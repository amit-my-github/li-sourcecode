using System;

namespace LI.Logging.Log4NetLogger
{
    /// <summary>
    /// Creates an empty logger. Used when no other factories are installed.
    /// </summary>
    public class NullLoggerFactory : ILogFactory
    {
        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns log
        /// </returns>
        public ILog GetLogger(string name)
        {
            return NullLogger.Instance;
        }

        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>
        /// Returns log
        /// </returns>
        public ILog GetLogger(Type type)
        {
            return NullLogger.Instance;
        }

        #region NullLogger

        /// <summary>
        /// Null logger class
        /// </summary>
        private sealed class NullLogger : ILog
        {
            /// <summary>
            /// The instance
            /// </summary>
            internal static readonly ILog Instance = new NullLogger();

            /// <summary>
            /// Prevents a default instance of the <see cref="NullLogger"/> class from being created.
            /// </summary>
            private NullLogger() { }

            #region ILog

            /// <summary>
            /// Gets a value indicating whether [is debug enabled].
            /// </summary>
            /// <value>
            ///   <c>true</c> if [is debug enabled]; otherwise, <c>false</c>.
            /// </value>
            bool ILog.IsDebugEnabled
            {
                get { return false; }
            }

            /// <summary>
            /// Gets a value indicating whether [is information enabled].
            /// </summary>
            /// <value>
            /// <c>true</c> if [is information enabled]; otherwise, <c>false</c>.
            /// </value>
            bool ILog.IsInfoEnabled
            {
                get { return false; }
            }

            /// <summary>
            /// Gets a value indicating whether [is warn enabled].
            /// </summary>
            /// <value>
            ///   <c>true</c> if [is warn enabled]; otherwise, <c>false</c>.
            /// </value>
            bool ILog.IsWarnEnabled
            {
                get { return false; }
            }

            /// <summary>
            /// Gets a value indicating whether [is error enabled].
            /// </summary>
            /// <value>
            ///   <c>true</c> if [is error enabled]; otherwise, <c>false</c>.
            /// </value>
            bool ILog.IsErrorEnabled
            {
                get { return false; }
            }

            /// <summary>
            /// Gets a value indicating whether [is fatal enabled].
            /// </summary>
            /// <value>
            ///   <c>true</c> if [is fatal enabled]; otherwise, <c>false</c>.
            /// </value>
            bool ILog.IsFatalEnabled
            {
                get { return false; }
            }

            /// <summary>
            /// Debugs the specified message.
            /// </summary>
            /// <param name="message">The message.</param>
            void ILog.Debug(object message) 
            { 
                // keep empty
            }

            /// <summary>
            /// Debugs message.
            /// </summary>
            /// <param name="message">The message.</param>
            /// <param name="exception">The exception.</param>
            void ILog.Debug(object message, Exception exception)
            {
                // keep empty
            }

            /// <summary>
            /// Information message.
            /// </summary>
            /// <param name="message">The message.</param>
            void ILog.Info(object message)
            {
                // keep empty
            }

            /// <summary>
            /// Information message.
            /// </summary>
            /// <param name="message">The message.</param>
            /// <param name="exception">The exception.</param>
            void ILog.Info(object message, Exception exception)
            {
                // keep empty
            }

            /// <summary>
            /// Warns the specified message.
            /// </summary>
            /// <param name="message">The message.</param>
            void ILog.Warn(object message)
            {
                // keep empty
            }

            /// <summary>
            /// Warns the specified message.
            /// </summary>
            /// <param name="message">The message.</param>
            /// <param name="exception">The exception.</param>
            void ILog.Warn(object message, Exception exception)
            {
                // keep empty
            }

            /// <summary>
            /// Errors the specified message.
            /// </summary>
            /// <param name="message">The message.</param>
            void ILog.Error(object message)
            {
                // keep empty
            }

            /// <summary>
            /// Errors the specified message.
            /// </summary>
            /// <param name="message">The message.</param>
            /// <param name="exception">The exception.</param>
            void ILog.Error(object message, Exception exception)
            {
                // keep empty
            }

            /// <summary>
            /// Fatal message.
            /// </summary>
            /// <param name="message">The message.</param>
            void ILog.Fatal(object message)
            {
                // keep empty
            }

            /// <summary>
            /// Fatal message.
            /// </summary>
            /// <param name="message">The message.</param>
            /// <param name="exception">The exception.</param>
            void ILog.Fatal(object message, Exception exception)
            {
                // keep empty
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
                return string.Empty;
            }

            #endregion
        }

        #endregion
    }
}
