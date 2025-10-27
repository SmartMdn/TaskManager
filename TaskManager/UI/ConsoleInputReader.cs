using TaskManager.Common;
using TaskManager.Helpers;

namespace TaskManager.UI;

public class ConsoleInputReader
{
    public string? ReadLine() => Console.ReadLine();

    public bool TryReadId(out int id)
    {
        return InputValidator.TryParseId(ReadLine(), out id);
    }

    public bool ReadConfirmation()
    {
        return InputValidator.IsConfirmation(ReadLine());
    }

    public (string? title, string description) ReadTaskInput()
    {
        Console.Write("Введите название задачи: ");
        var title = ReadLine();

        Console.Write("Введите описание задачи: ");
        var description = ReadLine() ?? string.Empty;

        return (title, description);
    }

    public void WaitForKey()
    {
        Console.WriteLine($"\n{Constants.Messages.PressKeyToContinue}");
        Console.ReadKey();
    }
}
