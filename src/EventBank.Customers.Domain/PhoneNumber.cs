namespace EventBank.Customers.Domain;

public sealed record PhoneNumber
{
    private PhoneNumber(string digits) => Digits = digits;

    public string Digits { get; }

    public static PhoneNumber Parse(string? value)
    {
        var digits = new string((value ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
        if (digits.StartsWith("55", StringComparison.Ordinal) && digits.Length > 11)
        {
            digits = digits[2..];
        }

        if (digits.Length is < 10 or > 11 || digits[0] == '0')
        {
            throw CustomerErrors.InvalidPhone();
        }

        return new PhoneNumber(digits);
    }

    internal static PhoneNumber Restore(string digits) => new(digits);

    public override string ToString() => Digits;
}
