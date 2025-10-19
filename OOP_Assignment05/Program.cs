using OOP_Assignment05.Abstraction;
using OOP_Assignment05.Classes;

namespace OOP_Assignment05
{
    internal class Program
    {
        public static void Result(User user , double p, int q)
        {
            Discount discount = user.GetDiscount();
            double totalDiscount = discount.CalculateDiscount(p, q);
            double totalbefore = p * q;
            double finalPrice = totalbefore - totalDiscount;

            Console.WriteLine("\n===== Result =====");
            Console.WriteLine($"User Type: {user.GetType().Name}");
            Console.WriteLine($"Discount Type: {discount.Name}");
            Console.WriteLine($"Total Before Discount: {totalbefore:C}");
            Console.WriteLine($"Discount Amount: {totalDiscount:C}");
            Console.WriteLine($"Final Price: {finalPrice:C}");
        }
        static void Main(string[] args)
        {
            #region First Project
            //Point3D p1 = new Point3D(10,10,10);
            //Console.WriteLine(p1);

            //Point3D p2 = Point3D.ReadPoint("P1");
            //Point3D p3 = Point3D.ReadPoint("P2");
            //if(p2 == p3)
            //{
            //    Console.WriteLine("P2 = P3");
            //}else
            //    Console.WriteLine("P2 != P3");
            //Point3D[] points =
            //{
            //    new Point3D(10,12,10),
            //    new Point3D(5,6,10),
            //    new Point3D(8,8,10),
            //    new Point3D(1,3,10),
            //    new Point3D(6,7,10),
            //    new Point3D(11,12,10),
            //};

            //Array.Sort(points);
            //foreach (Point3D point in points) {
            //    Console.WriteLine(point);
            //}

            #endregion

            #region Second Project

            //double a = 10;
            //double b = 20;
            //Console.WriteLine($"Add = {Maths.Add(a, b)}");
            //Console.WriteLine($"Subtract = {Maths.Subtract(a, b)}");
            //Console.WriteLine($"Multiply = {Maths.Multiply(a, b)}");
            //Console.WriteLine($"Divide = {Maths.Divide(a, b)}");
            #endregion

            #region Third Project
            Console.Write("Please Enter The Type(Regular / Premium / Guest): ");
            string? userType = Console.ReadLine()?.Trim().ToLower();
            User user = userType switch
            {
                "regular" => new RegularUser("Regular User"),
                "premium" => new PremiumUser("Premium User"),
                "guest" => new GuestUser("Guest User"),
                _ => new GuestUser("Gust")

            };
            bool isParsed;
            double price;
            int quantity;
            Console.WriteLine("Enter Product Details: ");
            do
            {
                Console.Write("Price : ");
                isParsed = double.TryParse(Console.ReadLine(), out  price);
                if(!isParsed)
                    Console.WriteLine("Invalid Price! Enter Valid Numeber");
            }while (!isParsed);

            do
            {
                Console.Write("Quantity : ");
                isParsed = int.TryParse(Console.ReadLine(), out  quantity);
                if (!isParsed)
                    Console.WriteLine("Invalid Quantity! Enter Valid Numeber");
            } while (!isParsed);

            Result(user,price,quantity);

            
            #endregion
        }
    }
}
