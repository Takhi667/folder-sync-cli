using System;
using System.IO;

public class Logger
{
    private readonly string _logFilePath;

    public Logger(string logFilePath)
    {
        _logFilePath = logFilePath;

        string? logDirectory = Path.GetDirectoryName(_logFilePath);
        if (!string.IsNullOrWhiteSpace(logDirectory) && !Directory.Exists(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }
    }

    public void Log(string message)
    {
        string timestampedMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

        Console.WriteLine(timestampedMessage);
        File.AppendAllText(_logFilePath, timestampedMessage + Environment.NewLine);
    }
}