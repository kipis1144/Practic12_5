using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Practic12_5
{
    internal class Settings
    {
        private static readonly string path = "*/Config.json";
        
        internal static void ShowInfo() {
            Console.WriteLine(path);
        }
    }
}
