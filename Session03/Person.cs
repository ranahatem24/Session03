using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session03
{
    internal class Person
    {
         public int Id { get; set; }
         public string? Name { get; set; }
        public override string ToString()
        {
            return $"Id={Id}:: Name={Name}";
        }
    }
}
