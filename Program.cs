using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input) || input.Length == 1)
        {
            Console.WriteLine("Result: " + input);
        }
        else
        {
            // Convert to char array
            char[] chars = input.ToCharArray();

            // Swap first and last characters
            char temp = chars[0];
            chars[0] = chars[chars.Length - 1];
            chars[chars.Length - 1] = temp;

            // Convert back to string
            string result = new string(chars);

            Console.WriteLine("Result: " + result);
        }
    }
}

