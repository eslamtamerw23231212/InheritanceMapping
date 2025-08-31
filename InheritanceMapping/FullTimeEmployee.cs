using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceMapping
{
    public class FullTimeEmployee:Employee
    {
        public decimal HourRate { get; set; }
        public int CountofHours { get; set; }
    }
}
