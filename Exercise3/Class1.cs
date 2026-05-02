using System;
using System.Collections.Generic;
using System.Text;

namespace Bài_tập.Exercise_2
{
    internal class Class1
    {
        private static void Main(string[] args)
        {
            //1. Calculator (+ - * /)
            Console.WriteLine("=== Bai 1 ===");
            Console.Write("Enter first number: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /): ");
            char op = Convert.ToChar(Console.ReadLine());

            Console.Write("Enter second number: ");
            double b = Convert.ToDouble(Console.ReadLine());

            double result = 0;

            if (op == '+') result = a + b;
            else if (op == '-') result = a - b;
            else if (op == '*') result = a * b;
            else if (op == '/') result = a / b;
            else Console.WriteLine("Invalid operator");

            Console.WriteLine("Result = " + result);


            //2. x = y^2 + 2y + 1
            Console.WriteLine("\n=== Bai 2 ===");
            for (int y = -5; y <= 5; y++)
            {
                int x = y * y + 2 * y + 1;
                Console.WriteLine("y = " + y + " => x = " + x);
            }


            //3. Speed (km/h and miles/h)
            Console.WriteLine("\n=== Bai 3 ===");
            Console.Write("Distance (km): ");
            double distance = Convert.ToDouble(Console.ReadLine());

            Console.Write("Hours: ");
            int h = Convert.ToInt32(Console.ReadLine());

            Console.Write("Minutes: ");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.Write("Seconds: ");
            int s = Convert.ToInt32(Console.ReadLine());

            double time = h + m / 60.0 + s / 3600.0;

            double speedKm = distance / time;
            double speedMiles = speedKm * 0.621371;

            Console.WriteLine("Speed = " + speedKm + " km/h");
            Console.WriteLine("Speed = " + speedMiles + " miles/h");


            //4. Sphere (surface & volume)
            Console.WriteLine("\n=== Bai 4 ===");
            Console.Write("Enter radius: ");
            double r = Convert.ToDouble(Console.ReadLine());

            double surface = 4 * Math.PI * r * r;
            double volume = 4.0 / 3 * Math.PI * r * r * r;

            Console.WriteLine("Surface = " + surface);
            Console.WriteLine("Volume = " + volume);


            //5. Check character
            Console.WriteLine("\n=== Bai 5 ===");
            Console.Write("Enter a character: ");
            char c = Convert.ToChar(Console.ReadLine());

            if (char.IsDigit(c))
            {
                Console.WriteLine("It is a digit");
            }
            else if ("aeiouAEIOU".Contains(c))
            {
                Console.WriteLine("It is a vowel");
            }
            else
            {
                Console.WriteLine("Other symbol");
            }


        }
    }
}
