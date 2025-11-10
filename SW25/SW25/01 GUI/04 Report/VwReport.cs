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
    public partial class VwReport : UserControl, IViewControl
    {
        private VwReport_ErrorList _vwErrorList;
        private enum EView
        {
            NONE,
            ALARM,
            SPC,
            ERROR_LIST
        }

        private readonly ViewManager<EView> _view;

        public VwReport()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.ALARM, new VwReport_Alarm());
            _view.Register(EView.SPC, new VwReport_SPC());

            _vwErrorList = new VwReport_ErrorList();
            _view.Register(EView.ERROR_LIST, _vwErrorList);

            rdb_Alarm.Tag = EView.ALARM;
            rdb_SPC.Tag = EView.SPC;
            rdb_ErrorList.Tag = EView.ERROR_LIST;
           
        }

        public void Open()
        {
            rdb_Alarm.Checked = true;
            _view.Show(EView.ALARM);
        }

        public void Close()
        {
            
        }

        public void Release()
        {

        }

        public void OnTick()
        {
            if (Data.Level == ELevel.MASTER)
            {
                btn_Save.Visible = true;
            }
            else
            {
                btn_Save.Visible = false;
            }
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
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (_vwErrorList == null) return;   // 안전
            _vwErrorList.SaveChanges();                // Save() 호출 (Error.List 갱신)
            MessageManager.ShowNotice(EMessageType.NOTICE, "Saved to Error.List");
        }
    }
}
