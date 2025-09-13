using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace entity_frame_work.Airplane.Data_Annotations
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public DateTime Hiring_Date { get; set; }

        [Column("Ins_Id")]
        public int InstructorId { get; set; }
    }
}
