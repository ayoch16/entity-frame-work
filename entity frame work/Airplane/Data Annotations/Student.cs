using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace entity_frame_work.Airplane.Data_Annotations
{
    internal class Student
    {

        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string? FName { get; set; }

        [Required, MaxLength(50)]
        public string? LName { get; set; }

        public int Age { get; set; }
        public string? Address { get; set; }

        [Column("Dep_Id")]
        public int DepartmentId { get; set; }
    }
}
