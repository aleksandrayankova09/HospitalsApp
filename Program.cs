using Bolnitsa.Data;
using Bolnitsa.Models;
using Microsoft.EntityFrameworkCore;

namespace Bolnitsa
{
    internal class Program
    {
        static void AddHospital(Hospital hospitals)
        {
            HospitalContext context = new HospitalContext();
            Console.WriteLine("Enter a name of a hospital");
            hospitals.Name = Console.ReadLine();
            Console.WriteLine($"Enter how many rooms for {hospitals.Name}");
            hospitals.Rooms = int.Parse(Console.ReadLine());
            context.Hospitals.Add(hospitals);
            context.SaveChanges();
        }
        static void AddPatient(Patient patient, int hospitalId)
        {

        }
        static void Main(string[] args)
        {
            HospitalContext context = new HospitalContext();

            Hospital hospitals = new Hospital();
            AddHospital(hospitals);

            //pacient
            var hospitalID = context.Hospitals.Find(1);
/*
            if (hospitalID != null)
            {
                Patient patient = new Patient();
                Console.WriteLine("Enter a name for the patient");
                patient.Name = Console.ReadLine();
                Console.WriteLine("Enter a diagnose for the patient");
                patient.Diagnose = Console.ReadLine();
                patient.Hospital = hospitalID;
                context.Patients.Add(patient);
                context.SaveChanges();
            }*/
            //pechatane
            var hospital = context.Hospitals
                .Include(hospitals => hospitals.Patients)
                .FirstOrDefault(hospitals => hospitals.Id == 1);
            foreach (var item in hospitals.Patients)
            {
                Console.WriteLine($"{item.Name} is with diagnose {item.Diagnose}");
            }

            //obnovqvane
            var patient = context.Patients.Find(2);
            /*if (patient != null)
            {
                Console.WriteLine("Enter a diagnose for the patient");
                patient.Diagnose = Console.ReadLine();
                context.SaveChanges();
            }
            foreach (var item in hospitals.Patients)
            {
                Console.WriteLine($"{item.Name} is with diagnose {item.Diagnose}");
            }*/
            if (patient != null)
            {
                context.Patients.Remove(patient);
                context.SaveChanges();
                Console.WriteLine("Patient is deleted");
            }

        }
    }
}