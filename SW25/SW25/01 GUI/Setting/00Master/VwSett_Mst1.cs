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
using SW25.Files;

namespace SW25.GUI.MasterUI
{
    public partial class VwSett_Mst1 : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        public VwSett_Mst1() 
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
            Data.Mst.IsVirtualGrinding = rdb_VgrdEnable.Checked;
            double.TryParse(txt_VgrdDep.Text, out Data.Mst.VirtualGrindingDepth);

            Data.Grind[0].IsSplLog = rdb_SplLogEn.Checked;
            Data.Mst.IsProbeCsvReverse = rdb_Csv.Checked;

            double.TryParse(txt_TsTblGap.Text, out Data.Mst.TsTblGap);

        }

        public void Set()
        {
            rdb_VgrdEnable.Checked = Data.Mst.IsVirtualGrinding;
            rdb_VgrdDisable.Checked = !Data.Mst.IsVirtualGrinding;
            txt_VgrdDep.Text = Data.Mst.VirtualGrindingDepth.ToString();

            rdb_SplLogEn.Checked = Data.Grind[0].IsSplLog;
            rdb_SplLogDn.Checked = !Data.Grind[0].IsSplLog;

            rdb_Csv.Checked = Data.Mst.IsProbeCsvReverse;
            txt_TsTblGap.Text = Data.Mst.TsTblGap.ToString();
        }

        private void rdb_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            rdb.Text = rdb.Checked ? "Enable" : "Disable";
        }
    }
}
