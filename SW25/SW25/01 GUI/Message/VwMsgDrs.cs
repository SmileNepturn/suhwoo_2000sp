using System;
using System.Windows.Forms;

namespace SW25.MessageUI
{
    public partial class VwMsgDrs : UserControl, IDialogDrs
    {
        public event Action InitRequested;
        public event Action PeriRequested;
        public event Action NoRequested;

        public VwMsgDrs()
        {
            InitializeComponent();
        }

        private void btn_No_Click(object sender, EventArgs e)
        {
            NoRequested?.Invoke();
        }

        private void btn_Init_Click(object sender, EventArgs e)
        {
            InitRequested?.Invoke();
        }

        private void btn_Peri_Click(object sender, EventArgs e)
        {
            PeriRequested?.Invoke();
        }
    }
}
