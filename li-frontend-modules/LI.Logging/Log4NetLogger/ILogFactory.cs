using System;

namespace LI.Logging.Log4NetLogger
{
    /// <summary>
    /// Interface for the log factory.
    /// </summary>
    public interface ILogFactory
    {
        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns log
        /// </returns>
        ILog GetLogger(string name);

        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>
        /// Returns log
        /// </returns>
        ILog GetLogger(Type type);
    }
}
