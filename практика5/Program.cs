using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;

//////////////////////////////////////////////////////////////
//           1-БӨЛІМ — ОДИНОЧКА (SINGLETON) ЛОГГЕР
//////////////////////////////////////////////////////////////

public enum LogLevel
{
    INFO = 1,
    WARNING = 2,
    ERROR = 3
}

public class LoggerConfig
{
    public string LogPath { get; set; }
    public LogLevel Level { get; set; }
}

public class Logger
{
    private static Logger _instance;
    private static readonly object _lock = new object();

    private string _logPath = "kunderlik.log";
    private LogLevel _currentLevel = LogLevel.INFO;

    private readonly object _fileLock = new object();

    private Logger() { }

    public static Logger GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                    _instance = new Logger();
            }
        }
        return _instance;
    }

    public void LoadConfig(string configPath)
    {
        if (!File.Exists(configPath))
            return;

        string json = File.ReadAllText(configPath);
        LoggerConfig cfg = JsonSerializer.Deserialize<LoggerConfig>(json);

        _logPath = cfg.LogPath;
        _currentLevel = cfg.Level;
    }

    public void SetLogLevel(LogLevel level) => _currentLevel = level;

    public void Log(string msg, LogLevel level)
    {
        if (level < _currentLevel)
            return;

        string line = $"{DateTime.Now:HH:mm:ss} [{level}] {msg}";

        lock (_fileLock)
        {
            File.AppendAllText(_logPath, line + Environment.NewLine);
        }
    }
}

public class LogReader
{
    private readonly string _path;

    public LogReader(string path)
    {
        _path = path;
    }

    public List<string> Read(LogLevel minLevel)
    {
        List<string> output = new();

        if (!File.Exists(_path))
            return output;

        foreach (var line in File.ReadAllLines(_path))
        {
            if (line.Contains("[ERROR]") && minLevel <= LogLevel.ERROR)
                output.Add(line);
            else if (line.Contains("[WARNING]") && minLevel <= LogLevel.WARNING)
                output.Add(line);
            else if (line.Contains("[INFO]") && minLevel <= LogLevel.INFO)
                output.Add(line);
        }

        return output;
    }
}

//////////////////////////////////////////////////////////////
//     2-БӨЛІМ — BUILDER: ЕСЕП БЕРУ ЖҮЙЕСІ (REPORT BUILDER)
//////////////////////////////////////////////////////////////

public class ReportStyle
{
    public string BackgroundColor;
    public string FontColor;
    public int FontSize;
}

public class Report
{
    public string Header;
    public string Content;
    public string Footer;
    public ReportStyle Style;

    public List<(string Title, string Body)> Sections = new();

    public void Export(string path)
    {
        using (var writer = new StreamWriter(path, false, Encoding.UTF8))
        {
            writer.WriteLine($"СТИЛЬ: Фон={Style.BackgroundColor}, Қаріп={Style.FontColor}, Өлшем={Style.FontSize}");
            writer.WriteLine($"Тақырып: {Header}");
            writer.WriteLine($"Мазмұны: {Content}");
            writer.WriteLine($"Аяқталуы: {Footer}");
            writer.WriteLine("\nБӨЛІМДЕР:");

            foreach (var s in Sections)
            {
                writer.WriteLine($"--- {s.Title} ---");
                writer.WriteLine(s.Body);
                writer.WriteLine();
            }
        }
    }
}

public interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    void AddSection(string name, string body);
    void SetStyle(ReportStyle style);
    Report GetReport();
}

public class TextReportBuilder : IReportBuilder
{
    private Report _report = new Report();

    public void SetHeader(string header) => _report.Header = header;
    public void SetContent(string content) => _report.Content = content;
    public void SetFooter(string footer) => _report.Footer = footer;
    public void AddSection(string name, string body) => _report.Sections.Add((name, body));
    public void SetStyle(ReportStyle style) => _report.Style = style;
    public Report GetReport() => _report;
}

public class HtmlReportBuilder : IReportBuilder
{
    private Report _report = new Report();

    public void SetHeader(string header) => _report.Header = $"<h1>{header}</h1>";
    public void SetContent(string content) => _report.Content = $"<p>{content}</p>";
    public void SetFooter(string footer) => _report.Footer = $"<footer>{footer}</footer>";
    public void AddSection(string name, string body) =>
        _report.Sections.Add(($"<h2>{name}</h2>", $"<div>{body}</div>"));
    public void SetStyle(ReportStyle style) => _report.Style = style;
    public Report GetReport() => _report;
}

public class PdfReportBuilder : IReportBuilder
{
    private Report _report = new Report();

    public void SetHeader(string header) => _report.Header = $"[PDF ТАҚЫРЫП] {header}";
    public void SetContent(string content) => _report.Content = $"[PDF МАЗМҰН] {content}";
    public void SetFooter(string footer) => _report.Footer = $"[PDF АЯҚТАЛУ] {footer}";
    public void AddSection(string name, string body) =>
        _report.Sections.Add(($"[PDF БӨЛІМ] {name}", body));
    public void SetStyle(ReportStyle style) => _report.Style = style;
    public Report GetReport() => _report;
}

public class ReportDirector
{
    public void Construct(IReportBuilder builder, ReportStyle style)
    {
        builder.SetStyle(style);
        builder.SetHeader("Жылдық есеп");
        builder.SetContent("Бұл бөлімде компанияның жылдық көрсеткіштері келтірілген.");
        builder.SetFooter("© 2026 Барлық құқықтар қорғалған");

        builder.AddSection("Сату бөлімі", "Сату көлемі 20% өсті.");
        builder.AddSection("HR бөлімі", "Жаңа қызметкерлер қосылды.");
        builder.AddSection("IT бөлімі", "Жүйе толық жаңартылды.");
    }
}

//////////////////////////////////////////////////////////////
//   3-БӨЛІМ — ПРОТОТИП: ОЙЫНДАҒЫ КЕЙІПКЕРДІ КӨШІРУ (CLONE)
//////////////////////////////////////////////////////////////

public class Weapon : ICloneable
{
    public string Name;
    public int Damage;

    public object Clone() => new Weapon { Name = this.Name, Damage = this.Damage };
}

public class Armor : ICloneable
{
    public string Name;
    public int Defense;

    public object Clone() => new Armor { Name = this.Name, Defense = this.Defense };
}

public class Skill : ICloneable
{
    public string Name;
    public int Power;

    public object Clone() => new Skill { Name = this.Name, Power = this.Power };
}

public class Character : ICloneable
{
    public string Name;
    public int Health;
    public int Strength;
    public int Agility;
    public int Intelligence;

    public Weapon Weapon;
    public Armor Armor;
    public List<Skill> Skills = new();

    public object Clone()
    {
        var copy = (Character)this.MemberwiseClone();

        copy.Weapon = (Weapon)this.Weapon.Clone();
        copy.Armor = (Armor)this.Armor.Clone();

        copy.Skills = new List<Skill>();
        foreach (var s in Skills)
            copy.Skills.Add((Skill)s.Clone());

        return copy;
    }
}

//////////////////////////////////////////////////////////////
//               НЕГІЗГІ БАҒДАРЛАМА (MAIN)
//////////////////////////////////////////////////////////////

class Program
{
    static void Main()
    {
        // ❗ Консоль UTF-8 форматында шығу үшін:
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("\n===== ЛОГГЕР ТЕСТІ =====\n");

        var logger = Logger.GetInstance();
        logger.LoadConfig("config.json");

        Thread t1 = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
                logger.Log("1-АҒЫН ➤ ақпарат", LogLevel.INFO);
        });

        Thread t2 = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
                logger.Log("2-АҒЫН ➤ ескерту", LogLevel.WARNING);
        });

        Thread t3 = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
                logger.Log("3-АҒЫН ➤ ҚАТЕ!!!", LogLevel.ERROR);
        });

        t1.Start(); t2.Start(); t3.Start();
        t1.Join(); t2.Join(); t3.Join();

        Console.WriteLine("Лог-файл жазылды: kunderlik.log\n");

        Console.WriteLine("===== ТЕК ҚАТЕЛЕРДІ ОҚУ =====\n");
        var reader = new LogReader("kunderlik.log");
        foreach (var line in reader.Read(LogLevel.ERROR))
            Console.WriteLine(line);

        Console.WriteLine("\n===== BUILDER: ЕСЕП БЕРУ =====\n");

        var style = new ReportStyle { BackgroundColor = "ақ", FontColor = "қара", FontSize = 14 };
        var director = new ReportDirector();

        var txt = new TextReportBuilder();
        director.Construct(txt, style);
        txt.GetReport().Export("esep.txt");

        var html = new HtmlReportBuilder();
        director.Construct(html, style);
        html.GetReport().Export("esep.html");

        var pdf = new PdfReportBuilder();
        director.Construct(pdf, style);
        pdf.GetReport().Export("esep.pdf");

        Console.WriteLine("Есептер сақталды: esep.txt, esep.html, esep.pdf");

        Console.WriteLine("\n===== ПРОТОТИП: КЕЙІПКЕР КЛОНЫ =====\n");

        var warrior = new Character
        {
            Name = "Жауынгер",
            Health = 150,
            Strength = 20,
            Agility = 10,
            Intelligence = 5,
            Weapon = new Weapon { Name = "Қылыш", Damage = 30 },
            Armor = new Armor { Name = "Қалқан", Defense = 50 },
            Skills = new List<Skill>
            {
                new Skill { Name = "Серпіліс", Power = 25 },
                new Skill { Name = "Қорғаныс", Power = 10 }
            }
        };

        var clone = (Character)warrior.Clone();
        clone.Name = "Жауынгер Клоны";
        clone.Weapon.Name = "Балта";

        Console.WriteLine($"Түпнұсқа қаруы: {warrior.Weapon.Name}");
        Console.WriteLine($"Клон қаруы: {clone.Weapon.Name}");
    }
}