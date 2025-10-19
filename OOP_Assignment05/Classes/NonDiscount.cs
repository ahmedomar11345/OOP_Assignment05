using OOP_Assignment05.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment05.Classes
{
    internal class NonDiscount : Discount
    {
        public NonDiscount(string name) : base(name) { }
        public override double CalculateDiscount(double price, int quantity)
        {
            return 0;
        }
    }
}
