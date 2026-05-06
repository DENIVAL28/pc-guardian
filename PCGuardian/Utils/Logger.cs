using System;

namespace PCGuardian.Utils
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error,
        Debug
    }

    public sealed class LogEventArgs : EventArgs
    {
        public string Message { get; }

        public LogEventArgs(string message)
        {
            Message = message;
        }
    }

    public static class Logger
    {
        public static event EventHandler<LogEventArgs>? Logged;

        public static void Log(string message, LogLevel level = LogLevel.Info)
        {
            var text = $"{DateTime.Now:HH:mm:ss} [{level}] {message}";
            Logged?.Invoke(null, new LogEventArgs(text));
        }

        public static void LogError(string message)
        {
            Log(message, LogLevel.Error);
        }

        public static void LogWarning(string message)
        {
            Log(message, LogLevel.Warning);
        }
    }
}
