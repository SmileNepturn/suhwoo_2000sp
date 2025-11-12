using SwUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SW25
{

    public enum EIoUnitID
    {
        NONE,

        // InRail 부분
        INRAIL_VACUUM,          // In Rail Plate Vacuum
        INRAIL_EJECT,           // In Rail Plate Vacuum break and Eject
        INRAIL_GRIPPER,         // In Rail Gripper cylinder
        INRAIL_CLEAN,           // In Rail Clean Suction

        // Picker 1
        PICKER1_VACUUM,         // Picker 1 Vacuum
        PICKER1_EJECT,          // Picker 1 Vacuum break and Eject
        //PICKER1_0_ROTATION,
        //PICKER1_90_ROTATION,

        // Picker 2
        PICKER2_VACUUM,         // Picker 2 Vacuum
        PICKER2_EJECT,          // Picker 2 Vacuum break and Eject
        PICKER2_BTM_AIR,        // Picker 2 Bottom Cleaning Air
        PICKER2_BTM_WATER,      // Picker 2 Bottom Cleaning Swing Water
        PICKER2_BTM_SWING,      // Picker 2 Bottom Cleaner Swing Cylinder
        PICKER2_BTM_SPONGE,     // Picker 2 Bottom Clean Sponge Water
        //PICKER2_0_ROTATION,
        //PICKER2_90_ROTATION,


        // Dryer
        DRYER_SWING_BLOWER,     // Dryer Swing Blower
        DRYER_SWING_WATER,      // Dryer Swing Water
        DRYER_BTM_BLOWER,       // Dryer Bottom Blower

        DRYER_GUIDE,            // Dryer Pickup Guide 
        DRYER_SHUTTER,          // Dryer Shutter Close/Open



        // Stage 부분
        TCLEANER1_DOWN,
        TCLEANER1_SPONGE,
        TCLEANER1_WKNIFE,
        TCLEANER1_AKNIFE,

        TCLEANER2_DOWN,
        TCLEANER2_SPONGE,
        TCLEANER2_WKNIFE,
        TCLEANER2_AKNIFE,


        SPINDLE1_COOLANT,
        SPINDLE1_WATER,
        GRINDING1_WATER,
        WHEEL1_CLEANER,

        SPINDLE2_COOLANT,
        SPINDLE2_WATER,
        GRINDING2_WATER,
        WHEEL2_CLEANER,


        TABLE1_WATER,
        TABLE1_EJECT,
        TABLE1_VACCUM,

        TABLE2_WATER,
        TABLE2_EJECT,
        TABLE2_VACCUM,

        PUMP1_RUN,
        PUMP2_RUN,

        LASER1_AIR1,
        LASER1_AIR2,
        LASER1_AIR3,

        LASER2_AIR1,
        LASER2_AIR2,
        LASER2_AIR3,


        LASER1_PURGE1,
        LASER1_PURGE2,
        LASER1_PURGE3,

        LASER2_PURGE1,
        LASER2_PURGE2,
        LASER2_PURGE3,

        PROBE1_BLOWER,
        PROBE2_BLOWER,

        VISION1_SHUTTER,            // Vision 영역 셔터 동작

        //PROBE_SHUTTER_OPEN,
    }

    public enum EIoUnitStatus
    {
        DONE,
        RUN,
        ERROR,
    }

    public class IoUnit
    {
        public EIoUnitID ID = EIoUnitID.NONE;
        public string Name;
        /// <summary>
        /// 현재 명령 상태
        /// </summary>
        public bool Signal { get; private set; } = false;
        /// <summary>
        /// On 신호시 체크해야할 Input
        /// </summary>
        public Dictionary<EIo, bool> dicInOn = new Dictionary<EIo, bool>();
        /// <summary>
        /// On 신호시 동작해야할 Output
        /// </summary>
        public Dictionary<EIo, bool> dicOutOn = new Dictionary<EIo, bool>();
        /// <summary>
        /// Off 신호시 체크해야할 Input
        /// </summary>
        public Dictionary<EIo, bool> dicInOff = new Dictionary<EIo, bool>();
        /// <summary>
        /// Off 신호시 동작해야할 Output
        /// </summary>
        public Dictionary<EIo, bool> dicOutOff = new Dictionary<EIo, bool>();
        /// <summary>
        /// 동작 수행시 타임아웃 시간 [ms]
        /// </summary>
        public int nTimeout = 10000;
        /// <summary>
        /// 반복 동작시 대기시간 [ms]
        /// </summary>
        public int nDelay = 2000;

        private SwTimer _timer = new SwTimer();
        private SwTimer _timerChk = new SwTimer();
        private CancellationTokenSource _cts;

        private bool _bFirst = true;        // 아직 사이클 무장되지 않음
        private bool _bLastSignal = false;  // 직전 명령 상태 기억
        private bool _bRunning = false;


        public EErr _OnError = EErr.NONE;           // On 실패시 Alarm Code
        public EErr _OffError = EErr.NONE;          // Off 실패시 Alarm Code



        public IoUnit(EIoUnitID id)
        {
            ID = id;
        }

        /// <summary>
        /// 해당 유닛을 초기화 (타이머등 초기화)
        /// </summary>
        public void Init()
        {
            _bFirst = true;
            _timer.Stop();
            _timerChk.Stop();
            _bRunning = false;
            _cts?.Cancel();
        }

        // Timeout 설정
        public void SetTimeout(int nTime)
        {
            nTimeout = nTime;
        }


        // Timeout 조회
        public int GetTimeout()
        {
            return nTimeout;
        }

        // 지정 동작에 대한 Error Code를 조회한다.
        public EErr GetAlarmCode(bool bAct)
        {
            return bAct ? _OnError : _OffError;
        }

        // 동작 지정
        public EIoUnitStatus Set(bool isAct)
        {
            Signal = isAct;

            // 최초 호출 or 명령 변경(엣지)일 때만 타이머
            if (_bFirst || isAct != _bLastSignal)
            {
                _bFirst = false;
                _bLastSignal = isAct;

                // 타이머 완전 초기화 후 재시작
                _timer.Restart(nTimeout);
            }

            // 출력 설정
            Dictionary<EIo, bool> output = isAct ? dicOutOn : dicOutOff;
            foreach (KeyValuePair<EIo, bool> val in output)
            {
                Io.Set(val.Key, val.Value);
            }

            Dictionary<EIo, bool> input = isAct ? dicInOn : dicInOff;
            // 가상 모드시 Input 활성화
            if (Data.IsVirtual)
            {
                foreach (KeyValuePair<EIo, bool> val in input)
                {
                    Io.Set(val.Key, val.Value);
                }
            }

            
            // 완료 여부 판단
            if ( (input.Count == 0) || input.All(io => Io.Get(io.Key) == io.Value) )
            {
                _timer.Stop();
                _bFirst = true;
                return EIoUnitStatus.DONE;              // 완료로 회신
            }

            // nTimeout 여부
            if (_timer.Check())
            {
                _timer.Stop();
                _bFirst = true;
                return EIoUnitStatus.ERROR;             // nTimeout 
            }


            return EIoUnitStatus.RUN;                   // 동작중
        }




        // 동작 완료 확인
        public bool Get(bool isAct)
        {
            if (isAct)
            {
                // ON에 해당되는 센서 조건이 일치하는지 여부
                return ((dicInOn.Count == 0) || dicInOn.All(io => Io.Get(io.Key) == io.Value));
            }

            // OFF에 해당되는 센서 조건 일치 여부
            return ((dicInOff.Count == 0) || dicInOff.All(io => Io.Get(io.Key) == io.Value));
        }




        public async Task<EIoUnitStatus> SetAsync(bool isAct)
        {
            if (_bRunning)
                return EIoUnitStatus.RUN;

            Signal = isAct;
            _bRunning = true;
            _cts?.Cancel(); // 기존 동작이 있다면 중단
            _cts = new CancellationTokenSource();

            try
            {
                return await _SetAsyncInternal(isAct, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                return EIoUnitStatus.ERROR; // 또는 CANCELLED
            }
            finally
            {
                _timer.Stop();
                _bRunning = false;
            }
        }

        public void Cancel()
        {
            _cts?.Cancel();
        }

        /// <summary>
        /// 유닛의 상태반환
        /// </summary>
        /// <param name="isAct">true:On상태를 확인  false:Off상태를 확인</param>
        /// <returns></returns>
        public bool Check(bool isAct = true)
        {
            if (isAct)
            {
                // ON 일때의 input 신호와 일치 하는지 여부
                return dicInOn.Count == 0 || dicInOn.All(io => Io.Get(io.Key) == io.Value);
            }

            // OFF 일때의 Input신호와 일치 하는지 여부
            return dicInOff.Count == 0 || dicInOff.All(io => Io.Get(io.Key) == io.Value);

            //var input = isAct ? InOn : InOff;
            //return input.Count == 0 || input.All(io => Io.Get(io.Key) == io.Value);
        }

        /// <summary>
        /// 일정시간동안 상태체크가 되지 않은경우 에러 반환
        /// </summary>
        /// <param name="isAct"></param>
        /// <param name="nTimeout"></param>
        /// <returns>정상동작중:RUN  일정시간 동작안함:ERROR</returns>
        public EIoUnitStatus Check(bool isAct, int nTimeout)
        {
            _timerChk.Start(nTimeout);

            if (Check(isAct))
            {
                _timerChk.Restart(nTimeout);
            }
            else
            {
                if (_timerChk.Check())
                {
                    _timerChk.Stop();
                    return EIoUnitStatus.ERROR;
                }
            }

            return EIoUnitStatus.RUN;
        }

        private async Task<EIoUnitStatus> _SetAsyncInternal(bool isAct, CancellationToken token)
        {
            // 출력 설정
            var output = isAct ? dicOutOn : dicOutOff;
            foreach (var val in output)
                Io.Set(val.Key, val.Value);

            var input = isAct ? dicInOn : dicInOff;
            // 가상 모드시 Input 활성화
            if (Data.IsVirtual)
            {
                foreach (var val in input)
                    Io.Set(val.Key, val.Value);
            }

            _timer.Restart(nTimeout);

            while (!_timer.Check())
            {
                token.ThrowIfCancellationRequested();

                bool isDone = true;
                if (input.Count != 0)
                {
                    isDone = input.All(io => Io.Get(io.Key) == io.Value);
                }

                if (isDone)
                {
                    return EIoUnitStatus.DONE;
                }

                await Task.Delay(50, token);  // CPU 사용을 줄이기 위해 약간 대기
            }

            return EIoUnitStatus.ERROR;
        }
    }

/*    
    public static class IoUnitManager
    {
        private static Dictionary<EIoUnitID, IoUnit> _map = new Dictionary<EIoUnitID, IoUnit>();
        public static List<EIoUnitID> Keys => _map.Keys.ToList();

        public static string[] _sPumpState = new string[2];            // Pump 상태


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
            _map[EIoUnitID.TCLEANER_WKNIFE].OutOn[EIo.Y_STAGE1_TOP_CLEAN_SPONGE1] = true;
            _map[EIoUnitID.TCLEANER_WKNIFE].OutOn[EIo.Y_STAGE1_TOP_CLEAN_NOZZLE1] = true;
            _map[EIoUnitID.TCLEANER_WKNIFE].OutOff[EIo.Y_STAGE1_TOP_CLEAN_SPONGE1] = false;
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
            _map[EIoUnitID.TABLE_VACCUM1].Name = "Table Vacuum #1";
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_STAGE1_TABLE_VAC_VALVE_ON] = true;
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_GRIND_PUMP1_RUN] = true;
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_GRIND_TABLE_VACUUM_VALVE1_OPEN] = true;
            _map[EIoUnitID.TABLE_VACCUM1].InOn[EIo.X_GRIND_TABLE_VACUUM_VALVE1_CLOSE] = false;
            _map[EIoUnitID.TABLE_VACCUM1].InOff[EIo.X_GRIND_TABLE_VACUUM_VALVE1_OPEN] = false;
            _map[EIoUnitID.TABLE_VACCUM1].InOff[EIo.X_GRIND_TABLE_VACUUM_VALVE1_CLOSE] = true;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_GRIND_PUMP1_RUN] = true;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_GRIND_TABLE_VACUUM_VALVE1_OPEN] = true;
            _map[EIoUnitID.TABLE_VACCUM1].OutOn[EIo.Y_GRIND_TABLE_VACUUM_VALVE1_CLOSE] = false;
            _map[EIoUnitID.TABLE_VACCUM1].OutOff[EIo.Y_GRIND_TABLE_VACUUM_VALVE1_OPEN] = false;
            _map[EIoUnitID.TABLE_VACCUM1].OutOff[EIo.Y_GRIND_TABLE_VACUUM_VALVE1_CLOSE] = true;
            // 테이블 버큠 2
            _map[EIoUnitID.TABLE_VACCUM2] = new IoUnit(EIoUnitID.TABLE_VACCUM2);
            _map[EIoUnitID.TABLE_VACCUM2].Name = "Table Vacuum #2";
            _map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_STAGE1_TABLE_VACUUM] = true;
            _map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_GRIND_PUMP2_RUN] = true;
            _map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_GRIND_TABLE_VACUUM_VALVE2_OPEN] = true;
            _map[EIoUnitID.TABLE_VACCUM2].InOn[EIo.X_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = false;
            _map[EIoUnitID.TABLE_VACCUM2].InOff[EIo.X_GRIND_TABLE_VACUUM_VALVE2_OPEN] = false;
            _map[EIoUnitID.TABLE_VACCUM2].InOff[EIo.X_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = true;
            _map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_PUMP2_RUN] = true;
            _map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_OPEN] = true;
            _map[EIoUnitID.TABLE_VACCUM2].OutOn[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = false;
            _map[EIoUnitID.TABLE_VACCUM2].OutOff[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_OPEN] = false;
            _map[EIoUnitID.TABLE_VACCUM2].OutOff[EIo.Y_GRIND_TABLE_VACUUM_VALVE2_CLOSE] = true;

            // 펌프 1
            _map[EIoUnitID.PUMP1_RUN] = new IoUnit(EIoUnitID.PUMP1_RUN);
            _map[EIoUnitID.PUMP1_RUN].Name = "Pump #1";
            _map[EIoUnitID.PUMP1_RUN].InOn[EIo.X_GRIND_PUMP1_RUN] = true;
            _map[EIoUnitID.PUMP1_RUN].InOff[EIo.X_GRIND_PUMP1_RUN] = false;
            _map[EIoUnitID.PUMP1_RUN].OutOn[EIo.Y_GRIND_PUMP1_RUN] = true;
            _map[EIoUnitID.PUMP1_RUN].OutOff[EIo.Y_GRIND_PUMP1_RUN] = false;
            // 펌프 2
            _map[EIoUnitID.PUMP2_RUN] = new IoUnit(EIoUnitID.PUMP2_RUN);
            _map[EIoUnitID.PUMP2_RUN].Name = "Pump #2";
            _map[EIoUnitID.PUMP2_RUN].InOn[EIo.X_GRIND_PUMP2_RUN] = true;
            _map[EIoUnitID.PUMP2_RUN].InOff[EIo.X_GRIND_PUMP2_RUN] = false;
            _map[EIoUnitID.PUMP2_RUN].OutOn[EIo.Y_GRIND_PUMP2_RUN] = true;
            _map[EIoUnitID.PUMP2_RUN].OutOff[EIo.Y_GRIND_PUMP2_RUN] = false;
            // 레이저 헤드1 에어 블로우
            _map[EIoUnitID.LASER1_AIR] = new IoUnit(EIoUnitID.LASER1_AIR);
            _map[EIoUnitID.LASER1_AIR].Name = "Laser Head #1 Air Blower";
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_GRIND_LASER1_AIR_BLOWER1_ON] = true;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_GRIND_LASER1_AIR_BLOWER1_OFF] = false;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_GRIND_LASER1_AIR_BLOWER2_ON] = true;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_GRIND_LASER1_AIR_BLOWER2_OFF] = false;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_GRIND_LASER1_AIR_BLOWER3_ON] = true;
            _map[EIoUnitID.LASER1_AIR].OutOn[EIo.Y_GRIND_LASER1_AIR_BLOWER3_OFF] = false;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_GRIND_LASER1_AIR_BLOWER1_ON] = false;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_GRIND_LASER1_AIR_BLOWER1_OFF] = true;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_GRIND_LASER1_AIR_BLOWER2_ON] = false;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_GRIND_LASER1_AIR_BLOWER2_OFF] = true;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_GRIND_LASER1_AIR_BLOWER3_ON] = false;
            _map[EIoUnitID.LASER1_AIR].OutOff[EIo.Y_GRIND_LASER1_AIR_BLOWER3_OFF] = true;
            _map[EIoUnitID.LASER1_AIR].Set(false);
            // 레이저 헤드2 에어 블로우
            _map[EIoUnitID.LASER2_AIR] = new IoUnit(EIoUnitID.LASER2_AIR);
            _map[EIoUnitID.LASER2_AIR].Name = "Laser Head #2 Air Blower";
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_GRIND_LASER2_AIR_BLOWER1_ON] = true;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_GRIND_LASER2_AIR_BLOWER1_OFF] = false;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_GRIND_LASER2_AIR_BLOWER2_ON] = true;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_GRIND_LASER2_AIR_BLOWER2_OFF] = false;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_GRIND_LASER2_AIR_BLOWER3_ON] = true;
            _map[EIoUnitID.LASER2_AIR].OutOn[EIo.Y_GRIND_LASER2_AIR_BLOWER3_OFF] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_GRIND_LASER2_AIR_BLOWER1_ON] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_GRIND_LASER2_AIR_BLOWER1_OFF] = true;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_GRIND_LASER2_AIR_BLOWER2_ON] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_GRIND_LASER2_AIR_BLOWER2_OFF] = true;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_GRIND_LASER2_AIR_BLOWER3_ON] = false;
            _map[EIoUnitID.LASER2_AIR].OutOff[EIo.Y_GRIND_LASER2_AIR_BLOWER3_OFF] = true;
            _map[EIoUnitID.LASER2_AIR].Set(false);
            // 레이저 헤드3 에어 블로우
            _map[EIoUnitID.LASER3_AIR] = new IoUnit(EIoUnitID.LASER3_AIR);
            _map[EIoUnitID.LASER3_AIR].Name = "Laser Head #3 Air Blower";
            _map[EIoUnitID.LASER3_AIR].OutOn[EIo.Y_GRIND_LASER3_AIR_BLOWER1_ON] = true;
            _map[EIoUnitID.LASER3_AIR].OutOn[EIo.Y_GRIND_LASER3_AIR_BLOWER1_OFF] = false;
            _map[EIoUnitID.LASER3_AIR].OutOn[EIo.Y_GRIND_LASER3_AIR_BLOWER2_ON] = true;
            _map[EIoUnitID.LASER3_AIR].OutOn[EIo.Y_GRIND_LASER3_AIR_BLOWER2_OFF] = false;
            _map[EIoUnitID.LASER3_AIR].OutOn[EIo.Y_GRIND_LASER3_AIR_BLOWER3_ON] = true;
            _map[EIoUnitID.LASER3_AIR].OutOn[EIo.Y_GRIND_LASER3_AIR_BLOWER3_OFF] = false;
            _map[EIoUnitID.LASER3_AIR].OutOff[EIo.Y_GRIND_LASER3_AIR_BLOWER1_ON] = false;
            _map[EIoUnitID.LASER3_AIR].OutOff[EIo.Y_GRIND_LASER3_AIR_BLOWER1_OFF] = true;
            _map[EIoUnitID.LASER3_AIR].OutOff[EIo.Y_GRIND_LASER3_AIR_BLOWER2_ON] = false;
            _map[EIoUnitID.LASER3_AIR].OutOff[EIo.Y_GRIND_LASER3_AIR_BLOWER2_OFF] = true;
            _map[EIoUnitID.LASER3_AIR].OutOff[EIo.Y_GRIND_LASER3_AIR_BLOWER3_ON] = false;
            _map[EIoUnitID.LASER3_AIR].OutOff[EIo.Y_GRIND_LASER3_AIR_BLOWER3_OFF] = true;
            _map[EIoUnitID.LASER3_AIR].Set(false);
            // 레이저 헤드1 에어 퍼지
            _map[EIoUnitID.LASER1_PURGE] = new IoUnit(EIoUnitID.LASER1_PURGE);
            _map[EIoUnitID.LASER1_PURGE].Name = "Laser Head #1 Purge";
            _map[EIoUnitID.LASER1_PURGE].OutOn[EIo.Y_GRIND_LASER1_AIR_PURGE_ON] = true;
            _map[EIoUnitID.LASER1_PURGE].OutOn[EIo.Y_GRIND_LASER1_AIR_PURGE_OFF] = false;
            _map[EIoUnitID.LASER1_PURGE].OutOff[EIo.Y_GRIND_LASER1_AIR_PURGE_ON] = false;
            _map[EIoUnitID.LASER1_PURGE].OutOff[EIo.Y_GRIND_LASER1_AIR_PURGE_OFF] = true;
            _map[EIoUnitID.LASER1_PURGE].Set(false);
            // 레이저 헤드2 에어 퍼지
            _map[EIoUnitID.LASER2_PURGE] = new IoUnit(EIoUnitID.LASER2_PURGE);
            _map[EIoUnitID.LASER2_PURGE].Name = "Laser Head #2 Purge";
            _map[EIoUnitID.LASER2_PURGE].OutOn[EIo.Y_GRIND_LASER2_AIR_PURGE_ON] = true;
            _map[EIoUnitID.LASER2_PURGE].OutOn[EIo.Y_GRIND_LASER2_AIR_PURGE_OFF] = false;
            _map[EIoUnitID.LASER2_PURGE].OutOff[EIo.Y_GRIND_LASER2_AIR_PURGE_ON] = false;
            _map[EIoUnitID.LASER2_PURGE].OutOff[EIo.Y_GRIND_LASER2_AIR_PURGE_OFF] = true;
            _map[EIoUnitID.LASER2_PURGE].Set(false);
            // 레이저 헤드3 에어 퍼지
            _map[EIoUnitID.LASER3_PURGE] = new IoUnit(EIoUnitID.LASER3_PURGE);
            _map[EIoUnitID.LASER3_PURGE].Name = "Laser Head #3 Purge";
            _map[EIoUnitID.LASER3_PURGE].OutOn[EIo.Y_GRIND_LASER3_AIR_PURGE_ON] = true;
            _map[EIoUnitID.LASER3_PURGE].OutOn[EIo.Y_GRIND_LASER3_AIR_PURGE_OFF] = false;
            _map[EIoUnitID.LASER3_PURGE].OutOff[EIo.Y_GRIND_LASER3_AIR_PURGE_ON] = false;
            _map[EIoUnitID.LASER3_PURGE].OutOff[EIo.Y_GRIND_LASER3_AIR_PURGE_OFF] = true;
            _map[EIoUnitID.LASER3_PURGE].Set(false);
            // 프로브 블로우
            _map[EIoUnitID.PROBE_BLOWER] = new IoUnit(EIoUnitID.PROBE_BLOWER);
            _map[EIoUnitID.PROBE_BLOWER].Name = "Probe Blower";
            _map[EIoUnitID.PROBE_BLOWER].OutOn[EIo.Y_GRIND_PROBE_BLOWER_ON] = true;
            _map[EIoUnitID.PROBE_BLOWER].OutOn[EIo.Y_GRIND_PROBE_BLOWER_OFF] = false;
            _map[EIoUnitID.PROBE_BLOWER].OutOff[EIo.Y_GRIND_PROBE_BLOWER_ON] = false;
            _map[EIoUnitID.PROBE_BLOWER].OutOff[EIo.Y_GRIND_PROBE_BLOWER_OFF] = true;
            _map[EIoUnitID.PROBE_BLOWER].Set(false);
            // 프로브 셔터 오픈
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN] = new IoUnit(EIoUnitID.PROBE_SHUTTER_OPEN);
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].Name = "Probe Shutter Open";
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOn[EIo.X_GRIND_SHUTTER_FRONT_OPEN] = true;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOn[EIo.X_GRIND_SHUTTER_FRONT_CLOSE] = false;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOn[EIo.X_GRIND_SHUTTER_REAR_OPEN] = true;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOn[EIo.X_GRIND_SHUTTER_REAR_CLOSE] = false;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOff[EIo.X_GRIND_SHUTTER_FRONT_OPEN] = false;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOff[EIo.X_GRIND_SHUTTER_FRONT_CLOSE] = true;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOff[EIo.X_GRIND_SHUTTER_REAR_OPEN] = false;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].InOff[EIo.X_GRIND_SHUTTER_REAR_CLOSE] = true;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].OutOn[EIo.Y_GRIND_PROBE_SHUTTER_OPEN] = true;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].OutOn[EIo.Y_GRIND_PROBE_SHUTTER_CLOSE] = false;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].OutOff[EIo.Y_GRIND_PROBE_SHUTTER_OPEN] = false;
            //_map[EIoUnitID.PROBE_SHUTTER_OPEN].OutOff[EIo.Y_GRIND_PROBE_SHUTTER_CLOSE] = true;
        }

        public static IoUnit Get(EIoUnitID id) => _map[id];

        // Pump의 상태 조회
        public static string PumpState(int num, ref int color)
        {
            color = 0;
            // string ret = "READY";

            if (num < 0 || num >= _sPumpState.Length)
            {
                return "ERROR";
            }

            if (Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_RUN : EIo.X_MAIN_PUMP2_RUN))
            {
                _sPumpState[num] = "RUN";
                color = 1;
            }
            else if (!Io.Get(num == 0 ? EIo.X_MAIN_PUMP1_FLOW_LOW : EIo.X_MAIN_PUMP2_FLOW_LOW))
            {
                _sPumpState[num] = "FLOW LOW";
                color = 2;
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

            return _sPumpState[num];
        }
    }
*/	
}
