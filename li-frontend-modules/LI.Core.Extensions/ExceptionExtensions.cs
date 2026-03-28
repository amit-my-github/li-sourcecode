using System;
using System.Text;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Exception extensions class
    /// </summary>
    public static class ExceptionExtensions
    {
        #region Methods

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns data
        /// </returns>
        public static object GetData(this Exception exception, object key)
        {
            return exception != null && exception.Data.Count > 0 && exception.Data.Contains(key) ? exception.Data[key].ToString() : (object)null;
        }

        /// <summary>
        /// Gets the stack trace.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <returns>
        /// Returns stack trace
        /// </returns>
        public static string GetStackTrace(this Exception exception)
        {
            var stackTrace = new StringBuilder();
            if (exception != null)
            {
                stackTrace.Append(exception.Message + Environment.NewLine + exception.StackTrace);
                while (exception.InnerException != null)
                {
                    exception = exception.InnerException;
                    stackTrace.Insert(0, exception.Message + Environment.NewLine + exception.StackTrace + Environment.NewLine);
                }
            }
            return stackTrace.ToString();
        }

        #endregion
    }
}
