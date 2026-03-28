using System;

namespace LI.Logging.Log4NetLogger
{
    /// <summary>
    /// Log4 net factory class
    /// </summary>
    public class Log4NetFactory : ILogFactory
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
            return new Log4NetWrapper(log4net.LogManager.GetLogger(name));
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
            return new Log4NetWrapper(log4net.LogManager.GetLogger(type));
        }
    }
}
