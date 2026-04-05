# Folder Sync CLI

A C# console application that performs one-way folder synchronization.

## Description

The program synchronizes a replica folder with a source folder.
After each synchronization cycle, the replica folder becomes an exact copy of the source folder.

Synchronization is one-way:
- files and directories are copied from source to replica
- changed files are updated in replica
- files and directories that do not exist in source are removed from replica

All file operations are logged both to the console and to a log file.

## Features

- One-way synchronization
- Periodic synchronization
- Console and file logging
- Command-line argument support
- No third-party folder synchronization libraries

## Command-line arguments

The application expects 4 arguments:

1. `sourcePath` — path to the source folder
2. `replicaPath` — path to the replica folder
3. `intervalSeconds` — synchronization interval in seconds
4. `logFilePath` — path to the log file

## Example

```bash
dotnet run -- "/Users/username/source" "/Users/username/replica" 10 "/Users/username/sync.log"
