using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public static class IoUnitManager
    {
        private static Dictionary<EIoUnitID, IoUnit> _map = new Dictionary<EIoUnitID, IoUnit>();
        public static List<EIoUnitID> Keys => _map.Keys.ToList();

        // Pump의 상태
        public static string[] _sPumpState = new string[2];         // State


        public static void Initialize()
        {

            // 탑크리너 다운
            _map[EIoUnitID.TCLEANER_DOWN] = new IoUnit(EIoUnitID.TCLEANER_DOWN);
            _map[EIoUnitID.TCLEANER_DOWN].Name = "Top Cleaner Down";
            _map[EIoUnitID.TCLEANER_DOWN].InOn[EIo.X_STAGE1_TOP_CLEANER_DOWN] = true;
            _map[EIoUnitID.TCLEANER_DOWN].InOn[EIo.X_STAGE1_TOP_CLEANER_UP] = false;
            _map[EIoUnitID.TCLEANER_DOWN].InOff[EIo.X_STAGE1_TOP_CLEANER_DOWN] = false;
            _map[EIoUnitID.TCLEANER_DOWN].InOff[EIo.X_STAGE1_TOP_CLEANER_UP] = true;
            _map[EIoUnitID.TCLEANER_DOWN].OutOn[EIo.Y_STAGE1_TOP_CLEAN_DOWN] = true;
            _map[EIoUnitID.TCLEANER_DOWN].OutOn[EIo.Y_STAGE1_TOP_CLEAN_UP] = false;
            _map[EIoUnitID.TCLEANER_DOWN].OutOff[EIo.Y_STAGE1_TOP_CLEAN_DOWN] = false;
            _map[EIoUnitID.TCLEANER_DOWN].OutOff[EIo.Y_STAGE1_TOP_CLEAN_UP] = true;
            _map[EIoUnitID.TCLEANER_DOWN].Set(false);

            // 탑크리너 스폰지 워터
            _map[EIoUnitID.TCLEANER_SPONGE] = new IoUnit(EIoUnitID.TCLEANER_SPONGE);
            _map[EIoUnitID.TCLEANER_SPONGE].Name = "Top Cleaner Sponge Water";
            _map[EIoUnitID.TCLEANER_SPONGE].InOn[EIo.X_STAGE1_TOP_CLEANER_FLOW] = true;
            _map[EIoUnitID.TCLEANER_SPONGE].InOff[EIo.X_STAGE1_TOP_CLEANER_FLOW] = false;
            _map[EIoUnitID.TCLEANER_SPONGE].OutOn[EIo.Y_STAGE1_TOP_CLEAN_SPONGE1] = true;
            _map[EIoUnitID.TCLEANER_SPONGE].OutOff[EIo.Y_STAGE1_TOP_CLEAN_SPONGE1] = false;
            _map[EIoUnitID.TCLEANER_SPONGE].Set(false);

            // 탑크리너 워터 나이프
            _map[EIoUnitID.TCLEANER_WKNIFE] = new IoUnit(EIoUnitID.TCLEANER_WKNIFE);
            _map[EIoUnitID.TCLEANER_WKNIFE].Name = "Top Cleaner Water Knife";
            _map[EIoUnitID.TCLEANER_WKNIFE].InOn[EIo.X_STAGE1_TOP_CLEANER_FLOW] = true;
            _map[EIoUnitID.TCLEANER_WKNIFE].InOff[EIo.X_STAGE1_TOP_CLEANER_FLOW] = false;
            _map[EIoUnitID.TCLEANER_WKNIFE].OutOn[EIo.Y_STAGE1_TOP_CLEAN_NOZZLE1] = true;
            _map[EIoUnitID.TCLEANER_WKNIFE].OutOff[EIo.Y_STAGE1_TOP_CLEAN_NOZZLE1] = false;
            _map[EIoUnitID.TCLEANER_WKNIFE].Set(false);

            // 탑크리너 에어 나이프
            _map[EIoUnitID.TCLEANER_AKNIFE] = new IoUnit(EIoUnitID.TCLEANER_AKNIFE);
            _map[EIoUnitID.TCLEANER_AKNIFE].Name = "Top Cleaner Air Knife";
            _map[EIoUnitID.TCLEANER_AKNIFE].OutOn[EIo.Y_STAGE1_TOP_CLEAN_AIR_ON] = true;
            _map[EIoUnitID.TCLEANER_AKNIFE].OutOn[EIo.Y_STAGE1_TOP_CLEAN_AIR_OFF] = false;
            _map[EIoUnitID.TCLEANER_AKNIFE].OutOff[EIo.Y_STAGE1_TOP_CLEAN_AIR_ON] = false;
            _map[EIoUnitID.TCLEANER_AKNIFE].OutOff[EIo.Y_STAGE1_TOP_CLEAN_AIR_OFF] = true;
            _map[EIoUnitID.TCLEANER_AKNIFE].Set(false);

            // 스핀들 냉각수
            _map[EIoUnitID.SPINDLE_COOLANT] = new IoUnit(EIoUnitID.SPINDLE_COOLANT);
            _map[EIoUnitID.SPINDLE_COOLANT].Name = "Spindle Coolant";
            _map[EIoUnitID.SPINDLE_COOLANT].InOn[EIo.X_STAGE1_SPINDLE_PCW_FLOW] = true;
            _map[EIoUnitID.SPINDLE_COOLANT].InOff[EIo.X_STAGE1_SPINDLE_PCW_FLOW] = false;
            _map[EIoUnitID.SPINDLE_COOLANT].OutOn[EIo.Y_STAGE1_SPINDLE_PCW_IN] = true;
            _map[EIoUnitID.SPINDLE_COOLANT].OutOn[EIo.Y_STAGE1_SPINDLE_PCW_OUT] = true;
            _map[EIoUnitID.SPINDLE_COOLANT].OutOff[EIo.Y_STAGE1_SPINDLE_PCW_IN] = false;
            _map[EIoUnitID.SPINDLE_COOLANT].OutOff[EIo.Y_STAGE1_SPINDLE_PCW_OUT] = false;
            _map[EIoUnitID.SPINDLE_COOLANT].Set(true);

            // 스핀들 워터
            _map[EIoUnitID.SPINDLE_WATER] = new IoUnit(EIoUnitID.SPINDLE_WATER);
            _map[EIoUnitID.SPINDLE_WATER].Name = "Spindle Water";
            _map[EIoUnitID.SPINDLE_WATER].InOn[EIo.X_STAGE1_SPINDLE_WATER_FLOW] = true;
            _map[EIoUnitID.SPINDLE_WATER].InOff[EIo.X_STAGE1_SPINDLE_WATER_FLOW] = false;
            _map[EIoUnitID.SPINDLE_WATER].OutOn[EIo.Y_STAGE1_SPINDLE_WATER] = true;
            _map[EIoUnitID.SPINDLE_WATER].OutOn[EIo.Y_STAGE1_SPINDLE_BLOWER_ON] = true;
            _map[EIoUnitID.SPINDLE_WATER].OutOn[EIo.Y_STAGE1_SPINDLE_BLOWER_OFF] = false;
            _map[EIoUnitID.SPINDLE_WATER].OutOff[EIo.Y_STAGE1_SPINDLE_WATER] = false;
            _map[EIoUnitID.SPINDLE_WATER].OutOff[EIo.Y_STAGE1_SPINDLE_BLOWER_ON] = false;
            _map[EIoUnitID.SPINDLE_WATER].OutOff[EIo.Y_STAGE1_SPINDLE_BLOWER_OFF] = true;
            _map[EIoUnitID.SPINDLE_WATER].Set(false);

            // 그라인딩 워터 (사이드워터)
            _map[EIoUnitID.GRINDING_WATER] = new IoUnit(EIoUnitID.GRINDING_WATER);
            _map[EIoUnitID.GRINDING_WATER].Name = "Grinding Water";
            _map[EIoUnitID.GRINDING_WATER].InOn[EIo.X_STAGE1_GRINDING_WATER_FLOW] = true;
            _map[EIoUnitID.GRINDING_WATER].InOff[EIo.X_STAGE1_GRINDING_WATER_FLOW] = false;
            _map[EIoUnitID.GRINDING_WATER].OutOn[EIo.Y_STAGE1_GRINDING_WATER] = true;
            _map[EIoUnitID.GRINDING_WATER].OutOn[EIo.Y_STAGE1_LWATER_AIR_MIX_ON] = true;
            _map[EIoUnitID.GRINDING_WATER].OutOn[EIo.Y_STAGE1_LWATER_AIR_MIX_OFF] = false;
            _map[EIoUnitID.GRINDING_WATER].OutOn[EIo.Y_STAGE1_RWATER_AIR_MIX_ON] = true;
            _map[EIoUnitID.GRINDING_WATER].OutOn[EIo.Y_STAGE1_RWATER_AIR_MIX_OFF] = false;
            _map[EIoUnitID.GRINDING_WATER].OutOff[EIo.Y_STAGE1_GRINDING_WATER] = false;
            _map[EIoUnitID.GRINDING_WATER].OutOff[EIo.Y_STAGE1_LWATER_AIR_MIX_ON] = false;
            _map[EIoUnitID.GRINDING_WATER].OutOff[EIo.Y_STAGE1_LWATER_AIR_MIX_OFF] = true;
            _map[EIoUnitID.GRINDING_WATER].OutOff[EIo.Y_STAGE1_RWATER_AIR_MIX_ON] = false;
            _map[EIoUnitID.GRINDING_WATER].OutOff[EIo.Y_STAGE1_RWATER_AIR_MIX_OFF] = true;
            _map[EIoUnitID.GRINDING_WATER].Set(false);

            // 휠 크리너 
            _map[EIoUnitID.WHEEL_CLEANER] = new IoUnit(EIoUnitID.WHEEL_CLEANER);
            _map[EIoUnitID.WHEEL_CLEANER].Name = "Wheel Cleaner";
            _map[EIoUnitID.WHEEL_CLEANER].InOn[EIo.X_STAGE1_WHEEL_CLEAN_WATER_FLOW] = true;
            _map[EIoUnitID.WHEEL_CLEANER].InOff[EIo.X_STAGE1_WHEEL_CLEAN_WATER_FLOW] = false;
            _map[EIoUnitID.WHEEL_CLEANER].OutOn[EIo.Y_STAGE1_WHEEL_CLEAN_WATER] = true;
            _map[EIoUnitID.WHEEL_CLEANER].OutOff[EIo.Y_STAGE1_WHEEL_CLEAN_WATER] = false;
            _map[EIoUnitID.WHEEL_CLEANER].Set(false);

            // 테이블 워터
            _map[EIoUnitID.TABLE_WATER] = new IoUnit(EIoUnitID.TABLE_WATER);
            _map[EIoUnitID.TABLE_WATER].Name = "Table Water";
            _map[EIoUnitID.TABLE_WATER].InOn[EIo.X_STAGE1_TABLE_CLEAN_FLOW] = true;
            _map[EIoUnitID.TABLE_WATER].InOff[EIo.X_STAGE1_TABLE_CLEAN_FLOW] = false;
            _map[EIoUnitID.TABLE_WATER].OutOn[EIo.Y_STAGE1_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE_WATER].OutOn[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = true;
            _map[EIoUnitID.TABLE_WATER].OutOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE_WATER].OutOn[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = true;
            _map[EIoUnitID.TABLE_WATER].OutOff[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE_WATER].Set(false);

            // 테이블 이젝트
            _map[EIoUnitID.TABLE_EJECT] = new IoUnit(EIoUnitID.TABLE_EJECT);
            _map[EIoUnitID.TABLE_EJECT].Name = "Table Ejector";
            _map[EIoUnitID.TABLE_EJECT].InOn[EIo.X_STAGE1_TABLE_VAC_VALVE_ON] = false;
            _map[EIoUnitID.TABLE_EJECT].InOn[EIo.X_STAGE1_TABLE_VACUUM] = false;
            _map[EIoUnitID.TABLE_EJECT].InOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = true;
            _map[EIoUnitID.TABLE_EJECT].InOff[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE_WATER].OutOn[EIo.Y_STAGE1_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE_WATER].OutOn[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = true;
            _map[EIoUnitID.TABLE_EJECT].OutOn[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE_EJECT].OutOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = true;
            _map[EIoUnitID.TABLE_EJECT].OutOff[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE_EJECT].Set(false);




            // 테이블 버큠 1
            _map[EIoUnitID.TABLE_VACCUM1] = new IoUnit(EIoUnitID.TABLE_VACCUM1);
            _map[EIoUnitID.TABLE_VACCUM1].Name = "Table Vacuum";
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_STAGE1_TABLE_VACUUM] = true;
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_STAGE1_TABLE_VAC_VALVE_ON] = true;
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_STAGE1_TABLE_VAC_VALVE_OFF] = false;
            _map[EIoUnitID.TABLE_VACCUM1].InOff[EIo.X_STAGE1_TABLE_VAC_VALVE_ON] = false;
            _map[EIoUnitID.TABLE_VACCUM1].InOff[EIo.X_STAGE1_TABLE_VAC_VALVE_OFF] = true;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_STAGE1_TABLE_VAC_BREAK] = false;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_STAGE1_TABLE_CLEAN_WATER] = false;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_STAGE1_TABLE_VACUUM_ON] = true;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = false;
            _map[EIoUnitID.TABLE_VACCUM1].OutOff[EIo.Y_STAGE1_TABLE_VACUUM_ON] = false;
            _map[EIoUnitID.TABLE_VACCUM1].OutOff[EIo.Y_STAGE1_TABLE_VACUUM_OFF] = true;

            //// 테이블 버큠 2
            //_map[EIoUnitID.TABLE_VACCUM2] = new IoUnit(EIoUnitID.TABLE_VACCUM2);
            //_map[EIoUnitID.TABLE_VACCUM2].Name = "Table Vacuum #2";
            //_map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_GRIND_TABLE_VACUUM2] = true;
            //_map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_GRIND_PUMP2_RUN] = true;
            //_map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_GRIND_TABLE_VACUUM_VALVE2_OPEN] = true;
            //_map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = false;
            //_map[EIoUnitID.TABLE_VACCUM2].InOff[EIo.X_GRIND_TABLE_VACUUM_VALVE2_OPEN] = false;
            //_map[EIoUnitID.TABLE_VACCUM2].InOff[EIo.X_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = true;
            //_map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_PUMP2_RUN] = true;
            //_map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_TABLE_EJECT_ON] = false;
            //_map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_TABLE_WATER_ON] = false;
            //_map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_OPEN] = true;
            //_map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = false;
            //_map[EIoUnitID.TABLE_VACCUM2].OutOff[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_OPEN] = false;
            //_map[EIoUnitID.TABLE_VACCUM2].OutOff[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = true;

            // 펌프 1
            _map[EIoUnitID.PUMP1_RUN] = new IoUnit(EIoUnitID.PUMP1_RUN);
            _map[EIoUnitID.PUMP1_RUN].Name = "Pump #1";
            _map[EIoUnitID.PUMP1_RUN].InOn[EIo.X_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.PUMP1_RUN].InOff[EIo.X_MAIN_PUMP1_RUN] = false;
            _map[EIoUnitID.PUMP1_RUN].OutOn[EIo.X_MAIN_PUMP1_RUN] = true;
            _map[EIoUnitID.PUMP1_RUN].OutOff[EIo.X_MAIN_PUMP1_RUN] = false;

            // 펌프 2
            _map[EIoUnitID.PUMP2_RUN] = new IoUnit(EIoUnitID.PUMP2_RUN);
            _map[EIoUnitID.PUMP2_RUN].Name = "Pump #2";
            _map[EIoUnitID.PUMP2_RUN].InOn[EIo.X_MAIN_PUMP2_RUN] = true;
            _map[EIoUnitID.PUMP2_RUN].InOff[EIo.X_MAIN_PUMP2_RUN] = false;
            _map[EIoUnitID.PUMP2_RUN].OutOn[EIo.X_MAIN_PUMP2_RUN] = true;
            _map[EIoUnitID.PUMP2_RUN].OutOff[EIo.X_MAIN_PUMP2_RUN] = false;

            // 레이저 헤드1 에어 블로우
            _map[EIoUnitID.LASER1_AIR] = new IoUnit(EIoUnitID.LASER1_AIR);
            _map[EIoUnitID.LASER1_AIR].Name = "Laser Head #1 Air Blower";
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_STAGE1_NCG1_AIR1_ON] = true;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_STAGE1_NCG1_AIR1_OFF] = false;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_STAGE1_NCG1_AIR2_ON] = true;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_STAGE1_NCG1_AIR2_OFF] = false;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_STAGE1_NCG1_AIR3_ON] = true;

            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_STAGE1_NCG1_AIR1_ON] = false;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_STAGE1_NCG1_AIR1_OFF] = true;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_STAGE1_NCG1_AIR2_ON] = false;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_STAGE1_NCG1_AIR2_OFF] = true;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_STAGE1_NCG1_AIR3_ON] = false;
            _map[EIoUnitID.LASER1_AIR].Set(false);

            // 레이저 헤드2 에어 블로우
            _map[EIoUnitID.LASER2_AIR] = new IoUnit(EIoUnitID.LASER2_AIR);
            _map[EIoUnitID.LASER2_AIR].Name = "Laser Head #2 Air Blower";
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG2_AIR1_ON] = true;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG2_AIR1_OFF] = false;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG2_AIR2_ON] = true;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG2_AIR2_OFF] = false;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG2_AIR3_ON] = true;

            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG2_AIR1_ON] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG2_AIR1_OFF] = true;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG2_AIR2_ON] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG2_AIR2_OFF] = true;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG2_AIR3_ON] = false;
            _map[EIoUnitID.LASER2_AIR].Set(false);

            // 레이저 헤드3 에어 블로우
            _map[EIoUnitID.LASER2_AIR] = new IoUnit(EIoUnitID.LASER3_AIR);
            _map[EIoUnitID.LASER2_AIR].Name = "Laser Head #3 Air Blower";
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG3_AIR1_ON] = true;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG3_AIR1_OFF] = false;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG3_AIR2_ON] = true;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG3_AIR2_OFF] = false;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_STAGE1_NCG3_AIR3_ON] = true;

            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG3_AIR1_ON] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG3_AIR1_OFF] = true;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG3_AIR2_ON] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG3_AIR2_OFF] = true;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_STAGE1_NCG3_AIR3_ON] = false;
            _map[EIoUnitID.LASER2_AIR].Set(false);


            // 휠 크리너 
            _map[EIoUnitID.PROBE_BLOWER] = new IoUnit(EIoUnitID.PROBE_BLOWER);
            _map[EIoUnitID.PROBE_BLOWER].Name = "Probe Blower";
            _map[EIoUnitID.PROBE_BLOWER].OutOn[EIo.Y_STAGE1_PROBE_BLOWER_ON] = true;
            _map[EIoUnitID.PROBE_BLOWER].OutOn[EIo.Y_STAGE1_PROBE_BLOWER_OFF] = false;
            _map[EIoUnitID.PROBE_BLOWER].OutOff[EIo.Y_STAGE1_PROBE_BLOWER_ON] = false;
            _map[EIoUnitID.PROBE_BLOWER].OutOff[EIo.Y_STAGE1_PROBE_BLOWER_OFF] = true;
            _map[EIoUnitID.PROBE_BLOWER].Set(false);


        }


        public static IoUnit Get(EIoUnitID id) => _map[id];

        // Pump의 상태를 조회한다.
        public static string PumpState(int num, ref int color)
        {
            color = 0;

            if (num < 0 || num >= _sPumpState.Length) return "ERROR";


            //string ret = "READY";
            if (Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_RUN : EIo.X_MAIN_PUMP2_RUN))
            {
                if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_FLOW_LOW : EIo.X_MAIN_PUMP2_FLOW_LOW))
                {
                    _sPumpState[num] = "FLOW LOW";
                    color = 2;
                }
                else
                {
                    _sPumpState[num] = "RUN";
                    color = 1;
                }
            }
            else if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_TEMP_HIGH : EIo.X_MAIN_PUMP2_TEMP_HIGH))
            {
                _sPumpState[num] = "TEMP HIGH";
                color = 2;
            }
            else if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_OVERLOAD : EIo.X_MAIN_PUMP2_OVERLOAD))
            {
                _sPumpState[num] = "OVERLOAD";
                color = 2;
            }
            else
                _sPumpState[num] = "READY";

            return _sPumpState[num];
        }
    }
}
