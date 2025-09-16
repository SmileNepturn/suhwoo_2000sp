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
    public enum EViewSetting
    {
        NONE,

        RECIPE = 11,
        WHEEL = 12,
        SPC = 13,

        OPTION = 20,
        ERROR = 21,
        POSITION = 22, 
        TABLE = 23,
        TOOLS = 24,
        IO = 25,
        MAINTENANCE = 26,

        MASTER = 40,
    }

    public partial class VwSett : UserControl, IViewControl
    {
        public delegate void EvtSettingView(EViewSetting page);
        public event EvtSettingView DrawView;

        public VwSett() : base()
        {
            InitializeComponent();

            btn_Recipe.Tag = EViewSetting.RECIPE;
            btn_Wheel.Tag = EViewSetting.WHEEL;
            btn_Spc.Tag = EViewSetting.SPC;
            
            btn_Option.Tag = EViewSetting.OPTION;
            btn_Error.Tag = EViewSetting.ERROR;
            btn_Position.Tag = EViewSetting.POSITION;
            btn_Table.Tag = EViewSetting.TABLE;
            btn_Tool.Tag = EViewSetting.TOOLS;
            btn_Io.Tag = EViewSetting.IO;
            btn_Mitn.Tag = EViewSetting.MAINTENANCE;

            btn_Master.Tag = EViewSetting.MASTER;
        }

        public void Open()
        {
            OnTick();
        }

        public void Close()
        {
        }

        public void Release()
        {
            
        }

        public void OnTick()
        {
            _Level();
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void _Level()
        {
            bool isVisible = Data.Level == ELevel.MASTER;
            if (btn_Master.Visible != isVisible)
            { btn_Master.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Recipe;
            if (btn_Recipe.Visible != isVisible)
            { btn_Recipe.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Wheel;
            if (btn_Wheel.Visible != isVisible)
            { btn_Wheel.Visible = isVisible; }

            //isVisible = Data.Level >= Option.Level.Spc;
            //if (btn_Spc.Visible != isVisible)
            //{ btn_Spc.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Option;
            if (btn_Option.Visible != isVisible)
            { btn_Option.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Error;
            if (btn_Error.Visible != isVisible)
            { btn_Error.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Position;
            if (btn_Position.Visible != isVisible)
            { btn_Position.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Table;
            if (btn_Table.Visible != isVisible)
            { btn_Table.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Tools;
            if (btn_Tool.Visible != isVisible)
            { btn_Tool.Visible = isVisible; }

            isVisible = Data.Level >= Option.Level.Io;
            if (btn_Io.Visible != isVisible)
            { btn_Io.Visible = isVisible; }
        }

        private void btn_Menu_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            EViewSetting type = (EViewSetting)btn.Tag;

            DrawView(type);
            //_Log($"Setting button click.  Type : {type}");
        }
    }
}
