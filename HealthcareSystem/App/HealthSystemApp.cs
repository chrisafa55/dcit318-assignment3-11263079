using System;
using System.Collections.Generic;
using System.Linq;
using HealthcareSystem.Models;
using HealthcareSystem.Repositories;

namespace HealthcareSystem.App
{
    public class HealthSystemApp
    {
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();

        // Key = PatientId, Value = List<Prescription>
        private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
            // Add patients
            _patientRepo.Add(new Patient(1, "Ama Opoku", 34, "Female"));
            _patientRepo.Add(new Patient(2, "Kwame Mensah", 45, "Male"));
            _patientRepo.Add(new Patient(3, "Esi Adjei", 29, "Female"));

            // Add prescriptions (PatientIds must match patients above)
            _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin 500mg", DateTime.Parse("2025-07-01")));
            _prescriptionRepo.Add(new Prescription(2, 1, "Paracetamol 500mg", DateTime.Parse("2025-07-03")));
            _prescriptionRepo.Add(new Prescription(3, 2, "Metformin 500mg", DateTime.Parse("2025-06-25")));
            _prescriptionRepo.Add(new Prescription(4, 3, "Ibuprofen 200mg", DateTime.Parse("2025-07-10")));
            _prescriptionRepo.Add(new Prescription(5, 2, "Atorvastatin 10mg", DateTime.Parse("2025-07-12")));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap.Clear();

            foreach (var p in _prescriptionRepo.GetAll())
            {
                if (!_prescriptionMap.TryGetValue(p.PatientId, out var list))
                {
                    list = new List<Prescription>();
                    _prescriptionMap[p.PatientId] = list;
                }
                list.Add(p);
            }
        }

        // f.e. wrapper to fetch from map
        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.TryGetValue(patientId, out var list) ? new List<Prescription>(list) : new List<Prescription>();
        }

        public void PrintAllPatients()
        {
            var all = _patientRepo.GetAll();
            Console.WriteLine("All Patients:");
            foreach (var p in all) Console.WriteLine(p);
        }

        public void PrintPrescriptionsForPatient(int patientId)
        {
            var patient = _patientRepo.GetById(p => p.Id == patientId);
            if (patient == null)
            {
                Console.WriteLine($"No patient found with Id {patientId}");
                return;
            }

            Console.WriteLine($"\nPrescriptions for {patient.Name} (Id={patientId}):");
            var prescriptions = GetPrescriptionsByPatientId(patientId);
            if (!prescriptions.Any())
            {
                Console.WriteLine("  (No prescriptions found)");
                return;
            }

            foreach (var rx in prescriptions)
                Console.WriteLine("  " + rx);
        }
    }
}
