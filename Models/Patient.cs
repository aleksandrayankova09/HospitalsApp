using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolnitsa.Models
{
    internal class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string Diagnose { get; set; }
        public int HospitalsId {get;set;}
        public Hospital Hospital { get; set; }.
    }
}
