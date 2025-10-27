using TaskManager.Common;

namespace TaskManager.Helpers;

public static class InputValidator
{
    public static bool TryParseId(string? input, out int id)
    {
        return int.TryParse(input, out id) && id > 0;
    }

    public static bool IsConfirmation(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var normalizedInput = input.Trim().ToLower();
        return Array.Exists(Constants.UserInput.YesResponses, response => response == normalizedInput);
    }

    public static bool IsValidTitle(string? title)
    {
        return !string.IsNullOrWhiteSpace(title) && title.Length <= Constants.Database.TitleMaxLength;
    }
}
