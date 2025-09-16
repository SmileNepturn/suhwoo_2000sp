using SwComponent.PAD;
using SwUtil;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.MessageUI
{
    public partial class VwMsgWarm : UserControl, ICloseRequestable
    {
        public event EventHandler CloseRequested;

        private ExNumberPadHelper _padHelper;

        private Timer _timer;
        private DateTime _dtTime;

        public VwMsgWarm()
        {
            InitializeComponent();

            _timer = new Timer();
            _timer.Interval = 100;
            _timer.Tick += _timer_Tick;
            _timer.Start();

            txt_Vel.Enabled = Data.Level >= Option.Level.Option;
            txt_Time.Enabled = Data.Level >= Option.Level.Option;
            txt_Inter.Enabled = Data.Level >= Option.Level.Option;
            btn_Save.Visible = Data.Level >= Option.Level.Option;

            txt_Vel.Text = Option.General.WarmUp_Vel.ToString();
            txt_Time.Text = Option.General.WarmUp_Time.ToString();
            txt_Inter.Text = Option.General.WarmUp_Interval.ToString();

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            txt_Vel.Enabled = Data.Level >= Option.Level.Option;
            txt_Time.Enabled = Data.Level >= Option.Level.Option;
            txt_Inter.Enabled = Data.Level >= Option.Level.Option;
            btn_Save.Visible = Data.Level >= Option.Level.Option;
            if (btn_Save.Visible)
            { btn_Save.Enabled = Data.IsEnable; }

            if (Data.IsWarm)
            { lbl_Elp.Text = $"{(DateTime.Now - Data.WarmLastTime).TotalMinutes}/{Option.General.WarmUp_Interval}"; }
            else
            { lbl_Elp.Text = $"{Option.General.WarmUp_Interval}/{Option.General.WarmUp_Interval}"; }

            TimeSpan remain = Data.Grind[0].WarmUpTarget - DateTime.Now;
            if (Data.State == EState.MANUAL 
                && Data.CurSequence[ESequence.STAGE1] == EManual.GRD_WARMUP 
                && Data.Grind[0].WarmUpTarget != DateTime.MinValue)
            { lbl_Rem.Text = $"{(int)remain.TotalMinutes:D2}:{remain.Seconds:D2}";}
            else
            { lbl_Rem.Text = $"-/{Option.General.WarmUp_Time}"; }

            if (lbl_Text.Visible && (DateTime.Now - _dtTime).TotalSeconds > 3)
            { lbl_Text.Visible = false; }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            int.TryParse(txt_Vel.Text, out Option.General.WarmUp_Vel);
            int.TryParse(txt_Time.Text, out Option.General.WarmUp_Time);
            int.TryParse(txt_Inter.Text, out Option.General.WarmUp_Interval);
            Option.Save_General();
            lbl_Text.Text = "Option file has been saved successfully.";
            lbl_Text.Visible = true;
            _dtTime = DateTime.Now;
        }

        private void btn_Warm_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_WARMUP);
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            Data.IsButton[1] = true;
        }
    }
}
