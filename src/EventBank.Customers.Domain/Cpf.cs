namespace EventBank.Customers.Domain;

public sealed record Cpf
{
    private const int Length = 11;

    private Cpf(string digits) => Digits = digits;

    public string Digits { get; }

    public string Formatted => $"{Digits[..3]}.{Digits[3..6]}.{Digits[6..9]}-{Digits[9..]}";

    public static Cpf Parse(string? value)
    {
        var digits = new string((value ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
        if (digits.Length != Length || digits.Distinct().Count() == 1 || !HasValidCheckDigits(digits))
        {
            throw CustomerErrors.InvalidCpf();
        }

        return new Cpf(digits);
    }

    internal static Cpf Restore(string digits) => new(digits);

    public override string ToString() => Formatted;

    private static bool HasValidCheckDigits(string digits) =>
        CheckDigit(digits, 9) == digits[9] - '0' && CheckDigit(digits, 10) == digits[10] - '0';

    private static int CheckDigit(string digits, int count)
    {
        var sum = 0;
        for (var index = 0; index < count; index++)
        {
            sum += (digits[index] - '0') * (count + 1 - index);
        }

        var remainder = sum * 10 % 11;
        return remainder == 10 ? 0 : remainder;
    }
}
