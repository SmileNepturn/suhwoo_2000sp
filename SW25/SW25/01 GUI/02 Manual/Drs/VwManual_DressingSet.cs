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
    public partial class VwManual_DressingSet : UserControl, IViewControl
    {
        public enum Eview
        {
            NONE,
            STAGE1,
            STAGE2,
        }
        private readonly ViewManager<Eview> _view;
        public VwManual_DressingSet()
        {
            InitializeComponent();
            _view = new ViewManager<Eview>(pnl_View);
            _view.Register(Eview.STAGE1, new VwManual_Table(ESequence.STAGE1));
            _view.Register(Eview.STAGE2, new VwManual_Table(ESequence.STAGE2));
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
        }

        public void Get()
        {
        }

        public void Set()
        {
        }
    }
}
