using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolnitsa.Models
{
    internal class Hospital
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get;set; }
        public int Rooms { get; set; }
        public Patient? Patient { get; set; } //pravim vruzkata
        public List<Patient> patients { get; set; } = new();
    }
}
