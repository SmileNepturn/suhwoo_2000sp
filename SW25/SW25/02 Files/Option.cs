using SwTools.Laser;
using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public class OptGeneral
    {
        /// <summary>
        /// 권한 자동으로 초기화되는 시간 [min]
        /// </summary>
        public int AutoLevelMin = 30;
        /// <summary>
        /// 로그 삭제 주기 [day]
        /// </summary>
        public int LogDeleteDay = 30;

        /// <summary>
        /// 웜업시 스핀들 속도 [rpm] 100~1000
        /// </summary>
        public int WarmUp_Vel = 200;
        /// <summary>
        /// 웜엄 시간 [min] 20~60
        /// </summary>
        public int WarmUp_Time = 20;
        /// <summary>
        /// 웜엄 주기 [min] 20~60
        /// </summary>
        public int WarmUp_Interval = 20;
        /// <summary>
        /// 그린모드 사용 유무
        /// </summary>
        public bool GreenUse = false;
        /// <summary>
        /// 그린모드 대기시간 [min]
        /// </summary>
        public int GreenTime;
        /// <summary>
        /// 그린모드 동작시 스핀들 냉각수 오프 여부
        /// </summary>
        public bool GreenAutoCool;
        /// <summary>
        /// 그린모드 동작시 펌프 오프 여부
        /// </summary>
        public bool GreenAutoPump;

        public Dictionary<ELevel, string> LvPWs = new Dictionary<ELevel, string>();
    }

    public class OptGrind
    {
        #region Table Cleaning
        public int CleanTbl_SpongeCount;
        public double CleanTbl_SpongeSpeed;
        public int CleanTbl_WKnifeCount;
        public double CleanTbl_WKnifeSpeed;
        public int CleanTbl_AKnifeCount;
        public double CleanTbl_AKnifeSpeed;
        #endregion
        #region Strip Cleaning
        public int CleanStr_WKnifeCount;
        public double CleanStr_WKnifeSpeed;
        public int CleanStr_AKnifeCount;
        public double CleanStr_AKnifeSpeed;
        #endregion
        /// <summary>
        /// 드레싱 완료후 휠 크리닝 시간 [sec]
        /// </summary>
        public int WheelCleanTime;
    }

    public class OptMeasure
    {
        public FilterOption Laser = new FilterOption();

        /// <summary>
        /// 횔 측정시 측정 카운트 (최대 10)
        /// </summary>
        public int WheelMeasureCount;
        /// <summary>
        /// 휠 측정시 스핀들 속도 [rpm]
        /// </summary>
        public int WheelMeasureRPM;
        /// <summary>
        /// 횔 측정시 스핀들 동작 딜레이 [ms]
        /// </summary>
        public int WheelMeasureDelay;

        /// <summary>
        /// 프로브 반복 체크 동작시 사용하는 테이블 속도 [mm/s]
        /// </summary>
        public double PrbRepeatSpeed;
        /// <summary>
        /// 프로브2 반복 체크 동작시 사용하는 테이블 속도 [mm/s]
        /// </summary>
        public double PrbRepeatSpeed2;

        public double TblSpeed;
    }

    public class OptLevel
    {
        public ELevel Setting = ELevel.OPERATOR;
        public ELevel Exit = ELevel.OPERATOR;
        public ELevel Manual = ELevel.OPERATOR;
               
        public ELevel Recipe = ELevel.OPERATOR;
        public ELevel Wheel = ELevel.OPERATOR;
        public ELevel Spc = ELevel.OPERATOR;
        public ELevel Option = ELevel.OPERATOR;
        public ELevel Error = ELevel.OPERATOR;
        public ELevel Position = ELevel.OPERATOR;
        public ELevel Table = ELevel.OPERATOR;
        public ELevel Tools = ELevel.OPERATOR;
        public ELevel Io = ELevel.OPERATOR;
    }

    public static class Option
    {
        public static OptGeneral General { get; set; } = new OptGeneral();
        public static List<OptGrind> Grinds { get; set; } = new List<OptGrind>();
        public static List<OptMeasure> Measures { get; set; } = new List<OptMeasure>();

        public static OptLevel Level { get; set; } = new OptLevel();

        public static void Initialize()
        {
            for (int i = 0; i < Globals.STAGE_COUNT; i++)
            {
                Grinds.Add(new OptGrind());
                Measures.Add(new OptMeasure());
            }

            Load_General();
            Load_Grind();
            Load_Measure();
            Load_Level();
        }

        public static void Save_General()
        {
            string path = $"{Paths.CONFIG}\\option_general.dat";
            var json = new JsonFileSerializer<OptGeneral>();
            json.Save(path, General);
        }

        public static void Save_Grind()
        {
            string path = $"{Paths.CONFIG}\\option_grind.dat";
            var json = new JsonFileSerializer<List<OptGrind>>();
            json.Save(path, Grinds);
        }

        public static void Save_Measure()
        {
            string path = $"{Paths.CONFIG}\\option_measure.dat";
            var json = new JsonFileSerializer<List<OptMeasure>>();
            json.Save(path, Measures);
        }

        public static void Save_Level()
        {
            string path = $"{Paths.CONFIG}\\option_level.dat";
            var json = new JsonFileSerializer<OptLevel>();
            json.Save(path, Level);
        }

        public static void Load_General()
        {
            string path = $"{Paths.CONFIG}\\option_general.dat";
            if (!File.Exists(path))
            {
                Save_General();
                return;
            }

            var serializer = new JsonFileSerializer<OptGeneral>();
            var loaded = serializer.Load(path);
            General.CopyFieldsAndPropertiesFrom(loaded); // 자동 복사

            foreach (ELevel lv in Enum.GetValues(typeof(ELevel)))
            {
                if (!General.LvPWs.ContainsKey(lv))
                { General.LvPWs.Add(lv, ""); }
            }
        }

        public static void Load_Grind()
        {
            string path = $"{Paths.CONFIG}\\option_grind.dat";
            if (!File.Exists(path))
            {
                Save_Grind();
                return;
            }

            var serializer = new JsonFileSerializer<List<OptGrind>>();
            var loaded = serializer.Load(path);
            if (loaded != null && loaded.Count > 0)
            {
                Grinds.CopyFromDeep(loaded);
            }
        }

        public static void Load_Measure()
        {
            string path = $"{Paths.CONFIG}\\option_measure.dat";
            if (!File.Exists(path))
            {
                Save_Measure();
                return;
            }

            var serializer = new JsonFileSerializer<List<OptMeasure>>();
            var loaded = serializer.Load(path);
            if (loaded != null && loaded.Count > 0)
            {
                Measures.CopyFromDeep(loaded);
            }
        }

        public static void Load_Level()
        {
            string path = $"{Paths.CONFIG}\\option_level.dat";
            if (!File.Exists(path))
            {
                Save_Level();
                return;
            }

            var serializer = new JsonFileSerializer<OptLevel>();
            var loaded = serializer.Load(path);
            if (loaded != null)
            {
                Level.CopyFieldsAndPropertiesFrom(loaded);
            }
        }
    }
}
