using System.Threading;
using System.Threading.Tasks;

namespace SwTools.Motion
{
    public interface IAxis
    {
        /// <summary>
        /// 축 번호 모션 제이기에서 사용되는 아이디 (하드웨어 아이디)
        /// </summary>
        int AxisNo{ get; }

        /// <summary>
        /// 축에서 최종적으로 발생한 오류 내용
        /// </summary>
        string LastError { set; get; }

        // 사용여부 ?
        double TargetPos { set; get; }          // 이동하고자 하는 Target 위치


        // EAx와 호환을 위한 축 index
        int AxisID { set; get; }

        /// <summary>
        /// 정지
        /// </summary>
        void Stop();
        /// <summary>
        /// 긴급 정지
        /// </summary>
        void EStop();
        /// <summary>
        /// 이름 조회
        /// </summary>
        /// <returns></returns>
        string GetName();
        /// <summary>
        /// 사용유무 조회
        /// </summary>
        /// <returns></returns>
        bool GetUse();
        /// <summary>
        /// 서보 상태 조회
        /// </summary>
        /// <returns></returns>
        bool GetServo();
        /// <summary>
        /// 알람 여부 조회
        /// </summary>
        /// <returns></returns>
        bool GetAlarm();
        /// <summary>
        /// In Position 상태 조회
        /// </summary>
        /// <returns></returns>
        bool GetInPos();
        /// <summary>
        /// 현재 동작 유무 조회
        /// </summary>
        /// <returns></returns>
        bool GetBusy();
        /// <summary>
        /// 홈 센서 감지 유무 조회
        /// </summary>
        /// <returns></returns>
        bool GetHomeSensor();
        /// <summary>
        /// 홈돈 상태 조회
        /// </summary>
        /// <returns></returns>
        bool GetHomeDone();
        /// <summary>
        /// NOT 센서 감지 유무 조회
        /// </summary>
        /// <returns></returns>
        bool GetNOT();
        /// <summary>
        /// POT 센서 감지 유무 조회
        /// </summary>
        /// <returns></returns>
        bool GetPOT();
        /// <summary>
        /// 커맨드 포지션 조회 [mm]
        /// </summary>
        /// <returns></returns>
        double GetCmd();
        /// <summary>
        /// 엔코더 포지션 조회 [mm]
        /// </summary>
        /// <returns></returns>
        double GetEnc();
        /// <summary>
        /// 엔코더 값이 일정 범위 내에 들어오는지 파악
        /// </summary>
        /// <param name="value">기준값</param>
        /// <param name="range">±range 값으로 판단</param>
        /// <returns>true:범위안에 들어옴  fasle:범위를 벗어남</returns>
        bool GetEncRange(double value, double range);
        /// <summary>
        /// 현재 속도 조회 [mm/s]
        /// </summary>
        /// <returns></returns>
        double GetVel();
        /// <summary>
        /// 현재 부하량 조회 [%]
        /// </summary>
        /// <returns></returns>
        double GetLoad();

        double GetError();
        /// <summary>
        /// 서보 제어 
        /// </summary>
        /// <param name="val">true:On false:Off</param>
        /// <returns></returns>
        bool SetServo(bool val);
        /// <summary>
        /// 알람 클리어
        /// </summary>
        /// <returns></returns>
        bool SetClear();
        /// <summary>
        /// 홈돈 상태 제어
        /// </summary>
        /// <param name="val"></param>
        /// <returns></returns>
        bool SetHomeDone(bool val);
        /// <summary>
        /// Absolute타입에서 현재위치 홈으로 지정
        /// </summary>
        /// <returns></returns>
        Task<bool> SetHome(CancellationToken ct);
        /// <summary>
        /// 절대 위치 이동 명령
        /// </summary>
        /// <param name="pos">이동할 포지션 [mm]</param>
        /// <param name="vel">이동할 속도 [mm/s]</param>
        /// <param name="acc">가속도 구간 시간 [ms]</param>
        /// <param name="dec">감속도 구간 시간 [ms]</param>
        /// <returns></returns>
        string MoveAbs(double pos, double vel, double acc, double dec);
        /// <summary>
        /// 셋팅된 고속으로 절대 위치 이동 명령
        /// </summary>
        /// <param name="pos">이동할 포지션 [mm]</param>
        /// <returns></returns>
        string MoveAbsF(double pos);
        /// <summary>
        /// 셋팅전 저속으로 절대 위치 이동 명령
        /// </summary>
        /// <param name="pos">이동할 포지션 [mm]</param>
        /// <returns></returns>
        string MoveAbsS(double pos);
        /// <summary>
        /// 상대 위치 이동 명령
        /// </summary>
        /// <param name="step">이동할 거리 [mm]</param>
        /// <param name="vel">이동할 속도 [mm/s]</param>
        /// <param name="acc">가속도 구간 시간 [ms]</param>
        /// <param name="dec">감속도 구간 시간 [ms]</param>
        /// <returns></returns>
        string MoveRel(double step, double vel, double acc, double dec);
        /// <summary>
        /// 셋팅된 고속으로 상대 위치 이동 명령
        /// </summary>
        /// <param name="step">이동할 거리 [mm]</param>
        /// <returns></returns>
        string MoveRelF(double step);
        /// <summary>
        /// 셋팅된 저속으로 상대 위치 이동 명령
        /// </summary>
        /// <param name="step">이동할 거리 [mm]</param>
        /// <returns></returns>
        string MoveRelS(double step);

        string Jog(double vel, double acc);
        string JogF(bool isReverse = false);
        string JogS(bool isReverse = false);

        string OverVelocity(double vel);
        string OverPosition(double pos);

        string Home();
        string HomeCancel();

        string Pause();

        string Resume();

        /// <summary>
        /// 모션 이동전 체크 사항
        /// </summary>
        /// <param name="isHome">홈동작 파악 여부</param>
        /// <param name="isLimit">리밋 센서 파악 여부</param>
        /// <param name="isFwd">진행방향 true:Positive  false:Negative</param>
        /// <returns></returns>
        string IsReady(bool isHome, bool isLimit, bool isFwd);

        bool IsStop();
        bool IsStop(double pos);

        bool IsInpos(double pos);

        bool IsAbnormalStop(double pos);
    }
}
