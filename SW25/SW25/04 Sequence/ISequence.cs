using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25.Sequence
{
    interface ISequence
    {
        EState State { get; }

        EErr PreCheck(EManual manual);
        void Start(EManual seq = EManual.NONE);
        /// <summary>
        /// 동작을 정지하는 함수.
        /// 현재 수행중인 동작이 끝나면 정지 예정.
        /// </summary>
        void Stop();
        void Reset();
        void Run();
    }
}
