using System;
using System.Windows.Forms;

namespace SW25.MessageUI
{
    public partial class VwMsgDialog : UserControl, IDialogControl
    {
        public event Action YesRequested;
        public event Action NoRequested;

        public VwMsgDialog(string text)
        {
            InitializeComponent();

            lbl_Note.Text = text;
        }

        private void btn_No_Click(object sender, EventArgs e)
        {
            NoRequested?.Invoke();
        }

        private void btn_Yes_Click(object sender, EventArgs e)
        {
            YesRequested?.Invoke();
        }
    }
}
