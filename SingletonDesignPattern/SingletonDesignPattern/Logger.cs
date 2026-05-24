using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonDesignPattern
{
    sealed class Logger
    {
        
       
        private static readonly Lazy<Logger> _instance =new Lazy<Logger>(() => new Logger());
        private readonly string _logFilePath;
        private Logger() { _logFilePath = "AppLog.txt"; }


        public static Logger Instance
        {
            get { return _instance.Value; }
        }

        // Logging method
        public void Log(string message)
        {
            string logMessage =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

            File.AppendAllText(
                _logFilePath,
                logMessage + Environment.NewLine
            );

            Console.WriteLine(logMessage);
        }
    }
}
