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

            dgv_List.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv_List.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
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
            foreach (var data in Error.List)
            {
                string note = data.Note?.Replace("\\n", Environment.NewLine);

                dgv_List.Rows.Add(data.Code, data.Name, note);
            }
        }
    }
}
