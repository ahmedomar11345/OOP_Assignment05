using OOP_Assignment05.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment05.Classes
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount(string name) : base(name) { }
        public override double CalculateDiscount(double price, int quantity)
        {
            if(price < 0 || quantity < 0) return 0;
            if (quantity <= 1)
                return 0;
            return (price / 2) * (quantity / 2);
            
        }
    }
}
