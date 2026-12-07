using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace BattleSystemLog
{

    // Singleton Logger
    public class Logger
    {
        private static Logger instance;
        private static readonly string logPath = "log.txt";

        private Logger() { }

        public static Logger GetInstance()
        {
            if (instance == null)
                instance = new Logger();
            return instance;
        }

        public void Log(string message)
        {
            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + "\n";
            File.AppendAllText(logPath, entry);
        }
    }
}
