using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Session__01
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int Ins_ID { get; set; }
        public Instructor Instructor { get; set; }

        public DateTime HiringDate { get; set; }

        public ICollection<Student> Students { get; set; }
    }
}
