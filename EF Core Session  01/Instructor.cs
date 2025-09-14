using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Session__01
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Bouns { get; set; }
        public decimal Salary { get; set; }
        public string Adress { get; set; }
        public decimal HourRate { get; set; }

        // Foreign Key
        public int Dept_ID { get; set; }
        public Department Department { get; set; }

        // Navigation
        public ICollection<Course_Inst> Course_Insts { get; set; }
    }
}
