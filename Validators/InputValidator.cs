using System.Text.RegularExpressions;

namespace LabEquipmentSystem.Validators;

public static class InputValidator
{
    public static bool IsValidEquipmentCode(string code)
    {
        return Regex.IsMatch(code, @"^EQ-\d{3}$", RegexOptions.ECMAScript);
    }

    public static bool IsValidPhoneNumber(string phoneNumber)
    {
        string cleanedNumber = Regex.Replace(phoneNumber, @"[\s-]", "");

        return Regex.IsMatch(cleanedNumber, @"^09\d{8}$", RegexOptions.ECMAScript)
            || Regex.IsMatch(cleanedNumber, @"^\+9639\d{8}$", RegexOptions.ECMAScript);
    }
}
