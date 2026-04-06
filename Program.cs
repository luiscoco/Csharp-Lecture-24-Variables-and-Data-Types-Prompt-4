using System;

class Program
{
    static void Main(string[] args)
    {
        // int: Commonly used for whole numbers, such as counting items or indexing arrays.
        int age = 25;
        Console.WriteLine($"Age: {age}");

        // double: Commonly used for floating-point numbers with double precision, such as scientific calculations or measurements.
        double pi = 3.14159;
        Console.WriteLine($"Pi: {pi}");

        // float: Commonly used for single-precision floating-point numbers, often in graphics or when memory is a concern.
        float temperature = 98.6f;
        Console.WriteLine($"Temperature: {temperature}");

        // decimal: Commonly used for financial calculations requiring high precision, like currency amounts.
        decimal price = 19.99m;
        Console.WriteLine($"Price: {price}");

        // bool: Commonly used for true/false values, such as flags or conditional checks.
        bool isStudent = true;
        Console.WriteLine($"Is Student: {isStudent}");

        // char: Commonly used for single characters, such as representing letters or symbols.
        char grade = 'A';
        Console.WriteLine($"Grade: {grade}");

        // string: Commonly used for sequences of characters, such as names, messages, or text data.
        string name = "Alice";
        Console.WriteLine($"Name: {name}");
    }
}