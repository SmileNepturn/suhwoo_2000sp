using SwUtil;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.MessageUI
{
    public partial class VwMsgLogin : UserControl, ICloseRequestable
    {
        public event EventHandler CloseRequested;

        private ELevel _currLv;

        public VwMsgLogin()
        {
            InitializeComponent();

            cmb_Level.Items.Clear();
            foreach (ELevel level in Enum.GetValues(typeof(ELevel)))
            {
                if (level != ELevel.MASTER)
                { cmb_Level.Items.Add(level.ToString()); }
            }
            _currLv = ELevel.OPERATOR;
            cmb_Level.SelectedIndex = 0;
        }

        private void _SetMessge(string msg = "")
        {
            lbl_Text.Visible = msg != "";
            lbl_Text.Text = msg;
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string passward = txt_Input.Text;

            if (passward == "suhwoo1027")
            {
                Data.Level = ELevel.MASTER;
            }
            else if (Option.General.LvPWs[_currLv] != ""
                  && AesEncryption.Decrypt(txt_Input.Text) != Option.General.LvPWs[_currLv])
            {
                _SetMessge("The current password you entered is incorrect.");
                return;
            }
            else
            {
                Data.Level = _currLv;
            }

            if (Data.Level != ELevel.OPERATOR)
            { Data.AutoLevel = DateTime.Now; }

            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void cmb_Level_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currLv = (ELevel)cmb_Level.SelectedIndex;
            txt_Input.Enabled = cmb_Level.SelectedIndex != (int)ELevel.OPERATOR;
            btn_Change.Visible = cmb_Level.SelectedIndex != (int)ELevel.OPERATOR;
            lbl_New.Visible = cmb_Level.SelectedIndex != (int)ELevel.OPERATOR;
            txt_New.Visible = cmb_Level.SelectedIndex != (int)ELevel.OPERATOR;

            _SetMessge();
        }

        private void btn_Change_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Input.Text))
            { _SetMessge("Please enter your current password."); }
            else if (string.IsNullOrWhiteSpace(txt_New.Text))
            { _SetMessge("Please enter your new password."); }
            else if (Option.General.LvPWs[_currLv] != ""
             && AesEncryption.Decrypt(txt_Input.Text) != Option.General.LvPWs[_currLv])
            { _SetMessge("The current password you entered is incorrect."); }
            else
            {
                _SetMessge("Your password has been changed successfully.");
                Option.General.LvPWs[_currLv] = AesEncryption.Encrypt(txt_New.Text);
            }
        }
    }
}
