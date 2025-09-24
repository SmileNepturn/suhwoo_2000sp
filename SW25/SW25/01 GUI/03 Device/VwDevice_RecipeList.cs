using SwComponent;
using SwUtil.File;
using System;
using System.IO;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwDevice_RecipeList : UserControl, IViewControl
    {
        public delegate void EvtEdit(bool isSelect);
        public event EvtEdit GoEdit;

        /// <summary>
        /// 리스트에서 선택된 그룹이름
        /// </summary>
        public string Group { get; private set; }
        /// <summary>
        /// 리스트에서 선택된 레시피 이름
        /// </summary>
        public string Recipe { get; private set; }

        private VwDevice_RecipeSum _vwSumm = new VwDevice_RecipeSum();

        public VwDevice_RecipeList() : base()
        {
            InitializeComponent();

            pnl_Summary.Controls.Add(_vwSumm);
            _vwSumm.Visible = false;
        }

        public void Open()
        {
            _GroupListUpdate();
        }

        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {
            GoEdit(lbx_Recipe.SelectedIndex >= 0);
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        /// <summary>
        /// 리스트에 그룹 내용을 업데이트
        /// </summary>
        private void _GroupListUpdate()
        {
            lbx_Group.Items.Clear();

            string[] dirs = Directory.GetDirectories(Paths.RECIPE);                      
            foreach (string dir in dirs)
            {
                lbx_Group.Items.Add(Path.GetFileName(dir));
            }

            lbx_Group.ClearSelected();
            lbx_Recipe.Items.Clear();
            _GroupSelected(false);
        }

        /// <summary>
        /// 그룹을 선택되었을때 동작
        /// </summary>
        /// <param name="isSelected"></param>
        private void _GroupSelected(bool isSelected)
        {
            btn_GCopy.Enabled = isSelected;
            btn_GDel.Enabled = isSelected;
            btn_RNew.Enabled = isSelected;
            btn_RCopy.Enabled = false;
            btn_RDel.Enabled = false;
            btn_Apply.Enabled = false;

            Group = isSelected ? lbx_Group.SelectedItem.ToString() : "";
            _RecipeListUpdate();
            _RecipeSelected(false);
        }

        /// <summary>
        /// 레시피 리스트 업데이트
        /// </summary>
        private void _RecipeListUpdate()
        {            
            lbx_Recipe.Items.Clear();

            // .rcp 파일만 가져오기
            string[] files = Directory.GetFiles(Path.Combine(Paths.RECIPE, Group), "*.rcp");
            foreach (string dir in files)
            {
                lbx_Recipe.Items.Add(Path.GetFileNameWithoutExtension(dir));
            }
        }

        /// <summary>
        /// 레시피 선택되었을때 동작
        /// </summary>
        /// <param name="isSelected"></param>
        private void _RecipeSelected(bool isSelected)
        {
            btn_RCopy.Enabled = isSelected;
            btn_RDel.Enabled = isSelected;
            btn_Apply.Enabled = isSelected;

            Recipe = isSelected ? lbx_Recipe.SelectedItem.ToString() : "";

            _DrawSummary(isSelected);
        }

        private void _DrawSummary(bool isShow)
        {
            if (isShow)
            { _vwSumm.Set(Group, Recipe); }
            _vwSumm.Visible = isShow;
        }

        private void lbx_Group_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lbx_Group.SelectedIndex;
            _GroupSelected(index >= 0);
        }

        private void lbx_Recipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lbx_Recipe.SelectedIndex;
            bool isSelect = index >= 0;
            
            _RecipeSelected(isSelect);
        }

        /// <summary>
        /// 그룹 생성 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_GNew_Click(object sender, EventArgs e)
        {
            TInputMessage parm = new TInputMessage()
            {
                Title1 = "Group name",
                IsVisible2 = false,
            };

            var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);

            if (isOk)
            {
                string path = $"{Paths.RECIPE}{value1}\\";
                if (Directory.Exists(path))
                {
                    MessageManager.ShowNotice(EMessageType.WARNING, "Group name already exists.");
                }
                else
                {
                    Directory.CreateDirectory(path);
                    _GroupListUpdate();
                }
            }
        }

        /// <summary>
        /// 그룹 복사 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_GCopy_Click(object sender, EventArgs e)
        {
            TInputMessage parm = new TInputMessage()
            {
                Title1 = "From Group",
                Title2 = "To Group",
                Input1 = Group,
                IsDisable1 = true,
                IsVisible2 = true,
            };

            var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);

            if (isOk)
            {
                string src = $"{Paths.RECIPE}{Group}\\";
                string dst = $"{Paths.RECIPE}{value2}\\";

                DirectoryHelper.CopyDirectory(src, dst);
                _GroupListUpdate();
            }
        }

        /// <summary>
        /// 그룹 삭제 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_GDel_Click(object sender, EventArgs e)
        {
            string text = $"Are you sure you want to delete the [{Group}]?";

            var isYes = await MessageManager.ShowDialogAsync(text);

            if (isYes)
            {
                string path = $"{Paths.RECIPE}{Group}\\";
                Directory.Delete(path, true);
                _GroupListUpdate();
            }
        }

        /// <summary>
        /// 레시피 생성 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_RNew_Click(object sender, EventArgs e)
        {
            TInputMessage parm = new TInputMessage()
            {
                Title1 = "Recipe name",
                IsVisible2 = false,
            };

            var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);

            if (isOk)
            {
                string path = $"{Paths.RECIPE}{Group}\\{value1}.rcp";
                if (Directory.Exists(path))
                {
                    MessageManager.ShowNotice(EMessageType.WARNING, "Recipe name already exists.");
                }
                else
                {
                    Files.Recipe recipe = new Files.Recipe(Group, value1);
                    recipe.Save();
                    _RecipeListUpdate();
                }
            }
        }

        /// <summary>
        /// 레시피 복사 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_RCopy_Click(object sender, EventArgs e)
        {
            TInputMessage parm = new TInputMessage()
            {
                Title1 = "From Recipe",
                Title2 = "To Recipe",
                Input1 = Recipe,
                IsDisable1 = true,
                IsVisible2 = true,
            };

            var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);

            if (isOk)
            {
                string src = $"{Paths.RECIPE}{Group}\\{Recipe}.rcp";
                string dst = $"{Paths.RECIPE}{Group}\\{value2}.rcp";

                File.Copy(src, dst);
                string srcImg = $"{Paths.RECIPE}{Group}\\{Recipe}.png";
                if (File.Exists(srcImg))
                {
                    string dstImg = $"{Paths.RECIPE}{Group}\\{value2}.png";
                    File.Copy(srcImg, dstImg, true);
                }
                _RecipeListUpdate();
            }
        }

        /// <summary>
        /// 레시피 삭제 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_RDel_Click(object sender, EventArgs e)
        {
            string text = $"Are you sure you want to delete the [{Recipe}]?";

            var isYes = await MessageManager.ShowDialogAsync(text);

            if (isYes)
            {
                string path = $"{Paths.RECIPE}{Group}\\{Recipe}.rcp";
                File.Delete(path);
                _RecipeListUpdate();
            }
        }

        /// <summary>
        /// 레시피 적용 버튼 (장비에 적용)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_Apply_Click(object sender, EventArgs e)
        {
            Data.RecipeApply(Group, Recipe);
        }
    }
}
