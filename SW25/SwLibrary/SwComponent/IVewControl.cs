using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwComponent
{
    public interface IViewControl
    {
        void Open();
        void Close();
        void Release();

        void OnTick();

        void Get();

        void Set();
    }
}
