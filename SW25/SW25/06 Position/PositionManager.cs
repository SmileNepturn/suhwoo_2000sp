using SW25.PosUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public static class PositionManager
    {
        public static Dictionary<ESequence, List<VwPosItem>> List { get; private set; }

        public static void Initialize()
        {
            List = new Dictionary<ESequence, List<VwPosItem>>();

            // Handler 부분 위치 등록
            _InitInConv(ESequence.INCONV);
            _InitOutConv(ESequence.OUTCONV);
            _InitInRail(ESequence.INRAIL);
            _InitPicker1(ESequence.PICKER1);
            _InitPicker2(ESequence.PICKER2);
            _InitDryer(ESequence.DRYER);

            // Grinding Stage 부분 등록
            _InitGrind(ESequence.STAGE1);
            _InitGrind(ESequence.STAGE2);
        }


        // In Conveyor 위치 정보  등록
        private static void _InitInConv(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();

            // In Conveyor Y1 : Rail 폭
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Rail Width",
                EAx.IN_CONV_Y1,
                () => PosSystem.Handler.InConv_Wait_Y1,
                (val) => PosSystem.Handler.InConv_Wait_Y1 = val
            ));

            // In conveyor Y2 : Rail 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Input ready position",
                EAx.IN_CONV_Y2,
                () => PosSystem.Handler.InConv_Wait_Y2,
                (val) => PosSystem.Handler.InConv_Wait_Y2 = val
            ));

            // IN_CONV_Y2 InRail과 일치시키는 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "In-Rail pass position",
                EAx.IN_CONV_Y2,
                () => PosSystem.Handler.InConv_InRail_Y2,
                (val) => PosSystem.Handler.InConv_InRail_Y2 = val
            ));

            // Conveyor R1, R2  // IN_CONV_R1  자재 감지시까지 회전
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Input material detection position",
                EAx.IN_CONV_R1,
                () => PosSystem.Handler.InConv_Loading_R,
                (val) => PosSystem.Handler.InConv_Loading_R = val
            ));

            // InRail로 넘겨주는 위치(Gripper)
            List[seq].Add(new VwPosItem(
                         EPosType.SYSTEM,
                         "Transfer to In-Rail",
                         EAx.IN_CONV_R1,
                         () => PosSystem.Handler.InConv_OutReady_R,
                         (val) => PosSystem.Handler.InConv_OutReady_R = val
                     ));

            // InRail로 넘겨주는 최대 위치
            List[seq].Add(new VwPosItem(
                         EPosType.SYSTEM,
                         "Maximum distance to transport by In-Rail",
                         EAx.IN_CONV_R1,
                         () => PosSystem.Handler.InConv_OutEnd_R,
                         (val) => PosSystem.Handler.InConv_OutEnd_R = val
                     ));

            // Barcode 읽기 위치
            List[seq].Add(new VwPosItem(
                         EPosType.SYSTEM,
                         "Barcode reading position",
                         EAx.IN_CONV_R1,
                         () => PosSystem.Handler.InConv_Barcode_R,
                         (val) => PosSystem.Handler.InConv_Barcode_R = val
                     ));

            // Conveyor 동작 시간 지정
            List[seq].Add(new VwPosItem(
                         EPosType.VALUE,
                         "Maximum time to material loading (sec)",
                         EAx.IN_CONV_R1,
                         () => PosSystem.Handler.InConv_LoadTimeout,       // IN_CONV_R1 Loading 동작의 시간 제한 (초),
                        (val) => PosSystem.Handler.InConv_LoadTimeout = val
                     ));

            // Conveyor 동작 시간 지정
            List[seq].Add(new VwPosItem(
                         EPosType.VALUE,
                         "Maximum time to material unloading (sec)",
                         EAx.IN_CONV_R1,
                         () => PosSystem.Handler.InConv_UnloadTimeout,       // IN_CONV_R1 Unloading 동작의 시간 제한 (초),
                        (val) => PosSystem.Handler.InConv_UnloadTimeout = val
                     ));


            // Barcode 대기 위치
            List[seq].Add(new VwPosItem(
                         EPosType.SYSTEM,
                         "Wait position",
                         EAx.IN_CONV_BY,
                         () => PosSystem.Handler.InConv_Wait_BY,
                         (val) => PosSystem.Handler.InConv_Wait_BY = val
                     ));

            // Barcode 읽기 위치
            List[seq].Add(new VwPosItem(
                         EPosType.SYSTEM,
                         "Barcode reading position",
                         EAx.IN_CONV_BY,
                         () => PosSystem.Handler.InConv_Barcode_BY,
                         (val) => PosSystem.Handler.InConv_Barcode_BY = val
                     ));
        }


        // Out Conveyor 위치 정보  등록
        private static void _InitOutConv(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();

            // Out Conveyor Y1 : Rail 폭
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Rail Width",
                EAx.OUT_CONV_Y1,
                () => PosSystem.Handler.OutConv_Wait_Y1,
                (val) => PosSystem.Handler.OutConv_Wait_Y1 = val
            ));

            // In conveyor Y2 : Rail 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Dryer rail ready position",
                EAx.OUT_CONV_Y2,
                () => PosSystem.Handler.OutConv_Wait_Y2,
                (val) => PosSystem.Handler.OutConv_Wait_Y2 = val
            ));

            // IN_CONV_Y2 배출용 conveyor와 일치시키는 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Output pass position",
                EAx.OUT_CONV_Y2,
                () => PosSystem.Handler.OutConv_OutPass_Y2,
                (val) => PosSystem.Handler.OutConv_OutPass_Y2 = val
            ));

            // Conveyor R1, R2  자재 감지시까지 회전
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Input material detection position",
                EAx.OUT_CONV_R1,
                () => PosSystem.Handler.OutConv_Ready_R,
                (val) => PosSystem.Handler.OutConv_Ready_R = val
            ));

            // 다음설비로 넘겨주는 최대 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Maximum distance to transport by Next EQ",
                EAx.OUT_CONV_R1,
                () => PosSystem.Handler.OutConv_OutEnd_R,
                (val) => PosSystem.Handler.OutConv_OutEnd_R = val
            ));


            // Conveyor 동작 시간 지정
            List[seq].Add(new VwPosItem(
                         EPosType.VALUE,
                         "Maximum time to material loading (sec)",
                         EAx.OUT_CONV_R1,
                         () => PosSystem.Handler.OutConv_LoadTimeout,       // OUT_CONV_R1 Loading 동작의 시간 제한 (초),
                        (val) => PosSystem.Handler.OutConv_LoadTimeout = val
                     ));

            // Conveyor 동작 시간 지정
            List[seq].Add(new VwPosItem(
                         EPosType.VALUE,
                         "Maximum time to material unloading (sec)",
                         EAx.OUT_CONV_R1,
                         () => PosSystem.Handler.OutConv_UnloadTimeout,       // OUT_CONV_R1 Unloading 동작의 시간 제한 (초),
                        (val) => PosSystem.Handler.OutConv_UnloadTimeout = val
                     ));

        }


        // InRail 위치 정보  등록
        private static void _InitInRail(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();

            // EAx.IN_RAIL_Y
            // 자재 폭 지정 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Rail Width",
                EAx.IN_RAIL_Y,
                () => PosSystem.Handler.InRail_Wait_Y,
                (val) => PosSystem.Handler.InRail_Wait_Y = val
            ));

            // Gripper 초기 대기 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.IN_RAIL_X,
                () => PosSystem.Handler.InRail_Wait_X,
                (val) => PosSystem.Handler.InRail_Wait_X = val
            ));

            // In Conveyor에서 제품을 받을때 Gripper가 대기하는 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Input ready Gripper Position",
                EAx.IN_RAIL_X,
                () => PosSystem.Handler.InRail_Ready_X,
                (val) => PosSystem.Handler.InRail_Ready_X = val
            ));

            // Barcode를 Gripper를 집은 뒤 읽는 모드에서 바코드 읽는 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Barcode read Position",
                EAx.IN_RAIL_X,
                () => PosSystem.Handler.InRail_Barcode_X,
                (val) => PosSystem.Handler.InRail_Barcode_X = val
            ));

            // 제품을 안착하는 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Align Position",
                EAx.IN_RAIL_X,
                () => PosSystem.Handler.InRail_Align_X,
                (val) => PosSystem.Handler.InRail_Align_X = val
            ));


            // Lifter down 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait (down) Position",
                EAx.IN_RAIL_Z,
                () => PosSystem.Handler.InRail_Wait_Z,
                (val) => PosSystem.Handler.InRail_Wait_Z = val
            ));

            // Lifter up 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Up Position",
                EAx.IN_RAIL_Z,
                () => PosSystem.Handler.InRail_LiftUp_Z,
                (val) => PosSystem.Handler.InRail_LiftUp_Z = val
            ));
        }


        // Picker 1 위치 정보  등록
        private static void _InitPicker1(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();

            // PICKER1_X
            //
            // 대기 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.PICKER1_X,
                () => PosSystem.Handler.Picker1_Wait_X,
                (val) => PosSystem.Handler.Picker1_Wait_X = val
            ));

            // InRail Pickup 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup in In-Rail",
                EAx.PICKER1_X,
                () => PosSystem.Handler.Picker1_PickupRail_X,
                (val) => PosSystem.Handler.Picker1_PickupRail_X = val
            ));

            // Stage 1 Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place to stage 1",
                EAx.PICKER1_X,
                () => PosSystem.Handler.Picker1_PlaceS1_X,
                (val) => PosSystem.Handler.Picker1_PlaceS1_X = val
            ));

            // Stage 2 Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place to stage 2",
                EAx.PICKER1_X,
                () => PosSystem.Handler.Picker1_PlaceS2_X,
                (val) => PosSystem.Handler.Picker1_PlaceS2_X = val
            ));


            // PICKER1_Z
            //
            // 대기 (안전) 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.PICKER1_Z,
                () => PosSystem.Handler.Picker1_Wait_Z,
                (val) => PosSystem.Handler.Picker1_Wait_Z = val
            ));

            // InRail Pickup 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup in In-Rail",
                EAx.PICKER1_Z,
                () => PosSystem.Handler.Picker1_PickupRail_Z,
                (val) => PosSystem.Handler.Picker1_PickupRail_Z = val
            ));

            // Stage 1 Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place to stage 1",
                EAx.PICKER1_Z,
                () => PosSystem.Handler.Picker1_PlaceS1_Z,
                (val) => PosSystem.Handler.Picker1_PlaceS1_Z = val
            ));

            // Stage 2 Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place to stage 2",
                EAx.PICKER1_Z,
                () => PosSystem.Handler.Picker1_PlaceS2_Z,
                (val) => PosSystem.Handler.Picker1_PlaceS2_Z = val
            ));


            // PICKER1_R
            //
            // 대기 (기본) 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.PICKER1_R,
                () => PosSystem.Handler.Picker1_Wait_R,
                (val) => PosSystem.Handler.Picker1_Wait_R = val
            ));

            // InRail Pickup 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup in In-Rail",
                EAx.PICKER1_R,
                () => PosSystem.Handler.Picker1_PickupRail_R,
                (val) => PosSystem.Handler.Picker1_PickupRail_R = val
            ));

            // Stage 1 Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place to stage 1",
                EAx.PICKER1_R,
                () => PosSystem.Handler.Picker1_PlaceS1_R,
                (val) => PosSystem.Handler.Picker1_PlaceS1_R = val
            ));

            // Stage 2 Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place to stage 2",
                EAx.PICKER1_R,
                () => PosSystem.Handler.Picker1_PlaceS2_R,
                (val) => PosSystem.Handler.Picker1_PlaceS2_R = val
            ));

        }

        // Picker 2 위치 정보  등록
        private static void _InitPicker2(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();

            // PICKER1_X
            //
            // 대기 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_Wait_X,
                (val) => PosSystem.Handler.Picker2_Wait_X = val
            ));

            // Stage 1 Pickup 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup in Stage 1",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_PickupS1_X,
                (val) => PosSystem.Handler.Picker2_PickupS1_X = val
            ));

            // Stage 2 Pickup/Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup/Place in Stage 2",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_PickupS2_X,
                (val) => PosSystem.Handler.Picker2_PickupS2_X = val
            ));

            // PICKER2_X   자재 Sponge 청소 시작 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Strip Sponge Cleaning Start",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_SpongeStrip_X,
                (val) => PosSystem.Handler.Picker2_SpongeStrip_X = val
            ));

            // PICKER2_X 자재 Sponge 청소 종료 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Strip Sponge Cleaning End",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_SpongeStripEnd_X,
                (val) => PosSystem.Handler.Picker2_SpongeStripEnd_X = val
            ));


            // PICKER2_X   Picker Sponge 청소 시작 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Picker Sponge Cleaning Start",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_SpongePicker_X,
                (val) => PosSystem.Handler.Picker2_SpongePicker_X = val
            ));

            // PICKER2_X Picker Sponge 청소 종료 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Picker Sponge Cleaning End",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_SpongePickerEnd_X,
                (val) => PosSystem.Handler.Picker2_SpongePickerEnd_X = val
            ));


            // PICKER2_X 자재 바닥 청소 위치
            List[seq].Add(new VwPosItem(
                 EPosType.SYSTEM,
                 "Bottom Cleaning Position",
                 EAx.PICKER2_X,
                 () => PosSystem.Handler.Picker2_BtmClean_X,
                 (val) => PosSystem.Handler.Picker2_BtmClean_X = val
             ));

            // PICKER2_X Dryer 내려놓는 위치
            List[seq].Add(new VwPosItem(
                 EPosType.SYSTEM,
                 "Place to Dryer",
                 EAx.PICKER2_X,
                 () => PosSystem.Handler.Picker2_PlaceDry_X,
                 (val) => PosSystem.Handler.Picker2_PlaceDry_X = val
             ));

            // Dryer 제품 안착 IV 체크 위치1
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place check Position 1",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_VisionDry1_X,
                (val) => PosSystem.Handler.Picker2_VisionDry1_X = val
            ));

            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place check Position 2",
                EAx.PICKER2_X,
                () => PosSystem.Handler.Picker2_VisionDry2_X,
                (val) => PosSystem.Handler.Picker2_VisionDry2_X = val
            ));


            // PICKER2_Z -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --
            //
            // 대기 (안전) 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.PICKER2_Z,
                () => PosSystem.Handler.Picker2_Wait_Z,
                (val) => PosSystem.Handler.Picker2_Wait_Z = val
            ));

            // Stage 1 Pickup 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup in Stage 1",
                EAx.PICKER2_Z,
                () => PosSystem.Handler.Picker2_PickupS1_Z,
                (val) => PosSystem.Handler.Picker2_PickupS1_Z = val
            ));

            // Stage 2 Pickup/Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup/Place in Stage 2",
                EAx.PICKER2_Z,
                () => PosSystem.Handler.Picker2_PickupS2_Z,
                (val) => PosSystem.Handler.Picker2_PickupS2_Z = val
            ));

            // 자재 Sponge 청소 위치 (높이)
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Strip Sponge Cleaning Start",
                EAx.PICKER2_Z,
                () => PosSystem.Handler.Picker2_SpongeStrip_Z,
                (val) => PosSystem.Handler.Picker2_SpongeStrip_Z = val
            ));

            // Picker Sponge 청소 위치 (높이)
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Picker Sponge Cleaning Start",
                EAx.PICKER2_Z,
                () => PosSystem.Handler.Picker2_SpongePicker_Z,
                (val) => PosSystem.Handler.Picker2_SpongePicker_Z = val
            ));

            // 자재 바닥 청소 위치
            List[seq].Add(new VwPosItem(
                 EPosType.SYSTEM,
                 "Bottom Cleaning Position",
                 EAx.PICKER2_Z,
                 () => PosSystem.Handler.Picker2_BtmClean_Z,
                 (val) => PosSystem.Handler.Picker2_BtmClean_Z = val
             ));

            // Dryer 내려놓는 위치
            List[seq].Add(new VwPosItem(
                 EPosType.SYSTEM,
                 "Place to Dryer",
                 EAx.PICKER2_Z,
                 () => PosSystem.Handler.Picker2_PlaceDry_Z,
                 (val) => PosSystem.Handler.Picker2_PlaceDry_Z = val
             ));

            // Dryer 제품 안착 IV 체크 위치 (높이)
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Vision check Position",
                EAx.PICKER2_Z,
                () => PosSystem.Handler.Picker2_VisionDry_Z,
                (val) => PosSystem.Handler.Picker2_VisionDry_Z = val
            ));


            // PICKER1_R
            //
            // 대기 (기본) 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.PICKER2_R,
                () => PosSystem.Handler.Picker2_Wait_R,
                (val) => PosSystem.Handler.Picker2_Wait_R = val
            ));

            // Stage 1 Pickup 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
               "Pickup in Stage 1",
                EAx.PICKER2_R,
                () => PosSystem.Handler.Picker2_PickupS1_R,
                (val) => PosSystem.Handler.Picker2_PickupS1_R = val
            ));

            // Stage 2 Place 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pickup in Stage 2",
                EAx.PICKER2_R,
                () => PosSystem.Handler.Picker2_PickupS2_R,
                (val) => PosSystem.Handler.Picker2_PickupS2_R = val
            ));


            // Sponge, Bottom Clean 회전 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Clean Position",
                EAx.PICKER2_R,
                () => PosSystem.Handler.Picker2_Clean_R,
                (val) => PosSystem.Handler.Picker2_Clean_R = val
            ));

            // Dryer 제품 안착 IV 체크 위치 
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Vision check Position",
                EAx.PICKER2_R,
                () => PosSystem.Handler.Picker2_VisionDry_R,
                (val) => PosSystem.Handler.Picker2_VisionDry_R = val
            ));

            //  Dryer에 내려놓을 때 회전 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Place to Dryer",
                EAx.PICKER2_R,
                () => PosSystem.Handler.Picker2_PlaceDry_R,
                (val) => PosSystem.Handler.Picker2_PlaceDry_R = val
            ));

        }


        // Dryer 위치 정보  등록
        private static void _InitDryer(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();

            // DRYER_X
            //
            // 대기 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.DRYER_X,
                () => PosSystem.Handler.Dry_Wait_X,
                (val) => PosSystem.Handler.Dry_Wait_X = val
            ));

            // 고속 배출 이동 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Fast move out",
                EAx.DRYER_X,
                () => PosSystem.Handler.Dry_PushFast_X,
                (val) => PosSystem.Handler.Dry_PushFast_X = val
            ));

            // 저속 배출 완료 이동 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Slow move out end",
                EAx.DRYER_X,
                () => PosSystem.Handler.Dry_PushEnd_X,
                (val) => PosSystem.Handler.Dry_PushEnd_X = val
            ));


            // DRYER_Z
            //
            // 대기 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.DRYER_Z,
                () => PosSystem.Handler.Dry_Wait_Z,
                (val) => PosSystem.Handler.Dry_Wait_Z= val
            ));

            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Dry down Position",
                EAx.DRYER_Z,
                () => PosSystem.Handler.Dry_DryRun_Z,
                (val) => PosSystem.Handler.Dry_DryRun_Z = val
            ));

            // DRYER_R
            //
            // 대기 위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.DRYER_R,
                () => PosSystem.Handler.Dry_Wait_R,
                (val) => PosSystem.Handler.Dry_Wait_R = val
            ));


            // DRYER_SR
            //
            // Swing 대기위치
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait Position",
                EAx.DRYER_SR,
                () => PosSystem.Handler.Dry_Wait_SR,
                (val) => PosSystem.Handler.Dry_Wait_SR = val
            ));

            //  Swing 시작
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Swing Start Position",
                EAx.DRYER_SR,
                () => PosSystem.Handler.Dry_Start_SR,
                (val) => PosSystem.Handler.Dry_Start_SR = val
            ));


            //  Swing 종료
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Swing End Position",
                EAx.DRYER_SR,
                () => PosSystem.Handler.Dry_End_SR,
                (val) => PosSystem.Handler.Dry_End_SR = val
            ));

        }


        // Stage Grinding 
        private static void _InitGrind(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();
            int num = 0;

            EAx axisY = EAx.STAGE1_Y;
            EAx axisZ = EAx.STAGE1_Z;
            EAx axisPX = EAx.STAGE1_PX;
            EAx axisPZ = EAx.STAGE1_PZ;
            EAx axisDZ = EAx.STAGE1_DZ;
            EAx axisVX = EAx.STAGE1_VX;


            // Stage 2에 맞는 Index와 축 번호 대입
            if (seq == ESequence.STAGE2)
            {
                num = 1;

                axisY = EAx.STAGE2_Y;
                axisZ = EAx.STAGE2_Z;
                axisPX = EAx.STAGE2_PX;
                axisPZ = EAx.STAGE2_PZ;
                axisDZ = EAx.STAGE2_DZ;
            }

            // Table Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                axisY,
                () => PosBase.Grinds[num].Tbl_Wait,
                (val) => PosBase.Grinds[num].Tbl_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Table Clean Start",
                axisY,
                () => PosSystem.Grinds[num].Tbl_CleanS,
                (val) => PosSystem.Grinds[num].Tbl_CleanS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Table Clean End",
                axisY,
                () => PosSystem.Grinds[num].Tbl_CleanE,
                (val) => PosSystem.Grinds[num].Tbl_CleanE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Grinding Start",
                axisY,
                () => PosSystem.Grinds[num].Tbl_GrdS,
                (val) => PosSystem.Grinds[num].Tbl_GrdS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Grinding End",
                axisY,
                () => PosSystem.Grinds[num].Tbl_GrdE,
                (val) => PosSystem.Grinds[num].Tbl_GrdE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wheel Dressing Start",
                axisY,
                () => PosSystem.Grinds[num].Tbl_DrsWhlS,
                (val) => PosSystem.Grinds[num].Tbl_DrsWhlS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wheel Dressing End",
                axisY,
                () => PosSystem.Grinds[num].Tbl_DrsWhlE,
                (val) => PosSystem.Grinds[num].Tbl_DrsWhlE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pad Dressing Start",
                axisY,
                () => PosSystem.Grinds[num].Tbl_DrsPadS,
                (val) => PosSystem.Grinds[num].Tbl_DrsPadS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pad Dressing End",
                axisY,
                () => PosSystem.Grinds[num].Tbl_DrsPadE,
                (val) => PosSystem.Grinds[num].Tbl_DrsPadE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Probe Meets Tool Setter",
                axisY,
                () => PosBase.Grinds[num].Tbl_Ts2Prb,
                (val) => PosBase.Grinds[num].Tbl_Ts2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Spindle Meets Tool Setter",
                axisY,
                () => PosBase.Grinds[num].Tbl_Ts2Spl,
                (val) => PosBase.Grinds[num].Tbl_Ts2Spl = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Meets Tool Setter",
                axisY,
                () => PosBase.Grinds[num].Tbl_Ts2Lsr,
                (val) => PosBase.Grinds[num].Tbl_Ts2Lsr = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Table Grinding Start Position",
                axisY,
                () => PosBase.Grinds[num].Tbl_TblGrdStart,
                (val) => PosBase.Grinds[num].Tbl_TblGrdStart = val
            ));
            List[seq].Add(new VwPosItem(
               EPosType.BASE,
               "Table Grinding End Position",
               axisY,
               () => PosBase.Grinds[num].Tbl_TblGrdEnd,
               (val) => PosBase.Grinds[num].Tbl_TblGrdEnd = val
           ));

            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Dresser Change",
                axisY,
                () => PosBase.Grinds[num].Tbl_DrsChange,
                (val) => PosBase.Grinds[num].Tbl_DrsChange = val
            ));


            // Stage 1인 경우 Vision 부분 추가
            if (num == Globals.STAGE_1)
            {
                List[seq].Add(new VwPosItem(
                    EPosType.SYSTEM,
                    "Table Vision Start Position",
                    axisY,
                    () => PosSystem.Grinds[num].Tbl_VisionStart,
                    (val) => PosSystem.Grinds[num].Tbl_VisionStart = val
                ));
            }



            // Probe Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                axisPX,
                () => PosBase.Grinds[num].Prb_Wait,
                (val) => PosBase.Grinds[num].Prb_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Porbe Meets Tool Setter",
                axisPX,
                () => PosBase.Grinds[num].Prb_Ts2Prb,
                (val) => PosBase.Grinds[num].Prb_Ts2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 1 Meets Probe",
                axisPX,
                () => PosBase.Grinds[num].Prb_Head[0],
                (val) => PosBase.Grinds[num].Prb_Head[0] = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 2 Meets Probe",
                axisPX,
                () => PosBase.Grinds[num].Prb_Head[1],
                (val) => PosBase.Grinds[num].Prb_Head[1] = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 3 Meets Probe",
                axisPX,
                () => PosBase.Grinds[num].Prb_Head[2],
                (val) => PosBase.Grinds[num].Prb_Head[2] = val
            ));

            // Spindle Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                axisZ,
                () => PosBase.Grinds[num].SplZ_Wait,
                (val) => PosBase.Grinds[num].SplZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Able",
                axisZ,
                () => PosSystem.Grinds[num].SplZ_Able,
                (val) => PosSystem.Grinds[num].SplZ_Able = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wheel Base Contact Tool Setter",
                axisZ,
                () => PosBase.Grinds[num].Spl_WhlBaseValue,
                (val) => PosBase.Grinds[num].Spl_WhlBaseValue = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wheel Change",
                axisZ,
                () => PosBase.Grinds[num].SplZ_WhlChange,
                (val) => PosBase.Grinds[num].SplZ_WhlChange = val
            ));
            // Probe-Z Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wait (Up)",
                axisPZ,
                () => PosBase.Grinds[num].PrbZ_Wait,
                (val) => PosBase.Grinds[num].PrbZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Down (Measure)",
                axisPZ,
                () => PosBase.Grinds[num].PrbZ_Down,
                (val) => PosBase.Grinds[num].PrbZ_Down = val
            ));

            // Dresser-Z Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wait (Down/Measure)",
                axisDZ,
                () => PosBase.Grinds[num].DrsZ_Wait,
                (val) => PosBase.Grinds[num].DrsZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Up (Dressing)",
                axisDZ,
                () => PosBase.Grinds[num].DrsZ_Up,
                (val) => PosBase.Grinds[num].DrsZ_Up = val
            ));


            // Stage 1인 경우 Vision 부분 추가
            if (num == Globals.STAGE_1)
            {
                List[seq].Add(new VwPosItem(
                    EPosType.SYSTEM,
                    "Vision Unit X Vision Start Position",
                    axisVX,
                    () => PosSystem.Grinds[num].VisionX_VisionStart,
                    (val) => PosSystem.Grinds[num].VisionX_VisionStart = val
                ));
            }


            // Value ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.VALUE,
                "Pin Measure Probe Value",
                EAx.NONE,
                () => PosBase.Grinds[num].Val_Pin2Prb,
                (val) => PosBase.Grinds[num].Val_Pin2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.VALUE,
                "Table Measure Probe Value",
                EAx.NONE,
                () => PosBase.Grinds[num].Val_Tbl2Prb,
                (val) => PosBase.Grinds[num].Val_Tbl2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.VALUE,
                "Dresser Base Measure Probe Value",
                EAx.NONE,
                () => PosBase.Grinds[num].Val_DrsBase2Prb,
                (val) => PosBase.Grinds[num].Val_DrsBase2Prb = val
            ));


            // Stage 1인 경우 Vision 부분 추가
            if (num == Globals.STAGE_1)
            {
                // Vision Y축 촬상 횟수[Count]
                List[seq].Add(new VwPosItem(
                    EPosType.VALUE,
                    "Number of Y-axis vision camera shots",
                    EAx.NONE,
                    () => PosSystem.Grinds[num].Val_VisionCountY,
                    (val) => PosSystem.Grinds[num].Val_VisionCountY = val
                ));

                // Vision Y축 촬상 위치별 이동 간격 [mm]
                List[seq].Add(new VwPosItem(
                    EPosType.VALUE,
                    "Pich of Y-axis vision camera shots",
                    EAx.NONE,
                    () => PosSystem.Grinds[num].Val_VisionPitchY,
                    (val) => PosSystem.Grinds[num].Val_VisionPitchY = val
                ));


                // Vision X축 촬상 횟수[Count]
                List[seq].Add(new VwPosItem(
                    EPosType.VALUE,
                    "Number of X-axis vision camera shots",
                    EAx.NONE,
                    () => PosSystem.Grinds[num].Val_VisionCountX,
                    (val) => PosSystem.Grinds[num].Val_VisionCountX = val
                ));

                // Vision X축 촬상 위치별 이동 간격 [mm]
                List[seq].Add(new VwPosItem(
                    EPosType.VALUE,
                    "Pich of Y-axis vision camera shots",
                    EAx.NONE,
                    () => PosSystem.Grinds[num].Val_VisionPitchX,
                    (val) => PosSystem.Grinds[num].Val_VisionPitchX = val
                ));
            }
        }
    }
}
