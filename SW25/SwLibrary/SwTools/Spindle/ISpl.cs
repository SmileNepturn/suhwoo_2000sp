using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Spindle
{
    public interface ISpl
    {
        int Number { get; }

        void Stop();

        void EStop();

        string GetName();

        bool GetUse();

        bool GetServo();

        bool SetServo(bool val);

        bool GetAlarm();

        bool GetBusy();

        int GetVel();
        /// <summary>
        /// 모터의 정격전류 비율 [%]
        /// </summary>
        /// <returns></returns>
        double GetLoad();

        /// <summary>
        /// 모터의 전류값 [A]
        /// </summary>
        /// <returns></returns>
        double GetCurrent();

        bool SetClear();

        Task<string> RunSync(int rpm);

        string Run(int rpm);

        string IsReady();

        bool IsReach(int rpm);

        double GetError();
    }
}
