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
    public partial class VwSystem_Probe : UserControl, IViewControl
    {
        private Label[] _lblTbl = new Label[10];
        private Label[] _lblBlock = new Label[10];
        private Label[] _lblDelta = new Label[10];
        private Label[] _lbl2Tbl = new Label[10];
        private Label[] _lbl2Block = new Label[10];
        private Label[] _lbl2Delta = new Label[10];
        private Label[] _Max = new Label[3];
        private Label[] _Min = new Label[3];
        private Label[] _TTV = new Label[3];
        private Label[] _2Max = new Label[3];
        private Label[] _2Min = new Label[3];
        private Label[] _2TTV = new Label[3];

        public VwSystem_Probe()
        {
            InitializeComponent();
            _LoadComPorts();
            _LoadComPorts2();


            for (int i = 0; i < 10; i++) 
            {
                _lblTbl[i] = pnl_Test.Controls[$"lbl_Tbl{i}"] as Label;
                _lblBlock[i] = pnl_Test.Controls[$"lbl_Block{i}"] as Label;
                _lblDelta[i] = pnl_Test.Controls[$"lbl_Delta{i}"] as Label;

                _lbl2Tbl[i] = pnl_Test2.Controls[$"lbl_2Tbl{i}"] as Label;
                _lbl2Block[i] = pnl_Test2.Controls[$"lbl_2Block{i}"] as Label;
                _lbl2Delta[i] = pnl_Test2.Controls[$"lbl_2Delta{i}"] as Label;
            }
            for (int i = 0; i < 3; i++)
            {
                _Max[i] = pnl_Test.Controls[$"lbl_Max_{i}"] as Label;
                _Min[i] = pnl_Test.Controls[$"lbl_Min_{i}"] as Label;
                _TTV[i] = pnl_Test.Controls[$"lbl_TTV_{i}"] as Label;

                _2Max[i] = pnl_Test2.Controls[$"lbl_2Max_{i}"] as Label;
                _2Min[i] = pnl_Test2.Controls[$"lbl_2Min_{i}"] as Label;
                _2TTV[i] = pnl_Test2.Controls[$"lbl_2TTV_{i}"] as Label;
            }
        }

        private void _LoadComPorts()
        {
            string[] ports = SerialPort.GetPortNames();

            // COM 포트 번호 기준으로 정렬
            var sortedPorts = ports
                .Where(p => p.StartsWith("COM"))
                .Select(p => new
                {
                    Name = p,
                    Number = int.TryParse(p.Substring(3), out int n) ? n : int.MaxValue
                })
                .OrderBy(p => p.Number)
                .Select(p => p.Name)
                .ToArray();

            cmb_Port.Items.Clear();
            cmb_Port2.Items.Clear();

            if (sortedPorts.Length > 0)
            {
                cmb_Port.Items.AddRange(sortedPorts);
                cmb_Port2.Items.AddRange(sortedPorts);

                cmb_Port.SelectedItem = sortedPorts[0];
                cmb_Port2.SelectedItem = sortedPorts[0];
            }
            else
            {
                cmb_Port.Items.Add("No connected port.");
                cmb_Port2.Items.Add("No connected port.");

                cmb_Port.SelectedIndex = 0;
                cmb_Port2.SelectedIndex = 0;
            }
        }

        private void _LoadComPorts2()
        {
            string[] ports = SerialPort.GetPortNames();

            // COM 포트 번호 기준으로 정렬
            var sortedPorts = ports
                .Where(p => p.StartsWith("COM"))
                .Select(p => new
                {
                    Name = p,
                    Number = int.TryParse(p.Substring(3), out int n) ? n : int.MaxValue
                })
                .OrderBy(p => p.Number)
                .Select(p => p.Name)
                .ToArray();

            cmb_Port.Items.Clear();

            if (sortedPorts.Length > 0)
            {
                cmb_Port.Items.AddRange(sortedPorts);
                cmb_Port.SelectedItem = sortedPorts[0];
            }
            else
            {
                cmb_Port.Items.Add("No connected port.");
                cmb_Port.SelectedIndex = 0;
            }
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
            bool isEnable = Data.IsRunAllow && Data.State == EState.IDLE;
            if (btn_MeaStart.Enabled != isEnable)
            {
                btn_MeaStart.Enabled = isEnable;
                pnl_pbtn.Enabled = isEnable;
            }
            if (btn_MeaStart2.Enabled != isEnable)
            {
                btn_MeaStart2.Enabled = isEnable;
                pnl_pbtn2.Enabled = isEnable;
            }
            bool isOpen = Probe.Manager.GetProbe(0).IsOpen;
            lbl_Stat.BackColor = Globals.COLOR_GL[isOpen];
            lbl_Stat.Text = isOpen ? "Open" : "Close";
            if (btn_Open.Enabled != !isOpen) btn_Open.Enabled = !isOpen;
            if (btn_Close.Enabled != isOpen) btn_Close.Enabled = isOpen;
            if (btn_Read.Enabled != isOpen) btn_Read.Enabled = isOpen;
            lbl_Val.Text = isOpen ? Probe.Manager.GetProbe(0).Value.ToString() : "-";

            bool isOpen2 = Probe.Manager.GetProbe(1).IsOpen;
            lbl_Stat2.BackColor = Globals.COLOR_GL[isOpen2];
            lbl_Stat2.Text = isOpen2 ? "Open" : "Close";
            if (btn_Open2.Enabled != !isOpen) btn_Open2.Enabled = !isOpen;
            if (btn_Close2.Enabled != isOpen) btn_Close2.Enabled = isOpen;
            if (btn_Read2.Enabled != isOpen) btn_Read2.Enabled = isOpen;
            lbl_Val2.Text = isOpen2 ? Probe.Manager.GetProbe(1).Value.ToString() : "-";

            if (Data.CurSequence[ESequence.STAGE1] == EManual.GRD_MEASURE_PROBE_REPEAT)
            {
                for (int i = 0; i < 10; i++)
                {
                    _lblTbl[i].Text = Probe.Repeats[0].Ref[i].ToString(); //label 형식배열이기 때문에 .Text로 받아서 넣어줌
                    _lblBlock[i].Text = Probe.Repeats[0].Center[i].ToString();
                    _lblDelta[i].Text = Probe.Repeats[0].Thickness[i].ToString();
                }
                
                double[][] data =
                {
                Probe.Repeats[0].Ref,
                Probe.Repeats[0].Center,
                Probe.Repeats[0].Thickness
                };

                for (int i = 0; i < 3; i++)
                {
                    var values = data[i];

                    // 0 제외한 값만 추출
                    var nonZeroValues = values.Where(v => v != 0);

                    if (nonZeroValues.Any()) // 값이 존재하면
                    {
                        _Max[i].Text = values.Max().ToString();
                        _Min[i].Text = nonZeroValues.Min().ToString();
                        _TTV[i].Text = SwMath.Sub(values.Max(), nonZeroValues.Min()).ToString();
                    }
                    else // 전부 0일 경우
                    {
                        _Max[i].Text = "0";
                        _Min[i].Text = "0";
                        _TTV[i].Text = "0";
                    }
                }
            }

            if (Data.CurSequence[ESequence.STAGE2] == EManual.GRD_MEASURE_PROBE_REPEAT) //프로브 2
            {
                for (int i = 0; i < 10; i++)
                {
                    _lbl2Tbl[i].Text = Probe.Repeats[1].Ref[i].ToString(); //label 형식배열이기 때문에 .Text로 받아서 넣어줌
                    _lbl2Block[i].Text = Probe.Repeats[1].Center[i].ToString();
                    _lbl2Delta[i].Text = Probe.Repeats[1].Thickness[i].ToString();
                }

                double[][] data =
                {
                Probe.Repeats[1].Ref,
                Probe.Repeats[1].Center,
                Probe.Repeats[1].Thickness
                };

                for (int i = 0; i < 3; i++)
                {
                    var values = data[i];

                    // 0 제외한 값만 추출
                    var nonZeroValues = values.Where(v => v != 0);

                    if (nonZeroValues.Any()) // 값이 존재하면
                    {
                        _2Max[i].Text = values.Max().ToString();
                        _2Min[i].Text = nonZeroValues.Min().ToString();
                        _2TTV[i].Text = SwMath.Sub(values.Max(), nonZeroValues.Min()).ToString();
                    }
                    else // 전부 0일 경우
                    {
                        _2Max[i].Text = "0";
                        _2Min[i].Text = "0";
                        _2TTV[i].Text = "0";
                    }
                }
            }
        }

        public void Get()
        {
            Probe.Manager.GetSetting(0).Port = cmb_Port.Text;
            Probe.Manager.GetSetting(0).BaudRate = SwMath.ToInt(cmb_Baud.Text);
            double.TryParse(txt_TblSpeed.Text, out Option.Measures[0].PrbRepeatSpeed);

            Probe.Manager.GetSetting(1).Port2 = cmb_Port2.Text;
            Probe.Manager.GetSetting(1).BaudRate2 = SwMath.ToInt(cmb_Baud2.Text);
            double.TryParse(txt_TblSpeed.Text, out Option.Measures[1].PrbRepeatSpeed2);
        }

        public void Set()
        {
            cmb_Port.SelectedItem = Probe.Manager.GetSetting(0).Port;
            cmb_Baud.SelectedItem = Probe.Manager.GetSetting(0).BaudRate.ToString();
            txt_TblSpeed.Text = Option.Measures[0].PrbRepeatSpeed.ToString();

            cmb_Port2.SelectedItem = Probe.Manager.GetSetting(1).Port2;
            cmb_Baud2.SelectedItem = Probe.Manager.GetSetting(1).BaudRate2.ToString();
           // txt_TblSpeed2.Text = Option.Measures[0].PrbRepeatSpeed2.ToString();
        }
        private void btn_MeaStart_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_MEASURE_PROBE_REPEAT);  
        }

        private void btn_MeaStart2_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE2, EManual.GRD_MEASURE_PROBE_REPEAT);
        }
        private void btn_Open_Click(object sender, EventArgs e)
        {
            string port = cmb_Port.Text;
            int baudRate = SwMath.ToInt(cmb_Baud.Text);
            Probe.Manager.GetProbe(0).Open(port, baudRate);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Probe.Manager.GetProbe(0).Close();
        }

        private void btn_Read_Click(object sender, EventArgs e)
        {
            Probe.Manager.GetProbe(0).Measure();
        }

        private void btn_Open2_Click(object sender, EventArgs e)
        {
            string port2 = cmb_Port2.Text;
            int baudRate2 = SwMath.ToInt(cmb_Baud2.Text);
            Probe.Manager.GetProbe(1).Open(port2, baudRate2);
        }

        private void btn_Close2_Click(object sender, EventArgs e)
        {
            Probe.Manager.GetProbe(1).Close();
        }

        private void btn_Read2_Click(object sender, EventArgs e)
        {
            Probe.Manager.GetProbe(1).Measure();
        }
    }
}
