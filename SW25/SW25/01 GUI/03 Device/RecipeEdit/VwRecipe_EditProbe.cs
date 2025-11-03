using SW25.Files;
using SwComponent;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwRecipe_EditProbe : UserControl, IViewControl
    {
        private int _index = 0;
        private ExMeasurePanel[] _pnl = new ExMeasurePanel[2];

        public VwRecipe_EditProbe()
        {
            InitializeComponent();

            for (int i = 0; i < 2; i++)
            {
                _pnl[i] = new ExMeasurePanel
                {
                    Width = 800,
                    Height = 800,
                    Margin = new Padding(0),
                    Location = new Point(0, 0),
                    ExAntiAlias = true,
                    ExShowLabels = false
                };

                pnl_Base.Controls.Add(_pnl[i]);
            }

            cmb_Src.Items.Clear();
            cmb_Dst.Items.Clear();
            foreach(var type in Enum.GetValues(typeof( EMeasureType)))
            {
                cmb_Src.Items.Add(type);
                cmb_Dst.Items.Add(type);
            }
        }

        public void Open()
        {
            Globals.Number = rdb_Stage1.Checked ? 0 : 1;
            _pnl[_index].ClearPoints();
            Set();
            _pnl[_index].BringToFront();
            lbl_Group.Text = Data.EditRecipe[Globals.Number].Group;
            lbl_Recipe.Text = Data.EditRecipe[Globals.Number].Name;
        }

        public void Close()
        {

        }

        public void Release()
        {
            pnl_Base.Controls.Clear();
            foreach (var pnl in _pnl)
            {
                pnl.Dispose();
            }
        }

        public void OnTick()
        {
            int cnt = _pnl[_index].SelectedPoints.Count;
            pnl_Align.Enabled = cnt > 1 && _pnl[_index].RefPoint != null;
            pnl_1st.Enabled = cnt > 0;
            lbl_1stX.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Pt.X.ToString() : "-";
            lbl_1stY.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Pt.Y.ToString() : "-";
            lbl_1stXpos.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Offset.X.ToString() : "-";
            lbl_1stYpos.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Offset.Y.ToString() : "-";
            lbl_Count.Text = cnt.ToString();
        }

        public void Get()
        {
            _pnl[0].Get(Data.EditRecipe[Globals.Number].BfPoints);
            _pnl[1].Get(Data.EditRecipe[Globals.Number].AfPoints);

            int top = SwMath.ToInt(txt_Top.Text);
            int bottom = SwMath.ToInt(txt_Bottom.Text);

            var allPoints = Data.EditRecipe[Globals.Number].BfPoints.Values.SelectMany(list => list).ToList();
            int count = allPoints.Count;
            if (count < top || count < bottom)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, "The specified number exceeds the total count.");
                return;
            }

            Data.EditRecipe[Globals.Number].TopCount = SwMath.ToInt(txt_Top.Text);
            Data.EditRecipe[Globals.Number].BottomCount = SwMath.ToInt(txt_Bottom.Text);

            // 화면 갱신용
            _pnl[0].Set(Data.EditRecipe[Globals.Number].Width, Data.EditRecipe[Globals.Number].Height, Data.EditRecipe[Globals.Number].BfPoints);
            _pnl[1].Set(Data.EditRecipe[Globals.Number].Width, Data.EditRecipe[Globals.Number].Height, Data.EditRecipe[Globals.Number].AfPoints);
        }

        public void Set()
        {
            _pnl[0].Set(Data.EditRecipe[Globals.Number].Width, Data.EditRecipe[Globals.Number].Height, Data.EditRecipe[Globals.Number].BfPoints);
            _pnl[1].Set(Data.EditRecipe[Globals.Number].Width, Data.EditRecipe[Globals.Number].Height, Data.EditRecipe[Globals.Number].AfPoints);

            txt_Top.Text = Data.EditRecipe[Globals.Number].TopCount.ToString();
            txt_Bottom.Text = Data.EditRecipe[Globals.Number].BottomCount.ToString();

            if (Data.EditRecipe[Globals.Number].ExistImage())
            {
                foreach (var pnl in _pnl)
                {
                    pnl.SetBackgroundImageFromFile(Data.EditRecipe[Globals.Number].GetImagePath());
                }
            }
        }

        private async void btn_AlignX_Click(object sender, EventArgs e)
        {
            string msg = "Would you like to horizontally align the selected points?\r\nWhen executed, the selected points will be aligned to the same horizontally row.";
            bool result = await MessageManager.ShowDialogAsync(msg);
            if (result)
                _pnl[_index].AlignX();
        }

        private async void btn_AlignY_Click(object sender, EventArgs e)
        {
            string msg = "Would you like to vertically align the selected points?\r\nWhen executed, the selected points will be aligned to the same vertical column.";
            bool result = await MessageManager.ShowDialogAsync(msg);
            if (result)
                _pnl[_index].AlignY();
        }

        private void rdb_Type_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (!rdb.Checked) { return; }
            int index = rdb_Bf.Checked ? 0 : 1;
            if (index != _index)
            {
                _index = index;
                _pnl[_index].BringToFront();
            }
        }

        private void btn_ImgLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "PNG File Open";
                dlg.Filter = "PNG Image (*.png)|*.png";
                dlg.Multiselect = false; // 여러 개 선택 허용 여부
                dlg.InitialDirectory = Paths.RECIPE;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string filePath = dlg.FileName;
                    string dstPath = Data.EditRecipe[Globals.Number].GetImagePath();
                    if (filePath != dstPath)
                    {
                        File.Copy(filePath, dstPath, true);
                        foreach (var pnl in _pnl)
                        {
                            pnl.SetBackgroundImageFromFile(dstPath);
                        }
                    }
                }
            }
        }

        private void btn_Copy_Click(object sender, EventArgs e)
        {
            if (cmb_Src.SelectedIndex < 0 || cmb_Dst.SelectedIndex < 0)
            { return; }

            EMeasureType src = (EMeasureType)cmb_Src.SelectedIndex;
            EMeasureType dst = (EMeasureType)cmb_Dst.SelectedIndex;
            Data.EditRecipe[Globals.Number].CopyPoints(src, dst);

            Set();

            MessageManager.ShowNotice(EMessageType.NOTICE, "Points have been successfully copied.");
        }
        private void rdb_Contact_CheckedChanged(object sender, EventArgs e)
        {
            //RadioButton rdb = sender as RadioButton;
            if (!(sender is RadioButton r) || !r.Checked) return;

            // 전 스테이지 편집값 먼저 저장
            Get();

            // 대상 스테이지 결정
            int next = rdb_Stage1.Checked ? 0 : 1;
            if (next == Globals.Number) return;

            Globals.Number = next;

            // 새 스테이지 값 화면에 로드
            Set();
        }
    }
}
