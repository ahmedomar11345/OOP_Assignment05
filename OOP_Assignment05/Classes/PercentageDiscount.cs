using OOP_Assignment05.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment05.Classes
{
    internal class PercentageDiscount : Discount
    {
        public double  Percentage {  get; set; }

        public PercentageDiscount(string name, double percentage) : base(name) {
            Percentage = percentage;
        }
            
        
        public override double CalculateDiscount(double price, int quantity)
        {
            if (price < 0 || quantity < 0) return 0;
            return price * quantity * (Percentage / 100);
        }
    }
}
