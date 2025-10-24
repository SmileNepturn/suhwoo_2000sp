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

namespace SW25.GUI.RecipeUI
{
    public partial class VwSett_RcpEdt_Etc : UserControl, IViewControl
    {
        public VwSett_RcpEdt_Etc() 
        {
            InitializeComponent();
        }

        public void Open()
        {
            Set();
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
            Data.EditRecipe[Globals.STAGE_1].IsProbe = rdb_Probe.Checked;
            Data.EditRecipe[Globals.STAGE_1].IsWhlLoss = rdb_WhlLossEnable.Checked;
        }

        public void Set()
        {
            rdb_Probe.Checked = Data.EditRecipe[Globals.STAGE_1].IsProbe;
            rdb_Laser.Checked = !Data.EditRecipe[Globals.STAGE_1].IsProbe;
            rdb_WhlLossDisable.Checked = !Data.EditRecipe[Globals.STAGE_1].IsWhlLoss;
            rdb_WhlLossEnable.Checked = Data.EditRecipe[Globals.STAGE_1].IsWhlLoss;
        }
    }
}
