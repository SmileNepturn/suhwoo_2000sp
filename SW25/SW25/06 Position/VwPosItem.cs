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

namespace SW25.PosUI
{
    public enum EPosType
    {
        BASE,
        SYSTEM,
        CALC,
        VALUE,
    }

    public partial class VwPosItem : UserControl
    {
        public EPosType Type { get; private set; }
        public string Label { get; private set; }           // UI 표기용
        public EAx Axis { get; private set; }               // 축 ID
        public Func<double> Getter { get; private set; }    // 저장값 가져오기
        public Action<double> Setter { get; private set; }  // 저장값 넣기

        public event Action<EAx, int, ExTextBox> OnMoveClicked;

        public VwPosItem(VwPosItem other)
            : this(other.Type, other.Label, other.Axis, other.Getter, other.Setter)
        {
            // OnMoveClicked 이벤트 핸들러는 복사 안함 (필요하면 수동으로 연결해야 함)
        }

        public VwPosItem(EPosType type, string label, EAx axis, Func<double> getter, Action<double> setter)
        {
            InitializeComponent();

            Type = type;
            Label = label;
            Axis = axis;
            Getter = getter;
            Setter = setter;

            lbl_Label.Text = label;

            if (Type == EPosType.CALC)
            {
                lbl_Label.ForeColor = Color.RoyalBlue;
                txt_Pos.ReadOnly = true;
                btn_Get.Visible = false;
                btn_Mv.Visible = false;
            }
            else if (Type == EPosType.VALUE)
            {
                lbl_Label.ForeColor = Color.DarkOrange;
                btn_Get.Visible = false;
                btn_Mv.Visible = false;
            }
        }

        public void SetType(EPosType type)
        {
            if (Type == EPosType.BASE && type == EPosType.SYSTEM)
            { 
                txt_Pos.ReadOnly = true;
                btn_Get.Visible = false;
            }
        }

        public void SetMvEnable(bool isEnable)
        {
            if (btn_Mv.Visible && btn_Mv.Enabled != isEnable)
                btn_Mv.Enabled = isEnable;
        }



        public void LoadFromData() => txt_Pos.Text = Getter?.Invoke().ToString() ?? "0";
        public void SaveToData()
        {
            if (double.TryParse(txt_Pos.Text, out double val))
                Setter?.Invoke(val);
        }

        private async void btn_Get_Click(object sender, EventArgs e)
        {
            var pos = Motion.GetAxis(Axis).GetEnc();
            if (pos.ToString() == txt_Pos.Text) return;

            string txt = $"Do you want to change '{txt_Pos.Text}mm' position value to '{pos}mm'?";
            if (await MessageManager.ShowDialogAsync(txt))
            {
                txt_Pos.Text = pos.ToString();
            }           
        }

        private async void btn_Mv_Click(object sender, EventArgs e)
        {
            var enc = Motion.GetAxis(Axis).GetEnc();
            double.TryParse(txt_Pos.Text, out double pos);
            if (pos == enc) return;

            string txt = $"Do you want to move the {Motion.GetAxis(Axis).GetName()} to the '{pos}mm' position?";
            if (await MessageManager.ShowDialogAsync(txt))
            {
                string ret = Motion.Safty(Axis, pos);
                if (ret != Globals.NONE)
                {
                    MessageManager.ShowNotice(EMessageType.ERROR, ret);
                    return;
                }

                Motion.GetAxis(Axis).MoveAbsF(pos);
            }
        }
    }
}
