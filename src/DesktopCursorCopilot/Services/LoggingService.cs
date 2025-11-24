using System;

using System.Collections.Generic;

using System.IO;

using System.Linq;

using DesktopCursorCopilot.Domain;



namespace DesktopCursorCopilot.Services;



public class LoggingService : IDisposable

{

    private readonly string _logsDirectory;

    private readonly string _logFilePath;

    private readonly object _lockObject = new object();

    private bool _disposed = false;

    private LogLevel _currentLogLevel = LogLevel.Info;

    private bool _enabled = true;

    private const int MaxLogFiles = 10;

    private const long MaxLogFileSize = 5 * 1024 * 1024; // 5 MB



    public LoggingService()

    {

        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        _logsDirectory = Path.Combine(appDataPath, "DesktopCursorCopilot", "logs");

        Directory.CreateDirectory(_logsDirectory);

        _logFilePath = Path.Combine(_logsDirectory, $"app_{DateTime.Now:yyyyMMdd}.log");

        RotateLogs();

    }



    public void Configure(bool enabled, LogLevel logLevel)

    {

        _enabled = enabled;

        _currentLogLevel = logLevel;

    }



    public void LogInfo(string message)

    {

        if (!_enabled || _currentLogLevel > LogLevel.Info) return;

        WriteLog("INFO", message);

    }



    public void LogWarning(string message)

    {

        if (!_enabled || _currentLogLevel > LogLevel.Warning) return;

        WriteLog("WARNING", message);

    }



    public void LogError(string message, Exception? exception = null)

    {

        if (!_enabled) return;

        var fullMessage = message;

        if (exception != null)

        {

            fullMessage += $"\nException: {exception.GetType().Name}\nMessage: {exception.Message}\nStack Trace: {exception.StackTrace}";

        }

        WriteLog("ERROR", fullMessage);

    }



    private void WriteLog(string level, string message)

    {

        if (_disposed) return;



        lock (_lockObject)

        {

            try

            {

                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

                var logEntry = $"[{timestamp}] [{level}] {message}\n";

                File.AppendAllText(_logFilePath, logEntry);



                // Rotate if file is too large

                var fileInfo = new FileInfo(_logFilePath);

                if (fileInfo.Length > MaxLogFileSize)

                {

                    RotateCurrentLog();

                }

            }

            catch

            {

                // Silently fail if logging fails to prevent infinite loops

            }

        }

    }



    private void RotateLogs()

    {

        try

        {

            var logFiles = Directory.GetFiles(_logsDirectory, "app_*.log")

                .Select(f => new FileInfo(f))

                .OrderByDescending(f => f.CreationTime)

                .ToList();



            // Keep only the most recent MaxLogFiles

            if (logFiles.Count > MaxLogFiles)

            {

                foreach (var file in logFiles.Skip(MaxLogFiles))

                {

                    try

                    {

                        File.Delete(file.FullName);

                    }

                    catch

                    {

                        // Ignore deletion errors

                    }

                }

            }

        }

        catch

        {

            // Ignore rotation errors

        }

    }



    private void RotateCurrentLog()

    {

        try

        {

            if (File.Exists(_logFilePath))

            {

                var rotatedPath = Path.Combine(_logsDirectory, $"app_{DateTime.Now:yyyyMMdd_HHmmss}.log");

                File.Move(_logFilePath, rotatedPath);

            }

        }

        catch

        {

            // Ignore rotation errors

        }

    }



    public List<LogEntry> GetRecentErrors(int count = 50)

    {

        var errors = new List<LogEntry>();



        try

        {

            var logFiles = Directory.GetFiles(_logsDirectory, "app_*.log")

                .Select(f => new FileInfo(f))

                .OrderByDescending(f => f.CreationTime)

                .ToList();



            foreach (var file in logFiles)

            {

                if (errors.Count >= count) break;



                var lines = File.ReadAllLines(file.FullName);

                foreach (var line in lines.Reverse())

                {

                    if (errors.Count >= count) break;

                    if (line.Contains("[ERROR]"))

                    {

                        var entry = ParseLogLine(line, file.Name);

                        if (entry != null)

                        {

                            errors.Add(entry);

                        }

                    }

                }

            }

        }

        catch

        {

            // Return empty list on error

        }



        return errors.OrderByDescending(e => e.Timestamp).Take(count).ToList();

    }



    public List<LogEntry> GetRecentLogs(int count = 100)

    {

        var logs = new List<LogEntry>();



        try

        {

            var logFiles = Directory.GetFiles(_logsDirectory, "app_*.log")

                .Select(f => new FileInfo(f))

                .OrderByDescending(f => f.CreationTime)

                .ToList();



            foreach (var file in logFiles)

            {

                if (logs.Count >= count) break;



                var lines = File.ReadAllLines(file.FullName);

                foreach (var line in lines.Reverse())

                {

                    if (logs.Count >= count) break;

                    var entry = ParseLogLine(line, file.Name);

                    if (entry != null)

                    {

                        logs.Add(entry);

                    }

                }

            }

        }

        catch

        {

            // Return empty list on error

        }



        return logs.OrderByDescending(e => e.Timestamp).Take(count).ToList();

    }



    private LogEntry? ParseLogLine(string line, string fileName)

    {

        try

        {

            // Format: [timestamp] [LEVEL] message

            var timestampStart = line.IndexOf('[') + 1;

            var timestampEnd = line.IndexOf(']', timestampStart);

            if (timestampEnd == -1) return null;



            var timestampStr = line.Substring(timestampStart, timestampEnd - timestampStart);

            if (!DateTime.TryParse(timestampStr, out var timestamp)) return null;



            var levelStart = line.IndexOf('[', timestampEnd + 1) + 1;

            var levelEnd = line.IndexOf(']', levelStart);

            if (levelEnd == -1) return null;



            var level = line.Substring(levelStart, levelEnd - levelStart);

            var message = line.Substring(levelEnd + 1).Trim();



            return new LogEntry

            {

                Timestamp = timestamp,

                Level = level,

                Message = message,

                SourceFile = fileName

            };

        }

        catch

        {

            return null;

        }

    }



    public void Dispose()

    {

        _disposed = true;

    }

}



public class LogEntry

{

    public DateTime Timestamp { get; set; }

    public string Level { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string SourceFile { get; set; } = string.Empty;

}

