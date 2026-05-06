using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Temperature calculator - convert between Celsius and Fahrenheit");
        Console.WriteLine("Select one of the options below, C or F: ");
        Console.WriteLine("C - if you want to convert temperature from Celsius to Fahrenheit ");
        Console.WriteLine("F - if you want to convert the temperature from Fahrenheit to Celsius ");

        Console.Write("Select one of the options above:  ");
        string choice = Console.ReadLine().ToUpper();

        if (choice == "C")
        {
            Console.Write("Enter your temperature in degrees Celsius: ");
            double temp_Celcjusza = double.Parse(Console.ReadLine());
            double temp_Farenheita = (temp_Celcjusza * 1.8) + 32;
            Console.WriteLine($"The temperature in degrees Celsius is: {temp_Celcjusza}, and in degrees Fahrenheit it is: {temp_Farenheita}");

        }
        else if (choice == "F")
        {
            Console.Write("Enter your temperature in Fahrenheit: ");
            double temp_Farenheita = double.Parse(Console.ReadLine());
            double temp_Celcjusza = (temp_Farenheita - 32) / 1.8;
            Console.WriteLine($"The temperature in degrees Fahrenheit is: {temp_Farenheita}, and in degrees Celsius it is: {temp_Celcjusza}");

        }
        else
        {
            Console.WriteLine("Incorrect selection");
        }
    }
}
