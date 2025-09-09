using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25.MessageUI
{
   

    public partial class VwMsgInput : UserControl, IInputControl<string>
    {
        public event Action<string, string> OkRequested;
        public event Action CancelRequested;

        public VwMsgInput(TInputMessage parms)
        {
            InitializeComponent();

            lbl_Title1.Text = parms.Title1;
            lbl_Title2.Text = parms.Title2;

            txt_Input1.Text = parms.Input1;
            txt_Input2.Text = parms.Input2;

            lbl_Title2.Visible = parms.IsVisible2;
            txt_Input2.Visible = parms.IsVisible2;

            txt_Input1.Enabled = !parms.IsDisable1;
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            CancelRequested?.Invoke();
        }

        private void btn_Ok_Click(object sender, EventArgs e)
        {
            OkRequested?.Invoke(txt_Input1.Text, txt_Input2.Text);
        }
    }
}
