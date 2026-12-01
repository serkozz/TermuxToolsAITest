using System.CommandLine;
using Spectre.Console;
using TermuxTools.Services;
using TermuxTools.UI;

if (args.Length == 0)
{
    InteractiveMenu.Run();
    return 0;
}

var rootCommand = new RootCommand("TermuxTools - утилиты разработчика для консоли");

ConfigureBase64Commands(rootCommand);
ConfigureEncodingCommands(rootCommand);
ConfigureRandomCommands(rootCommand);

var interactiveCommand = new Command("interactive", "Запустить в интерактивном режиме с меню");
interactiveCommand.SetAction(_ =>
{
    InteractiveMenu.Run();
    return 0;
});
rootCommand.Subcommands.Add(interactiveCommand);

return rootCommand.Parse(args).Invoke();


static void ConfigureBase64Commands(RootCommand rootCommand)
{
    var base64Command = new Command("base64", "Кодирование и декодирование в Base64");

    var b64EncodeCommand = new Command("encode", "Закодировать текст в Base64");
    var textArgToEncode = new Argument<string>("text") { Description = "Текст для кодирования" };
    var encOpt = new Option<string>("--encoding") { Description = "Кодировка текста", DefaultValueFactory = _ => "utf-8" };
    b64EncodeCommand.Arguments.Add(textArgToEncode);
    b64EncodeCommand.Options.Add(encOpt);
    b64EncodeCommand.SetAction(parseResult =>
    {
        var text = parseResult.GetValue(textArgToEncode)!;
        var encodingName = parseResult.GetValue(encOpt)!;
        try
        {
            var encoding = EncodingService.GetEncoding(encodingName);
            Console.WriteLine(EncodingService.Base64Encode(text, encoding));
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка:[/] {Markup.Escape(ex.Message)}");
            return 1;
        }
    });

    var b64DecodeCommand = new Command("decode", "Декодировать строку из Base64");
    var textArgToDecode = new Argument<string>("base64") { Description = "Строка в формате Base64" };
    b64DecodeCommand.Arguments.Add(textArgToDecode);
    b64DecodeCommand.Options.Add(encOpt);
    b64DecodeCommand.SetAction(parseResult =>
    {
        var text = parseResult.GetValue(textArgToDecode)!;
        var encodingName = parseResult.GetValue(encOpt)!;
        try
        {
            var encoding = EncodingService.GetEncoding(encodingName);
            Console.WriteLine(EncodingService.Base64Decode(text, encoding));
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка:[/] {Markup.Escape(ex.Message)}");
            return 1;
        }
    });

    base64Command.Subcommands.Add(b64EncodeCommand);
    base64Command.Subcommands.Add(b64DecodeCommand);
    rootCommand.Subcommands.Add(base64Command);
}

static void ConfigureEncodingCommands(RootCommand rootCommand)
{
    var encCommand = new Command("encoding", "Конвертация текста между кодировками");
    var encConvertCommand = new Command("convert", "Конвертировать текст из одной кодировки в другую");
    var convertTextArg = new Argument<string>("text") { Description = "Текст для преобразования" };
    var fromOpt = new Option<string>("--from") { Description = "Исходная кодировка (utf-8, windows-1251, ascii и т.д.)", DefaultValueFactory = _ => "utf-8" };
    var toOpt = new Option<string>("--to") { Description = "Целевая кодировка", DefaultValueFactory = _ => "windows-1251" };
    encConvertCommand.Arguments.Add(convertTextArg);
    encConvertCommand.Options.Add(fromOpt);
    encConvertCommand.Options.Add(toOpt);
    encConvertCommand.SetAction(parseResult =>
    {
        var text = parseResult.GetValue(convertTextArg)!;
        var fromName = parseResult.GetValue(fromOpt)!;
        var toName = parseResult.GetValue(toOpt)!;
        try
        {
            var fromEnc = EncodingService.GetEncoding(fromName);
            var toEnc = EncodingService.GetEncoding(toName);
            Console.WriteLine(EncodingService.ConvertEncoding(text, fromEnc, toEnc));
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка:[/] {Markup.Escape(ex.Message)}");
            return 1;
        }
    });

    encCommand.Subcommands.Add(encConvertCommand);
    rootCommand.Subcommands.Add(encCommand);
}

static void ConfigureRandomCommands(RootCommand rootCommand)
{
    var randomCommand = new Command("random", "Генерация случайных строк, GUID и байтов");

    var randomStrCommand = new Command("string", "Сгенерировать случайную строку");
    var lenOpt = new Option<int>("--length") { Description = "Длина строки", DefaultValueFactory = _ => 16 };
    var digitsOpt = new Option<bool>("--digits") { Description = "Включать цифры", DefaultValueFactory = _ => true };
    var lowerOpt = new Option<bool>("--lower") { Description = "Включать строчные буквы", DefaultValueFactory = _ => true };
    var upperOpt = new Option<bool>("--upper") { Description = "Включать заглавные буквы", DefaultValueFactory = _ => true };
    var specialOpt = new Option<bool>("--special") { Description = "Включать спецсимволы", DefaultValueFactory = _ => false };
    var countOpt = new Option<int>("--count") { Description = "Количество строк", DefaultValueFactory = _ => 1 };

    randomStrCommand.Options.Add(lenOpt);
    randomStrCommand.Options.Add(digitsOpt);
    randomStrCommand.Options.Add(lowerOpt);
    randomStrCommand.Options.Add(upperOpt);
    randomStrCommand.Options.Add(specialOpt);
    randomStrCommand.Options.Add(countOpt);

    randomStrCommand.SetAction(parseResult =>
    {
        var length = parseResult.GetValue(lenOpt);
        var useDigits = parseResult.GetValue(digitsOpt);
        var useLower = parseResult.GetValue(lowerOpt);
        var useUpper = parseResult.GetValue(upperOpt);
        var useSpecial = parseResult.GetValue(specialOpt);
        var count = parseResult.GetValue(countOpt);

        var sets = CharacterSets.None;
        if (useDigits) sets |= CharacterSets.Digits;
        if (useLower) sets |= CharacterSets.Lowercase;
        if (useUpper) sets |= CharacterSets.Uppercase;
        if (useSpecial) sets |= CharacterSets.Special;

        try
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(RandomGeneratorService.Generate(length, sets));
            }
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка:[/] {Markup.Escape(ex.Message)}");
            return 1;
        }
    });

    var guidCommand = new Command("guid", "Сгенерировать GUID");
    var guidUpperOpt = new Option<bool>("--uppercase") { Description = "Верхний регистр букв", DefaultValueFactory = _ => false };
    var guidHyphensOpt = new Option<bool>("--no-hyphens") { Description = "Без дефисов", DefaultValueFactory = _ => false };
    var guidCountOpt = new Option<int>("--count") { Description = "Количество GUID", DefaultValueFactory = _ => 1 };
    guidCommand.Options.Add(guidUpperOpt);
    guidCommand.Options.Add(guidHyphensOpt);
    guidCommand.Options.Add(guidCountOpt);
    guidCommand.SetAction(parseResult =>
    {
        var upper = parseResult.GetValue(guidUpperOpt);
        var noHyphens = parseResult.GetValue(guidHyphensOpt);
        var count = parseResult.GetValue(guidCountOpt);

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(RandomGeneratorService.GenerateGuid(!noHyphens, upper));
        }
        return 0;
    });

    var hexCommand = new Command("hex", "Сгенерировать случайные байты в HEX");
    var hexBytesOpt = new Option<int>("--bytes") { Description = "Количество байт", DefaultValueFactory = _ => 16 };
    var hexLowerOpt = new Option<bool>("--lowercase") { Description = "Нижний регистр", DefaultValueFactory = _ => false };
    hexCommand.Options.Add(hexBytesOpt);
    hexCommand.Options.Add(hexLowerOpt);
    hexCommand.SetAction(parseResult =>
    {
        var byteCount = parseResult.GetValue(hexBytesOpt);
        var lower = parseResult.GetValue(hexLowerOpt);
        try
        {
            Console.WriteLine(RandomGeneratorService.GenerateHexBytes(byteCount, !lower));
            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка:[/] {Markup.Escape(ex.Message)}");
            return 1;
        }
    });

    randomCommand.Subcommands.Add(randomStrCommand);
    randomCommand.Subcommands.Add(guidCommand);
    randomCommand.Subcommands.Add(hexCommand);
    rootCommand.Subcommands.Add(randomCommand);
}

