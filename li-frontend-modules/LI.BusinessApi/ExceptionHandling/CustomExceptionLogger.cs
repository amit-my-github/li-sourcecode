using System;
using System.Net.Http;
using System.Text;
using System.Web.Http.ExceptionHandling;

namespace LI.BusinessApi.ExceptionHandling
{
    /// <summary>
    /// Custom exception logger class
    /// </summary>
    internal class CustomExceptionLogger : ExceptionLogger
    {
        #region Methods


        /// <summary>
        /// When overridden in a derived class, logs the exception synchronously.
        /// </summary>
        /// <param name="context">The exception logger context.</param>
        public override void Log(ExceptionLoggerContext context)
        {
            if (context != null)
            {
                WriteException(context.Request, context.Exception);
            }
        }

        /// <summary>
        /// Writes the exception.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="appException">The application exception.</param>
        private static void WriteException(HttpRequestMessage request, Exception appException)
        {
            if (appException == null) return;
            var errorMessage = appException.InnerException != null ? appException.Message : string.Empty;
            var innerException = appException.InnerException ?? appException;

            errorMessage += innerException.Message;
            var stackTrace = GetStackTrace(appException);
            var requestUrl = string.Empty;
            if (request?.RequestUri != null)
            {
                requestUrl = request.RequestUri.AbsoluteUri;
            }
            
            var errorText = errorMessage + Environment.NewLine +
                            stackTrace + Environment.NewLine +
                            "[Url]: " + requestUrl + Environment.NewLine;

            Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(errorText);
        }

        /// <summary>
        /// Gets the stack trace.
        /// </summary>
        /// <param name="appException">The application exception.</param>
        /// <returns>
        /// Returns stack trace
        /// </returns>
        private static string GetStackTrace(Exception appException)
        {            
            var stackTrace = new StringBuilder();
            if (appException != null)
            {
                stackTrace.Append(appException.StackTrace);
                while (appException.InnerException != null)
                {
                    appException = appException.InnerException;
                    stackTrace.Insert(0, appException.Message + Environment.NewLine + appException.StackTrace + Environment.NewLine);
                }
            }
            return stackTrace.ToString();
        }

        #endregion
    }
}
