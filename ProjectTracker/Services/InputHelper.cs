using System;
using System.Globalization;

namespace ProjectTracker.Services;

public static class InputHelper
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value)) return value;
            Console.WriteLine("Введите целое число.");
        }
    }

    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = (Console.ReadLine() ?? "").Trim();
            if (text.Length > 0) return text;
            Console.WriteLine("Поле не может быть пустым.");
        }
    }

    public static DateTime ReadDeadline()
    {
        while (true)
        {
            string text = ReadText("Дедлайн (дд.мм.гггг): ");
            if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
                Console.WriteLine("Неверный формат даты.");
            else if (date < DateTime.Today)
                Console.WriteLine("Дедлайн не может быть в прошлом.");
            else
                return date;
        }
    }

    public static T ReadEnum<T>(string title) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();
        Console.WriteLine(title);
        for (int i = 0; i < values.Length; i++)
            Console.WriteLine($"  {i + 1} - {values[i]}");

        while (true)
        {
            int number = ReadInt("Номер: ");
            if (number >= 1 && number <= values.Length) return values[number - 1];
            Console.WriteLine("Такого варианта нет.");
        }
    }
}