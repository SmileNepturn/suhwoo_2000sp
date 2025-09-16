using SwComponent;
using SwUtil;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25.GUI.OptionUI
{
    public partial class VwSett_OptMea_Gen : UserControl, IViewControl
    { 
        public VwSett_OptMea_Gen() 
        {
            InitializeComponent();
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
            Option.Measures[0].WheelMeasureCount = SwMath.ToInt(txt_WhlCnt.Text);
            Option.Measures[0].WheelMeasureRPM = SwMath.ToInt(txt_WhlVel.Text);
            Option.Measures[0].WheelMeasureDelay = SwMath.ToInt(txt_WhlDelay.Text);
        }

        public void Set()
        {
            txt_WhlCnt.Text = Option.Measures[0].WheelMeasureCount.ToString();
            txt_WhlVel.Text = Option.Measures[0].WheelMeasureRPM.ToString();
            txt_WhlDelay.Text = Option.Measures[0].WheelMeasureDelay.ToString();
        }
    }
}
