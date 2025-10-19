using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment05.Abstraction
{
    #region Part 01
    internal abstract class Discount
    {
        public string Name { get; set; }

        public Discount(string name)
        {
            Name = name;
        }

        public abstract double CalculateDiscount(double price, int quantity);
    } 
    #endregion


}
