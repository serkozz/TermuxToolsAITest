using System.Security.Cryptography;
using System.Text;

namespace TermuxTools.Services;

[Flags]
public enum CharacterSets
{
    None = 0,
    Digits = 1 << 0,
    Lowercase = 1 << 1,
    Uppercase = 1 << 2,
    Special = 1 << 3,
    Hex = 1 << 4,
    AllAlphaNumeric = Digits | Lowercase | Uppercase,
    All = Digits | Lowercase | Uppercase | Special
}

public static class RandomGeneratorService
{
    private const string DigitsChars = "0123456789";
    private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
    private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string SpecialChars = "!@#$%^&*()-_=+[]{}|;:,.<>?";
    private const string HexChars = "0123456789ABCDEF";

    public static string Generate(int length, CharacterSets sets)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Длина последовательности должна быть больше 0.");
        }

        var poolBuilder = new StringBuilder();

        if (sets.HasFlag(CharacterSets.Hex))
        {
            poolBuilder.Append(HexChars);
        }
        else
        {
            if (sets.HasFlag(CharacterSets.Digits)) poolBuilder.Append(DigitsChars);
            if (sets.HasFlag(CharacterSets.Lowercase)) poolBuilder.Append(LowercaseChars);
            if (sets.HasFlag(CharacterSets.Uppercase)) poolBuilder.Append(UppercaseChars);
            if (sets.HasFlag(CharacterSets.Special)) poolBuilder.Append(SpecialChars);
        }

        string charPool = poolBuilder.ToString();
        if (string.IsNullOrEmpty(charPool))
        {
            charPool = DigitsChars + LowercaseChars + UppercaseChars;
        }

        var result = new StringBuilder(length);
        for (int i = 0; i < length; i++)
        {
            int index = RandomNumberGenerator.GetInt32(charPool.Length);
            result.Append(charPool[index]);
        }

        return result.ToString();
    }

    public static string GenerateGuid(bool withHyphens = true, bool uppercase = false)
    {
        var guid = Guid.NewGuid();
        string format = withHyphens ? "D" : "N";
        string result = guid.ToString(format);
        return uppercase ? result.ToUpperInvariant() : result;
    }

    public static string GenerateHexBytes(int byteCount, bool uppercase = true)
    {
        if (byteCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(byteCount), "Количество байт должно быть больше 0.");
        }

        byte[] bytes = RandomNumberGenerator.GetBytes(byteCount);
        string hex = Convert.ToHexString(bytes);
        return uppercase ? hex : hex.ToLowerInvariant();
    }
}
