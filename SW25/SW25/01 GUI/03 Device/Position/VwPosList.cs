using SwComponent;
using SwComponent.PAD;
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

namespace SW25.PosUI
{
    public partial class VwPosList : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        private ESequence _seg;
        private EPosType _type;
        private List<Label> _inLbl = new List<Label>();
        private List<Label> _outLbl = new List<Label>();

        private EAx _axis = EAx.NONE;
        public EAx Axis
        {
            get => _axis;
            set
            {
                if (_axis != value)
                {
                    _axis = value;
                    _SetAxis(); // 값이 바뀔 때 자동으로 set() 호출
                }
            }
        }
        private EAx _axisList = EAx.NONE;
        private bool _isJog;
        private double _step = 0;

        private Label[] _lblName;
        private Label[] _lblPos;
        private Label[] _lblStat;
        private RadioButton[] _rdbCtrl;
        private List<VwPosItem> _list;
        public VwPosList(ESequence seq, EPosType type)
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, true); // 더블클릭 허용

            _seg = seq;
            _type = type;
            _list = PositionManager.List[seq]
                    .Select(item => new VwPosItem(item))
                    .ToList();

            _lblName = new Label[6] { lbl_AxisName0, lbl_AxisName1, lbl_AxisName2, lbl_AxisName3, lbl_AxisName4, lbl_AxisName5 };
            _lblPos = new Label[6] { lbl_Pos0, lbl_Pos1, lbl_Pos2, lbl_Pos3, lbl_Pos4, lbl_Pos5 };
            _lblStat = new Label[6] { lbl_Stat0, lbl_Stat1, lbl_Stat2, lbl_Stat3, lbl_Stat4, lbl_Stat5 };
            _rdbCtrl = new RadioButton[8] { rdb_100um, rdb_10um, rdb_1um, rdb_500um, rdb_50um, rdb_5um, rdb_Abs, rdb_Cus };
            
           
            cmb_Axis.Items.Clear();
            foreach (EAx axis in SeqManager.Axes[_seg])
            {
                cmb_Axis.Items.Add(axis);
            }

            for (int i = 0; i < _lblName.Length; i++) // 저장되어있는 축 이름 적용 및 활성화
            {
                if (i < cmb_Axis.Items.Count)
                {
                    _lblName[i].Text = cmb_Axis.Items[i].ToString();
                    _lblName[i].Visible = true;
                    _lblPos[i].Visible = true;
                    _lblStat[i].Visible = true;
                }
                else
                {
                    _lblName[i].Visible = false;
                    _lblPos[i].Visible = false;
                    _lblStat[i].Visible = false;
                }
            }



            btn_JogN.Tag = 0;
            btn_JogP.Tag = 1;

            _DrawIO();
            _DrawPos(type);

            if (seq == ESequence.STAGE1 && type == EPosType.BASE)
            { btn_MeaMeca.Visible = true; }

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            cmb_Axis.SelectedIndex = 0;
            Axis = EAx.STAGE1_Y;

            rdb_Jog.Checked = true;
            _isJog = true;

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
            if (this.Enabled != Data.IsEnable)
            {
                this.Enabled = Data.IsEnable;
            }

            if (Data.IsEnable)
            {
                foreach (var ctrl in _list)
                {
                    ctrl.SetMvEnable(Data.IsRunAllow);
                }
                foreach (var rdb in _rdbCtrl)
                {
                    if (rdb.Enabled != Data.IsRunAllow)
                        rdb.Enabled = Data.IsRunAllow;
                }

                if (!Data.IsRunAllow)
                {
                    if (!rdb_Jog.Checked)
                        rdb_Jog.Checked = true;
                }
            }

            int nIdx = 0;
            SwTools.Motion.IAxis pAxis;

            foreach (EAx axis in SeqManager.Axes[_seg])
            {
                if (axis != EAx.NONE)
                {
                    pAxis = Motion.GetAxis(axis);
                    if (pAxis != null)
                    {
                        _lblPos[nIdx].Text = pAxis.GetEnc().ToString();
                        _lblStat[nIdx].Text = pAxis.GetBusy() ? "Running" : "Idle";
                    }
                }
            }

            foreach (Label lbl in _inLbl)
            {
                lbl.BackColor = Globals.COLOR_GL[Io.Get((EIo)lbl.Tag)];
            }

            foreach (Label lbl in _outLbl)
            {
                lbl.BackColor = Globals.COLOR_GR[Io.Get((EIo)lbl.Tag)];
            }

            if (txt_Cus.Enabled != rdb_Cus.Checked)
            { txt_Cus.Enabled = rdb_Cus.Checked; }

            if (txt_Abs.Enabled != rdb_Abs.Checked)
            { txt_Abs.Enabled = rdb_Abs.Checked; }
        }

        public void Get()
        {
            foreach (var ctrl in _list)
            { ctrl.SaveToData(); }
        }

        public void Set()
        {


            foreach (var ctrl in _list)
            { 
                ctrl.LoadFromData(); 
            }
        }

        private void _DrawIO()
        {
            pnl_In.Padding = new Padding(0);
            pnl_Out.Padding = new Padding(0);

            const int RowH = 49;
            const int TotalRows = 10; // 항상 10칸 유지
            var segNo = ((int)_seg + 2).ToString();

            // ===== IN =====
            var inList = Io.Manager.InList.Where(x => x.Group == segNo).ToList();
            foreach (var input in inList)
            {
                Label lbl = new Label
                {
                    Name = $"lbl_In{input.SwID}",
                    Tag = (EIo)input.SwID,
                    Width = pnl_In.Width,
                    Height = RowH,
                    Margin = new Padding(0),
                    BackColor = Color.White, // 전체 흰색
                    Text = input.UiName,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                lbl.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.DarkGray, 1))
                    {
                        // 왼쪽 선
                        e.Graphics.DrawLine(pen, 0, 0, 0, lbl.Height - 1);
                        // 오른쪽 선
                        e.Graphics.DrawLine(pen, lbl.Width - 1, 0, lbl.Width - 1, lbl.Height - 1);
                        // 아래 선
                        e.Graphics.DrawLine(pen, 0, lbl.Height - 1, lbl.Width, lbl.Height - 1);
                    }
                };

                _inLbl.Add(lbl);
                pnl_In.Controls.Add(lbl);
            }

            // 부족하면 빈 칸으로 채움
            for (int i = inList.Count; i < TotalRows; i++)
            {
                Label filler = new Label
                {
                    Width = pnl_In.Width,
                    Height = RowH,
                    Margin = new Padding(0),
                    BackColor = Color.White, // 전체 흰색
                    Text = "",
                    Enabled = false
                };

                filler.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.DarkGray, 1))
                    {
                        e.Graphics.DrawLine(pen, 0, 0, 0, filler.Height - 1);
                        e.Graphics.DrawLine(pen, filler.Width - 1, 0, filler.Width - 1, filler.Height - 1);
                        e.Graphics.DrawLine(pen, 0, filler.Height - 1, filler.Width, filler.Height - 1);
                    }
                };

                pnl_In.Controls.Add(filler);
            }

            // ===== OUT =====
            var outList = Io.Manager.OutList.Where(x => x.Group == segNo).ToList();
            foreach (var output in outList)
            {
                Label lbl = new Label
                {
                    Name = $"lbl_Out{output.SwID}",
                    Tag = (EIo)output.SwID,
                    Width = pnl_Out.Width,
                    Height = RowH,
                    Margin = new Padding(0),
                    BackColor = Color.White, // 전체 흰색
                    Text = output.UiName,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                lbl.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.DarkGray, 1))
                    {
                        e.Graphics.DrawLine(pen, 0, 0, 0, lbl.Height - 1);
                        e.Graphics.DrawLine(pen, lbl.Width - 1, 0, lbl.Width - 1, lbl.Height - 1);
                        e.Graphics.DrawLine(pen, 0, lbl.Height - 1, lbl.Width, lbl.Height - 1);
                    }
                };

                lbl.DoubleClick += _Lbl_Click;

                _outLbl.Add(lbl);
                pnl_Out.Controls.Add(lbl);
            }

            for (int i = outList.Count; i < TotalRows; i++)
            {
                Label filler = new Label
                {
                    Width = pnl_Out.Width,
                    Height = RowH,
                    Margin = new Padding(0),
                    BackColor = Color.White, // 전체 흰색
                    Text = "",
                    Enabled = false
                };

                filler.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Color.DarkGray, 1))
                    {
                        e.Graphics.DrawLine(pen, 0, 0, 0, filler.Height - 1);
                        e.Graphics.DrawLine(pen, filler.Width - 1, 0, filler.Width - 1, filler.Height - 1);
                        e.Graphics.DrawLine(pen, 0, filler.Height - 1, filler.Width, filler.Height - 1);
                    }
                };

                pnl_Out.Controls.Add(filler);
            }
        }


        private void _Lbl_Click(object sender, EventArgs e)
        {
            // 마스터 + 버추얼 모드일 때만 허용
            if (!(Data.IsVirtual && Data.Level == ELevel.MASTER))
                return;

            Label lbl = sender as Label;
            if (lbl == null) return;

            EIo io = (EIo)lbl.Tag;
            Io.Set(io);
        }


        private void _DrawPos(EPosType type)
        {
            foreach(var ctrl in _list)
            {
                if (ctrl.Axis != _axisList)
                {
                    _axisList = ctrl.Axis;
                    string title = _axisList == EAx.NONE ? "Value [mm]" : Motion.Manager.GetInitSetting((int)_axisList).Name + " [mm]";
                    Label lbl = new Label
                    {
                        AutoSize = false,
                        Text = title,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(20, 0, 0, 0),
                        Margin = new Padding(10, pnl_Pos.Controls.Count == 0 ? 10 : 0, 0, 5),
                        Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold),
                        BackColor = Color.DarkGray,
                        Size = new Size(675, 30),
                    };
                    pnl_Pos.Controls.Add(lbl);
                }

                ctrl.SetType(type);
                if (type == EPosType.BASE)
                {
                    if (ctrl.Type == EPosType.BASE || ctrl.Type == EPosType.VALUE)
                        pnl_Pos.Controls.Add(ctrl);
                }
                else
                {
                    pnl_Pos.Controls.Add(ctrl);
                }
            }
        }

        private void _SetAxis()
        {
            var initSet = Motion.Manager.GetInitSetting((int)Axis);
            btn_JogN.Text = initSet.NegName;
            btn_JogP.Text = initSet.PosName;
        }

        private void cmb_Axis_SelectedIndexChanged(object sender, EventArgs e)
        {
            EAx axis;
            Enum.TryParse(cmb_Axis.SelectedItem.ToString(), out axis);
            Axis = axis;
        }

        private void rdb_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (!rdb.Checked) return;

            _step = 0;
            _isJog = rdb_Jog.Checked;
            if (rdb == rdb_Cus) { txt_Cus.Enabled = rdb.Checked; }
            else if (rdb == rdb_Abs) 
            {
                txt_Abs.Enabled = rdb.Checked; 
            }
            else if (rdb != rdb_Jog)
            {
                _step = SwMath.ToDouble(rdb.Tag.ToString());
            }
        }

        private void btn_Jog_Click(object sender, EventArgs e)
        {
            if (_isJog) { return; }

            if (rdb_Abs.Checked)
            {
                double pos = SwMath.ToDouble(txt_Abs.Text);
                string ret = Motion.Safty(_axis, pos);
                if (ret != Globals.NONE)
                {
                    MessageManager.ShowNotice(EMessageType.ERROR, ret);
                    return;
                }
                Motion.GetAxis(_axis).MoveAbsF(pos);
            }
            else
            {
                int tag = (int)(sender as Button).Tag;
                if (rdb_Cus.Checked)
                { _step = SwMath.ToDouble(txt_Cus.Text); }
                double step = (tag == 1) ? _step : -_step;
                Motion.GetAxis(_axis).MoveRelS(step);
            }
        }

        private void btn_Jog_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_isJog) { return; }
            int tag = (int)(sender as Button).Tag;

            var axis = Motion.GetAxis(_axis);
            if (Data.IsRunAllow)
            {
                axis.JogF(tag == 0);
            }
            else
            {
                axis.JogS(tag == 0);
            }
        }

        private void btn_Jog_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_isJog) { return; }

            var axis = Motion.GetAxis(_axis);
            axis.Stop();
        }

        private void btn_MeaMeca_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(_seg, EManual.GRD_MEASURE_ORIGIN);
        }

        private void btn_Stop_Click_1(object sender, EventArgs e)
        {
            Motion.GetAxis(_axis).Stop();
        }

        private void VwPosList_Load(object sender, EventArgs e)
        {

        }
    }
}
