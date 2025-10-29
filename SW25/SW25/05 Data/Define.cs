using SW25.Files;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public enum ELevel
    {
        OPERATOR = 0,
        ENGINEER = 1,
        MASTER = 2,
    }

    public enum EToolChangeState
    {
        FAIL = -1,
        NONE = 0,
        PASS = 1,
    }

    public enum EPoint
    {
        DF = 0,
        L_Before = 1,
        Onepoint = 2,
        SecondPoint = 3,
        L_After = 4,
        R_Before = 5,
        R_After = 6,
    }


    // Barcode 및 IV Vision 동작 상태
    public enum EVisionResult
    {
        NONE = 0,               // 아무런 동작을 하지 않는 초기상태
        Run,                    // 동작 중
        OK,                     // 정상 동작 완료
        NG,                     // 불량 발생
    }

    // Picker 2의 Sponge를 이용한 Clean 작업 종류
    public enum ESpongeType
    {
        Picker = 0,
        Strip = 1,
    }
}
