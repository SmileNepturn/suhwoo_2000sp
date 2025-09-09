using SwComponent;
using SwUtil;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwSett_RcpEdt_Lsr : UserControl, IViewControl
    {
        public VwSett_RcpEdt_Lsr()
        {
            InitializeComponent();
        }

        public void Open()
        {
            Set();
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
            int.TryParse(txt_SegCount.Text, out Data.TempRecipe.Segment.Count);
            double.TryParse(txt_SegHeight.Text, out Data.TempRecipe.Segment.Height);
            double.TryParse(txt_GapHeight.Text, out Data.TempRecipe.Segment.GapHeight);
            double.TryParse(txt_MeaGap.Text, out Data.TempRecipe.Segment.MeasureGap);
            double.TryParse(txt_MeaRange.Text, out Data.TempRecipe.Segment.MeasureRange);
            double.TryParse(txt_StartPos.Text, out Data.TempRecipe.Segment.StartPos);

            Data.TempRecipe.LaserHead[0] = ckb_Head1.Checked;
            Data.TempRecipe.LaserHead[1] = ckb_Head2.Checked;
            Data.TempRecipe.LaserHead[2] = ckb_Head3.Checked;

            _GetSeg();
        }

        public void Set()
        {
            txt_SegCount.Text = Data.TempRecipe.Segment.Count.ToString();
            txt_SegHeight.Text = Data.TempRecipe.Segment.Height.ToString();
            txt_GapHeight.Text = Data.TempRecipe.Segment.GapHeight.ToString();
            txt_MeaGap.Text = Data.TempRecipe.Segment.MeasureGap.ToString();
            txt_MeaRange.Text = Data.TempRecipe.Segment.MeasureRange.ToString();
            txt_StartPos.Text = Data.TempRecipe.Segment.StartPos.ToString();

            ckb_Head1.Checked = Data.TempRecipe.LaserHead[0];
            ckb_Head2.Checked = Data.TempRecipe.LaserHead[1];
            ckb_Head3.Checked = Data.TempRecipe.LaserHead[2];

            _DrawSeg(Data.TempRecipe.Segment.Count);
        }

        private void btn_Set_Click(object sender, System.EventArgs e)
        {
            int cnt = SwMath.ToInt(txt_SegCount.Text);
            Data.TempRecipe.Segment.Segments = new Files.TRecipeSegment[cnt];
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
                if (Data.TempRecipe.Segment.Segments.Length > i)
                {
                    ckb.Checked = Data.TempRecipe.Segment.Segments[i].Use;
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
            double startPos = Data.TempRecipe.Segment.StartPos;
            int cnt = pnl_Seg.Controls.Count;
            Data.TempRecipe.Segment.Segments = new Files.TRecipeSegment[cnt];
            for (int i = 0; i < cnt; i++)
            {
                Data.TempRecipe.Segment.Segments[i].Use = ((CheckBox)pnl_Seg.Controls[i]).Checked;
                double start = (Data.TempRecipe.Segment.Height * i) + (Data.TempRecipe.Segment.GapHeight * i);
                start = SwMath.Add(startPos, start);
                Data.TempRecipe.Segment.Segments[i].Start = SwMath.Add(start, Data.TempRecipe.Segment.MeasureGap);
                Data.TempRecipe.Segment.Segments[i].End = SwMath.Add(Data.TempRecipe.Segment.Segments[i].Start, Data.TempRecipe.Segment.MeasureRange);
            }
        }
    }
}
