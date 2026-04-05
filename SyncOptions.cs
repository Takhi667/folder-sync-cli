public class SyncOptions
{
    public string SourcePath { get; set; } = string.Empty;
    public string ReplicaPath { get; set; } = string.Empty;
    public int IntervalSeconds { get; set; }
    public string LogFilePath { get; set; } = string.Empty;
}