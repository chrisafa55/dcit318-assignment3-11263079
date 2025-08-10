using System;
using HealthcareSystem.App;

namespace HealthcareSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var app = new HealthSystemApp();

            // i. Seed data
            app.SeedData();

            // ii. Build prescription map
            app.BuildPrescriptionMap();

            // iii. Print all patients
            app.PrintAllPatients();

            // iv. Select one patient id and display prescriptions
            Console.WriteLine("\nEnter a patient Id to view prescriptions (e.g., 1):");
            if (int.TryParse(Console.ReadLine(), out var id))
            {
                app.PrintPrescriptionsForPatient(id);
            }
            else
            {
                // fallback: demonstrate for patient 2
                Console.WriteLine("Invalid input — showing prescriptions for patient Id = 2 as example.");
                app.PrintPrescriptionsForPatient(2);
            }
        }
    }
}
