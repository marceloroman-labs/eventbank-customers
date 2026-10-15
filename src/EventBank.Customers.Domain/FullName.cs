namespace EventBank.Customers.Domain;

public sealed record FullName
{
    public const int MaxLength = 120;

    private FullName(string value) => Value = value;

    public string Value { get; }

    public static FullName Parse(string? value)
    {
        var parts = (value ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var normalized = string.Join(' ', parts);
        if (parts.Length < 2 || parts.Any(part => part.Length < 2) || normalized.Length > MaxLength)
        {
            throw CustomerErrors.InvalidName();
        }

        return new FullName(normalized);
    }

    internal static FullName Restore(string value) => new(value);

    public override string ToString() => Value;
}
