using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Logging;
using StructureMap;
using System;
using System.Net.Http;
using System.Web.Http.ExceptionHandling;

namespace LI.WebApi.Core.ExceptionHandling
{
    /// <summary>
    /// Application exception logger class
    /// </summary>
    public class ApplicationExceptionLogger : ExceptionLogger
    {
        #region Member Variables

        /// <summary>
        /// The logging manager
        /// </summary>
        private ILoggingManager _loggingManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingManager LoggingService
        {
            get { return _loggingManager ?? (_loggingManager = ObjectFactory.Container.GetInstance<ILoggingManager>()); }
            set { _loggingManager = value; }
        }

        #endregion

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
        private void WriteException(HttpRequestMessage request, Exception appException)
        {
            if (appException == null) return;

            appException.Data.Add(ExceptionDataKeys.ErrorId, Guid.NewGuid().ToString());
            var innerException = appException.InnerException ?? appException;
            LoggingService.LogException(innerException, request);
        }

        #endregion
    }
}