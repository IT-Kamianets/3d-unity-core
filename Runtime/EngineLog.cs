using UnityEngine;

namespace ITKamianets.Engine.Core
{
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error,
        None,
    }

    /// <summary>
    /// Logging with a category ("Network", "Input", ...) and a minimum level, so a dedicated
    /// server or a debug build can show more or less without code changes. Lines look like
    /// <c>[Network] Client 1 joined</c> and go through Unity's logger.
    /// </summary>
    public static class EngineLog
    {
        /// <summary>Messages below this level are dropped. Debug in the Editor and development builds, Info otherwise.</summary>
        public static LogLevel MinimumLevel { get; set; } = DefaultLevel;

        private static LogLevel DefaultLevel => Application.isEditor || UnityEngine.Debug.isDebugBuild ? LogLevel.Debug : LogLevel.Info;

        // With Enter Play Mode Options (no domain reload) statics survive between play sessions: start each one at the default.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetLevel()
        {
            MinimumLevel = DefaultLevel;
        }

        public static void Debug(string category, string message, Object context = null)
        {
            Write(LogLevel.Debug, category, message, context);
        }

        public static void Info(string category, string message, Object context = null)
        {
            Write(LogLevel.Info, category, message, context);
        }

        public static void Warning(string category, string message, Object context = null)
        {
            Write(LogLevel.Warning, category, message, context);
        }

        public static void Error(string category, string message, Object context = null)
        {
            Write(LogLevel.Error, category, message, context);
        }

        public static bool IsEnabled(LogLevel level)
        {
            return level >= MinimumLevel && level != LogLevel.None;
        }

        private static void Write(LogLevel level, string category, string message, Object context)
        {
            if (!IsEnabled(level))
            {
                return;
            }

            var line = $"[{category}] {message}";
            switch (level)
            {
                case LogLevel.Error:
                    UnityEngine.Debug.LogError(line, context);
                    break;
                case LogLevel.Warning:
                    UnityEngine.Debug.LogWarning(line, context);
                    break;
                default:
                    UnityEngine.Debug.Log(line, context);
                    break;
            }
        }
    }
}
