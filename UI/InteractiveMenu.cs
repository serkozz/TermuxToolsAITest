using System.Text;
using Spectre.Console;
using TermuxTools.Services;

namespace TermuxTools.UI;

public static class InteractiveMenu
{
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new FigletText("Termux Tools")
                    .LeftJustified()
                    .Color(Color.Cyan1));

            AnsiConsole.MarkupLine("[dim]Утилиты разработчика для консоли[/]");
            AnsiConsole.WriteLine();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Выберите инструмент:[/]")
                    .PageSize(10)
                    .AddChoices(
                        "1. Base64 Кодирование",
                        "2. Base64 Декодирование",
                        "3. Конвертация кодировок текста",
                        "4. Исправление кодировки (\"кракозябры\")",
                        "5. Генерация случайной строки",
                        "6. Генерация GUID",
                        "7. Генерация случайных HEX-байт",
                        "0. Выход"
                    ));

            if (choice.StartsWith('0'))
            {
                AnsiConsole.MarkupLine("[green]До свидания![/]");
                break;
            }

            try
            {
                switch (choice[0])
                {
                    case '1':
                        HandleBase64Encode();
                        break;
                    case '2':
                        HandleBase64Decode();
                        break;
                    case '3':
                        HandleEncodingConvert();
                        break;
                    case '4':
                        HandleEncodingFix();
                        break;
                    case '5':
                        HandleRandomString();
                        break;
                    case '6':
                        HandleGenerateGuid();
                        break;
                    case '7':
                        HandleGenerateHexBytes();
                        break;
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Ошибка:[/] {Markup.Escape(ex.Message)}");
            }

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[grey]Нажмите любую клавишу для продолжения...[/]");
            Console.ReadKey(intercept: true);
        }
    }

    private static void HandleBase64Encode()
    {
        var text = AnsiConsole.Ask<string>("[blue]Введите текст для кодирования в Base64:[/] ");
        var encName = SelectEncoding("Кодировка исходного текста (по умолчанию UTF-8):");
        var enc = EncodingService.GetEncoding(encName);

        var result = EncodingService.Base64Encode(text, enc);
        ShowResult("Base64 результат", result);
    }

    private static void HandleBase64Decode()
    {
        var text = AnsiConsole.Ask<string>("[blue]Введите строку Base64 для декодирования:[/] ");
        var encName = SelectEncoding("Целевая кодировка текста (по умолчанию UTF-8):");
        var enc = EncodingService.GetEncoding(encName);

        var result = EncodingService.Base64Decode(text, enc);
        ShowResult("Декодированный текст", result);
    }

    private static void HandleEncodingConvert()
    {
        var text = AnsiConsole.Ask<string>("[blue]Введите текст для конвертации:[/] ");
        var srcName = SelectEncoding("Исходная кодировка:");
        var dstName = SelectEncoding("Целевая кодировка:");

        var srcEnc = EncodingService.GetEncoding(srcName);
        var dstEnc = EncodingService.GetEncoding(dstName);

        var result = EncodingService.ConvertEncoding(text, srcEnc, dstEnc);
        ShowResult($"Конвертировано ({srcName} -> {dstName})", result);
    }

    private static void HandleEncodingFix()
    {
        var text = AnsiConsole.Ask<string>("[blue]Введите поврежденный текст (\"кракозябры\"):[/] ");
        var fromName = SelectEncoding("В какой кодировке текст был ошибочно интерпретирован (например, Windows-1251 или ISO-8859-1):");
        var toName = SelectEncoding("В какой кодировке текст сохранен на самом деле (например, UTF-8):");

        var fromEnc = EncodingService.GetEncoding(fromName);
        var toEnc = EncodingService.GetEncoding(toName);

        var result = EncodingService.ChangeEncodingInterpretation(text, fromEnc, toEnc);
        ShowResult("Восстановленный текст", result);
    }

    private static void HandleRandomString()
    {
        var length = AnsiConsole.Prompt(
            new TextPrompt<int>("[blue]Длина последовательности:[/] ")
                .DefaultValue(16)
                .Validate(n => n > 0 ? ValidationResult.Success() : ValidationResult.Error("Длина должна быть больше 0")));

        var selectedSets = AnsiConsole.Prompt(
            new MultiSelectionPrompt<string>()
                .Title("[yellow]Выберите наборы символов (Пробел — выбор, Enter — подтвердить):[/]")
                .Required()
                .AddChoices("Цифры (0-9)", "Строчные буквы (a-z)", "Заглавные буквы (A-Z)", "Спецсимволы (!@#$...)"));

        var sets = CharacterSets.None;
        if (selectedSets.Contains("Цифры (0-9)")) sets |= CharacterSets.Digits;
        if (selectedSets.Contains("Строчные буквы (a-z)")) sets |= CharacterSets.Lowercase;
        if (selectedSets.Contains("Заглавные буквы (A-Z)")) sets |= CharacterSets.Uppercase;
        if (selectedSets.Contains("Спецсимволы (!@#$...)")) sets |= CharacterSets.Special;

        var count = AnsiConsole.Prompt(
            new TextPrompt<int>("[blue]Сколько вариантов сгенерировать:[/] ")
                .DefaultValue(1)
                .Validate(n => n is > 0 and <= 100 ? ValidationResult.Success() : ValidationResult.Error("Количество от 1 до 100")));

        var results = new List<string>(count);
        for (int i = 0; i < count; i++)
        {
            results.Add(RandomGeneratorService.Generate(length, sets));
        }

        ShowResult("Сгенерированные строки", string.Join(Environment.NewLine, results));
    }

    private static void HandleGenerateGuid()
    {
        var uppercase = AnsiConsole.Confirm("Использовать верхний регистр?", defaultValue: false);
        var hyphens = AnsiConsole.Confirm("Включать дефисы?", defaultValue: true);
        var count = AnsiConsole.Prompt(
            new TextPrompt<int>("[blue]Количество GUID:[/] ")
                .DefaultValue(1)
                .Validate(n => n is > 0 and <= 50 ? ValidationResult.Success() : ValidationResult.Error("Количество от 1 до 50")));

        var guids = new List<string>(count);
        for (int i = 0; i < count; i++)
        {
            guids.Add(RandomGeneratorService.GenerateGuid(hyphens, uppercase));
        }

        ShowResult("Сгенерированные GUID", string.Join(Environment.NewLine, guids));
    }

    private static void HandleGenerateHexBytes()
    {
        var bytes = AnsiConsole.Prompt(
            new TextPrompt<int>("[blue]Количество байт:[/] ")
                .DefaultValue(16)
                .Validate(n => n > 0 ? ValidationResult.Success() : ValidationResult.Error("Количество байт должно быть больше 0")));

        var uppercase = AnsiConsole.Confirm("Верхний регистр букв?", defaultValue: true);
        var result = RandomGeneratorService.GenerateHexBytes(bytes, uppercase);

        ShowResult($"Случайные HEX-байты ({bytes} байт / {result.Length} символов)", result);
    }

    private static string SelectEncoding(string promptTitle)
    {
        var choices = EncodingService.SupportedEncodings.Keys.ToList();
        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[yellow]{Markup.Escape(promptTitle)}[/]")
                .PageSize(10)
                .AddChoices(choices));

        return EncodingService.SupportedEncodings[selected];
    }

    private static void ShowResult(string title, string value)
    {
        var panel = new Panel(new Text(value))
        {
            Header = new PanelHeader($"[green]{Markup.Escape(title)}[/]"),
            Border = BoxBorder.Rounded,
            Padding = new Padding(1, 1, 1, 1)
        };

        AnsiConsole.WriteLine();
        AnsiConsole.Write(panel);
    }
}

