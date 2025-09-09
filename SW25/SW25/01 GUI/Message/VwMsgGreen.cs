using SwUtil;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.MessageUI
{
    public partial class VwMsgGreen : UserControl, ICloseRequestable
    {
        public event EventHandler CloseRequested;

        private Timer _timer;
        private DateTime _dtTime;

        public VwMsgGreen()
        {
            InitializeComponent();

            _timer = new Timer();
            _timer.Interval = 100;
            _timer.Tick += _timer_Tick;
            _timer.Start();

            rdb_GreenOn.Checked = Option.General.GreenUse;
            rdb_GreenOff.Checked = !Option.General.GreenUse;
            txt_Time.Text = Option.General.GreenTime.ToString();
            rdb_CoolOn.Checked = Option.General.GreenAutoCool;
            rdb_CoolOff.Checked = !Option.General.GreenAutoCool;
            rdb_PumpOn.Checked = Option.General.GreenAutoPump;
            rdb_PumpOff.Checked = !Option.General.GreenAutoPump;

            btn_Save.Visible = Data.Level >= Option.Level.Option;
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            btn_Save.Visible = Data.Level >= Option.Level.Option;
            if (btn_Save.Visible)
            { btn_Save.Enabled = Data.IsEnable; }

            bool isEnable = rdb_GreenOn.Checked;

            if (pnl_Standby.Enabled != isEnable) pnl_Standby.Enabled = isEnable;
            if (pnl_Cool.Enabled != isEnable) pnl_Cool.Enabled = isEnable;
            if (pnl_Pump.Enabled != isEnable) pnl_Pump.Enabled = isEnable;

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
            Option.General.GreenUse = rdb_GreenOn.Checked;
            int.TryParse(txt_Time.Text, out Option.General.GreenTime);
            Option.General.GreenAutoCool = rdb_GreenOn.Checked;
            Option.General.GreenAutoPump = rdb_PumpOn.Checked;

            Option.Save_General();
            lbl_Text.Text = "Option file has been saved successfully.";
            lbl_Text.Visible = true;
            _dtTime = DateTime.Now;           
        }
    }
}
