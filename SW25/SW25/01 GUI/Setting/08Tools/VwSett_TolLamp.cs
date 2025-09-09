using SwComponent;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SW25.GUI.ToolUI
{
    public partial class VwSett_TolLamp : UserControl, IViewControl
    {
        public VwSett_TolLamp()
        {
            InitializeComponent();

            cmb_Stat.Items.Clear();
            foreach(EState stat in Enum.GetValues(typeof(EState)))
            {
                cmb_Stat.Items.Add(stat);
            }
            cmb_Stat.SelectedIndex = 0;
        }

        public void Open() 
        {
            Set();
        }

        public void Close() 
        {
            LampManager.TestStop();
        }

        public void Release() { }

        public void OnTick() 
        {
            pnl_Test.Enabled = Data.State == EState.IDLE;
        }

        public void Get()
        {
            TowerLamp.Lamps[(int)EState.IDLE].Red = (ELamp)cmb_RIdle.SelectedIndex;
            TowerLamp.Lamps[(int)EState.IDLE].Yellow = (ELamp)cmb_YIdle.SelectedIndex;
            TowerLamp.Lamps[(int)EState.IDLE].Green = (ELamp)cmb_GIdle.SelectedIndex;
            TowerLamp.Lamps[(int)EState.IDLE].Buzz = (EBuzz)cmb_BIdle.SelectedIndex;

            TowerLamp.Lamps[(int)EState.AUTO].Red = (ELamp)cmb_RAuto.SelectedIndex;
            TowerLamp.Lamps[(int)EState.AUTO].Yellow = (ELamp)cmb_YAuto.SelectedIndex;
            TowerLamp.Lamps[(int)EState.AUTO].Green = (ELamp)cmb_GAuto.SelectedIndex;
            TowerLamp.Lamps[(int)EState.AUTO].Buzz = (EBuzz)cmb_BAuto.SelectedIndex;

            TowerLamp.Lamps[(int)EState.MANUAL].Red = (ELamp)cmb_RMan.SelectedIndex;
            TowerLamp.Lamps[(int)EState.MANUAL].Yellow = (ELamp)cmb_YMan.SelectedIndex;
            TowerLamp.Lamps[(int)EState.MANUAL].Green = (ELamp)cmb_GMan.SelectedIndex;
            TowerLamp.Lamps[(int)EState.MANUAL].Buzz = (EBuzz)cmb_BMan.SelectedIndex;

            TowerLamp.Lamps[(int)EState.ERROR].Red = (ELamp)cmb_RErr.SelectedIndex;
            TowerLamp.Lamps[(int)EState.ERROR].Yellow = (ELamp)cmb_YErr.SelectedIndex;
            TowerLamp.Lamps[(int)EState.ERROR].Green = (ELamp)cmb_GErr.SelectedIndex;
            TowerLamp.Lamps[(int)EState.ERROR].Buzz = (EBuzz)cmb_BErr.SelectedIndex;

            TowerLamp.Lamps[(int)EState.ToSTOP].Red = (ELamp)cmb_RStop.SelectedIndex;
            TowerLamp.Lamps[(int)EState.ToSTOP].Yellow = (ELamp)cmb_YStop.SelectedIndex;
            TowerLamp.Lamps[(int)EState.ToSTOP].Green = (ELamp)cmb_GStop.SelectedIndex;
            TowerLamp.Lamps[(int)EState.ToSTOP].Buzz = (EBuzz)cmb_BStop.SelectedIndex;

            TowerLamp.Lamps[(int)EState.INITIAL].Red = (ELamp)cmb_RInit.SelectedIndex;
            TowerLamp.Lamps[(int)EState.INITIAL].Yellow = (ELamp)cmb_YInit.SelectedIndex;
            TowerLamp.Lamps[(int)EState.INITIAL].Green = (ELamp)cmb_GInit.SelectedIndex;
            TowerLamp.Lamps[(int)EState.INITIAL].Buzz = (EBuzz)cmb_BInit.SelectedIndex;
        }

        public void Set()
        {
            cmb_RIdle.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.IDLE].Red;
            cmb_YIdle.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.IDLE].Yellow;
            cmb_GIdle.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.IDLE].Green;
            cmb_BIdle.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.IDLE].Buzz;
                                     
            cmb_RAuto.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.AUTO].Red;
            cmb_YAuto.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.AUTO].Yellow;
            cmb_GAuto.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.AUTO].Green;
            cmb_BAuto.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.AUTO].Buzz;

            cmb_RMan.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.MANUAL].Red;
            cmb_YMan.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.MANUAL].Yellow;
            cmb_GMan.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.MANUAL].Green;
            cmb_BMan.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.MANUAL].Buzz;
                                  
            cmb_RErr.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ERROR].Red;
            cmb_YErr.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ERROR].Yellow;
            cmb_GErr.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ERROR].Green;
            cmb_BErr.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ERROR].Buzz;

            cmb_RStop.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ToSTOP].Red;
            cmb_YStop.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ToSTOP].Yellow;
            cmb_GStop.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ToSTOP].Green;
            cmb_BStop.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.ToSTOP].Buzz;
                                    
            cmb_RInit.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.INITIAL].Red;
            cmb_YInit.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.INITIAL].Yellow;
            cmb_GInit.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.INITIAL].Green;
            cmb_BInit.SelectedIndex = (int)TowerLamp.Lamps[(int)EState.INITIAL].Buzz;
        }

        private void btn_Test_Click(object sender, EventArgs e)
        {
            EState stat = (EState)cmb_Stat.SelectedIndex;
            LampManager.TestStart(stat);
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            LampManager.TestStop();
        }
    }
}
