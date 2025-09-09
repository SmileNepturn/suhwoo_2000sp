using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.IO
{
    public interface IIoManager
    {
        Dictionary<int, IoSetting> IoMap { get; }
        List<IoSetting> InList { get; }
        List<IoSetting> OutList { get; }
        List<string> AiList{ get; }
        Dictionary<int, AnSetting> AnMap{ get; }
        void SaveAnalog();
        void LoadAnalog();
        string Open();
        string Close();
        bool Get(int addr);
        bool Get(int hwByte, int bit, bool isIn = true);
        byte[] GetBytes(int hwByte, int size, bool isIn = true);
        double GetAnalog(int addr, int unit = 2);
        void Set(int addr);
        void Set(int addr, bool value);
        void Set(int hwByte, int bit, bool isIn);
        void Set(int hwByte, int bit, bool value, bool isIn);
        Task PulseOut(int addr, int durationMs);
    }
}
