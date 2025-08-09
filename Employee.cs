using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Staj2
{
    public class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double Salary { get; set; }
        public double Prim { get; set; }
        public int SellCount { get; set; }
        public string GetInfo()
        {
            return $"{FirstName} {LastName} - Sell Count: {SellCount} - Salary: {Salary} - Prim: {Prim}";
        }

}
    
}
