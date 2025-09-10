using SwUtil.Files;
using System.Collections.Generic;
using System.IO;

namespace SwTools.Motion
{
    public class AxisInitSetting
    {
        /// <summary>
        /// 프로그램 상에서 사용하는 축 ID
        /// </summary>
        public int SwID;
        /// <summary>
        /// 제어기에서 사용하는 축 ID (드리어버에서 설정한 ID)
        /// </summary>
        public int HwID;
        /// <summary>
        /// 다축 서보의 경우 필요 단축이라면 0
        /// </summary>
        public int SubIndex = 0;
        /// <summary>
        /// 제어기에서 사용하는 슬레이브 ID
        /// </summary>
        public int SlaveID;
        /// <summary>
        /// 이름
        /// </summary>
        public string Name;
        /// <summary>
        /// 사용유무
        /// </summary>
        public bool Use;
        /// <summary>
        /// 기어비 분자
        /// </summary>
        public double GearNumerator;
        /// <summary>
        /// 기어비 분모
        /// </summary>
        public double GearDenominator;
        /// <summary>
        /// 방향
        /// </summary>
        public int Polarity;
        /// <summary>
        /// InPosition 허용 범위 [mm]
        /// </summary>
        public double InPosWidth;
        /// <summary>
        /// 긴급정지 감속값
        /// </summary>
        public int QuickDec;
        /// <summary>
        /// 1mm 이동에 필요한 pulse
        /// </summary>
        public int PP1;
        /// <summary>
        /// 최대 사용가능한 속도 [mm/s]
        /// </summary>
        public double MaxSpeed = 5;
        /// <summary>
        /// -방향 이름 기본값 N
        /// </summary>
        public string NegName;
        /// <summary>
        /// +방향 이름 기본값 P
        /// </summary>
        public string PosName;
        /// <summary>
        /// NOT 센서 사용 유무
        /// </summary>
        public bool IsNOT;
        /// <summary>
        /// POT 센서 사용 유무
        /// </summary>
        public bool IsPOT;

        /// <summary>
        /// 홈 동작 방식 
        /// 0:현재위치 0
        /// 3:HSHS
        /// </summary>
        public int HmType;
        /// <summary>
        /// 홈 진행 방향
        /// 0:Normal
        /// 1:Reverse
        /// </summary>
        public int HmDir;
        /// <summary>
        /// 홈센서 사용 방법
        /// </summary>
        public int HmSensor;
        
    }

    public class AxisRuntimeSetting
    {
        /// <summary>
        /// 홈 동작시 저속 속도 [mm/s]
        /// </summary>
        public double HmSlowVel;
        /// <summary>
        /// 홈 동작시 저속 가속 시간 [ms]
        /// </summary>
        public double HmSlowAcc;
        /// <summary>
        /// 홈 동작시 저속 감속 시간 [ms]
        /// </summary>
        public double HmSlowDec;
        /// <summary>
        /// 홈 동작시 고속 속도 [mm/s]
        /// </summary>
        public double HmFastVel;
        /// <summary>
        /// 홈 동작시 고속 가속 시간 [ms]
        /// </summary>
        public double HmFastAcc;
        /// <summary>
        /// 홈 동작시 고속 감속 시간 [ms]
        /// </summary>
        public double HmFastDec;
        /// <summary>
        /// 홈 완료후 홈위지 이동 거리 [mm]
        /// </summary>
        public double HmShift;
        /// <summary>
        /// 저속 이동 속도 [mm/s]
        /// </summary>
        public double SlowVel;
        /// <summary>
        /// 저속 이동 가속 시간 [ms]
        /// </summary>
        public double SlowAcc;
        /// <summary>
        /// 저속 이동 감속 시간 [ms]
        /// </summary>
        public double SlowDec;
        /// <summary>
        /// 고속 이동 속도 [mm/s]
        /// </summary>
        public double FastVel;
        /// <summary>
        /// 고속 이동 가속 시간 [ms]
        /// </summary>
        public double FastAcc;
        /// <summary>
        /// 고속 이동 감속 시간 [ms]
        /// </summary>
        public double FastDec;

        /// <summary>
        /// limit negative position
        /// </summary>
        public double NotLimitPos;
        /// <summary>
        /// limit positive position
        /// </summary>
        public double PotLimitPos;
    }

    public class AxisSetting
    {
        public AxisInitSetting Init { get; set; } = new AxisInitSetting();
        public AxisRuntimeSetting Runtime { get; set; } = new AxisRuntimeSetting();
    }

    public class AxisBase
    {
        protected string _path;
        protected Dictionary<int, IAxis> _axisMap = new Dictionary<int, IAxis>();
        protected Dictionary<int, AxisSetting> _settingMap = new Dictionary<int, AxisSetting>();

        public void Save()
        {
            var json = new JsonFileSerializer<Dictionary<int, AxisSetting>>();
            json.Save(_path, _settingMap);
        }

        public void Load()
        {
            if (!File.Exists(_path))
            {
                Save();
                return;
            }

            var json = new JsonFileSerializer<Dictionary<int, AxisSetting>>();
            var loaded = json.Load(_path);
            if (loaded != null && loaded.Count > 0)
            {
                _settingMap.CopyFromDeep(loaded);
            }
        }

        public IAxis GetAxis(int axisNo)
        {
            if (_axisMap.ContainsKey(axisNo))
            {
                return _axisMap[axisNo];
            }

            return null;
        }

        public AxisRuntimeSetting GetRunSetting(int axisNo)
        {
            if (_settingMap.ContainsKey(axisNo))
            {
                return _settingMap[axisNo].Runtime;
            }

            return null;
        }

        public AxisInitSetting GetInitSetting(int axisNo) //init 값을 받아오기 위해 추가
        {
            if (_settingMap.ContainsKey(axisNo))
            {
                return _settingMap[axisNo].Init;
            }

            return null;
        }
    }
}
