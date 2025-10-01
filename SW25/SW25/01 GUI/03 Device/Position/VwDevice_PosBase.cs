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
    public partial class VwDevice_PosBase : UserControl, IViewControl
    {
        public enum Eview
        {
            NONE,
            DIMENSION1,
            STAGE1,
            STAGE2,
        }

        private readonly ViewManager<Eview> _view;

        public VwDevice_PosBase() 
        {
            InitializeComponent();

            _view = new ViewManager<Eview>(pnl_View);
            _view.Register(Eview.DIMENSION1, new VwDevice_PosBaseDim(0));
            _view.Register(Eview.STAGE1, new VwPosList(ESequence.STAGE1, EPosType.BASE));
            _view.Register(Eview.STAGE2, new VwPosList(ESequence.STAGE2, EPosType.BASE));

            rdb_Dim1.Tag = Eview.DIMENSION1;
            rdb_Stage1.Tag = Eview.STAGE1;
            rdb_Stage2.Tag = Eview.STAGE2;
        }

        public void Open()
        {
            _view.Show(Eview.DIMENSION1);
            rdb_Dim1.Checked = true;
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
            RadioButton rdb = sender as RadioButton;
            _view.Show((Eview)rdb.Tag);
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"SETTING->POSITION Menu change ({rdb.Tag})");
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            _view.Get();            // 화면의 내용을 변수에 대입
            PosBase.Save();
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"DEVICE - POS_BASE ({_view.Current}) -> SAVE button click.");
            MessageManager.ShowNotice(EMessageType.NOTICE, $"The position (BASE) has been saved successfully.");
        }
    }
}
