using System.Diagnostics;
using GameFramework;
using System;

namespace GameFramework
{
    /// <summary>
    /// A thread-safe singleton logger for tracing messages in the game framework.
    /// </summary>
    /// <remarks>
    /// By default, this logger does not output to the console.
    /// Consumers of the library can add <see cref="TraceListener"/> instances to receive log messages.
    /// </remarks>
    public sealed class MyLogger
    {
        private static readonly Lazy<MyLogger> lazy = new(() => new MyLogger());

        /// <summary>
        /// Gets the singleton instance of <see cref="MyLogger"/>.
        /// </summary>
        public static MyLogger Instance => lazy.Value;

        // Private constructor to enforce singleton pattern
        private MyLogger()
        {
            // default: no console traces in library; consumer can add listeners
        }

        /// <summary>
        /// Adds a <see cref="TraceListener"/> to receive log messages.
        /// </summary>
        /// <param name="listener">The listener to add.</param>
        public void AddListener(TraceListener listener) => Trace.Listeners.Add(listener);

        /// <summary>
        /// Removes a <see cref="TraceListener"/> from receiving log messages.
        /// </summary>
        /// <param name="listener">The listener to remove.</param>
        public void RemoveListener(TraceListener listener) => Trace.Listeners.Remove(listener);

        /// <summary>
        /// Logs an informational message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void LogInfo(string message) => Trace.TraceInformation(message);

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void LogWarning(string message) => Trace.TraceWarning(message);

        /// <summary>
        /// Logs an error message.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void LogError(string message) => Trace.TraceError(message);
    }
}
