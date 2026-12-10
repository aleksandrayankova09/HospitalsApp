using Bolnitsa.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolnitsa.Data
{
    internal class HospitalContext:DbContext
    {
        //suzdavame tablicite
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Hospital> Hospitals { get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)//catalog = Hospital
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Hospital;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
        }
    }
}
