using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25.Files
{
    public class Strip
    {
        public string Name = "";
        public DateTime StartTime;
        public DateTime FinishTime;

        public List<TPadGrdParameter> PadParas = new List<TPadGrdParameter>();
    }
}
