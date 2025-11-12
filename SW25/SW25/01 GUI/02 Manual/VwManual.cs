using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwManual : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            GENERAL,
            LOADER,
            PICKER,
            STAGE1,
            STAGE2,
            DRYER,
            DRESSING,
            TABLE,
        }

        private readonly ViewManager<EView> _view;

        public VwManual()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.GENERAL, new VwManual_General());
            _view.Register(EView.LOADER, new VwManual_Loader());
            _view.Register(EView.PICKER, new VwManual_Picker());
            _view.Register(EView.STAGE1, new VwManual_Stage(Globals.STAGE_1));        // Stage 1
            _view.Register(EView.STAGE2, new VwManual_Stage(Globals.STAGE_2));        // Stage 2
            _view.Register(EView.DRYER, new VwManual_Dryer());
            _view.Register(EView.DRESSING, new VwManual_DressingSet());
            _view.Register(EView.TABLE, new VwManual_TableSet());

            rdb_General.Tag = EView.GENERAL;
            rdb_Loader.Tag = EView.LOADER;
            rdb_Picker.Tag = EView.PICKER;
            rdb_Stage1.Tag = EView.STAGE1;
            rdb_Stage2.Tag = EView.STAGE2;
            rdb_Dryer.Tag = EView.DRYER;
            rdb_Dressing.Tag = EView.DRESSING;
            rdb_Table.Tag = EView.TABLE;
        }

        public void Open()
        {
            rdb_General.Checked = true;
            _view.Show(EView.GENERAL);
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

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rdb && rdb.Checked)
            {
                _view.Show((EView)rdb.Tag);
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Data.IsButton[2] = true;
        }
    }
}
