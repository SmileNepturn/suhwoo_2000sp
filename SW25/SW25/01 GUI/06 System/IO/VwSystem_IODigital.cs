using ScottPlot;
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
    public partial class VwSystem_IODigital : UserControl, IViewControl
    {
        private VwSystem_IOValue _vwIn = new VwSystem_IOValue(EIoType.INPUT);
        private VwSystem_IOValue _vwOut = new VwSystem_IOValue(EIoType.OUTPUT);

        public VwSystem_IODigital() 
        {
            InitializeComponent();

            pnl_In.Controls.Add(_vwIn);
            pnl_Out.Controls.Add(_vwOut);
        }

        public void Open()
        {
            _vwIn.Open();
            _vwOut.Open();
        }

        public void Close()
        {
            _vwIn.Close();
            _vwOut.Close();
        }

        public void Release()
        {
            _vwIn.Release();
            _vwOut.Release();
        }

        public void OnTick()
        {
            _vwIn.OnTick();
            _vwOut.OnTick();
        }

        public void Get()
        {

        }

        public void Set()
        {

        }
    }
}
