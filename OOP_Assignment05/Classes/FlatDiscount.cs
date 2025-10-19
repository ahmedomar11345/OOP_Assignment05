using OOP_Assignment05.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment05.Classes
{
    internal class FlatDiscount : Discount
    {
        public double FloatAmount { get; set; }

        public FlatDiscount(string name ,double amount) : base(name)
        {
            FloatAmount = amount;
        }
        public override double CalculateDiscount(double price, int quantity)
        {
            if(price < 0 || quantity < 0) return 0;
            return FloatAmount * Math.Min(quantity, 1);
        }
    }
}
