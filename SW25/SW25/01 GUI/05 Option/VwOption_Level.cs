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

namespace SW25.GUI.OptionUI
{
    public partial class VwOption_Level : UserControl, IViewControl
    {
        public VwOption_Level()
        {
            InitializeComponent();

            foreach (Control ctrl in Controls)
            {
                if (ctrl is FlowLayoutPanel pnl)
                {
                    foreach (Control ctrlSub in pnl.Controls)
                    {
                        foreach (Control ctrlLast in ctrlSub.Controls)
                        {
                            if (ctrlLast is ComboBox cmbSub)
                            {
                                foreach (ELevel lv in Enum.GetValues(typeof(ELevel)))
                                {
                                    if (lv != ELevel.MASTER)
                                    { cmbSub.Items.Add(lv); }
                                }
                            }
                        }
                    }
                }
            }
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
            Option.Level.Setting = (ELevel)cmb_MainSetting.SelectedIndex;
            Option.Level.Exit = (ELevel)cmb_MainExit.SelectedIndex;
            Option.Level.Manual = (ELevel)cmb_MainManual.SelectedIndex;

            Option.Level.Recipe = (ELevel)cmb_SetRcp.SelectedIndex;
            Option.Level.Wheel = (ELevel)cmb_SetPad.SelectedIndex;
            Option.Level.Spc = (ELevel)cmb_SetSpc.SelectedIndex;
            Option.Level.Option = (ELevel)cmb_SetOpt.SelectedIndex;
            Option.Level.Error = (ELevel)cmb_SetErr.SelectedIndex;
            Option.Level.Position = (ELevel)cmb_SetPos.SelectedIndex;
            Option.Level.Table = (ELevel)cmb_SetTbl.SelectedIndex;
            Option.Level.Tools = (ELevel)cmb_SetTol.SelectedIndex;
            Option.Level.Io = (ELevel)cmb_SetIo.SelectedIndex;
        }

        public void Set()
        {
            cmb_MainSetting.SelectedItem = Option.Level.Setting;
            cmb_MainExit.SelectedItem = Option.Level.Exit;
            cmb_MainManual.SelectedItem = Option.Level.Manual;

            cmb_SetRcp.SelectedItem = Option.Level.Recipe;
            cmb_SetPad.SelectedItem = Option.Level.Wheel;
            cmb_SetSpc.SelectedItem = Option.Level.Spc;
            cmb_SetOpt.SelectedItem = Option.Level.Option;
            cmb_SetErr.SelectedItem = Option.Level.Error;
            cmb_SetPos.SelectedItem = Option.Level.Position;
            cmb_SetTbl.SelectedItem = Option.Level.Table;
            cmb_SetTol.SelectedItem = Option.Level.Tools;
            cmb_SetIo.SelectedItem = Option.Level.Io;
        }
    }
}
