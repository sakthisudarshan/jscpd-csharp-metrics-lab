namespace MetricsLab.Billing;

public class AuditLogger
{
    private readonly string _name;

    public AuditLogger(string name)
    {
        _name = name;
    }

    public void Error(string message)
    {
        Write("ERROR", message);
    }

    public void Warning(string message)
    {
        Write("WARN", message);
    }

    public void Info(string message)
    {
        Write("INFO", message);
    }

    public void Debug(string message)
    {
        Write("DEBUG", message);
    }

    private void Write(string level, string message)
    {
        var timestamp = DateTime.UtcNow.ToString("HH:mm:ss.fff");
        var threadId = Environment.CurrentManagedThreadId;
        Console.WriteLine($"{timestamp} {level,-5} [{threadId,2}] {_name}: {message}");
    }
}
