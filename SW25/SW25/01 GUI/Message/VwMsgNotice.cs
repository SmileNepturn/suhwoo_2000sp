using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.MessageUI
{
    public partial class VwMsgNotice : UserControl, ICloseRequestable
    {
        public event EventHandler CloseRequested;

        private Color[] _colors = new Color[3] { Color.LightGray, Color.Orange, Color.Firebrick };

        public VwMsgNotice(EMessageType type, string text)
        {
            InitializeComponent();

            lbl_Note.Text = text;
            BackColor = _colors[(int)type];
            lbl_Title.Text = type.ToString();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
