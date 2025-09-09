using SwComponent;
using SwUtil;
using System.Windows.Forms;
using SwComponent.PAD;

namespace SW25.GUI.PositionUI
{
    public partial class VwSett_PosBse_Dim : UserControl, IViewControl
    {
        private readonly int _num;
        private ExNumberPadHelper _padHelper;

        public VwSett_PosBse_Dim(int num) 
        {
            InitializeComponent();

            _num = num;

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            Set();
            OnTick();
        }

        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {
            this.Enabled = (Data.State == EState.IDLE || Data.State == EState.ERROR);
        }

        public void Get()
        {
            var grind = PosBase.Grinds[_num];

            grind.Dim_Ts2TblCenter = SwMath.ToDouble(txt_Ts2Tbl.Text);
            grind.Dim_Ts2DrsCenter = SwMath.ToDouble(txt_Ts2Drs.Text);
            grind.Dim_Ts2Pin = SwMath.ToDouble(txt_Ts2Pin.Text);
            grind.Dim_TblCenter2Insp = SwMath.ToDouble(txt_Tbl2Insp.Text);
            grind.Dim_DrsCover = SwMath.ToDouble(txt_DrsCover.Text);
        }

        public void Set()
        {
            var grind = PosBase.Grinds[_num];
            txt_Ts2Tbl.Text = grind.Dim_Ts2TblCenter.ToString();
            txt_Ts2Drs.Text = grind.Dim_Ts2DrsCenter.ToString();
            txt_Ts2Pin.Text = grind.Dim_Ts2Pin.ToString();
            txt_Tbl2Insp.Text = grind.Dim_TblCenter2Insp.ToString();
            txt_DrsCover.Text = grind.Dim_DrsCover.ToString();
        }
    }
}
