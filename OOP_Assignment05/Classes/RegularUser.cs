using OOP_Assignment05.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment05.Classes
{
    internal class RegularUser : User
    {
        public RegularUser(string name):base (name) { }
        public override Discount GetDiscount()
        {
            return new PercentageDiscount("Regular User", 5);
        }
    }
}
