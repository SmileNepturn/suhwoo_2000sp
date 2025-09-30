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
            POSITION,
            LIGHTING,
            DIEMAP,
            RESULT,
            KEYENCE,
        }

        private readonly ViewManager<EViewVision> _viewManager;

        public VwVision()
        {
            InitializeComponent();

            _viewManager = new ViewManager<EViewVision>(pnl_View);
            _viewManager.Register(EViewVision.POSITION, new VwVision_Position());
            _viewManager.Register(EViewVision.LIGHTING, new VwVision_Lighting());
            _viewManager.Register(EViewVision.DIEMAP, new VwVision_DieMap());
            _viewManager.Register(EViewVision.RESULT, new VwVision_Result());
            _viewManager.Register(EViewVision.KEYENCE, new VwVision_KeyenceTest());

            rdb_Position.Tag = EViewVision.POSITION;
            rdb_Lighting.Tag = EViewVision.LIGHTING;
            rdb_DieMap.Tag = EViewVision.DIEMAP;
            rdb_Result.Tag = EViewVision.RESULT;
            rdb_Keyence.Tag = EViewVision.KEYENCE;
        }

        public void Open()
        {
            _viewManager.Show(EViewVision.POSITION);
            rdb_Position.Checked = true;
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
            _viewManager.Show((EViewVision)rdb.Tag);
        }
    }
}