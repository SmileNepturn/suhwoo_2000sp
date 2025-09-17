using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwComponent
{
    [Flags]
    public enum CornerOption
    {
        None = 0,
        TopLeft = 1,
        TopRight = 2,
        BottomRight = 4,
        BottomLeft = 8,
        All = TopLeft | TopRight | BottomRight | BottomLeft,
        Left = TopLeft | BottomLeft,
        Right = TopRight | BottomRight,
        Top = TopLeft | TopRight,
        Bottom = BottomLeft | BottomRight,
        TLeft_BRight = TopLeft | BottomRight,
        TRight_BLeft = TopRight | BottomLeft,
    }

    public enum CornerMode
    {
        None,
        Round,
        Bevel
    }
}
