using SwComponent;
using SwComponent.PAD;
using SwUtil;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwSystem_IOAnalog : UserControl, IViewControl
    {
        public VwSystem_IOAnalog() 
        {
            InitializeComponent();
            VwSystem_IOAnalog_Value uc = new VwSystem_IOAnalog_Value();
            pnl_Base.Controls.Add(uc);
            uc.Open();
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
