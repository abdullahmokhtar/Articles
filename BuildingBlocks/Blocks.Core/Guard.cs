using Blocks.Exceptions;

namespace Blocks.Core;

public static class Guard
{
    public static void ThrowIfNullOrWhitespace(string value)
        => ArgumentException.ThrowIfNullOrWhiteSpace(value);

    public static void ThrowIfNotEqual<T>(T value, T other) where T : IEquatable<T>
    => ArgumentOutOfRangeException.ThrowIfNotEqual(value, other);

    public static T AgainstNull<T>(T value, string parmeterName)
        => value ?? throw new ArgumentNullException(parmeterName, $"value can not be null: {parmeterName}.");

    public static void ThrowIfFalse(this bool condition, string message = "Condition must be true.")
    {
        if (!condition)
            throw new ArgumentException(message);
    }

    public static T NotFound<T>(T? value) where T : class
        => value ?? throw new NotFoundException($"{typeof(T).Name} not found.");

}
