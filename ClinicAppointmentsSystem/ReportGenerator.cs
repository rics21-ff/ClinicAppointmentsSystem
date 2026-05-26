
using System;
using System.Collections.Generic;
using System.IO;

namespace ClinicAppointmentsSystem
{
    public class ReportGenerator
    {
        public void GenerateActiveAppointmentsReport(List<AppointmentRecord> records)
        {
            string reportPath = @"Data\report.txt";

            using (StreamWriter writer = new StreamWriter(reportPath))
            {
                writer.WriteLine("ACTIVE APPOINTMENTS REPORT");
                writer.WriteLine("Generated: " + DateTime.Now);
                writer.WriteLine("----------------------------------");

                foreach (AppointmentRecord record in records)
                {
                    if (record.IsActive)
                    {
                        writer.WriteLine("Record ID: " + record.RecordId);
                        writer.WriteLine("Patient: " + record.PatientName);
                        writer.WriteLine("Doctor: " + record.DoctorName);
                        writer.WriteLine("Date: " + record.AppointmentDate);
                        writer.WriteLine("Reason: " + record.Reason);
                        writer.WriteLine("----------------------------------");
                    }
                }
            }
        }
    }
}
