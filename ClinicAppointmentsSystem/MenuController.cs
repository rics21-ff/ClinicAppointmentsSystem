
using System;
using System.Collections.Generic;

namespace ClinicAppointmentsSystem
{
    public class MenuController
    {
        private FileRepository repository = new FileRepository();
        private ValidationComponent validator = new ValidationComponent();
        private AuditLogger logger = new AuditLogger();
        private ReportGenerator reportGenerator = new ReportGenerator();

        public void Run()
        {
            repository.InitializeStorage();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== CLINIC APPOINTMENTS SYSTEM ====");
                Console.WriteLine("1. Add Record");
                Console.WriteLine("2. View Records");
                Console.WriteLine("3. Update Record");
                Console.WriteLine("4. Soft Delete Record");
                Console.WriteLine("5. Generate Report");
                Console.WriteLine("6. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddRecord();
                            break;
                        case "2":
                            ViewRecords();
                            break;
                        case "3":
                            UpdateRecord();
                            break;
                        case "4":
                            DeleteRecord();
                            break;
                        case "5":
                            GenerateReport();
                            break;
                        case "6":
                            return;
                        default:
                            Console.WriteLine("Invalid choice.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    logger.Log("ERROR", ex.Message);
                    Console.WriteLine("Error: " + ex.Message);
                    Pause();
                }
            }
        }

        private void AddRecord()
        {
            AppointmentRecord record = new AppointmentRecord();

            Console.Write("Patient Name: ");
            record.PatientName = Console.ReadLine();

            Console.Write("Doctor Name: ");
            record.DoctorName = Console.ReadLine();

            Console.Write("Appointment Date: ");
            record.AppointmentDate = Console.ReadLine();

            Console.Write("Reason: ");
            record.Reason = Console.ReadLine();

            if (!validator.ValidateInput(record.PatientName) ||
                !validator.ValidateInput(record.DoctorName))
            {
                Console.WriteLine("Invalid input.");
                Pause();
                return;
            }

            record.RecordId = repository.GenerateId();
            record.CreatedAt = DateTime.Now;
            record.UpdatedAt = DateTime.Now;
            record.IsActive = true;
            record.Checksum = repository.GenerateChecksum(record);

            List<AppointmentRecord> records = repository.GetAll();
            records.Add(record);
            repository.SaveAll(records);

            logger.Log("ADD", "Added record " + record.RecordId);

            Console.WriteLine("Record added successfully.");
            Pause();
        }

        private void ViewRecords()
        {
            List<AppointmentRecord> records = repository.GetAll();

            Console.Write("Search Patient Name (leave blank for all): ");
            string search = Console.ReadLine();

            foreach (AppointmentRecord record in records)
            {
                if (record.IsActive)
                {
                    if (string.IsNullOrWhiteSpace(search) ||
                        record.PatientName.ToLower().Contains(search.ToLower()))
                    {
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("ID: " + record.RecordId);
                        Console.WriteLine("Patient: " + record.PatientName);
                        Console.WriteLine("Doctor: " + record.DoctorName);
                        Console.WriteLine("Date: " + record.AppointmentDate);
                        Console.WriteLine("Reason: " + record.Reason);
                    }
                }
            }

            logger.Log("READ", "Viewed records");
            Pause();
        }

        private void UpdateRecord()
        {
            List<AppointmentRecord> records = repository.GetAll();

            Console.Write("Enter Record ID: ");
            string id = Console.ReadLine();

            foreach (AppointmentRecord record in records)
            {
                if (record.RecordId == id)
                {
                    Console.Write("New Patient Name: ");
                    record.PatientName = Console.ReadLine();

                    Console.Write("New Doctor Name: ");
                    record.DoctorName = Console.ReadLine();

                    record.UpdatedAt = DateTime.Now;
                    record.Checksum = repository.GenerateChecksum(record);

                    repository.SaveAll(records);

                    logger.Log("UPDATE", "Updated record " + id);

                    Console.WriteLine("Updated successfully.");
                    Pause();
                    return;
                }
            }

            Console.WriteLine("Record not found.");
            Pause();
        }

        private void DeleteRecord()
        {
            List<AppointmentRecord> records = repository.GetAll();

            Console.Write("Enter Record ID: ");
            string id = Console.ReadLine();

            foreach (AppointmentRecord record in records)
            {
                if (record.RecordId == id)
                {
                    record.IsActive = false;
                    record.UpdatedAt = DateTime.Now;

                    repository.SaveAll(records);

                    logger.Log("DELETE", "Soft deleted record " + id);

                    Console.WriteLine("Record soft deleted.");
                    Pause();
                    return;
                }
            }

            Console.WriteLine("Record not found.");
            Pause();
        }

        private void GenerateReport()
        {
            List<AppointmentRecord> records = repository.GetAll();

            reportGenerator.GenerateActiveAppointmentsReport(records);

            logger.Log("REPORT", "Generated report");

            Console.WriteLine("Report generated in Data/report.txt");
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
