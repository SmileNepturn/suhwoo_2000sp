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
using SwComponent.PAD;
using SwTools.Laser;
using System.IO;
using SwUtil;

namespace SW25.GUI.ToolUI
{
    public partial class VwSett_TolLsr : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        private const string KEY = "MENUAL";

        private FormsPlot[] _plots;
        private bool _isDraw = false;

        public VwSett_TolLsr() 
        {
            InitializeComponent();

            _plots = new FormsPlot[] { plot_1, plot_2, plot_3 };
            foreach (var plot in _plots)
            {
                plot.Plot.Legend(location: Alignment.UpperRight);
                plot.Plot.XLabel("Count");
                plot.Plot.YLabel("Thickness (mm)");
            }

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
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
            btn_Lsr.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;

            if (Data.Grind[0].LsrData.ContainsKey(KEY))
            {
                if (_isDraw)
                {
                    _DrawChart();
                }

                for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
                {
                    int num = i + 1;
                    pnl_Result.Controls[$"lbl_NdMin{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[0].NDLvMin.ToString();
                    pnl_Result.Controls[$"lbl_NdMax{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[0].NDLvMax.ToString();
                    pnl_Result.Controls[$"lbl_Min{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[0].Min.ToString();
                    pnl_Result.Controls[$"lbl_Max{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[0].Max.ToString();
                    pnl_Result.Controls[$"lbl_Avg{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[0].Avg.ToString();
                    pnl_Result.Controls[$"lbl_Cnt{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[0].Count.ToString();
                    pnl_Result.Controls[$"lbl_Ret{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[0].Result.ToString();
                    pnl_Result.Controls[$"lbl_SNdMin{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[1].NDLvMin.ToString();
                    pnl_Result.Controls[$"lbl_SNdMax{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[1].NDLvMax.ToString();
                    pnl_Result.Controls[$"lbl_SMin{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[1].Min.ToString();
                    pnl_Result.Controls[$"lbl_SMax{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[1].Max.ToString();
                    pnl_Result.Controls[$"lbl_SAvg{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[1].Avg.ToString();
                    pnl_Result.Controls[$"lbl_SCnt{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[1].Count.ToString();
                    pnl_Result.Controls[$"lbl_SRet{num}"].Text = Data.Grind[0].LsrData[KEY][i].Results[1].Result.ToString();
                }
            }
        }

        public void Get()
        {
            double.TryParse(txt_Tbl.Text, out Option.Measures[0].TblSpeed);
        }

        public void Set()
        {
            txt_Tbl.Text = Option.Measures[0].TblSpeed.ToString();
        }

        private void _DrawChart()
        {
            if (!Data.Grind[0].LsrData.ContainsKey(KEY)) { return; }

            foreach (var plot in _plots)
            {
                plot.Plot.Clear();
            }

            for (int j = 0; j < Globals.LASER_HEAD_COUNT; j++)
            {
                THeadData data = Data.Grind[0].LsrData[KEY][j];
                int dataCnt = data.UiStrip.Count;
                _plots[j].Plot.AddSignal(data.UiStrip.ToArray(), label: KEY);
            }

            plot_1.Refresh();
            plot_2.Refresh();
            plot_3.Refresh();

            _isDraw = false;
        }

        private async void btn_Lsr_Click(object sender, EventArgs e)
        {
            double.TryParse(txt_Tbl.Text, out double spd);
            if (spd != Option.Measures[0].TblSpeed)
            {
                string txt = "The saved table speed is different from the current input value.";
                txt += "\r\nDo you want to save the current input value and proceed?";
                txt += $"\r\nSaved speed:{Option.Measures[0].TblSpeed}mm/s";
                txt += $"\r\nEntered speed:{spd}mm/s";

                if( await MessageManager.ShowDialogAsync(txt))
                {
                    // Save
                    Option.Measures[0].TblSpeed = spd;
                    Option.Save_Measure();
                }
                else
                {
                    // No save
                    txt_Tbl.Text = Option.Measures[0].TblSpeed.ToString();
                }
            }

            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_MEASURE_LASER);
            _isDraw = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string txt = "";
            int cnt = 0;
            using (StreamReader read = new StreamReader(Paths.TOOLS + "MANUAL_Data.csv"))
            {
                txt = read.ReadToEnd();
                txt = txt.Replace("\r", "");
                string[] arr = txt.Split("\n".ToCharArray());
                cnt = arr.Length - 2;
                Data.Grind[0].InitLaserData("MANUAL", arr.Length - 2);
                for (int i = 2; i < arr.Length; i++)
                {
                    if (i == arr.Length -1)
                    { continue; }
                    int index = i - 2;
                    string temp = arr[i];
                    string[] arr2 = temp.Split(',');
                    double val = SwMath.ToDouble(arr2[2]);
                    Data.Grind[0].LsrData["MANUAL"][0].Datas[index] = new TLaserPoint { Index = index, Value = val, IsValid = true };

                    val = SwMath.ToDouble(arr2[6]);
                    Data.Grind[0].LsrData["MANUAL"][1].Datas[index] = new TLaserPoint { Index = index, Value = val, IsValid = true };

                    val = SwMath.ToDouble(arr2[10]);
                    Data.Grind[0].LsrData["MANUAL"][2].Datas[index] = new TLaserPoint { Index = index, Value = val, IsValid = true };
                }
                TSegment[] seg;
                _Calc_Segment(out seg, cnt);
            }
        }

        private void _Calc_Segment(out TSegment[] segs, int dataCount)
        {
            int cnt = Data.Grind[0].Recipe.Segment.Count + 1;    // 지정된 세그먼트 + 레퍼런스
            segs = new TSegment[cnt];

            // 레이저 측정시 총 이동거리
            double startTotal = PosSystem.GetTblPos_LsrStart(0);
            double endTotal = PosSystem.GetTblPos_LsrEnd(0);
            double distance = SwMath.Sub(endTotal, startTotal, 4);
            distance = SwMath.Mul(distance, 1000);
            // 1um 당 카운트 개수
            double cpu = SwMath.Div(dataCount, distance);  // count per um

            // 레퍼런스 시작 위치선정
            double temp = SwMath.Add(PosBase.Grinds[0].Dim_Ts2TblCenter, PosBase.Grinds[0].Dim_TblCenter2Insp);
            temp = SwMath.Add(PosBase.Grinds[0].Tbl_Ts2Lsr, temp);

            double start = SwMath.Sub(temp, Option.Measures[0].Laser.RefArea);
            double end = SwMath.Add(temp, Option.Measures[0].Laser.RefArea);

            segs[0].Begin = (int)Math.Ceiling(start * cpu);  // 계산값보다 올림, 인덱스 벗어남 방지를 위해
            segs[0].End = (int)Math.Floor(end * cpu);   // 계산값보다 내림, 인덱스 벗어남 방지를 위해
            segs[0].Count = segs[0].End - segs[0].Begin + 1;

            for (int i = 1; i < cnt; i++)
            {
                int index = i - 1;
                if (Data.Grind[0].Recipe.Segment.Segments[index].Use)
                {
                    start = Data.Grind[0].Recipe.Segment.Segments[index].Start;
                    end = Data.Grind[0].Recipe.Segment.Segments[index].End;

                    segs[i].Begin = (int)Math.Ceiling(start * cpu);  // 계산값보다 올림, 인덱스 벗어남 방지를 위해
                    segs[i].End = (int)Math.Floor(end * cpu);   // 계산값보다 내림, 인덱스 벗어남 방지를 위해
                    segs[i].Count = segs[i].End - segs[i].Begin + 1;
                }
            }
        }
    }
}
