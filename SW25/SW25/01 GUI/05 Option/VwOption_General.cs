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
using SwComponent.PAD;

namespace SW25.GUI.OptionUI
{
    public partial class VwOption_General : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        public VwOption_General() 
        {
            InitializeComponent();

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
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
            int.TryParse(txt_AutoLevel.Text, out Option.General.AutoLevelMin);
            int.TryParse(txt_DelLog.Text, out Option.General.LogDeleteDay);
        }

        public void Set()
        {
            txt_AutoLevel.Text = Option.General.AutoLevelMin.ToString();
            txt_DelLog.Text = Option.General.LogDeleteDay.ToString();
        }
    }
}
