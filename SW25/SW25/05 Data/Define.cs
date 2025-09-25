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
    };
}
