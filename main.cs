namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Fizz();
            //   Percent();
            //Add();
            Temperature();
        }

        //static void Fizz()
        //{
        //    Console.Write("Write the number between 1 and 100 -> ");
        //    int a = Convert.ToInt32(Console.ReadLine());
        //    if (a >=1  && a <= 100)
        //    {
        //        if ((a % 3 == 0) && (a % 5 == 0))
        //        {
        //            Console.WriteLine("FizzBuzz");
        //        }
        //        else if (a % 3 == 0)
        //        {
        //            Console.WriteLine("Fizz");
        //        }
        //        else if (a % 5 == 0)
        //        {
        //            Console.WriteLine("Buzz");
        //        }
        //        else if(a % 3 != 0 && a % 5 != 0)
        //        {
        //            Console.WriteLine($"{a}");
        //        }
        //    }

        //    else
        //    {
        //        Console.WriteLine("Wrong number");

        //    }
        //}

        //static void Percent()
        //{
        //    Console.WriteLine("Write the number between 1 and 100 -> ");
        //    int n = Convert.ToInt32(Console.ReadLine());

        //    if (n >= 1 && n <= 100)
        //    {
        //        Console.WriteLine("Write the percent -> ");
        //        int percent = Convert.ToInt32(Console.ReadLine());
        //        double result = (n * percent) / 100.0;
        //        Console.WriteLine($"The {percent}% of {n} is {result}");

        //    }
        //    else
        //    {
        //        Console.WriteLine("Wrong number");

        //    }
        //}

        //static void Add() {
        //    Console.WriteLine("Write four numbers by entering them one by one:");
        //    string n1 = Console.ReadLine();
        //    string n2 = Console.ReadLine();
        //    string n3 = Console.ReadLine();
        //    string n4 = Console.ReadLine();
        //    string sum = Convert.ToString(n1) + Convert.ToString(n2) + Convert.ToString(n3) + Convert.ToString(n4);
        //    Console.WriteLine($"The sum of the four numbers is {sum}");
        //}

        static void Temperature()
        {
            Console.WriteLine("Choose the conversion type:");
            Console.WriteLine("1. Celsius to Fahrenheit");
            Console.WriteLine("2. Fahrenheit to Celsius");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("Write the temperature in Celsius -> ");
                double celsius = Convert.ToDouble(Console.ReadLine());
                double fahrenheit = (celsius * 9 / 5) + 32;
                Console.WriteLine($"The temperature in Fahrenheit is {fahrenheit}");
            }
            else if (choice == 2)
            {
                Console.WriteLine("Write the temperature in Fahrenheit -> ");
                double fahrenheit = Convert.ToDouble(Console.ReadLine());
                double celsius = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"The temperature in Celsius is {celsius}");
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }
        }
    }
}
