using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwUtil;
using SwUtil.Files;

namespace SW25.Files
{
    public class Wheel
    {
        /// <summary>
        /// 휠의 이름
        /// </summary>
        public string Name{ get; private set; }
        /// <summary>
        /// 휠의 시리얼 번호
        /// </summary>
        public string Serial { get; set; }
        /// <summary>
        /// 횔의 외경 지름 [mm]
        /// </summary>
        public double Outer { get; set; }
        /// <summary>
        /// 휠의 팁넓이 [mm]
        /// </summary>
        public double TipWidth { get; set; }
        /// <summary>
        /// 패드 팁 길이 관리를 위한 측정 [mm]
        /// </summary>
        public double RefPosition { get; set; }
        /// <summary>
        /// 패드 팁 길이 관리를 위한 측정 [mm]
        /// </summary>
        public double RefTip { get; set; }
        /// <summary>
        /// 휠 팁의 두께 현재값 [mm]
        /// </summary>
        public double TipThk => TipThkList.DefaultIfEmpty(0).Max();
        /// <summary>
        /// 휠 팁의 두께 이전값 [mm]
        /// </summary>
        public double TipThkPre { get; private set; } = 0;
        /// <summary>
        /// 휠 팁의 두께 이전값 - 현재값 [mm]
        /// </summary>
        public double TipThkLoss { get; private set; } = 0;
        /// <summary>
        /// 휠 측정시 측정된 포지션(Z축)들의 리스트 [mm]
        /// </summary>
        public List<double> TipPosList { get; private set; } = new List<double>();
        /// <summary>
        /// 휠 측정시 포지션 기준으로 계산된 팁 두께의 리스트 [mm]
        /// </summary>
        public List<double> TipThkList { get; private set; } = new List<double>();
        /// <summary>
        /// 드레셔 외경 크기 [mm]
        /// </summary>
        public double DrsOuter { get; private set; }
        /// <summary>
        /// 드레셔 두께 현재값 [mm]
        /// </summary>
        public double DrsThk { get; private set; }
        /// <summary>
        /// 드레셔 두께 이전값 [mm]
        /// </summary>
        public double DrsThkPre { get; private set; }
        /// <summary>
        /// 드레셔 두께 이전값 - 현재값 [mm]
        /// </summary>
        public double DrsThkLoss{ get; private set; }

        /// <summary>
        /// 초기 드레싱 파라메터
        /// 0:에어컷  1~:드레싱 스탭
        /// </summary>
        public GrindParm[] ParmInit = new GrindParm[Globals.DRESSING_PARA_COUNT];
        /// <summary>
        /// 드레싱 주기별 드레싱 파라메터
        /// /// 0:에어컷  1~:드레싱 스탭
        /// </summary>
        public GrindParm[] ParmPrd = new GrindParm[Globals.DRESSING_PARA_COUNT];

        public Wheel()
        {
            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                ParmInit[i] = new GrindParm();
                ParmPrd[i] = new GrindParm();
            }
        }

        /// <summary>
        /// 신규 휠 파일 작성시 
        /// </summary>
        /// <param name="name"></param>
        public void New(string name)
        {
            Name = name;
            Save();
        }

        /// <summary>
        /// 휠 파일 저장
        /// </summary>
        public void Save()
        {
            string path = $"{Paths.WHEEL}\\{Name}.whl";
            var json = new JsonFileSerializer<Wheel>();
            json.Save(path, this);
        }

        /// <summary>
        /// 휠 파일 불러오기
        /// </summary>
        /// <param name="name"></param>
        public void Load(string name)
        {
            string path = $"{Paths.WHEEL}\\{name}.whl";
            var serializer = new JsonFileSerializer<Wheel>();
            var loaded = serializer.Load(path);
            this.CopyFieldsAndPropertiesFrom(loaded); // 자동 복사
        }

        /// <summary>
        /// 휠 측정시작전 데이터 초기화
        /// </summary>
        public void Initial()
        {
            TipThkPre = TipThk;
            TipPosList = new List<double>();
            TipThkList = new List<double>();
        }

        /// <summary>
        /// 휠 측정시 휠팁 포지션 등록 (일반 휠 전용)
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="whlBase"></param>
        public void AddWhl(double pos, double whlBase)
        {
            TipPosList.Add(pos);
            // 테이블 그라인딩용 휠은 휠 베이스에 서 빼서 팁 두꼐 관리
            double tip = SwMath.Sub(pos, whlBase);
            TipThkList.Add(tip);
            TipThkLoss = SwMath.Sub(TipThkPre, TipThk);
        }

        /// <summary>
        /// 패드 측정시 패드팁 포지션 등록 (패드 전용)
        /// </summary>
        /// <param name="pos"></param>
        public void AddPad(double pos)
        {
            TipPosList.Add(pos);
            // 최초 기준 측정 포지셔에서 현재 포지션 빼줌
            double tip = SwMath.Sub(pos, RefPosition);
            // 최초포지션과의 차이를 이용하여 최초 두께에서 빼줌
            tip = SwMath.Sub(RefTip, tip);
            TipThkList.Add(tip);
            TipThkLoss = SwMath.Sub(TipThkPre, TipThk);
        }

        public void AddWhlDrs(double prb, double drsBase, double drsCover)
        {
            DrsThkPre = DrsThk;            
            double temp = SwMath.Sub(prb, drsBase);
            DrsThk = SwMath.Sub(temp, drsCover);
            DrsThkLoss = SwMath.Sub(DrsThkPre, DrsThk);
        }

        public void AddPadDrs(double prb)
        {
            DrsThkPre = DrsThk;
            DrsThk = prb;
        }
    }
}
