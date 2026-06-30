public static class ConsoleHelper
{
    public static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }
                
            WriteWarning("Поле не может быть пустым. Попробуйте еще раз.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(Console.ReadLine(), out decimal input) && input >= 0)
            {
                return input;
            }

            WriteWarning("Некорректное значение. Введите неотрицательное число");
        }
    }

    public static int ReadRating(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int input) && input >= 1 && input <= 5)
            {
                return input;
            }

            WriteWarning("Некорректная оценка. Введите целое число от 1 до 5.");
        }
    }

    public static Guid ReadGuid(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (Guid.TryParse(input, out var result))
            {
                return result;
            }

            WriteWarning("Неверный формат ID. Ожидается корректный Guid (например: d3b07384-d113-4956-a5e1-075894744d71).");
        }
    }

    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[УСПЕХ] {message}");
        Console.ResetColor();
    }

    public static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[ПРЕДУПРЕЖДЕНИЕ] {message}");
        Console.ResetColor();
    }

    public static void WriteInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}