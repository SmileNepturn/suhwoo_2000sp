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

            EErr err = Error.CurError;
            lbl_Code.Text = ((int)err).ToString();
            lbl_Name.Text = Error.ErrMap[err].Name;
            lbl_Msg.Text = Error.Curtext;
            lbl_How.Text = Error.ErrMap[err].Note.Replace("\\n", Environment.NewLine);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
