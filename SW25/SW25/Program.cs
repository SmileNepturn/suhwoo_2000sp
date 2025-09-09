using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25
{
    static class Program
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppDomain.CurrentDomain.AssemblyResolve += (s, e) =>
            {
                var asmName = new AssemblyName(e.Name).Name + ".dll";
                var probePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_dll", asmName);
                return File.Exists(probePath) ? Assembly.LoadFrom(probePath) : null;
            };

            Paths.Initialize();

            Application.Run(new FmMain());
        }
    }
}
