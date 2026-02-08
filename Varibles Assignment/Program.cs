namespace Varibles_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Curtis Apfelbeck

            // Part 1
            int room, graduationYear;
            double price;
            string courseName, myName;

            room = 29;
            price = 2.99;
            courseName = "Computer Science";

            Console.WriteLine("This is room #" + room);
            Console.WriteLine("The price is $" + price);
            Console.WriteLine("I am learning a bit about " + courseName + "!");
            Console.WriteLine();
            
            // Part 2
            graduationYear = 2027;
            myName = "Curtis Apfelbeck";

            Console.WriteLine("My name is " + myName + " and I'll graduate in " + graduationYear);
            Console.WriteLine();

            // Part 3
            double radius = 3;
            const double PI = Math.PI;
            double area = PI * radius * radius;

            Console.WriteLine("The area of circle that has a radius of 5cm rounded to 1 decimal place is " + Math.Round(area, 1));
            Console.WriteLine("The area of circle that has a radius of 5cm rounded to 2 decimal places is " + Math.Round(area, 2));
            Console.WriteLine();

            // Part 4
            double A = 3;
            double B = 4;
            double squaredSides = (A * A) + (B * B);
            double C = Math.Sqrt(squaredSides);

            Console.WriteLine("A tringle has a side A = 3 and side B = 4 and the value of side C is unknown but by doing Pythagorean Theorem it equals " + C);

        }
    }
}
