using SwUtil;
using System;
using System.Drawing;
using System.IO;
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
            int code = (int)err;
            lbl_Code.Text = code.ToString();
            lbl_Name.Text = Error.ErrMap[err].Name;
            lbl_Msg.Text = Error.Curtext;
            lbl_How.Text = Error.ErrMap[err].Note.Replace("\\n", Environment.NewLine);

            string path = Paths.ERR_IMG + code + ".png";
            if (File.Exists(path))
            {
                pnl_Img.BackgroundImage = Image.FromFile(path);
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            // pnl_Img.BackgroundImage.Dispose();
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
