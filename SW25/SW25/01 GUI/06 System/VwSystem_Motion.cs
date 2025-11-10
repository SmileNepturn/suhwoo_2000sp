using SwComponent;
using SwComponent.PAD;
using SwUtil;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwSystem_Motion : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        private int _axis;
        public int Axis
        {
            get => _axis;
            set
            {
                if (_axis != value)
                {
                    _axis = value;
                    Set(); // 값이 바뀔 때 자동으로 set() 호출
                }
            }
        }

        private double _step;
        private bool _isCus = false;
        private bool _isEnter = false;

        public VwSystem_Motion() 
        {
            InitializeComponent();

            _LoadAxisNames();
            _axis = (int)EAx.IN_CONV_R1;            // 가장 첫번째 축 ???

            if (lbx_Axis.Items.Count > 0)
                lbx_Axis.SelectedIndex = 0;

            btn_JogP.Tag = false;
            btn_JogN.Tag = true;

            rdb_1000um.Checked = true;
            _step = 1;

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        private void _LoadAxisNames()
        {
            lbx_Axis.Items.Clear();
            foreach (int axis in Motion.Map)
            {
                try
                {
                    var setting = Motion.Manager.GetInitSetting(axis);
                    var axisName = setting.Name?.ToString();

                    if (!string.IsNullOrEmpty(axisName))
                        lbx_Axis.Items.Add(axisName);
                }
                catch
                {
                    break;
                }
            }
        }

        public void Open()
        {
            OnTick();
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
            bool isEnable = Data.IsEnable && Data.IsRunAllow;
            if (pnl_Para.Enabled != Data.IsEnable) pnl_Para.Enabled = Data.IsEnable;
            if (pnl_Stat.Enabled != Data.IsEnable) pnl_Stat.Enabled = Data.IsEnable;
            if (pnl_Jog.Enabled != Data.IsEnable) pnl_Jog.Enabled = Data.IsEnable;
            if (pnl_Move.Enabled != Data.IsEnable) pnl_Move.Enabled = Data.IsEnable;
            if (pnl_Repeat.Enabled != isEnable) pnl_Repeat.Enabled = isEnable;
            if (pnl_RelativeM.Enabled != isEnable) pnl_RelativeM.Enabled = isEnable; 

            var axis = Motion.Manager.GetAxis(_axis);
            lbl_Servo.BackColor = Globals.COLOR_GL[axis.GetServo()];
            lbl_Alarm.BackColor = Globals.COLOR_GR[axis.GetAlarm()];
            lbl_Not.BackColor = Globals.COLOR_GL[axis.GetNOT()];
            lbl_Home.BackColor = Globals.COLOR_GL[axis.GetHomeSensor()];
            lbl_Pot.BackColor = Globals.COLOR_GL[axis.GetPOT()];
            lbl_Busy.BackColor = Globals.COLOR_GL[axis.GetBusy()];
            lbl_Inpos.BackColor = Globals.COLOR_GL[axis.GetInPos()];
            lbl_HDone.BackColor = Globals.COLOR_GL[axis.GetHomeDone()];
            
            lbl_Cmd.Text = axis.GetCmd().ToString("0.0000");
            lbl_Enc.Text = axis.GetEnc().ToString("0.0000");
            lbl_Vel.Text = axis.GetVel().ToString("0.0");
            lbl_Load.Text = axis.GetLoad().ToString("0.00");
            lbl_Err.Text = axis.GetError().ToString();
            
            ButtonChange();
            ButtonChange_Right();
        }
        public void ButtonChange()
        {

            if (btn_JogN.Text == "UP")
            {
                btn_JogN.CornerOption = BtnCornerOption.Top;
                btn_JogN.Padding = new Padding(0, 30, 0, 0);
                btn_JogN.Location = new Point(51, 58);
                btn_JogN.Size = new Size(138, 140);
            }
            else if(btn_JogN.Text == "DOWN")
            {
                btn_JogN.CornerOption = BtnCornerOption.Bottom;
                btn_JogN.Padding = new Padding(0, 0, 0, 30);
                btn_JogN.Location = new Point(51, 58);
                btn_JogN.Size = new Size(138, 141);
            }
            else 
            {
                btn_JogN.CornerOption = BtnCornerOption.Left;
                btn_JogN.Padding = new Padding(20, 0, 0, 0);
                btn_JogN.Location = new Point(49, 58);
                btn_JogN.Size = new Size(140, 140);
            }
        }

        public void ButtonChange_Right()
        {

            if (btn_JogP.Text == "DOWN")
            {
                btn_JogP.CornerOption = BtnCornerOption.Bottom;
                btn_JogP.Padding = new Padding(0, 0, 0, 30);
                btn_JogP.Location = new Point(369, 57);
                btn_JogP.Size = new Size(138, 141);
            }
            else if(btn_JogP.Text == "UP")
            {
                btn_JogP.CornerOption =  BtnCornerOption.Top;
                btn_JogP.Padding = new Padding(0, 30, 0, 0);
                btn_JogP.Location = new  Point(369, 57);
                btn_JogP.Size = new Size(138, 140);
            }
            else
            {
                btn_JogP.CornerOption = BtnCornerOption.Right;
                btn_JogP.Padding = new Padding(0, 0, 20, 0);
                btn_JogP.Location = new Point(369, 58);
                btn_JogP.Size = new Size(140, 140);
            }
        }
        
        public void Get()
        {
            var runSet = Motion.Manager.GetRunSetting(Axis);

            if (double.TryParse(txt_FastVel.Text, out double val)) runSet.FastVel = val;
            if (double.TryParse(txt_FastAcc.Text, out val)) runSet.FastAcc = val;
            if (double.TryParse(txt_FastDec.Text, out val)) runSet.FastDec = val;
            if (double.TryParse(txt_SlowVel.Text, out val)) runSet.SlowVel = val;
            if (double.TryParse(txt_SlowAcc.Text, out val)) runSet.SlowAcc = val;
            if (double.TryParse(txt_SlowDec.Text, out val)) runSet.SlowDec = val;
            if (double.TryParse(txt_LimitNeg.Text, out val)) runSet.NotLimitPos = val;
            if (double.TryParse(txt_LimitPos.Text, out val)) runSet.PotLimitPos = val;
        }

        public void Set()
        {
            txt_Pos.Text = "0";
            txt_Cus.Text = "0";

            var initSet = Motion.Manager.GetInitSetting(Axis);
            var runSet = Motion.Manager.GetRunSetting(Axis);
            double max = initSet.MaxSpeed;
            lbl_LowMax.Text = $"Min : 1mm/s  Max : {max}mm/s";
            lbl_HighMax.Text = $"Min : 1mm/s  Max : {max}mm/s";
            txt_FastVel.ExMax = max;
            txt_FastVel.Text = runSet.FastVel.ToString();
            txt_FastAcc.Text = runSet.FastAcc.ToString();
            txt_FastDec.Text = runSet.FastDec.ToString();
            txt_SlowVel.ExMax = max;
            txt_SlowVel.Text = runSet.SlowVel.ToString();
            txt_SlowAcc.Text = runSet.SlowAcc.ToString();
            txt_SlowDec.Text = runSet.SlowDec.ToString();
            txt_LimitNeg.Text = runSet.NotLimitPos.ToString();
            txt_LimitPos.Text = runSet.PotLimitPos.ToString();

            btn_JogN.Text = initSet.NegName;
            btn_JogP.Text = initSet.PosName;
            btn_RelMvN.Text = initSet.NegName;
            btn_RelMvP.Text = initSet.PosName;

        }
               
        private void _lbx_Axis_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            // 텍스트 박스 높이 90, 위,아래 간격 5을 표현하기 위해 위쪽 80만 사용
            Rectangle textRect = new Rectangle(
                e.Bounds.X+5,
                e.Bounds.Y + 5,
                e.Bounds.Width-10,
                80 // 텍스트+테두리 높이만
            );

            // 배경 색 (선택 여부)
            Brush bg = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                ? Brushes.LightGreen : Brushes.White;

            e.Graphics.FillRectangle(bg, textRect);

            // 텍스트 가운데 정렬
            using (StringFormat sf = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                string text = lbx_Axis.Items[e.Index].ToString();
                e.Graphics.DrawString(text, e.Font, Brushes.Black, textRect, sf);
            }

            // 외곽선
            using (Pen pen = new Pen(Color.Gray))
            {
                e.Graphics.DrawRectangle(pen, textRect.X, textRect.Y, textRect.Width - 1, textRect.Height - 1);
            }

        }

        private void _lbx_Axis_SelectedIndexChanged(object sender, EventArgs e)
        {
            Axis = (int)Enum.GetValues(typeof(EAx)).GetValue(lbx_Axis.SelectedIndex);
        }

        private void btn_SrvOn_Click(object sender, EventArgs e)
        {
            Motion.Manager.GetAxis(_axis).SetServo(true);
        }

        private void btn_SrvOff_Click(object sender, EventArgs e)
        {
            Motion.Manager.GetAxis(_axis).SetServo(false);
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            Motion.Manager.GetAxis(_axis).SetClear();
        }

        private async void btn_Home_Click(object sender, EventArgs e)
        {
            bool isRet = await MessageManager.ShowDialogAsync(
            "Would you like to set the current position as the origin position?\n" +
            "Warning : Setting the origin position may affect the base position or system position.");

            if (!isRet) return;

            this.Enabled = false;
            try
            {
                using (var cts = new CancellationTokenSource())
                {
                    bool ret = await Motion.Manager.GetAxis(_axis).SetHome(cts.Token);
                    MessageManager.ShowNotice(ret ? EMessageType.NOTICE : EMessageType.ERROR,
                                               ret ? "Set zero success." : "Set zero fail.");
                }
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Home failed: {ex.Message}");
            }
            finally
            {
                this.Enabled = true;
            }
        }

        private void btn_EStop_Click(object sender, EventArgs e)
        {
            Motion.Manager.GetAxis(_axis).EStop();
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            Motion.Manager.GetAxis(_axis).Stop();
        }

        private void btn_Move_Click(object sender, EventArgs e)
        {
            double pos = SwMath.ToDouble(txt_Pos.Text);
            string ret = Motion.Safty((EAx)_axis, pos);
            if (ret != Globals.NONE)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, ret);
                return;
            }

            Motion.Manager.GetAxis(_axis).MoveAbsF(pos);
        }

        private void btn_Jog_MouseDown(object sender, MouseEventArgs e)
        {
            var axis = Motion.Manager.GetAxis(_axis);
            
            bool isRev = (bool)(sender as Button).Tag;
            double pos = axis.GetEnc();
            if (!isRev && pos > Motion.Manager.GetRunSetting(_axis).PotLimitPos)
            {
                axis.Stop();
                return;
            }

            if (isRev && pos < Motion.Manager.GetRunSetting(_axis).NotLimitPos)
            {
                axis.Stop();
                return;
            }

            if (rdb_Fast.Checked)
            { axis.JogF(isRev); }
            else
            { axis.JogS(isRev); }
            _isEnter = true;
        }

        private void btn_Jog_MouseEnter(object sender, EventArgs e)
        {
            if (_isEnter)
            {
                var axis = Motion.Manager.GetAxis(_axis);
                bool isRev = (bool)(sender as Button).Tag;
                double pos = axis.GetEnc();
                if (!isRev && pos > Motion.Manager.GetRunSetting(_axis).PotLimitPos)
                {
                    _isEnter = false;
                    axis.Stop();
                    return;
                }

                if (isRev && pos < Motion.Manager.GetRunSetting(_axis).NotLimitPos)
                {
                    _isEnter = false;
                    axis.Stop();
                    return;
                }
            }
        }

        private void btn_Jog_MouseUp(object sender, MouseEventArgs e)
        {
            Motion.Manager.GetAxis(_axis).Stop();
            _isEnter = false;
        }

        private void btn_ReStart_Click(object sender, EventArgs e)
        {

        }

        private void btn_ReStop_Click(object sender, EventArgs e)
        {

        }

        private void rdb_Click(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (!rdb.Checked) return;

            if (double.TryParse(rdb.Tag?.ToString(), out double tag))
            {
                _isCus = (tag == 0);
                _step = tag;
            }
            else
            {
                _step = 0;
            }
        }

        private void btn_RelMvN_Click(object sender, EventArgs e)
        {
            if (_isCus) double.TryParse(txt_Cus.Text, out _step);

            string ret = Motion.Manager.GetAxis(_axis).IsReady(true, false, false);
            if (ret != SwTools.Define.SUCCESS)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, ret);
                return;
            }

            Motion.Manager.GetAxis(_axis).MoveRelF(-_step);
        }

        private void btn_RelMvP_Click(object sender, EventArgs e)
        {
            if (_isCus) double.TryParse(txt_Cus.Text, out _step);

            string ret = Motion.Manager.GetAxis(_axis).IsReady(true, false, false);
            if (ret != SwTools.Define.SUCCESS)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, ret);
                return;
            }

            Motion.Manager.GetAxis(_axis).MoveRelF(_step);
        }
    }
}
