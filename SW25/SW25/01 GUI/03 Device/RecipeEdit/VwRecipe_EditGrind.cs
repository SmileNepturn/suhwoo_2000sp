using SW25.Files;
using SwComponent;
using SwComponent.PAD;
using SwUtil;
using System;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwRecipe_EditGrind : UserControl, IViewControl
    {
        private int _number = 0;
        private ExNumberPadHelper _padHelper;

        public VwRecipe_EditGrind() 
        {
            InitializeComponent();

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }

            cmb_Target.Items.Clear();
            foreach (var item in Enum.GetValues(typeof(EPadTarget)))
            {
                cmb_Target.Items.Add(item.ToString());
            }

            cmb_Dir.Items.Clear();
            foreach (var item in Enum.GetValues(typeof(EDirection)))
            {
                cmb_Dir.Items.Add(item.ToString());
            }
        }
        private void EnsureParm(int stage)
        {
            // Parm[0], Parm[1]이 항상 존재하도록 보장
            var rec = Data.EditRecipe[stage];
            if (rec.Parm == null || rec.Parm.Length < 2)
            {
                rec.Parm = new GrindParm[2];
            }
            if (rec.Parm[0] == null) rec.Parm[0] = new GrindParm();
            if (rec.Parm[1] == null) rec.Parm[1] = new GrindParm();
        }
        public void Open()
        {
            _number = rdb_Stage1.Checked ? 0 : 1;
            Set();
            lbl_Group.Text = Data.EditRecipe[Globals.STAGE_1].Group;
            lbl_Recipe.Text = Data.EditRecipe[Globals.STAGE_1].Name;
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
            EnsureParm(_number);
            Data.EditRecipe[_number].Parm[0] = new GrindParm
            {
                Cycle = SwMath.ToDouble(txt_AirCycle.Text),
                Depth = SwMath.ToDouble(txt_AirDepth.Text),
                Spindle = SwMath.ToInt(txt_AirSpl.Text),
                Table = SwMath.ToDouble(txt_AirTbl.Text),
                AirSplLoad = SwMath.ToDouble(txt_AirCurr.Text),                
            };
            Data.EditRecipe[_number].IsContactFirst = rdb_ContactFirst.Checked;

            Data.EditRecipe[_number].Parm[1] = new GrindParm
            {
                TargetType = (EPadTarget)cmb_Target.SelectedIndex,
                Direction = (EDirection)cmb_Dir.SelectedIndex,
                Spindle = SwMath.ToInt(txt_Spl.Text),
                Table = SwMath.ToDouble(txt_Tbl.Text),
                Depth = SwMath.ToDouble(txt_Depth.Text),
                Spark = SwMath.ToInt(txt_Spark.Text),
                LoopCnt = 1, //SwMath.ToInt(txt_Loop.Text),
            };
            Data.EditRecipe[_number].IsContactStep = rdb_ContactStep.Checked;
        }

        public void Set()
        {
            EnsureParm(_number);
            rdb_ContactFirst.Checked    = Data.EditRecipe[_number].IsContactFirst;
            txt_AirCycle.Text           = Data.EditRecipe[_number].Parm[0].Cycle.ToString();
            txt_AirDepth.Text           = Data.EditRecipe[_number].Parm[0].Depth.ToString();
            txt_AirSpl.Text             = Data.EditRecipe[_number].Parm[0].Spindle.ToString();
            txt_AirTbl.Text             = Data.EditRecipe[_number].Parm[0].Table.ToString();
            txt_AirCurr.Text            = Data.EditRecipe[_number].Parm[0].AirSplLoad.ToString();

            rdb_ContactStep.Checked     = Data.EditRecipe[_number].IsContactStep;
            cmb_Target.SelectedIndex    = (int)Data.EditRecipe[_number].Parm[1].TargetType;
            cmb_Dir.SelectedIndex       = (int)Data.EditRecipe[_number].Parm[1].Direction;
            txt_Spl.Text                = Data.EditRecipe[_number].Parm[1].Spindle.ToString();
            txt_Tbl.Text                = Data.EditRecipe[_number].Parm[1].Table.ToString();
            txt_Depth.Text              = Data.EditRecipe[_number].Parm[1].Depth.ToString();
            txt_Spark.Text              = Data.EditRecipe[_number].Parm[1].Spark.ToString();
            txt_Loop.Text               = Data.EditRecipe[_number].Parm[1].LoopCnt.ToString();
        }

        private void rdb_Contact_CheckedChanged(object sender, EventArgs e)
        {
            //RadioButton rdb = sender as RadioButton;
            if (!(sender is RadioButton r) || !r.Checked) return;

            // 전 스테이지 편집값 먼저 저장
            Get(); 

            // 대상 스테이지 결정
            int next = rdb_Stage1.Checked ? 0 : 1;
            if (next == _number) return;

            _number = next;

            // 새 스테이지 값 화면에 로드
            Set();
        }
    }
}
