using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwComponent;

namespace SW25.MessageUI.Wait
{
    public partial class VwMsgWait_Laser : UserControl, ICloseRequestable, IViewControl
    {
        public event EventHandler CloseRequested;

        public VwMsgWait_Laser() : base()
        {
            InitializeComponent();
        }

        public void Open()
        {
            _ListUpdate();
        }

        public void Close()
        {
            
        }

        public void Release()
        {
           
        }

        public void OnTick()
        {
            
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void _ListUpdate()
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (string key in Data.Grind[0].MeaKey)
            {
                CheckBox ckb = new CheckBox();
                ckb.Name = "ckb_" + key;
                ckb.AutoSize = false;
                ckb.Appearance = Appearance.Button;
                ckb.Size = new Size(330, 50);
                ckb.Margin = new Padding(5, 5, 0, 5);
                ckb.FlatStyle = FlatStyle.Flat;
                ckb.BackColor = Color.LightGray;
                ckb.FlatAppearance.BorderColor = Color.Black;
                ckb.FlatAppearance.BorderSize = 1;
                ckb.FlatAppearance.CheckedBackColor = Color.Lime;
                ckb.Font = flowLayoutPanel1.Font;
                ckb.Text = key;
                ckb.Checked = false;
                ckb.CheckedChanged += Ckb_CheckedChanged;

                flowLayoutPanel1.Controls.Add(ckb);
            }
        }

        private void Ckb_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btn_Continue_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btn_Finish_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
