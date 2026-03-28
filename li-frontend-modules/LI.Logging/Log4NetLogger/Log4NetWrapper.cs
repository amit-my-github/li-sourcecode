using log4net.Appender;
using System;

namespace LI.Logging.Log4NetLogger
{
    /// <summary>
    /// Log4 net wrapper class
    /// </summary>
    internal class Log4NetWrapper : ILog
    {
        /// <summary>
        /// The log
        /// </summary>
        private readonly log4net.ILog _log;

        /// <summary>
        /// Initializes a new instance of the <see cref="Log4NetWrapper"/> class.
        /// </summary>
        /// <param name="log">The log.</param>
        public Log4NetWrapper(log4net.ILog log)
        {
            _log = log;
        }

        /// <summary>
        /// Gets a value indicating whether [is debug enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [is debug enabled]; otherwise, <c>false</c>.
        /// </value>
        bool ILog.IsDebugEnabled
        {
            get { return _log.IsDebugEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether [is information enabled].
        /// </summary>
        /// <value>
        /// <c>true</c> if [is information enabled]; otherwise, <c>false</c>.
        /// </value>
        bool ILog.IsInfoEnabled
        {
            get { return _log.IsInfoEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether [is warn enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [is warn enabled]; otherwise, <c>false</c>.
        /// </value>
        bool ILog.IsWarnEnabled
        {
            get { return _log.IsWarnEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether [is error enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [is error enabled]; otherwise, <c>false</c>.
        /// </value>
        bool ILog.IsErrorEnabled
        {
            get { return _log.IsErrorEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether [is fatal enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [is fatal enabled]; otherwise, <c>false</c>.
        /// </value>
        bool ILog.IsFatalEnabled
        {
            get { return _log.IsFatalEnabled; }
        }

        /// <summary>
        /// Debugs the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        void ILog.Debug(object message)
        {
            _log.Debug(message);
        }

        /// <summary>
        /// Debugs the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="exception">The exception.</param>
        void ILog.Debug(object message, Exception exception)
        {
            _log.Debug(message, exception);
        }

        /// <summary>
        /// Informations the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        void ILog.Info(object message)
        {
            _log.Info(message);
        }

        /// <summary>
        /// Informations the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="exception">The exception.</param>
        void ILog.Info(object message, Exception exception)
        {
            _log.Info(message, exception);
        }

        /// <summary>
        /// Warns the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        void ILog.Warn(object message)
        {
            _log.Warn(message);
        }

        /// <summary>
        /// Warns the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="exception">The exception.</param>
        void ILog.Warn(object message, Exception exception)
        {
            _log.Warn(message, exception);
        }

        /// <summary>
        /// Errors the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        void ILog.Error(object message)
        {
            _log.Error(message);
        }

        /// <summary>
        /// Errors the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="exception">The exception.</param>
        void ILog.Error(object message, Exception exception)
        {
            _log.Error(message, exception);
        }

        /// <summary>
        /// Fatals the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        void ILog.Fatal(object message)
        {
            _log.Fatal(message);
        }

        /// <summary>
        /// Fatals the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="exception">The exception.</param>
        void ILog.Fatal(object message, Exception exception)
        {
            _log.Fatal(message, exception);
        }

        /// <summary>
        /// Gets the log file.
        /// </summary>
        /// <param name="appenderName">Name of the appender.</param>
        /// <returns>
        /// Returns log file path
        /// </returns>
        string ILog.GetFile(string appenderName)
        {
            IAppender[] appenders = _log.Logger.Repository.GetAppenders();
            // Check each appender this logger has
            foreach (IAppender appender in appenders)
            {
                Type t = appender.GetType();
                // Get the file name from the first FileAppender found and return
                if ((t == typeof (FileAppender) || t == typeof (RollingFileAppender)) && (string.IsNullOrWhiteSpace(appenderName) || string.Equals(appenderName, appender.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    return ((FileAppender) appender).File;
                }
            }
            return string.Empty;
        }
    }
}
