using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.MessageUI
{   
    public partial class VwMsgSafty : UserControl, ICloseRequestable
    {
        public event EventHandler CloseRequested;

        private Timer _timer = new Timer();

        public VwMsgSafty()
        {
            InitializeComponent();

            _timer.Interval = 100;
            _timer.Tick += _timer_Tick;
            _timer.Start();
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            bool isTeach = !Io.Get(EIo.X_MAIN_SAFTY_MODE_KEY);
            btn_AllLock.Enabled = isTeach;
            btn_AllUnlock.Enabled = isTeach;
            ckb_Lock1.Enabled = isTeach;
            ckb_Lock2.Enabled = isTeach;
            ckb_Lock3.Enabled = isTeach;
            ckb_Lock4.Enabled = isTeach;
            ckb_Lock5.Enabled = isTeach;

            ckb_Lock1.Checked = Io.Get(EIo.Y_MAIN_DOOR1_LOCK);
            ckb_Lock1.Text = ckb_Lock1.Checked ? "DOOR #1\nLOCK" : "DOOR #1\nUNLOCK";
            ckb_Lock2.Checked = Io.Get(EIo.Y_MAIN_DOOR2_LOCK);
            ckb_Lock2.Text = ckb_Lock2.Checked ? "DOOR #2\nLOCK" : "DOOR #2\nUNLOCK";
            ckb_Lock3.Checked = Io.Get(EIo.Y_MAIN_DOOR3_LOCK);
            ckb_Lock3.Text = ckb_Lock3.Checked ? "DOOR #3\nLOCK" : "DOOR #3\nUNLOCK";
            ckb_Lock4.Checked = Io.Get(EIo.Y_MAIN_DOOR4_LOCK);
            ckb_Lock4.Text = ckb_Lock4.Checked ? "DOOR #4\nLOCK" : "DOOR #4\nUNLOCK";
            ckb_Lock5.Checked = Io.Get(EIo.Y_MAIN_DOOR5_LOCK);
            ckb_Lock5.Text = ckb_Lock5.Checked ? "DOOR #5\nLOCK" : "DOOR #5\nUNLOCK";

            lbl_Lock1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_DOOR1_UNLOCK)];
            lbl_Lock1.Text = Io.Get(EIo.X_MAIN_DOOR1_UNLOCK) ? "DOOR #1\nUNLOCK" : "DOOR #1\nLOCK";
            lbl_Lock2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_DOOR2_UNLOCK)];
            lbl_Lock2.Text = Io.Get(EIo.X_MAIN_DOOR2_UNLOCK) ? "DOOR #2\nUNLOCK" : "DOOR #2\nLOCK";
            lbl_Lock3.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_DOOR3_UNLOCK)];
            lbl_Lock3.Text = Io.Get(EIo.X_MAIN_DOOR3_UNLOCK) ? "DOOR #3\nUNLOCK" : "DOOR #3\nLOCK";
            lbl_Lock4.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_DOOR4_UNLOCK)];
            lbl_Lock4.Text = Io.Get(EIo.X_MAIN_DOOR4_UNLOCK) ? "DOOR #4\nUNLOCK" : "DOOR #4\nLOCK";
            lbl_Lock5.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_DOOR5_UNLOCK)];
            lbl_Lock5.Text = Io.Get(EIo.X_MAIN_DOOR5_UNLOCK) ? "DOOR #5\nUNLOCK" : "DOOR #5\nLOCK";

            lbl_Jig1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_MANUAL_JIG_DETECT1)];
            lbl_Jig2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_MANUAL_JIG_DETECT2)];

            lbl_CoverL.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_GRIND_COVER_LEFT_CLOSE)];
            lbl_CoverL.Text = Io.Get(EIo.X_GRIND_COVER_LEFT_CLOSE) ? "LEFT COVER\nOPEN" : "LEFT COVER\nCLOSE";
            lbl_CoverR.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_GRIND_COVER_RIGHT_CLOSE)];
            lbl_CoverR.Text = Io.Get(EIo.X_GRIND_COVER_RIGHT_CLOSE) ? "RIGHT COVER\nOPEN" : "RIGHT COVER\nCLOSE";

            lbl_Key.Text = isTeach ? "TEACH" : "AUTO";
            lbl_Key.BackColor = Globals.COLOR_GL[!isTeach];

            lbl_Auto.Text = Io.Get(EIo.Y_MAIN_SAFTY_KEY_LOCK) ? "AUTO MODE\nALLOWED" : "AUTO MODE\nNOT ALLOWED";
            lbl_Auto.BackColor = Globals.COLOR_GR[Io.Get(EIo.Y_MAIN_SAFTY_KEY_LOCK)];
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();

            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btn_AllLock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.X_MAIN_SAFTY_MODE_KEY)) { return; }

            Io.Set(EIo.Y_MAIN_DOOR1_LOCK, true);
            Io.Set(EIo.Y_MAIN_DOOR2_LOCK, true);
            Io.Set(EIo.Y_MAIN_DOOR3_LOCK, true);
            Io.Set(EIo.Y_MAIN_DOOR4_LOCK, true);
            Io.Set(EIo.Y_MAIN_DOOR5_LOCK, true);
        }

        private void btn_AllUnlock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.X_MAIN_SAFTY_MODE_KEY)) { return; }

            Io.Set(EIo.Y_MAIN_DOOR1_LOCK, false);
            Io.Set(EIo.Y_MAIN_DOOR2_LOCK, false);
            Io.Set(EIo.Y_MAIN_DOOR3_LOCK, false);
            Io.Set(EIo.Y_MAIN_DOOR4_LOCK, false);
            Io.Set(EIo.Y_MAIN_DOOR5_LOCK, false);
        }

        private void ckb_Lock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.X_MAIN_SAFTY_MODE_KEY)) { return; }

            CheckBox ckb = sender as CheckBox;
            int tag = int.Parse(ckb.Tag.ToString());

            switch(tag)
            {
                case 1:
                    Io.Set(EIo.Y_MAIN_DOOR1_LOCK);
                    break;
                case 2:
                    Io.Set(EIo.Y_MAIN_DOOR2_LOCK);
                    break;
                case 3:
                    Io.Set(EIo.Y_MAIN_DOOR3_LOCK);
                    break;
                case 4:
                    Io.Set(EIo.Y_MAIN_DOOR4_LOCK);
                    break;
                case 5:
                    Io.Set(EIo.Y_MAIN_DOOR5_LOCK);
                    break;
            }
        }

        private void lbl_Key_Click(object sender, EventArgs e)
        {
            if (Data.IsVirtual)
                Io.Set(EIo.X_MAIN_SAFTY_MODE_KEY);
        }
    }
}
