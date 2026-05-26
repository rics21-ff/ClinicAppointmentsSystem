
using System;
using System.IO;

namespace ClinicAppointmentsSystem
{
    public class AuditLogger
    {
        private string logPath = @"Data\audit.txt";

        public void Log(string action, string details)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                          + " | " + action + " | " + details;

            File.AppendAllText(logPath, line + Environment.NewLine);
        }
    }
}
