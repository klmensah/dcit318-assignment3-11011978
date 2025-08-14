using System;
using System.Collections.Generic;

namespace HospitalApp
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // initialized
        public string Gender { get; set; } = string.Empty; // initialized
    }

    public class Prescription
    {
        public int PatientId { get; set; }
        public string MedicineName { get; set; } = string.Empty; // initialized
        public string Dosage { get; set; } = string.Empty; // initialized
    }

    public class Repository
    {
        public List<Patient> Patients { get; set; }
        public List<Prescription> Prescriptions { get; set; }

        public Repository()
        {
            Patients = new List<Patient>
            {
                new Patient { Id = 1, Name = "Ama Manu", Gender = "Female" },
                new Patient { Id = 2, Name = "Kofi Adoma", Gender = "Male" },
                new Patient { Id = 3, Name = "Atta Amankwa", Gender = "Male" },
                new Patient { Id = 4, Name = "Afua Amevi", Gender = "Female" }
            };

            Prescriptions = new List<Prescription>
            {
                new Prescription { PatientId = 1, MedicineName = "Paracetamol", Dosage = "500mg Twice Daily" },
                new Prescription { PatientId = 2, MedicineName = "Amoxicillin", Dosage = "250mg Three Times Daily" },
                new Prescription { PatientId = 3, MedicineName = "Ibuprofen", Dosage = "400mg Twice Daily" },
                new Prescription { PatientId = 4, MedicineName = "Cetirizine", Dosage = "10mg Once Daily" }
            };
        }
    }

    public class HospitalApp
    {
        private Repository _repository;

        public HospitalApp()
        {
            _repository = new Repository();
        }

        public void DisplayAllPatients()
        {
            Console.WriteLine("Patient List:");
            foreach (var patient in _repository.Patients)
            {
                Console.WriteLine($"ID: {patient.Id}, Name: {patient.Name}, Gender: {patient.Gender}");
            }
        }

        public void DisplayPrescriptionsForPatient(int patientId)
        {
            var patient = _repository.Patients.Find(p => p.Id == patientId);

            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;
            }

            Console.WriteLine($"\nPrescriptions for {patient.Name}:");
            foreach (var prescription in _repository.Prescriptions)
            {
                if (prescription.PatientId == patientId)
                {
                    Console.WriteLine($"- {prescription.MedicineName}, Dosage: {prescription.Dosage}");
                }
            }
        }
    }

    public static class Program
    {
        public static void Main()
        {
            var app = new HospitalApp();

            app.DisplayAllPatients();

            Console.Write("\nEnter Patient ID to view prescriptions: ");
            if (int.TryParse(Console.ReadLine(), out int patientId))
            {
                app.DisplayPrescriptionsForPatient(patientId);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid numeric ID.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
