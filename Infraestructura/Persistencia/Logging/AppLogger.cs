using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.Interfaces;

namespace Infraestructura.Persistencia.Logging
{
    // Singleton thread-safe
    public sealed class AppLogger : IAppLogger
    {
        private static readonly Lazy<AppLogger> _inst = new(() => new AppLogger());
        public static AppLogger Instance => _inst.Value;

        private readonly BlockingCollection<string> _queue = new();
        private readonly string _logPath;

        private AppLogger()
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(dir);
            _logPath = Path.Combine(dir, "app.log");
            var t = new Thread(Writer) { IsBackground = true };
            t.Start();
        }

        private void Writer()
        {
            foreach (var msg in _queue.GetConsumingEnumerable())
            {
                File.AppendAllText(_logPath, msg + Environment.NewLine);
            }
        }

        public void Info(string mensaje, string usuario = "")
            => _queue.Add($"[INFO] {DateTime.UtcNow:o} {usuario} {mensaje}");

        public void Error(string mensaje, string usuario = "")
            => _queue.Add($"[ERROR] {DateTime.UtcNow:o} {usuario} {mensaje}");
    }
}
