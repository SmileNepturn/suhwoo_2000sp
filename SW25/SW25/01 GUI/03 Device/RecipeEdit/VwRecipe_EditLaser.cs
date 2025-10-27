using SwComponent;
using SwComponent.PAD;
using SwUtil;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwRecipe_EditLaser : UserControl, IViewControl
    {
        private int _number = 0;
        private ExNumberPadHelper _padHelper;

        public VwRecipe_EditLaser()
        {
            InitializeComponent();

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            _number = rdb_Stage1.Checked ? 0 : 1;
            Set();
            lbl_Group.Text = Data.EditRecipe[_number].Group;
            lbl_Recipe.Text = Data.EditRecipe[_number].Name;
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
            int.TryParse(txt_SegCount.Text,     out Data.EditRecipe[_number].Segment.Count);
            double.TryParse(txt_SegHeight.Text, out Data.EditRecipe[_number].Segment.Height);
            double.TryParse(txt_GapHeight.Text, out Data.EditRecipe[_number].Segment.GapHeight);
            double.TryParse(txt_MeaGap.Text,    out Data.EditRecipe[_number].Segment.MeasureGap);
            double.TryParse(txt_MeaRange.Text,  out Data.EditRecipe[_number].Segment.MeasureRange);
            double.TryParse(txt_1stOffset.Text, out Data.EditRecipe[_number].Segment.StartOffset);

            Data.EditRecipe[_number].LaserHead[0] = ckb_Head1.Checked;
            Data.EditRecipe[_number].LaserHead[1] = ckb_Head2.Checked;
            Data.EditRecipe[_number].LaserHead[2] = ckb_Head3.Checked;

            _GetSeg();
        }

        public void Set()
        {
            txt_SegCount.Text       = Data.EditRecipe[_number].Segment.Count.ToString();
            txt_SegHeight.Text      = Data.EditRecipe[_number].Segment.Height.ToString();
            txt_GapHeight.Text      = Data.EditRecipe[_number].Segment.GapHeight.ToString();
            txt_MeaGap.Text         = Data.EditRecipe[_number].Segment.MeasureGap.ToString();
            txt_MeaRange.Text       = Data.EditRecipe[_number].Segment.MeasureRange.ToString();
            txt_1stOffset.Text      = Data.EditRecipe[_number].Segment.StartOffset.ToString();

            ckb_Head1.Checked = Data.EditRecipe[_number].LaserHead[0];
            ckb_Head2.Checked = Data.EditRecipe[_number].LaserHead[1];
            ckb_Head3.Checked = Data.EditRecipe[_number].LaserHead[2];

            _DrawSeg(Data.EditRecipe[_number].Segment.Count);
        }

        private void btn_Set_Click(object sender, System.EventArgs e)
        {
            int cnt = SwMath.ToInt(txt_SegCount.Text);
            Data.EditRecipe[_number].Segment.Segments = new Files.TRecipeSegment[cnt];
            _DrawSeg(cnt);
        }

        private void _DrawSeg(int count)
        {
            pnl_Seg.Controls.Clear();

            for (int i = 0; i < count; i++)
            {
                CheckBox ckb = new CheckBox();
                ckb.Name = "ckb_Seg" + i;
                ckb.AutoSize = false;
                ckb.Size = new Size(330, 60);
                ckb.Appearance = Appearance.Button;
                ckb.FlatStyle = FlatStyle.Flat;
                ckb.FlatAppearance.BorderColor = Color.Black;
                ckb.FlatAppearance.BorderSize = 2;
                ckb.FlatAppearance.CheckedBackColor = Color.Lime;
                ckb.TextAlign = ContentAlignment.MiddleCenter;
                ckb.Margin = new Padding(10, 10, 10, 0);
                ckb.BackColor = Color.White;
                ckb.Text = $"Segment {(i + 1):D3}";
                if (Data.EditRecipe[_number].Segment.Segments.Length > i)
                {
                    ckb.Checked = Data.EditRecipe[_number].Segment.Segments[i].Use;
                }
                else
                {
                    ckb.Checked = false;
                }
                pnl_Seg.Controls.Add(ckb);
            }
        }

        private void _GetSeg()
        {
            // 시작위치는 레이저가 테이블 중앙에서 옵셋만큼 이동한 위치
            double startPos = SwMath.Sub(PosBase.GetPos_Tbl2Lsr(0), Data.EditRecipe[_number].Segment.StartOffset);
            int cnt = pnl_Seg.Controls.Count;
            Data.EditRecipe[_number].Segment.Segments = new Files.TRecipeSegment[cnt];
            for (int i = 0; i < cnt; i++)
            {
                Data.EditRecipe[_number].Segment.Segments[i].Use = ((CheckBox)pnl_Seg.Controls[i]).Checked;
                double start = (Data.EditRecipe[_number].Segment.Height * i) + (Data.EditRecipe[_number].Segment.GapHeight * i);
                start = SwMath.Add(startPos, start);
                Data.EditRecipe[_number].Segment.Segments[i].Start = SwMath.Add(start, Data.EditRecipe[_number].Segment.MeasureGap);
                Data.EditRecipe[_number].Segment.Segments[i].End = SwMath.Add(Data.EditRecipe[_number].Segment.Segments[i].Start, Data.EditRecipe[_number].Segment.MeasureRange);
            }
        }
        private void rdb_Contact_CheckedChanged(object sender, EventArgs e)
        {
            //RadioButton rdb = sender as RadioButton;
            if (!(sender is RadioButton r) || !r.Checked) return;

            // 전 스테이지 편집값 먼저 저장
            Get();

            // 대상 스테이지 결정
            int next = rdb_Stage1.Checked ? 0 : 1;
            if (next == _number) return;

            _number = next;

            // 새 스테이지 값 화면에 로드
            Set();
        }
    }
}
