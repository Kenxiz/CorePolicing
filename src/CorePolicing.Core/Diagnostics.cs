using System;
using System.Diagnostics;
using System.IO;
using CorePolicing.Framework.Events;

namespace CorePolicing.Framework.Diagnostics
{
    public sealed class StructuredLogger
    {
        private readonly object _sync = new object();
        private readonly string _logPath;

        public StructuredLogger(string gameDirectory)
        {
            string directory = Path.Combine(gameDirectory, "plugins", "LSPDFR", "CorePolicing", "Logs");
            Directory.CreateDirectory(directory);
            _logPath = Path.Combine(directory, "CorePolicing.log");
        }

        public void Info(string category, string message)
        {
            Write("INFO", category, message, null);
        }

        public void Warning(string category, string message)
        {
            Write("WARN", category, message, null);
        }

        public void Error(string category, string message, Exception exception)
        {
            Write("ERROR", category, message, exception);
        }

        private void Write(string level, string category, string message, Exception exception)
        {
            string line = DateTime.UtcNow.ToString("o") + " [" + level + "] " + category + " | " + message;
            if (exception != null)
            {
                line += " | " + exception.GetType().FullName + ": " + exception.Message;
            }

            lock (_sync)
            {
                File.AppendAllText(_logPath, line + Environment.NewLine);
            }
        }
    }

    public sealed class PerformanceManager
    {
        private readonly CoreEventBus _events;
        private readonly StructuredLogger _logger;
        private readonly Stopwatch _frameWatch;
        private int _frameCount;
        private double _lastFrameMs;

        public PerformanceManager(CoreEventBus events, StructuredLogger logger)
        {
            _events = events;
            _logger = logger;
            _frameWatch = new Stopwatch();
        }

        public double LastFrameMilliseconds
        {
            get { return _lastFrameMs; }
        }

        public void BeginFrame()
        {
            _frameWatch.Reset();
            _frameWatch.Start();
        }

        public void EndFrame()
        {
            _frameWatch.Stop();
            _lastFrameMs = _frameWatch.Elapsed.TotalMilliseconds;
            _frameCount++;

            if (_lastFrameMs > 16.0)
            {
                _events.Publish(new PerformanceWarningEvent(_lastFrameMs, "CorePolicing frame exceeded 16ms."));
            }

            if (_frameCount % 600 == 0)
            {
                _logger.Info("Performance", "LastFrameMs=" + _lastFrameMs.ToString("0.00"));
            }
        }
    }

    public sealed class PerformanceWarningEvent
    {
        public double FrameMilliseconds { get; private set; }
        public string Recommendation { get; private set; }

        public PerformanceWarningEvent(double frameMilliseconds, string recommendation)
        {
            FrameMilliseconds = frameMilliseconds;
            Recommendation = recommendation;
        }
    }
}
