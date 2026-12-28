using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        List<string> history = new List<string>();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(">_ NothingOrNo Labs // ConsoleCalc");
        Console.ResetColor();
        Console.WriteLine("Commands: +  -  *  /  |  history  |  clear  |  exit\n");

        while (true)
        {
            Console.Write("> ");
            string line = Console.ReadLine();
            if (line == null)
                break;

            line = line.Trim();
            if (line.Length == 0)
                continue;

            if (line.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            if (line.Equals("clear", StringComparison.OrdinalIgnoreCase))
            {
                Console.Clear();
                continue;
            }

            if (line.Equals("history", StringComparison.OrdinalIgnoreCase))
            {
                if (history.Count == 0)
                    Console.WriteLine("(no calculations yet)");
                else
                    foreach (string entry in history)
                        Console.WriteLine(entry);
                continue;
            }

            string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            double a, b;
            if (parts.Length != 3 ||
                !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out a) ||
                !double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out b))
            {
                Console.WriteLine("Format: <num> <+|-|*|/> <num>  (example: 12.5 * 4)");
                continue;
            }

            string op = parts[1];
            double result;

            switch (op)
            {
                case "+":
                    result = a + b;
                    break;
                case "-":
                    result = a - b;
                    break;
                case "*":
                    result = a * b;
                    break;
                case "/":
                    if (b == 0)
                    {
                        Console.WriteLine("Error: division by zero.");
                        continue;
                    }
                    result = a / b;
                    break;
                default:
                    Console.WriteLine("Unknown operator '" + op + "'. Use +, -, *, or /.");
                    continue;
            }

            string formatted =
                a.ToString(CultureInfo.InvariantCulture) + " " +
                op + " " +
                b.ToString(CultureInfo.InvariantCulture) + " = " +
                result.ToString(CultureInfo.InvariantCulture);

            history.Add(formatted);
            Console.WriteLine(formatted);
        }
    }
}
