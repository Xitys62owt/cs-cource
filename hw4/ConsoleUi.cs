using System.Globalization;

namespace TaskHub;

public static class ConsoleUi
{
    private static readonly object SyncRoot = new();
    private static readonly string[] SupportedDateFormats =
    {
        "dd.MM.yyyy HH:mm",
        "dd.MM.yyyy",
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd"
    };

    public static void WriteHeader(string text)
    {
        lock (SyncRoot)
        {
            Console.Clear();
            Console.WriteLine($"=== {text} ===");
            Console.WriteLine();
        }
    }

    public static void WriteLine(string message = "")
    {
        lock (SyncRoot)
        {
            Console.WriteLine(message);
        }
    }

    public static void WriteSuccess(string message) => WriteColored(message, ConsoleColor.Green);

    public static void WriteError(string message) => WriteColored(message, ConsoleColor.Red);

    public static void WriteNotification(string message) => WriteColored(message, ConsoleColor.Yellow);

    public static void WriteTasks(IReadOnlyList<TaskItem> tasks, string title)
    {
        lock (SyncRoot)
        {
            Console.WriteLine();
            Console.WriteLine(title);
            Console.WriteLine(new string('-', title.Length));

            if (tasks.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            for (var index = 0; index < tasks.Count; index++)
            {
                var task = tasks[index];
                var overdueMark = task.IsOverdue ? " | OVERDUE" : string.Empty;

                Console.WriteLine(
                    $"[{index + 1}] {task.Title} | {task.Status} | {task.Priority} | дедлайн: {task.Deadline:dd.MM.yyyy HH:mm}{overdueMark}");
                Console.WriteLine($"    {task.Description}");
            }
        }
    }

    public static string PromptNonEmpty(string label)
    {
        while (true)
        {
            var input = PromptRaw($"{label}: ");
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            WriteError("Значение не должно быть пустым.");
        }
    }

    public static string PromptOptional(string label)
    {
        return PromptRaw($"{label}: ").Trim();
    }

    public static int PromptInt(string label, int minValue, int maxValue)
    {
        while (true)
        {
            var input = PromptRaw($"{label} [{minValue}-{maxValue}]: ");
            if (int.TryParse(input, out var value) && value >= minValue && value <= maxValue)
            {
                return value;
            }

            WriteError("Введите корректный номер.");
        }
    }

    public static bool AskYesNo(string label)
    {
        while (true)
        {
            var input = PromptRaw($"{label} (y/n): ");
            if (string.Equals(input, "y", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(input, "n", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            WriteError("Введите y или n.");
        }
    }

    public static TEnum PromptEnum<TEnum>(string label) where TEnum : struct, Enum
    {
        var values = Enum.GetValues<TEnum>();

        while (true)
        {
            WriteLine(label + ":");
            for (var index = 0; index < values.Length; index++)
            {
                WriteLine($"{index + 1}. {values[index]}");
            }

            var input = PromptRaw("Введите номер: ");
            if (int.TryParse(input, out var selectedIndex) && selectedIndex >= 1 && selectedIndex <= values.Length)
            {
                return values[selectedIndex - 1];
            }

            WriteError("Введите корректный номер.");
        }
    }

    public static DateTime PromptDateTime(string label)
    {
        while (true)
        {
            var input = PromptRaw($"{label}: ");
            if (DateTime.TryParseExact(
                    input,
                    SupportedDateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces,
                    out var parsedDate))
            {
                return parsedDate;
            }

            if (DateTime.TryParse(input, out parsedDate))
            {
                return parsedDate;
            }

            WriteError("Некорректная дата. Пример: 25.05.2026 18:30");
        }
    }

    public static string PromptPath(string label, string defaultValue)
    {
        var input = PromptRaw($"{label} (Enter = {defaultValue}): ");
        return string.IsNullOrWhiteSpace(input) ? defaultValue : input.Trim();
    }

    public static void Pause()
    {
        PromptRaw("Нажмите Enter, чтобы продолжить...");
        WriteLine();
    }

    private static string PromptRaw(string label)
    {
        lock (SyncRoot)
        {
            Console.Write(label);
            return Console.ReadLine() ?? string.Empty;
        }
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        lock (SyncRoot)
        {
            var currentColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = currentColor;
        }
    }
}
