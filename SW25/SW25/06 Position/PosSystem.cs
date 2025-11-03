using SwUtil;
using SwUtil.Files;
using System.Collections.Generic;
using System.IO;

namespace SW25
{
    // Stage에 관련된 위치 정보
    public class TSPosStage
    {
       
        public double Tbl_CleanS;
        public double Tbl_CleanE;
        public double Tbl_GrdS;
        public double Tbl_GrdE;
        public double Tbl_DrsWhlS;
        public double Tbl_DrsWhlE;
        public double Tbl_DrsPadS;
        public double Tbl_DrsPadE;

        // Vision 부분 추가
        /// <summary>
        /// 테이블축 Vision 촬상 시작 위치 (좌상단) [mm]
        /// </summary>
        public double Tbl_VisionStart;


        public double SplZ_Able;                // 이동가능 Z축 위치


        // Vision 부분 추가
        /// <summary>
        /// Vision X축 Vision 촬상 시작 위치 (좌상단) [mm]
        /// </summary>
        public double VisionX_VisionStart;

        /// <summary>
        /// Vision Y축 촬상 횟수 [Count]
        /// </summary>
        public double Val_VisionCountY;

        /// <summary>
        /// Vision X축 촬상 횟수 [Count]
        /// </summary>
        public double Val_VisionCountX;


        /// <summary>
        /// Vision Y축 촬상 위치별 이동 간격 [mm]
        /// </summary>
        public double Val_VisionPitchY;

        /// <summary>
        /// Vision X축 촬상 위치별 이동 간격 [mm]
        /// </summary>
        public double Val_VisionPitchX;

    }


    public class TSPosHandler
    {
        // InConv에 관련된 위치 정보
        public double InConv_Wait_Y1;           // IN_CONV_Y1  Rail 폭
        public double InConv_Wait_Y2;           // IN_CONV_Y2  Rail 이동 위치
        public double InConv_Wait_BY;           // IN_CONV_BY BCR 대기
        public double InConv_InRail_Y2;         // IN_CONV_Y2 InRail과 일치시키는 위치
        public double InConv_Loading_R;         // IN_CONV_R1  자재 감지시까지 회전
        public double InConv_Barcode_BY;        // IN_CONV_BY Barcode 읽기 위치
        public double InConv_Barcode_R;         // IN_CONV_R1
        public double InConv_OutReady_R;        // IN_CONV_R1  InRail로 넘겨주는 위치(Gripper)
        public double InConv_OutEnd_R;          // IN_CONV_R1  InRail로 넘겨주는 최대 위치
        public double InConv_LoadTimeout;       // IN_CONV_R1 Loading 동작의 시간 제한 (초)
        public double InConv_UnloadTimeout;     // IN_CONV_R1 Unloading 동작의 시간 제한 (초)

        // InRail 에 관련된 위치 정보
        public double InRail_Wait_Y;            //  IN_RAIL_Y   자재 폭 지정 위치
        public double InRail_Wait_X;            //  IN_RAIL_X   초기 대기 위치 Gripper 대기 위치
        public double InRail_Wait_Z;            //  IN_RAIL_Z Lifter Down 위치
        public double InRail_Ready_X;           //  IN_RAIL_X   Gripper 대기 위치
        public double InRail_Barcode_X;         //  IN_RAIL_X Barcode 읽기 위치
        public double InRail_Align_X;           //  IN_RAIL_X   자재 투입 안착 위치
        public double InRail_LiftUp_Z;          //  IN_RAIL_Z   Lifter Up 위치

        // Picker 1 
        public double Picker1_Wait_X;           // PICKER1_X   InRail 상단 위치
        public double Picker1_Wait_Z;           // PICKER1_Z 이동 안전 위치
        public double Picker1_Wait_R;           // PICKER1_R Rail 방향 0도 위치
        public double Picker1_PickupRail_X;     // PICKER1_X   InRail 상단 위치
        public double Picker1_PickupRail_Z;     // PICKER1_Z InRail Lifter 접촉 위치
        public double Picker1_PickupRail_R;     // PICKER1_R Rail 방향 0도 위치
        public double Picker1_PlaceS1_X;        // PICKER1_X   Stage 1 위치
        public double Picker1_PlaceS1_Z;        // PICKER1_Z Stage 1 Table 접촉 위치
        public double Picker1_PlaceS1_R;        // PICKER1_R Table 방향으로 90도 위치
        public double Picker1_PlaceS2_X;        // PICKER1_X   Stage 2 위치
        public double Picker1_PlaceS2_Z;        // PICKER1_Z Stage 2 Table 접촉 위치
        public double Picker1_PlaceS2_R;        // PICKER1_R	90도 위치


        // Picker 2
        public double Picker2_Wait_X;           // PICKER2_X   Dryer 상단 위치
        public double Picker2_Wait_Z;           // PICKER2_Z 이동 안전 위치
        public double Picker2_Wait_R;           // PICKER2_R Rail 방향 0도 위치
        public double Picker2_PickupS1_X;       // PICKER2_X   Stage 1 위치
        public double Picker2_PickupS1_Z;       // PICKER2_Z Stage 1 Table 접촉 위치
        public double Picker2_PickupS1_R;       // PICKER2_R Table 방향으로	90도 위치
        public double Picker2_PickupS2_X;       // PICKER2_X Stage 2 위치
        public double Picker2_PickupS2_Z;       // PICKER2_Z Stage 2 Table 접촉 위치
        public double Picker2_PickupS2_R;       // PICKER2_R Table 방향으로90도 위치
        public double Picker2_Clean_R;          // PICKER2_R Sponge, Bottom Clean 회전 위치
        public double Picker2_SpongeStrip_X;    // PICKER2_X  자재 Sponge 청소 시작 위치
        public double Picker2_SpongeStrip_Z;    // PICKER2_Z 자재 Sponge 청소 위치
        public double Picker2_SpongeStripEnd_X; // PICKER2_X 자재 Sponge 청소 종료 위치
        public double Picker2_SpongePicker_X;   // PICKER2_X   Picker Sponge 청소 시작 위치
        public double Picker2_SpongePicker_Z;   // PICKER2_Z Picker Sponge 청소 위치
        public double Picker2_SpongePickerEnd_X;// PICKER2_X Picker Sponge 청소 종료 위치
        public double Picker2_BtmClean_X;       // PICKER2_X 자재 바닥 청소 위치
        public double Picker2_BtmClean_Z;       // PICKER2_Z 자재 바닥 청소 위치
        public double Picker2_PlaceDry_X;       // PICKER2_X Dryer 내려놓는 위치
        public double Picker2_PlaceDry_Z;       // PICKER2_Z Dryer 내려놓는 위치
        public double Picker2_PlaceDry_R;       // PICKER2_R Dryer에 내려놓을 때 회전 위치
        public double Picker2_VisionDry1_X;     // PICKER2_X Dryer 제품 안착 IV 체크 위치1
        public double Picker2_VisionDry_Z;      // PICKER2_Z Dryer 제품 안착 IV 체크 Z축 위치
        public double Picker2_VisionDry_R;      // PICKER2_R Dryer 제품 안착 IV 체크 R축 위치
        public double Picker2_VisionDry2_X;     // PICKER2_X Dryer 제품 안착 IV 체크 위치2

        // Dryer
        public double Dry_Wait_X;               // DRYER_X  Pusher 대기위치
        public double Dry_Wait_Z;               // DRYER_Z; 이동안전 대기위치
        public double Dry_Wait_R;               // DRYER_R; 회전 대기위치 Rail
        public double Dry_Wait_SR;              // DRYER_SR; Swing 대기위치
        public double Dry_DryRun_Z;             // DRYER_Z; 건조 Down 위치
        public double Dry_Start_SR;             // DRYER_SR Swing 시작
        public double Dry_End_SR;               // DRYER_SR Swing 종료'
        public double Dry_PushFast_X;           // DRYER_X 고속 배출 이동 위치
        public double Dry_PushEnd_X;            // DRYER_X 저속 배출 이동 위치

        // Out Conveyor
        public double OutConv_Wait_Y1;          // OUT_CONV_Y1 Rail 폭
        public double OutConv_Wait_Y2;          // OUT_CONV_Y2 Dryer Rail 이동 위치
        public double OutConv_OutPass_Y2;       // OUT_CONV_Y2 Convyeor 배출 이동 위치
        public double OutConv_Ready_R;          // OUT_CONV_R1 자재 감지시까지 회전
        public double OutConv_OutEnd_R;         // OUT_CONV_R1 다음 설비로 넘겨주는 최대 위치
        public double OutConv_LoadTimeout;      // OUT_CONV_R1 Loading 동작의 시간 제한 (초)
        public double OutConv_UnloadTimeout;    // OUT_CONV_R1 Unloading 동작의 시간 제한 (초)

    }



    public static class PosSystem
    {
        private static readonly string _path1 = Paths.CONFIG + "position_sys.dat";
        private static readonly string _path2 = Paths.CONFIG + "HandlerPos_sys.dat";
        private static readonly double LSR_OFFSET = 10;

        public static List<TSPosStage> Grinds = new List<TSPosStage>();     // Stage sysstem 좌표
        public static TSPosHandler Handler = new TSPosHandler();            // 핸들러 System 좌표 

        public static void Initialize()
        {
            for (int i = 0; i < Globals.STAGE_COUNT; i++)
            {
                Grinds.Add(new TSPosStage());
            }
        }

        public static void Save()
        {
            // Stage Position 저장
            var json = new JsonFileSerializer<List<TSPosStage>>();
            json.Save(_path1, Grinds);

            // Handler Position 저장
            var json2 = new JsonFileSerializer<TSPosHandler>();
            json2.Save(_path2, Handler);

        }

        public static void Load()
        {
            if (!File.Exists(_path1) || !File.Exists(_path2))
            {
                Save();
                return;
            }

            // Stage 좌표
            var json = new JsonFileSerializer<List<TSPosStage>>();
            var loaded = json.Load(_path1);
            if (loaded != null && loaded.Count > 0)
            {
                Grinds.CopyFromDeep(loaded);
            }
            else
            {
                Initialize();
            }

            // Handler 좌표
            var serializer = new JsonFileSerializer<TSPosHandler>();
            var loaded2 = serializer.Load(_path2);
            if (loaded2 != null)
            {
                Handler.CopyFieldsAndPropertiesFrom(loaded2); // 자동 복사
            }

        }

        /// <summary>
        /// 프로브로 테이블 측정하는 테이블축 포지션 반환 [mm]
        /// </summary>
        /// <returns></returns>
        public static double GetTblPos_TblInsp(int grind, EMeasureTbl index = EMeasureTbl.CENTER_TOP)
        {
            if (index == EMeasureTbl.END) { return 0; }

            double dist = 0;
            if (index == EMeasureTbl.LEFT1_TOP || index == EMeasureTbl.LEFT2_TOP || index == EMeasureTbl.CENTER_TOP ||
                index == EMeasureTbl.RIGHT1_TOP || index == EMeasureTbl.RIGHT2_TOP)
            { dist = SwMath.Sub(PosBase.Grinds[grind].Dim_Ts2TblCenter, PosBase.Grinds[grind].Dim_TblCenter2Insp); }
            else
            { dist = SwMath.Add(PosBase.Grinds[grind].Dim_Ts2TblCenter, PosBase.Grinds[grind].Dim_TblCenter2Insp); }

            return SwMath.Add(PosBase.Grinds[grind].Tbl_Ts2Prb, dist);
        }

        /// <summary>
        /// 프로브로 테이블 측정하는 테이블축 포지션 반환 [mm]
        /// </summary>
        /// <returns></returns>
        public static double GetPrbPos_TblInsp(int grind, EMeasureTbl index = EMeasureTbl.CENTER_TOP)
        {
            if (index == EMeasureTbl.END) { return 0; }

            double pos = 0;
            if (index == EMeasureTbl.CENTER_TOP || index == EMeasureTbl.CENTER_BTM)
            { pos = PosBase.Grinds[grind].Prb_Ts2Prb; }
            else if (index == EMeasureTbl.LEFT1_TOP || index == EMeasureTbl.LEFT1_BTM)
            { pos = SwMath.Sub(PosBase.Grinds[grind].Prb_Ts2Prb, 120); }
            else if (index == EMeasureTbl.RIGHT1_TOP || index == EMeasureTbl.RIGHT1_BTM)
            { pos = SwMath.Add(PosBase.Grinds[grind].Prb_Ts2Prb, 120); }
            else if (index == EMeasureTbl.LEFT2_TOP || index == EMeasureTbl.LEFT2_BTM)
            { pos = SwMath.Sub(PosBase.Grinds[grind].Prb_Ts2Prb, 60); }
            else if (index == EMeasureTbl.RIGHT2_TOP || index == EMeasureTbl.RIGHT2_BTM)
            { pos = SwMath.Add(PosBase.Grinds[grind].Prb_Ts2Prb, 60); }

            return pos;
        }

        /// <summary>
        /// 프로브로 드레셔 측정하는 테이블축 포지션 반환 [mm]
        /// </summary>
        /// <param name="grind"></param>
        /// <returns></returns>
        public static double GetTblPos_DrsInsp(int grind)
        {
            return SwMath.Sub(PosBase.Grinds[grind].Tbl_Ts2Prb, PosBase.Grinds[grind].Dim_Ts2DrsCenter);
        }

        /// <summary>
        /// 휠 측정을 위한 테이블 측정 위치
        /// </summary>
        /// <param name="grind"></param>
        /// <returns></returns>
        public static double GetTblPos_WhlInsp(int grind, bool isPad = false)
        {
            var whl = isPad ? Data.Grind[grind].Pad : Data.Table[grind].Wheel;
            double halfOut = SwMath.Div(whl.Outer, 2);  // 휠의 반지름
            double halfTip = SwMath.Div(whl.TipWidth, 2);   // 팁 의 중앙
            double dist = SwMath.Sub(halfOut, halfTip); // 휠의 중앙에서 측정위치까지의 거리
            // 휠이 툴세터의 오는 위치에서 휠중앙에서 측정위치까지의 거리를 빼줌 (테이블 좌측으로 이동해야함)
            return SwMath.Sub(PosBase.Grinds[grind].Tbl_Ts2Spl, dist);
        }

        /// <summary>
        /// 레이저 측정 시작 위치
        /// 레이저가 테이블 센터에 오는 위치 - 테이블센터에서 테이블 베이스까지 거리
        /// </summary>
        /// <param name="grind"></param>
        /// <returns></returns>
        public static double GetTblPos_LsrStart(int grind)
        {
            return SwMath.Sub(PosBase.GetPos_Tbl2Lsr(grind), PosBase.Grinds[grind].Dim_TblCenter2Insp);
        }

        /// <summary>
        /// 레이저 측정 종료 위치
        /// 레이저가 테이블 센터에 오는 위치 + 테이블센터에서 테이블 베이스까지 거리
        /// </summary>
        /// <param name="grind"></param>
        /// <returns></returns>
        public static double GetTblPos_LsrEnd(int grind)
        {
            return SwMath.Add(PosBase.GetPos_Tbl2Lsr(grind), PosBase.Grinds[grind].Dim_TblCenter2Insp);
        }
    }
}
