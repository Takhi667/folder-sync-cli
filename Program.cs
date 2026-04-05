using System;
using System.IO;
using System.Threading;

class Program
{
    private static bool _stopRequested = false;

    static void Main(string[] args)
    {
        if (args.Length != 4)
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("dotnet run -- <sourcePath> <replicaPath> <intervalSeconds> <logFilePath>");
            return;
        }

        string sourcePath = args[0];
        string replicaPath = args[1];
        string intervalArgument = args[2];
        string logFilePath = args[3];

        if (!Directory.Exists(sourcePath))
        {
            Console.WriteLine($"Source folder does not exist: {sourcePath}");
            return;
        }

        if (!int.TryParse(intervalArgument, out int intervalSeconds) || intervalSeconds <= 0)
        {
            Console.WriteLine("Interval must be a positive integer.");
            return;
        }

        if (!Directory.Exists(replicaPath))
        {
            Directory.CreateDirectory(replicaPath);
            Console.WriteLine($"Replica folder created: {replicaPath}");
        }

        var options = new SyncOptions
        {
            SourcePath = sourcePath,
            ReplicaPath = replicaPath,
            IntervalSeconds = intervalSeconds,
            LogFilePath = logFilePath
        };

        var logger = new Logger(options.LogFilePath);
        var syncService = new SyncService(logger);

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            _stopRequested = true;
            logger.Log("Stop requested. Finishing current cycle...");
        };

        logger.Log("Application started.");
        logger.Log($"Source: {options.SourcePath}");
        logger.Log($"Replica: {options.ReplicaPath}");
        logger.Log($"Interval: {options.IntervalSeconds} seconds");
        logger.Log($"Log file: {options.LogFilePath}");

        while (!_stopRequested)
        {
            try
            {
                logger.Log("Synchronization started.");
                syncService.Synchronize(options.SourcePath, options.ReplicaPath);
                logger.Log("Synchronization completed.");
            }
            catch (Exception ex)
            {
                logger.Log($"Error during synchronization: {ex.Message}");
            }

            if (!_stopRequested)
            {
                Thread.Sleep(TimeSpan.FromSeconds(options.IntervalSeconds));
            }
        }

        logger.Log("Application stopped.");
    }
}