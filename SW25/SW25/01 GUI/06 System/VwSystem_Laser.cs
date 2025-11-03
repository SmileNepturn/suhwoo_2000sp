using ScottPlot;
using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwComponent.PAD;
using SwTools.Laser;
using System.IO;
using SwUtil;

namespace SW25.GUI
{
    public partial class VwSystem_Laser : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;

        public VwSystem_Laser() 
        {
            InitializeComponent();

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            Set();
            OnTick();
        }

        public void Close()
        {
     
        }

        public void Release()
        {
            
        }

        public void OnTick()
        {
            bool isOpen = Laser.Manager.GetLaser(0).IsOpen;
            bool isOpen_2 = Laser.Manager.GetLaser(1).IsOpen;

            lbl_Stat.BackColor = Globals.COLOR_GL[isOpen];
            lbl_Stat.Text = isOpen ? "Connect" : "Disconnect";
            txt_Ip.Enabled = !isOpen;
            txt_Port.Enabled = !isOpen;

            btn_Open.Enabled = !isOpen;
            btn_Close.Enabled = isOpen;

            lbl_Stat2.BackColor = Globals.COLOR_GL[isOpen_2];
            lbl_Stat2.Text = isOpen_2 ? "Connect" : "Disconnect";
            txt_Ip2.Enabled = !isOpen_2;
            txt_Port2.Enabled = !isOpen_2;

            btn_Open2.Enabled = !isOpen_2;
            btn_Close2.Enabled = isOpen_2;
        }

        public void Get()
        {
            if (!System.Net.IPAddress.TryParse(txt_Ip.Text, out _))
            {
                MessageManager.ShowNotice(EMessageType.ERROR, "Please enter a valid IP address.");
                return;
            }

            Laser.Manager.GetSetting(0).Ip = txt_Ip.Text;
            Laser.Manager.GetSetting(0).Port = SwMath.ToInt(txt_Port.Text);

            if (!System.Net.IPAddress.TryParse(txt_Ip2.Text, out _))
            {
                MessageManager.ShowNotice(EMessageType.ERROR, "Please enter a valid IP address.");
                return;
            }

            Laser.Manager.GetSetting(1).Ip2 = txt_Ip.Text;
            Laser.Manager.GetSetting(1).Port2 = SwMath.ToInt(txt_Port.Text);
        }

        public void Set()
        {
            txt_Ip.Text = Laser.Manager.GetSetting(0).Ip;
            txt_Port.Text = Laser.Manager.GetSetting(0).Port.ToString();

            txt_Ip.Text = Laser.Manager.GetSetting(1).Ip2;
            txt_Port.Text = Laser.Manager.GetSetting(1).Port2.ToString();
        }
        private void btn_Open_Click(object sender, EventArgs e)
        {
            Laser.Manager.GetLaser(0).Open(3);
            Laser.Manager.GetLaser(1).Open(3);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Laser.Manager.GetLaser(0).Close();
            Laser.Manager.GetLaser(1).Close();
        }
    }
}
