using SwComponent;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SwComponent.PAD;
using SwUtil;

namespace SW25.GUI
{
    public partial class VwSystem_Spindle : UserControl, IViewControl
    {
        private int _spindleIndex;
        public int SpindleIndex
        {
            get => _spindleIndex;
            set
            {
                if (_spindleIndex != value)
                {
                    _spindleIndex = value;
                    Set(); // 값이 바뀔 때 자동으로 set() 호출
                }
            }
        }

        private ExNumberPadHelper _padHelper;

        public VwSystem_Spindle()
        {
            InitializeComponent();

            lbx_Spindle.DrawMode = DrawMode.OwnerDrawFixed;
            lbx_Spindle.ItemHeight = 75;
            lbx_Spindle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lbx_Spindle.DrawItem += _lbx_Spindle_DrawItem;
            lbx_Spindle.SelectedIndexChanged += _lbx_Spindle_SelectedIndexChanged;

            _LoadSpindleNames();

            if (lbx_Spindle.Items.Count > 0)
            {
                lbx_Spindle.SelectedIndex = 0;
            }

            Set();

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        private void _LoadSpindleNames()
        {
            lbx_Spindle.Items.Clear();
            foreach(int spindle in Spindle.Map)
            {
                try
                {
                    var setting = Spindle.Manager.GetInitSetting(spindle);
                    var spindlename = setting.Name?.ToString();

                    if (!string.IsNullOrEmpty(spindlename))
                        lbx_Spindle.Items.Add(spindlename);
                }
                catch
                {
                    break;
                }
            }
           
        }

        public void Open() 
        {
            //_LoadSpindleNames();

            //if (lbx_Spindle.Items.Count > 0)
            //    lbx_Spindle.SelectedIndex = 0;

            Set();

            OnTick();
        }
        public void Close() { }
        public void Release() { }
        public void OnTick() 
        {
            if (pnl_Stat.Enabled != Data.IsEnable) pnl_Stat.Enabled = Data.IsEnable;
            if (pnl_Run.Enabled != Data.IsEnable) pnl_Run.Enabled = Data.IsEnable;

            lbl_Servo.BackColor = Globals.COLOR_GL[Spindle.Manager.GetSpl(_spindleIndex).GetServo()];
            lbl_Alarm.BackColor = Globals.COLOR_GR[Spindle.Manager.GetSpl(_spindleIndex).GetAlarm()];
            lbl_Busy.BackColor = Globals.COLOR_GL[Spindle.Manager.GetSpl(_spindleIndex).GetBusy()];
            lbl_Cool.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_PCW_FLOW)];

            var spl = Spindle.Manager.GetSpl(_spindleIndex);
            lbl_Vel.Text = spl.GetVel().ToString();
            lbl_ErrorCode.Text = spl.GetError().ToString(); // 이부분 return 값 없음 추가 해야함
            lbl_Load.Text = spl.GetLoad().ToString("0.0");
            lbl_Cur.Text = spl.GetCurrent().ToString("0.000");
        }

        public void Get()
        {
            double.TryParse(txt_MaxVel.Text, out Spindle.Manager.GetRunSetting(_spindleIndex).MaxVel);
            double.TryParse(txt_MinVel.Text, out Spindle.Manager.GetRunSetting(_spindleIndex).MinVel);                
        }

        public void Set()
        {
            txt_MaxVel.Text = Spindle.Manager.GetRunSetting(_spindleIndex).MaxVel.ToString();
            txt_MinVel.Text = Spindle.Manager.GetRunSetting(_spindleIndex).MinVel.ToString();
        }

        private void _lbx_Spindle_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            Rectangle textRect = new Rectangle(
                e.Bounds.X + 5,
                e.Bounds.Y + 10,
                e.Bounds.Width - 10,
                e.Bounds.Height - 10
                
            );

            Brush bg = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                ? Brushes.Lime : Brushes.White;

            e.Graphics.FillRectangle(bg, textRect);

            using (StringFormat sf = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                string text = lbx_Spindle.Items[e.Index].ToString();
                e.Graphics.DrawString(text, e.Font, Brushes.Black, textRect, sf);
            }

            using (Pen pen = new Pen(Color.Gray))
            {
                e.Graphics.DrawRectangle(pen, textRect.X, textRect.Y, textRect.Width - 1, textRect.Height - 1);
            }
        }

        private void _lbx_Spindle_SelectedIndexChanged(object sender, EventArgs e)
        {
            SpindleIndex = lbx_Spindle.SelectedIndex;
        }

        private void btn_SrvOn_Click(object sender, EventArgs e)
        {
            Spindle.Manager.GetSpl(_spindleIndex).SetServo(true);

            IoUnitManager.Get(EIoUnitID.SPINDLE1_COOLANT).Set(true);
        }

        private void btn_SrvOff_Click(object sender, EventArgs e)
        {
            Spindle.Manager.GetSpl(_spindleIndex).SetServo(false);
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            Spindle.Manager.GetSpl(_spindleIndex).SetClear();
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            Spindle.Manager.GetSpl(_spindleIndex).Stop();
        }

        private async void btn_Run_Click(object sender, EventArgs e)
        {
            int rpm = SwMath.ToInt(txt_Pos.Text);
            if (rpm == 0)
            {
                Spindle.Manager.GetSpl(_spindleIndex).Stop();
            }
            else if (rpm < 0)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, "Spindle speed cannot be set to a negative value.");
            }
            else
            {
                await Spindle.Manager.GetSpl(_spindleIndex).RunSync(rpm);
            }
        }
    }
}
