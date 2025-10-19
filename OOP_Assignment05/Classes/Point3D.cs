using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment05.Classes
{
    internal class Point3D : ICloneable , IComparable<Point3D>
    {
        public double X {  get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Point3D() : this(0, 0, 0) { }

        public Point3D(double x, double y) : this(x, y, 0) { }
        
        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public static Point3D ReadPoint(string name)
        {
            double x , y , z ;
            bool isParsed;
            Console.WriteLine($"\nEnter Coordinates For {name}:");
            do
            {
                Console.Write("Enter X : ");
                isParsed = double.TryParse(Console.ReadLine(), out x);
                if (!isParsed)
                {
                    Console.WriteLine("Invalid Input! Enter a Valid Number.  ");
                }
            } while (!isParsed);
            do
            {
                Console.Write("Enter Y : ");
                isParsed = double.TryParse(Console.ReadLine(), out y);
                if (!isParsed)
                {
                    Console.WriteLine("Invalid Input! Enter a Valid Number.  ");
                }
            } while (!isParsed);
            do
            {
                Console.Write("Enter Z : ");
                isParsed = double.TryParse(Console.ReadLine(), out z);
                if (!isParsed)
                {
                    Console.WriteLine("Invalid Input! Enter a Valid Number.  ");
                }
            } while (!isParsed);

            return new Point3D (x,y,z);
        }

        public static bool operator == (Point3D left, Point3D right) { 
            
             if(ReferenceEquals(left, right)) return true;
             if(ReferenceEquals(left,null) || ReferenceEquals(right,null)) return false;
            return (left.X == right.X && left.Y == right.Y && left.Z == right.Z);
        }

        public static bool operator != (Point3D left , Point3D right) { return !(left == right); }
        public object Clone()
        {
            return new Point3D()
            {
                X = this.X,
                Y = this.Y,
                Z = this.Z
            };
        }

        public int CompareTo(Point3D? other)
        {
            if (this.X > other?.X && this.Y > other?.Y)
                return 1;
            else if (this.X < other?.X && this.Y < other?.Y)
                return -1;
            else return 0;
        }
    }
}
