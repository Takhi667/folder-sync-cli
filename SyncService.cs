using System;
using System.IO;

public class SyncService
{
    private readonly Logger _logger;

    public SyncService(Logger logger)
    {
        _logger = logger;
    }

    public void Synchronize(string sourcePath, string replicaPath)
    {
        CreateMissingDirectories(sourcePath, replicaPath);
        CopyAndUpdateFiles(sourcePath, replicaPath);
        DeleteExtraFiles(sourcePath, replicaPath);
        DeleteExtraDirectories(sourcePath, replicaPath);
    }

    private void CreateMissingDirectories(string sourcePath, string replicaPath)
    {
        string[] sourceDirectories = Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories);

        foreach (string sourceDirectory in sourceDirectories)
        {
            string relativePath = Path.GetRelativePath(sourcePath, sourceDirectory);
            string replicaDirectory = Path.Combine(replicaPath, relativePath);

            if (!Directory.Exists(replicaDirectory))
            {
                Directory.CreateDirectory(replicaDirectory);
                _logger.Log($"Created directory: {replicaDirectory}");
            }
        }
    }

    private void CopyAndUpdateFiles(string sourcePath, string replicaPath)
    {
        string[] sourceFiles = Directory.GetFiles(sourcePath, "*", SearchOption.AllDirectories);

        foreach (string sourceFile in sourceFiles)
        {
            string relativePath = Path.GetRelativePath(sourcePath, sourceFile);
            string replicaFile = Path.Combine(replicaPath, relativePath);

            string? replicaDirectory = Path.GetDirectoryName(replicaFile);
            if (!string.IsNullOrWhiteSpace(replicaDirectory) && !Directory.Exists(replicaDirectory))
            {
                Directory.CreateDirectory(replicaDirectory);
                _logger.Log($"Created directory: {replicaDirectory}");
            }

            if (!File.Exists(replicaFile))
            {
                File.Copy(sourceFile, replicaFile);
                _logger.Log($"Copied file: {sourceFile} -> {replicaFile}");
            }
            else if (FilesAreDifferent(sourceFile, replicaFile))
            {
                File.Copy(sourceFile, replicaFile, true);
                _logger.Log($"Updated file: {sourceFile} -> {replicaFile}");
            }
        }
    }

    private void DeleteExtraFiles(string sourcePath, string replicaPath)
    {
        string[] replicaFiles = Directory.GetFiles(replicaPath, "*", SearchOption.AllDirectories);

        foreach (string replicaFile in replicaFiles)
        {
            string relativePath = Path.GetRelativePath(replicaPath, replicaFile);
            string sourceFile = Path.Combine(sourcePath, relativePath);

            if (!File.Exists(sourceFile))
            {
                File.Delete(replicaFile);
                _logger.Log($"Deleted file: {replicaFile}");
            }
        }
    }

    private void DeleteExtraDirectories(string sourcePath, string replicaPath)
    {
        string[] replicaDirectories = Directory.GetDirectories(replicaPath, "*", SearchOption.AllDirectories);

        Array.Sort(replicaDirectories, (a, b) => b.Length.CompareTo(a.Length));

        foreach (string replicaDirectory in replicaDirectories)
        {
            string relativePath = Path.GetRelativePath(replicaPath, replicaDirectory);
            string sourceDirectory = Path.Combine(sourcePath, relativePath);

            if (!Directory.Exists(sourceDirectory))
            {
                Directory.Delete(replicaDirectory, true);
                _logger.Log($"Deleted directory: {replicaDirectory}");
            }
        }
    }

    private bool FilesAreDifferent(string sourceFile, string replicaFile)
    {
        FileInfo sourceInfo = new FileInfo(sourceFile);
        FileInfo replicaInfo = new FileInfo(replicaFile);

        return sourceInfo.Length != replicaInfo.Length ||
               sourceInfo.LastWriteTimeUtc != replicaInfo.LastWriteTimeUtc;
    }
}