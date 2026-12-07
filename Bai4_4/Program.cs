using Xceed.Words.NET;
using Xceed.Drawing;
ConsoleLogger cl = new ConsoleLogger();
cl.Log("Lỗi kết nối");
((ILogger)cl).LogError("Không có kết nối");

using (FileLogger logger = new FileLogger("Error.docx"))
{
    logger.Log("Bắt đầu chương trình");
    logger.LogError("Có lỗi xảy ra");
}

public interface ILogger
{
    void Log(string message);
    void LogError(string message)=> Console.WriteLine($"[ERROR] {DateTime.Now}: {message}");
}
public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[INFO] {message}");
    }
}

public class FileLogger : ILogger, IDisposable
{
    private DocX _doc;
    private string _filePath;

    public FileLogger(string filePath)
    {
        _filePath = filePath;
        _doc = DocX.Create(filePath);

        _doc.InsertParagraph("LOG SYSTEM")
            .FontSize(20)
            .Bold()
            .Color(Xceed.Drawing.Color.Blue);
    }

    public void Log(string message)
    {
        var p = _doc.InsertParagraph();

        p.Append($"ℹ️ [INFO] {DateTime.Now}: {message}")
            .Color(Xceed.Drawing.Color.Green);
    }

    public void LogError(string message)
    {
        var p = _doc.InsertParagraph();

        p.Append($"❌ [ERROR] {DateTime.Now}: {message}")
            .Color(Xceed.Drawing.Color.Red);
    }

    public void Dispose()
    {
        _doc?.Save();
        _doc?.Dispose();
        _doc = null!;
    }
}
