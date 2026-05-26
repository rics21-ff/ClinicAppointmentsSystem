
using System;

namespace ClinicAppointmentsSystem
{
    public class AppointmentRecord
    {
        public string RecordId { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string AppointmentDate { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
        public string Checksum { get; set; }

        public override string ToString()
        {
            return RecordId + "|" + PatientName + "|" + DoctorName + "|" +
                   AppointmentDate + "|" + Reason + "|" +
                   CreatedAt.ToString("s") + "|" +
                   UpdatedAt.ToString("s") + "|" +
                   IsActive + "|" + Checksum;
        }

        public static AppointmentRecord FromString(string line)
        {
            string[] parts = line.Split('|');

            if (parts.Length != 9)
                return null;

            AppointmentRecord record = new AppointmentRecord();
            record.RecordId = parts[0];
            record.PatientName = parts[1];
            record.DoctorName = parts[2];
            record.AppointmentDate = parts[3];
            record.Reason = parts[4];
            record.CreatedAt = DateTime.Parse(parts[5]);
            record.UpdatedAt = DateTime.Parse(parts[6]);
            record.IsActive = bool.Parse(parts[7]);
            record.Checksum = parts[8];

            return record;
        }
    }
}
