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

namespace SW25.GUI
{
    public partial class VwVision : UserControl, IViewControl
    {
        private enum EViewVision
        {
            NONE,
            DIEMAP,
            RESULT,
            LIGHTING,
            KEYENCE,
        }

        private readonly ViewManager<EViewVision> _viewManager;

        public VwVision()
        {
            InitializeComponent();

            _viewManager = new ViewManager<EViewVision>(pnl_View);
            _viewManager.Register(EViewVision.LIGHTING, new VwVision_Lighting());
            _viewManager.Register(EViewVision.DIEMAP, new VwVision_DieMap());
            _viewManager.Register(EViewVision.RESULT, new VwVision_Result());
            _viewManager.Register(EViewVision.KEYENCE, new VwVision_KeyenceTest());

            rdb_Lighting.Tag = EViewVision.LIGHTING;
            rdb_DieMap.Tag = EViewVision.DIEMAP;
            rdb_Result.Tag = EViewVision.RESULT;
            rdb_Keyence.Tag = EViewVision.KEYENCE;
        }

        public void Open()
        {
            _viewManager.Show(EViewVision.DIEMAP);
            rdb_DieMap.Checked = true;
        }

        public void Close()
        {
            _viewManager.Stop();
        }

        public void Release()
        {
            _viewManager.Dispose();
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

        private void rdb_Tab_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (rdb == null || !(rdb.Tag is EViewVision))
                return;

            _viewManager?.Show((EViewVision)rdb.Tag);
        }
    }
}