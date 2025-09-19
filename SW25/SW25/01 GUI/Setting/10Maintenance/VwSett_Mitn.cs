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
    
    public partial class VwSett_Mitn : UserControl, IViewControl
    {
        public VwSett_Mitn() : base()
        {
            InitializeComponent();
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
            btn_WhlReplace.Enabled = isEnable;
            btn_DrsReplace.Enabled = isEnable;

            ckb_AllWater.Enabled = Data.IsEnable;
            ckb_AirPurge.Enabled = Data.IsEnable;
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void ckb_AllWater_Click(object sender, EventArgs e)
        {
            bool isAct = ckb_AllWater.Checked;

            IoUnitManager.Get(EIoUnitID.TCLEANER1_WKNIFE).Set(isAct);
            IoUnitManager.Get(EIoUnitID.SPINDLE1_WATER).Set(isAct);
            IoUnitManager.Get(EIoUnitID.GRINDING1_WATER).Set(isAct);
            IoUnitManager.Get(EIoUnitID.WHEEL1_CLEANER).Set(isAct);
            IoUnitManager.Get(EIoUnitID.TABLE1_WATER).Set(isAct);
        }

        private async void ckb_AirPurge_Click(object sender, EventArgs e)
        {
            string msg = "Please run the equipment with all DI water supply shut off.";
            if (await MessageManager.ShowDialogAsync(msg))
            {
                
            }
            else
            { ckb_AirPurge.Checked = false; }
        }

        private void btn_WhlReplace_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_REPLACE_WHEEL);
        }

        private void btn_DrsReplace_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_REPLACE_DRESSER);
        }
    }
}
