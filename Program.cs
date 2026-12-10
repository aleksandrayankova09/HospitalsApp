using Bolnitsa.Data;
using Bolnitsa.Models;

namespace Bolnitsa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new HospitalContext();

            //dobavqne
            Hospital hospitals = new Hospital()
            {
                Name = "TestHospital",
                Rooms = 500
            };
            context.Hospitals.Add(hospitals);
            
            context.SaveChanges();

            //pacient
            Patient patient = new Patient();
            patient.Name = "Test";
            patient.Diagnose = "Zapek";
            patient.HospitalsId = hospitals.Id;
            context.Patients.Add(patient);
            context.SaveChanges();
            //pechatane



        }
    }
}