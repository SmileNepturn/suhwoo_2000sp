using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.MessageUI
{   
    public partial class VwMsgSafty : UserControl, ICloseRequestable
    {
        public event EventHandler CloseRequested;

        private bool _bAutoTechKey = false;         // Auto Teach Key가 On 되었는가 ?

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
            // Auto Teach Key가 Off 되었는가 ? -> Teaching 가능 모드여부
            _bAutoTechKey = Io.Get(EIo.X_MAIN_AUTO_TEACH_KEY);         
            btn_AllLock.Enabled     = !_bAutoTechKey;
            btn_AllUnlock.Enabled   = !_bAutoTechKey;
            ckb_Lock1.Enabled = !_bAutoTechKey;
            ckb_Lock2.Enabled = !_bAutoTechKey;
            ckb_Lock3.Enabled = !_bAutoTechKey;
            ckb_Lock4.Enabled = !_bAutoTechKey;
            ckb_Lock5.Enabled = !_bAutoTechKey;

            ckb_Lock1.Checked = Io.Get(EIo.X_MAIN_DOOR_LD_FRONT1);
            ckb_Lock1.Text = ckb_Lock1.Checked ? "DOOR #1\nLOCK" : "DOOR #1\nUNLOCK";
            ckb_Lock2.Checked = Io.Get(EIo.X_MAIN_DOOR_LD_FRONT2);
            ckb_Lock2.Text = ckb_Lock2.Checked ? "DOOR #2\nLOCK" : "DOOR #2\nUNLOCK";
            ckb_Lock3.Checked = Io.Get(EIo.X_MAIN_DOOR_LD_FRONT3);
            ckb_Lock3.Text = ckb_Lock3.Checked ? "DOOR #3\nLOCK" : "DOOR #3\nUNLOCK";
            ckb_Lock4.Checked = Io.Get(EIo.X_MAIN_DOOR_LD_FRONT4);
            ckb_Lock4.Text = ckb_Lock4.Checked ? "DOOR #4\nLOCK" : "DOOR #4\nUNLOCK";
            ckb_Lock5.Checked = Io.Get(EIo.X_MAIN_DOOR_LD_FRONT5);
            ckb_Lock5.Text = ckb_Lock5.Checked ? "DOOR #5\nLOCK" : "DOOR #5\nUNLOCK";

            lbl_Lock1.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT1)];
            lbl_Lock1.Text = Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT1) ? "DOOR #1\nUNLOCK" : "DOOR #1\nLOCK";
            lbl_Lock2.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT2)];
            lbl_Lock2.Text = Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT2) ? "DOOR #2\nUNLOCK" : "DOOR #2\nLOCK";
            lbl_Lock3.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT3)];
            lbl_Lock3.Text = Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT3) ? "DOOR #3\nUNLOCK" : "DOOR #3\nLOCK";
            lbl_Lock4.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT4)];
            lbl_Lock4.Text = Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT4) ? "DOOR #4\nUNLOCK" : "DOOR #4\nLOCK";
            lbl_Lock5.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT5)];
            lbl_Lock5.Text = Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT5) ? "DOOR #5\nUNLOCK" : "DOOR #5\nLOCK";

            // lbl_Jig1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_MANUAL_JIG_DETECT1)];
            // lbl_Jig2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_MANUAL_JIG_DETECT2)];

            lbl_CoverL.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_WATER_COVER_OPEN)];
            lbl_CoverL.Text = Io.Get(EIo.X_STAGE1_WATER_COVER_OPEN) ? "LEFT COVER\nOPEN" : "LEFT COVER\nCLOSE";

            //lbl_CoverR.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_GRIND_COVER_RIGHT_CLOSE)];
            //lbl_CoverR.Text = Io.Get(EIo.X_GRIND_COVER_RIGHT_CLOSE) ? "RIGHT COVER\nOPEN" : "RIGHT COVER\nCLOSE";

            lbl_Key.Text = _bAutoTechKey ? "AUTO" : "TEACH";
            lbl_Key.BackColor = Globals.COLOR_GL[_bAutoTechKey];

            lbl_Auto.Text = Io.Get(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK) ? "AUTO MODE\nALLOWED" : "AUTO MODE\nNOT ALLOWED";
            lbl_Auto.BackColor = Globals.COLOR_GR[Io.Get(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK)];
        }


        private void btn_Close_Click(object sender, EventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();

            CloseRequested?.Invoke(this, EventArgs.Empty);
        }


        private void btn_AllLock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK)) { return; }

            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT1, true);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT2, true);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT3, true);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT4, true);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT5, true);
        }


        private void btn_AllUnlock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK)) { return; }

            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT1, false);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT2, false);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT3, false);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT4, false);
            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT5, false);
        }


        private void ckb_Lock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK)) { return; }

            CheckBox ckb = sender as CheckBox;
            int tag = int.Parse(ckb.Tag.ToString());

            switch(tag)
            {
                case 1:
                    Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT1);
                    break;

                case 2:
                    Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT2);
                    break;

                case 3:
                    Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT3);
                    break;

                case 4:
                    Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT4);
                    break;

                case 5:
                    Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT5);
                    break;
            }
        }

        private void lbl_Key_Click(object sender, EventArgs e)
        {
            if (Data.IsVirtual)
            {
                Io.Set(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK);
            }
        }
    }
}
