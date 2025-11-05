using SW25.GUI.IoUI;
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

namespace SW25.GUI
{
    
    public partial class VwManual_General : UserControl, IViewControl
    {
        public VwManual_General() : base()
        {
            InitializeComponent();

            //사진이 많아 버퍼링 걸리는걸 줄이기 위해 사용
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
        }

        public void Open()
        {

        }

        public void Close()
        {
           
        }

        public void Release()
        {
            
        }

        public void OnTick()
        {
            bool isEnable = Data.IsRunAllow && Data.IsEnable;
            //btn_WhlReplace.Enabled = isEnable;
            //btn_DrsReplace.Enabled = isEnable;

            //ckb_AllWater.Enabled = Data.IsEnable;
            //ckb_AirPurge.Enabled = Data.IsEnable;
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void btn_WarmUp_Click(object sender, EventArgs e)
        {
            MessageManager.ShowWarm();
        }

        private void btn_Safety_Click(object sender, EventArgs e)
        {
            MessageManager.ShowSafty();
        }
        
        //private void ckb_Lamp_Click(object sender, EventArgs e)
        //{
        //    Io.Set(EIo.Y_MAIN_ROOM_LAMP, ckb_Lamp.Checked);
        //}
    }
}
