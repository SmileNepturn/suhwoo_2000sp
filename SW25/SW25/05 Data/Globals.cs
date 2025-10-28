using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public static class Globals
    {
        public static readonly string SWVERSION = "Ver 0.0.0.0";        // Program Version


        public static readonly string NONE = "NONE";

        /// <summary>
        /// 장비의 Stage 갯수
        /// </summary>
        public static readonly int STAGE_COUNT = 2;

        // Stage 상수값 정의
        public static readonly int STAGE_1 = 0;         // Stage 1
        public static readonly int STAGE_2 = 1;         // Stage 2

        //Recipe Stage
        public static int Number = 0;
        public static int Number_Grind;
        public static int Number_Probe;
        public static int Number_Laser;

        /// <summary>
        /// 그라인딩 파라메터 갯수 (0은 에어컷)
        /// </summary>
        public static readonly int GRINDING_PARA_COUNT = 2;
        /// <summary>
        /// 드레싱 파라메터 갯수 (0은 에어컷)
        /// </summary>
        public static readonly int DRESSING_PARA_COUNT = 5;
        /// <summary>
        /// 테이블 그라인딩 파라메터 갯수 (0은 에어컷)
        /// </summary>
        public static readonly int TGRINDING_PARA_COUNT = 5;
        /// <summary>
        /// PAD 옵션 설정
        /// </summary>
        public static readonly int PAD_OPTION = 1;

        public static readonly int LASER_HEAD_COUNT = 3;

        //public static Color[] COLOR_GL = new Color[2] { Color.LightGray, Color.Lime };
        //public static Color[] COLOR_GR = new Color[2] { Color.LightGray, Color.Red };
        public static Color[] COLOR_POINT = new Color[3] { Color.Red, Color.Orange, Color.Purple };
        public static Color[] COLOR_LEVEL = new Color[3] { Color.White, Color.Orange, Color.Firebrick };





        public static Dictionary<bool, Color> COLOR_GL = new Dictionary<bool, Color>
        {
            { false, Color.White },
            { true, Color.LightGreen },
        };

        public static Dictionary<bool, Color> COLOR_GR = new Dictionary<bool, Color>
        {
            { false, Color.White },
            { true, Color.LightCoral },
        };


        ////////////////////////
        public static int nGem_ConnStatus = 0;          //1: Connected, 2 Disconnected
        public static int nGem_ControlStatus = 0;       //1: Remote, 2: Local, 3: Offline  


    }
}
