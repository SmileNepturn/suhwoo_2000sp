using SwComponent;
using SwUtil.File;
using System;
using System.IO;
using System.Windows.Forms;

namespace SW25.GUI.WheelUI
{
    public partial class VwSett_WhlLst : UserControl, IViewControl
    {
        public delegate void EvtEdit(bool isSelect);
        public event EvtEdit GoEdit;

        /// <summary>
        /// 리스트에서 선택된 레시피 이름
        /// </summary>
        public string WheelName { get; private set; }

        public VwSett_WhlLst() : base()
        {
            InitializeComponent();
        }

        public void Open()
        {
            _ListUpdate();
        }

        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {

        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        /// <summary>
        /// 리스트 업데이트
        /// </summary>
        private void _ListUpdate()
        {            
            lbx_List.Items.Clear();

            string[] dirs = Directory.GetFiles(Paths.WHEEL);
            foreach (string dir in dirs)
            {
                lbx_List.Items.Add(Path.GetFileNameWithoutExtension(dir));
            }
        }

        /// <summary>
        /// 파일 선택되었을때 동작
        /// </summary>
        /// <param name="isSelected"></param>
        private void _Selected(bool isSelected)
        {
            btn_Copy.Enabled = isSelected;
            btn_Del.Enabled = isSelected;
            btn_Apply.Enabled = isSelected;

            WheelName = isSelected ? lbx_List.SelectedItem.ToString() : "";

            _DrawSummary();
        }

        private void _DrawSummary()
        {
            
        }

        private void lbx_List_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lbx_List.SelectedIndex;
            bool isSelect = index >= 0;
            GoEdit(isSelect);
            _Selected(isSelect);
        }

        /// <summary>
        /// 생성 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_New_Click(object sender, EventArgs e)
        {
            TInputMessage parm = new TInputMessage()
            {
                Title1 = "PAD name",
                IsVisible2 = false,
            };

            var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);

            if (isOk)
            {
                string path = $"{Paths.WHEEL}{value1}.pad";
                if (Directory.Exists(path))
                {
                    MessageManager.ShowNotice(EMessageType.WARNING, "PAD name already exists.");
                }
                else
                {
                    Files.Wheel whl = new Files.Wheel();
                    whl.New(value1);
                    _ListUpdate();
                }
            }
        }

        /// <summary>
        /// 복사 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_Copy_Click(object sender, EventArgs e)
        {
            TInputMessage parm = new TInputMessage()
            {
                Title1 = "From PAD",
                Title2 = "To PAD",
                Input1 = WheelName,
                IsDisable1 = true,
                IsVisible2 = true,
            };

            var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);

            if (isOk)
            {
                string src = $"{Paths.WHEEL}{WheelName}.whl";
                string dst = $"{Paths.WHEEL}{value2}.whl";

                File.Copy(src, dst);
                _ListUpdate();
            }
        }

        /// <summary>
        /// 삭제 버튼
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_Del_Click(object sender, EventArgs e)
        {
            string text = $"Are you sure you want to delete the [{WheelName}]?";

            var isYes = await MessageManager.ShowDialogAsync(text);

            if (isYes)
            {
                string path = $"{Paths.WHEEL}{WheelName}.pad";
                File.Delete(path);
                _ListUpdate();
            }
        }

        /// <summary>
        /// 적용 버튼 (장비에 적용)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_Apply_Click(object sender, EventArgs e)
        {
            Data.Grind[0].Pad.Load(WheelName);
            LastConfig.Data.Wheel[0] = WheelName;
            LastConfig.Save();
        }
    }
}
