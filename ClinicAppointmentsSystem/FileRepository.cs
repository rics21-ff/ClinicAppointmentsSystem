
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ClinicAppointmentsSystem
{
    public class FileRepository
    {
        private string dataFolder = "Data";
        private string dataFile = @"Data\appointments.txt";

        public void InitializeStorage()
        {
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            if (!File.Exists(dataFile))
            {
                File.Create(dataFile).Close();
            }

            if (!File.Exists(@"Data\audit.txt"))
            {
                File.Create(@"Data\audit.txt").Close();
            }
        }

        public List<AppointmentRecord> GetAll()
        {
            List<AppointmentRecord> records = new List<AppointmentRecord>();

            string[] lines = File.ReadAllLines(dataFile);

            foreach (string line in lines)
            {
                try
                {
                    AppointmentRecord record = AppointmentRecord.FromString(line);

                    if (record != null)
                    {
                        records.Add(record);
                    }
                }
                catch
                {
                }
            }

            return records;
        }

        public void SaveAll(List<AppointmentRecord> records)
        {
            List<string> lines = new List<string>();

            foreach (AppointmentRecord record in records)
            {
                lines.Add(record.ToString());
            }

            File.WriteAllLines(dataFile, lines.ToArray());
        }

        public string GenerateId()
        {
            return "APP-" + DateTime.Now.Ticks.ToString();
        }

        public string GenerateChecksum(AppointmentRecord record)
        {
            string raw = record.RecordId + record.PatientName +
                         record.DoctorName + record.AppointmentDate +
                         record.Reason;

            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(raw);
            byte[] hash = md5.ComputeHash(inputBytes);

            StringBuilder sb = new StringBuilder();

            foreach (byte b in hash)
            {
                sb.Append(b.ToString("X2"));
            }

            return sb.ToString();
        }
    }
}
