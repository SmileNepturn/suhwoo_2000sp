using SW25.PosUI;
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
    public partial class VwDevice_PosSystem : UserControl, IViewControl
    {
        public enum Eview
        {
            NONE,
            INCONV,
            INRAIL,
            PICKER1,
            STAGE1,
            STAGE2,
            PICKER2,
            DRYER,
            OUTCONV,
        }

        private readonly ViewManager<Eview> _view;

        public VwDevice_PosSystem() 
        {
            InitializeComponent();

            _view = new ViewManager<Eview>(pnl_View);
            _view.Register(Eview.INCONV, new VwPosList(ESequence.INCONV, EPosType.SYSTEM));
            _view.Register(Eview.INRAIL, new VwPosList(ESequence.INRAIL, EPosType.SYSTEM));
            _view.Register(Eview.PICKER1, new VwPosList(ESequence.PICKER1, EPosType.SYSTEM));
            _view.Register(Eview.STAGE1, new VwPosList(ESequence.STAGE1, EPosType.SYSTEM));
            _view.Register(Eview.STAGE2, new VwPosList(ESequence.STAGE2, EPosType.SYSTEM));
            _view.Register(Eview.PICKER2, new VwPosList(ESequence.PICKER2, EPosType.SYSTEM));
            _view.Register(Eview.DRYER, new VwPosList(ESequence.DRYER, EPosType.SYSTEM));
            _view.Register(Eview.OUTCONV, new VwPosList(ESequence.OUTCONV, EPosType.SYSTEM));

            rdb_InConv.Tag = Eview.INCONV;
            rdb_InRail.Tag = Eview.INRAIL;
            rdb_Picker1.Tag = Eview.PICKER1;
            rdb_Stage1.Tag = Eview.STAGE1;
            rdb_Stage2.Tag = Eview.STAGE2;
            rdb_Picker2.Tag = Eview.PICKER2;
            rdb_Dryer.Tag = Eview.DRYER;
            rdb_OutConv.Tag = Eview.OUTCONV;
        }

        public void Open()
        {
            _view.Show(Eview.INCONV);
            rdb_InConv.Checked = true;
        }

        public void Close()
        {
            _view.Stop();
        }

        public void Release()
        {
            _view.Dispose();
        }

        public void OnTick()
        {

        }

        public void Get()
        {
            _view.Get();
        }

        public void Set()
        {
            _view.Set();
        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            if (_view == null) return;

            RadioButton rdb = sender as RadioButton;
            // int nIdx = Convert.ToInt32(rdb.Tag);
            // _view.Show((Eview)nIdx);
            _view.Show((Eview)rdb.Tag);
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"SETTING->POSITION Menu change ({rdb.Tag})");
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Get();                  // 화면의 내용을 취득한다.
            PosSystem.Save();       // 파일로 저장한다.
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"DEVICE - POS_SYSTEM : {_view.Current} -> SAVE button click.");
            MessageManager.ShowNotice(EMessageType.NOTICE, $"The position (SYSTEM) has been saved successfully.");
        }
    }
}
