
using SW25.Files;
using System;
using System.Collections.Generic;

namespace SW25
{
    public enum EState
    {
        IDLE = 0,
        AUTO,
        MANUAL,
        ERROR,
        ToSTOP,

        INITIAL,
    }

    public enum EDataShift
    {
        EQ_READY = 0,    // 설비 가동 전
        ONL_MGZ_PICK = 1,    // On-Loader MGZ Pick Data
        ONL_STRIP_PUSH = 2,    // In-Rail Load Strip Data (Strip Push -> Backward)
        INR_DF_MEAS = 3,    // In-Rail DF Measure Data
        INR_BCR_READ = 4,    // In-Rail BCR Data
        ONP_STRIP_PICK = 5,    // On-Picker Strip Pick Data (Strip Pick -> Vacuum Sensor On 후)
        GRL_TBL_CHUCK = 6,    // Left Table Data(ONP -> Left Table)
        GRL_BF_MEAS = 7,    // Left Table Before Measure Data
        GRL_ONE_MEAS = 8,    // Left Table One-Point Measure Data
        GRL_2ND_MEAS = 9,    // Left Table 2'nd-Point Measure Data
        GRL_AF_MEAS = 10,   // Left Table After Measure Data
        OFP_LT_PICK = 11,   // Off-Picker Data (Left Table Strip -> OFP Pick)
        GRR_TBL_CHUCK = 12,   // Right Table Data(ONP -> Right Table)
        GRR_BF_MEAS = 13,   // Right Table Before Measure Data
        GRR_ONE_MEAS = 14,   // Right Table One-Point Measure Data
        GRR_2ND_MEAS = 15,   // Right Table 2'nd-Point Measure Data
        GRR_AF_MEAS = 16,   // Right Table After Measure Data
        OFP_RT_PICK = 17,   // Off-Picker Data (Right Table Strip -> OFP Pick)
        OFP_CLEAN = 19,   // Off-Picker Strip Cleaning Data
        OFP_PLACE = 20,   // Off-Picker Place Data (OFP -> DRY)
        DRY_WORK = 21,   // Dry Working Data
        QC_JUDGE = 22,   // QC-Vision Inspection Data (GOOD or NG), AGV Type일때는 UDTR
        OFL_STRIP_OUT = 23,   // Off-Loader Strip Out Data (Dry or QC-Vision -> OFL MGZ)
        OFL_MGZ_PLACE = 24,   // Off-Loader MGZ Place Data
        LOT_END = 25,   // Off-Loader Data

        MAX_COUNT = 26,     // Enum item count
    };


    // Program Main Data Class
    public static class Data
    {
        // 설비 설정 모드
        public static bool IsVirtual = false;               // H/W 연결없이 시뮬레이션 동작 모드인가 ?
        public static bool IsDryRun = false;                // 제품없이 물류 진행하는 DryRun mode인가 ?
        public static bool IsVirtualGrind = false;          // 제품없이 Grinding 동작을 수행하는 mode인가 ?
        public static bool IsStandAlone = false;            // 상/하 물류없이 단독으로 제품을 처리하는 모드인가 ?


        // 설비 운영 상태 조회
        public static EState State { get; set; } = EState.IDLE;
        public static Dictionary<ESequence, EManual> CurSequence = new Dictionary<ESequence, EManual>();


        public static bool IsEnable => State == EState.IDLE || State == EState.ERROR;

        /// <summary>
        /// 버튼 배열.  0:Start  1:Stop  2:Reset
        /// </summary>
        public static bool[] IsButton = new bool[3];

        /// <summary>
        /// 오토모드 여부  true:오토모드  false:티치모드
        /// </summary>
        public static bool IsRunAllow { get; set; } = false;

        /// <summary>
        /// 웜업 수행 여부  true:웜업 수행됨  false:웜업 필요
        /// </summary>
        public static bool IsWarm { get; set; } = false;

        /// <summary>
        /// 웜업 최종 수행 시간
        /// </summary>
        public static DateTime WarmLastTime { get; set; } = DateTime.MinValue;

        public static ELevel Level { get; set; } = ELevel.MASTER;
        public static DateTime AutoLevel = DateTime.MinValue;

        /// <summary>
        /// 현재 사용중인 디바이스 파일의 경로
        /// </summary>
        public static string DevCur = "";

        public static string DevGr = "";

        #region Recipe
        public static string Group { get; private set; }
        public static string Recipe { get; private set; }

        public static string EditGroup{ get; set; }
        public static string EditRecipeName{ get; set; }

        /// <summary>
        /// 레시피 수정 화면에서 쓰이는 변수 
        /// 절대 시퀀스에서 사용하면 안됨
        /// </summary>
        public static Recipe[] EditRecipe = new Recipe[Globals.STAGE_COUNT];

        /// <summary>
        /// 패드 수정 화면에서 쓰이는 변수 
        /// 절대 시퀀스에서 사용하면 안됨
        /// </summary>
        public static Wheel[] TempPad = new Wheel[Globals.STAGE_COUNT];

        #endregion
        public static DataGrind[] Grind = new DataGrind[Globals.STAGE_COUNT];

        public static Table[] Table = new Table[Globals.STAGE_COUNT];

        public static Master Mst = new Master();

        public static TLotInfo LotInfo = new TLotInfo();
        public const int Strip_Max_Cnt = (int)EDataShift.MAX_COUNT;
        public static SECSGEM_STRIP_DATA[,] Gem_Strip_Data = new SECSGEM_STRIP_DATA[Strip_Max_Cnt, 5]; // GV.UNIT_MAX];
        public static TSecsgem_Data SecsGem_Data = new TSecsgem_Data();

        public static void Initialize()
        {

            // 각 Sequence에 맞는 Manual 초기화
            foreach (ESequence nSeq in Enum.GetValues(typeof(ESequence)))
            {
                if (!CurSequence.ContainsKey(nSeq))
                {
                    CurSequence.Add(nSeq, EManual.NONE);
                }
            }


            for (int i = 0; i < Globals.STAGE_COUNT; i++)
            {
                Grind[i] = new DataGrind();
                Table[i] = new Table();

                EditRecipe[i] = new Recipe();
                TempPad[i] = new Wheel();

                string group = LastConfig.Data.Group[i];
                string recipe = LastConfig.Data.Recipe[i];
                if (group != null && group != "" &&
                    recipe != null && recipe != "")
                {
                    Grind[i].Recipe.Load(group, recipe);
                }

                if (LastConfig.Data.Wheel[i] == "" || LastConfig.Data.Wheel[i] == null)
                {
                    Grind[i].Pad.New($"Temp_{i}");
                    LastConfig.Data.Wheel[i] = $"Temp_{i}";
                    LastConfig.Save();
                }
                else
                {
                    //Grind[i].Wheel.Load(LastConfig.Data.Wheel[i]);
                    Grind[i].Pad.Load(LastConfig.Data.Wheel[i]);
                }

                Table[i].Load();
            }

            Mst.Load();

            for (int i = 0; i < Data.Strip_Max_Cnt; i++)
            { 
                for (int u = 0; u < 3; u++)
                {
                    Data.Gem_Strip_Data[i, u] = new SECSGEM_STRIP_DATA();
                }
            }
        }

        public static void RecipeApply(string group, string recipe)
        {
            Group = group;
            Recipe = recipe;

            Grind[0].Recipe = new Recipe();
            Grind[0].Recipe.Load(group, recipe);

            LastConfig.Data.Group[0] = group;
            LastConfig.Data.Recipe[0] = recipe;
            LastConfig.Save();
        }
    }
}
