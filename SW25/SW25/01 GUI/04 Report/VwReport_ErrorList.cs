using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using SwUtil;

namespace SW25.GUI
{
    public partial class VwReport_ErrorList : UserControl, IViewControl
    {
        public VwReport_ErrorList()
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
        }

        public void Set()
        {
            dgv_List.Rows.Clear();
            var list = Error.List;

            foreach(var data in list)
            {
                dgv_List.Rows.Add(data.Code, data.Name, data.Note);
            }
            dgv_List.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv_List.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv_List.Rows.Add("E001\n ", "Motor Error\n ", "Main motor overload\nCheck power");

        }
    }
}
