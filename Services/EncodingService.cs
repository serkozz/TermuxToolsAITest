using System.Text;

namespace TermuxTools.Services;

public static class EncodingService
{
    static EncodingService()
    {
        // Регистрируем провайдер кодировок для поддержки Windows-1251, KOI8-R и прочих кодовых страниц
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public static readonly IReadOnlyDictionary<string, string> SupportedEncodings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["UTF-8"] = "utf-8",
        ["Windows-1251"] = "windows-1251",
        ["ASCII"] = "us-ascii",
        ["ISO-8859-1 (Latin-1)"] = "iso-8859-1",
        ["UTF-16 LE (Unicode)"] = "utf-16",
        ["UTF-16 BE"] = "utf-16BE",
        ["KOI8-R"] = "koi8-r"
    };

    public static Encoding GetEncoding(string nameOrWebName)
    {
        try
        {
            return Encoding.GetEncoding(nameOrWebName);
        }
        catch (ArgumentException)
        {
            throw new ArgumentException($"Кодировка '{nameOrWebName}' не поддерживается.");
        }
    }

    public static string Base64Encode(string input, Encoding? encoding = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        encoding ??= Encoding.UTF8;
        byte[] bytes = encoding.GetBytes(input);
        return Convert.ToBase64String(bytes);
    }

    public static string Base64Decode(string input, Encoding? encoding = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        encoding ??= Encoding.UTF8;
        byte[] bytes = Convert.FromBase64String(input.Trim());
        return encoding.GetString(bytes);
    }

    public static string ConvertEncoding(string text, Encoding sourceEncoding, Encoding targetEncoding)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(sourceEncoding);
        ArgumentNullException.ThrowIfNull(targetEncoding);

        byte[] sourceBytes = sourceEncoding.GetBytes(text);
        byte[] targetBytes = Encoding.Convert(sourceEncoding, targetEncoding, sourceBytes);
        return targetEncoding.GetString(targetBytes);
    }

    public static string ChangeEncodingInterpretation(string text, Encoding fromEncoding, Encoding toEncoding)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(fromEncoding);
        ArgumentNullException.ThrowIfNull(toEncoding);

        // Интерпретирует байты текста из одной кодовой страницы в другую (исправление "кракозябр")
        byte[] rawBytes = fromEncoding.GetBytes(text);
        return toEncoding.GetString(rawBytes);
    }
}
