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

namespace SW25.MessageUI.Wait
{
    public partial class VwMsgWait_Probe : UserControl, ICloseRequestable, IViewControl
    {
        public event EventHandler CloseRequested;

        public VwMsgWait_Probe() : base()
        {
            InitializeComponent();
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
