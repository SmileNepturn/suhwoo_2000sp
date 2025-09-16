using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SW25.Files;
using SwComponent;
using SwUtil;

namespace SW25.MessageUI.Wait
{
    public partial class VwMsgWait_Main : UserControl, ICloseRequestable, IViewControl
    {
        public event EventHandler CloseRequested;

        private DataGrind _data;

        public VwMsgWait_Main() : base()
        {
            InitializeComponent();

            _data = Data.Grind[0];
        }

        public void Open()
        {
            Set();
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
            bool isTeach = !Io.Get(EIo.X_MAIN_AUTO_TEACH_KEY);
            if (Data.Level == ELevel.MASTER)
            { isTeach = false; }
            lbl_Key.Text = isTeach ? "TEACH" : "AUTO";
            lbl_Key.BackColor = Globals.COLOR_GL[!isTeach];
            ckb_Lock1.Checked = Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT1);
            ckb_Lock1.Text = ckb_Lock1.Checked ? "DOOR #1\nLOCK" : "DOOR #1\nUNLOCK";
            lbl_Lock1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_DOOR_LD_FRONT1)];
            lbl_Lock1.Text = Io.Get(EIo.X_MAIN_DOOR_LD_FRONT1) ? "DOOR #1\nUNLOCK" : "DOOR #1\nLOCK";
            lbl_Auto.Text = Io.Get(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK) ? "AUTO MODE\nALLOWED" : "AUTO MODE\nNOT ALLOWED";
            lbl_Auto.BackColor = Globals.COLOR_GR[Io.Get(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK)];

            if (pnl_Safty.Enabled != isTeach) pnl_Safty.Enabled = isTeach;

            if (btn_Finish.Enabled != !isTeach) btn_Finish.Enabled = !isTeach;
            if (btn_Continue.Enabled != !isTeach) btn_Continue.Enabled = !isTeach;
        }

        public void Get()
        {
            _data.Para.TargetType = (EPadTarget)cmb_Target.SelectedIndex;
            _data.Para.Direction = (EDirection)cmb_Dir.SelectedIndex;
            _data.Para.Spindle = SwMath.ToInt(txt_Spl.Text);
            _data.Para.Table = SwMath.ToDouble(txt_Tbl.Text);
            _data.Para.Depth = SwMath.ToDouble(txt_Depth.Text);
            _data.Para.Spark = SwMath.ToInt(txt_Spark.Text);
            _data.Para.LoopCnt = SwMath.ToInt(txt_Loop.Text);
        }

        public void Set()
        {
            lbl_Id.Text = _data.StripID;
            lbl_Recipe.Text = _data.Recipe.Name;
            lbl_Pad.Text = _data.Pad.Name;

            cmb_Target.SelectedIndex = (int)_data.Para.TargetType;
            cmb_Dir.SelectedIndex = (int)_data.Para.Direction;
            txt_Spl.Text = _data.Para.Spindle.ToString();
            txt_Tbl.Text = _data.Para.Table.ToString();
            txt_Depth.Text = _data.Para.Depth.ToString();
            txt_Spark.Text = _data.Para.Spark.ToString();
            txt_Loop.Text = _data.Para.LoopCnt.ToString();

            _SetResult();
        }

        private void _SetResult()
        {
            lbl_StdMea.Text = _data.Recipe.IsProbe ? "Probe" : "Laser";
            lbl_StrLoss.Text = _data.StripLoss.ToString();
            lbl_WhlLoss.Text = _data.WheelLoss.ToString();
            lbl_SplCurr.Text = _data.SplCurrPeak.ToString();
            lbl_SplLoad.Text = _data.SplLoadPeak.ToString();

            string key = _data.MeaKey.Last();
            if (_data.PrbResult.ContainsKey(key))
            {
                var result = _data.PrbResult[key];
                lbl_PrbMin.Text = result.Min.ToString();
                lbl_PrbMax.Text = result.Max.ToString();
                lbl_PrbAvg.Text = result.Avg.ToString();
                double ttv = SwMath.Sub(result.Max, result.Min);
                lbl_PrbTTV.Text = ttv.ToString();
                lbl_PrbThk.Text = result.Max.ToString(); ;
            }

            if (_data.LsrResultArray.ContainsKey(key))
            {
                for (int i = 0; i < 3; i++)
                {
                    var result = _data.LsrResultArray[key][i];
                    pnl_Result.Controls[$"lbl_H{i + 1}Min"].Text = result.Min.ToString();
                    pnl_Result.Controls[$"lbl_H{i + 1}Max"].Text = result.Max.ToString();
                    pnl_Result.Controls[$"lbl_H{i + 1}Avg"].Text = result.Avg.ToString();
                    double ttv = SwMath.Sub(result.Max, result.Min);
                    pnl_Result.Controls[$"lbl_H{i + 1}Ttv"].Text = ttv.ToString();
                }

                lbl_Thk.Text = _data.LsrResult[key].Max.ToString();
            }
        }

        private void btn_Continue_Click(object sender, EventArgs e)
        {
            Get();
            _data.IsContinue = true;
            _data.IsFinish = false;
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btn_Finish_Click(object sender, EventArgs e)
        {
            _data.IsContinue = false;
            _data.IsFinish = true;
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ckb_Lock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.X_MAIN_AUTO_TEACH_KEY)) { return; }

            Io.Set(EIo.Y_MAIN_DOORLOCK_LD_FRONT1);
        }
    }
}
