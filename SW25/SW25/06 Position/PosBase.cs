using SwUtil;
using SwUtil.Files;
using System.Collections.Generic;
using System.IO;

namespace SW25
{
    public class BaseSetup
    {
        /// <summary>
        /// 툴세터에서 테이블 센터까지의 거리 [mm]
        /// </summary>
        public double Dim_Ts2TblCenter = 254;
        /// <summary>
        /// 툴세터에서 드레셔 센터까지의 거리 [mm]
        /// </summary>
        public double Dim_Ts2DrsCenter = 121;
        /// <summary>
        /// 툴세터에서 핀까지의 거리 [mm]
        /// </summary>
        public double Dim_Ts2Pin = 41.5;
        /// <summary>
        /// 테이블 센터에서 테이블 베이스 측정위치까지의 거리 [mm]
        /// </summary>
        public double Dim_TblCenter2Insp = 170;
        /// <summary>
        /// 드레셔 커버 두께 [mm]
        /// </summary>
        public double Dim_DrsCover;

        /// <summary>
        /// 테이블축 대기위치 [mm]
        /// </summary>
        public double Tbl_Wait;
        /// <summary>
        /// 테이블축 툴세터와 프로브가 만나는 포지션값 [mm]
        /// </summary>
        public double Tbl_Ts2Prb;
        /// <summary>
        /// 테이블축 툴세터와 스핀들 센터가 만나는 포지션값 [mm]
        /// </summary>
        public double Tbl_Ts2Spl;
        /// <summary>
        /// 테이블축 툴세터와 레이저가 만나는 포지션값 [mm]
        /// </summary>
        public double Tbl_Ts2Lsr;
        /// <summary>
        /// 테이블축 테이블 그라인딩 시작 포지션 [mm]
        /// </summary>
        public double Tbl_TblGrdStart;
        /// <summary>
        /// 테이블축 테이블 그라인딩 종료 포지션 [mm]
        /// </summary>
        public double Tbl_TblGrdEnd;

        /// <summary>
        /// 테이블축 드레셔 교체 포지션 [mm]
        /// </summary>
        public double Tbl_DrsChange;

 
        /// <summary>
        /// 프로브축 대기위치 [mm]
        /// </summary>
        public double Prb_Wait;
        /// <summary>
        /// 프로브축 툴세터와 프로브가 만나는 포지션값 [mm]
        /// </summary>
        public double Prb_Ts2Prb;
        /// <summary>
        /// 프로브축 레이저 헤드에 위치하는 포지션값 [mm]
        /// </summary>
        public double[] Prb_Head = new double[10];

        /// <summary>
        /// 스핀들축 대기위치 [mm]
        /// </summary>
        public double SplZ_Wait;
        /// <summary>
        /// 스핀들축 휠 베이스로 툴세터 감지되는 포지션값 [mm]
        /// </summary>
        public double Spl_WhlBaseValue;

        /// <summary>
        /// 스핀들축 휠 교체 포지션 [mm]
        /// </summary>
        public double SplZ_WhlChange;

        /// <summary>
        /// 프로브 Z축 대기위치 (업위치) [mm]
        /// </summary>
        public double PrbZ_Wait;
        /// <summary>
        /// 프로브 Z축 다운위치 (측정위치) [mm]
        /// </summary>
        public double PrbZ_Down;

        /// <summary>
        /// 드레셔 Z축 대기위치 (다운위치/측정위치) [mm]
        /// </summary>
        public double DrsZ_Wait;
        /// <summary>
        /// 드레셔 Z축 상승위치 (드레싱위치) [mm]
        /// </summary>
        public double DrsZ_Up;



        /// <summary>
        /// 프로브로 핀 측정한 측정값 [mm]
        /// </summary>
        public double Val_Pin2Prb;
        /// <summary>
        /// 프로브로 테이블 측정한 측정값 [mm]
        /// </summary>
        public double Val_Tbl2Prb;
        /// <summary>
        /// 드레셔 베이스를 측정한 프로브 값 [mm]
        /// </summary>
        public double Val_DrsBase2Prb;


        //// Vision 부분 추가

        ///// <summary>
        ///// Vision Y축 촬상 횟수 [Count]
        ///// </summary>
        //public double Val_VisionCountY;

        ///// <summary>
        ///// Vision X축 촬상 횟수 [Count]
        ///// </summary>
        //public double Val_VisionCountX;


        ///// <summary>
        ///// Vision Y축 촬상 위치별 이동 간격 [mm]
        ///// </summary>
        //public double Val_VisionPitchY;

        ///// <summary>
        ///// Vision X축 촬상 위치별 이동 간격 [mm]
        ///// </summary>
        //public double Val_VisionPitchX;


    }

    public static class PosBase
    {
        private static readonly string _path = Paths.CONFIG + "position_base.dat";

        public static List<BaseSetup> Grinds { get; set; } = new List<BaseSetup>();

        public static void Initialize()
        {
            for (int i = 0; i < Globals.STAGE_COUNT; i++)
            {
                Grinds.Add(new BaseSetup());
            }
        }

        public static void Save()
        {
            var json = new JsonFileSerializer<List<BaseSetup>>();
            json.Save(_path, Grinds);
        }

        public static void Load()
        {
            if (!File.Exists(_path))
            {
                Save();
                return;
            }

            var json = new JsonFileSerializer<List<BaseSetup>>();
            var loaded = json.Load(_path);
            if (loaded != null && loaded.Count > 0)
            {
                Grinds.CopyFromDeep(loaded);
            }
            else
            {
                Initialize();
            }
        }

        /// <summary>
        /// 프로브가 핀에 위치하는 테이블 포지션 값 [mm]
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static double GetPos_Pin2Prb(int num)
        {
            return SwMath.Add(Grinds[num].Tbl_Ts2Prb, Grinds[num].Dim_Ts2Pin);
        }

        /// <summary>
        /// 테이블 센터에 프로브가 위치하는 포지션 계산 [mm]
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static double GetPos_Tbl2Prb(int num)
        {
            return SwMath.Add(Grinds[num].Tbl_Ts2Prb, Grinds[num].Dim_Ts2TblCenter);
        }

        /// <summary> 
        /// 테이블 센터에 레이저가 위치하는 포지션 계산 [mm]
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static double GetPos_Tbl2Lsr(int num)
        {
            return SwMath.Add(Grinds[num].Tbl_Ts2Lsr, Grinds[num].Dim_Ts2TblCenter);
        }

        /// <summary>
        /// 레이저와 프로브의 거리 [mm]
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static double GetVal_Prb2Lsr(int num)
        {
            return SwMath.Sub(Grinds[num].Tbl_Ts2Prb, Grinds[num].Tbl_Ts2Lsr);
        }
    }
}
