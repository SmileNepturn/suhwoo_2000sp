using SwUtil;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.MessageUI
{
    public partial class VwMsgError : UserControl, ICloseRequestable
    {
        public event EventHandler CloseRequested;

        public VwMsgError()
        {
            InitializeComponent();

            lbl_Code.Text = ((int)Error.CurError).ToString();
            lbl_Msg.Text = Error.Curtext;
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
