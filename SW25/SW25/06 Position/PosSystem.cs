using SwUtil;
using SwUtil.Files;
using System.Collections.Generic;
using System.IO;

namespace SW25
{
    public class TSPosStage
    {
        public double Tbl_Wait;
        public double Tbl_CleanS;
        public double Tbl_CleanE;
        public double Tbl_GrdS;
        public double Tbl_GrdE;
        public double Tbl_DrsS;
        public double Tbl_DrsE;

        //public double Tbl_OriginIpg;

        public double Prb_Wait;

        public double SplZ_Wait;
        public double SplZ_Able;

        public double PrbZ_Wait;
        public double PrbZ_Down;

        public double DrsZ_Wait;
        public double DrsZ_Up;
    }

    public static class PosSystem
    {
        private static readonly string _path = Paths.CONFIG + "position_sys.dat";
        private static readonly double LSR_OFFSET = 10;

        public static List<TSPosStage> Grinds = new List<TSPosStage>();

        public static void Initialize()
        {
            for (int i = 0; i < Globals.GRIND_COUNT; i++)
            {
                Grinds.Add(new TSPosStage());
            }
        }

        public static void Save()
        {
            var json = new JsonFileSerializer<List<TSPosStage>>();
            json.Save(_path, Grinds);
        }

        public static void Load()
        {
            if (!File.Exists(_path))
            {
                Save();
                return;
            }

            var json = new JsonFileSerializer<List<TSPosStage>>();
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
            return SwMath.Add(PosBase.Grinds[grind].Tbl_Ts2Prb, PosBase.Grinds[grind].Dim_Ts2DrsCenter);
        }

        /// <summary>
        /// 휠 측정을 위한 테이블 측정 위치
        /// </summary>
        /// <param name="grind"></param>
        /// <returns></returns>
        public static double GetTblPos_WhlInsp(int grind, bool isPad = false)
        {
            var whl = isPad ? Data.Grind[grind].Pad : Data.Grind[grind].Wheel;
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
