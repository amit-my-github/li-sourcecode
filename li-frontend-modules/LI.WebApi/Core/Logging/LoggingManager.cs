using LI.Core.Extensions;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using Microsoft.Owin;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;

namespace LI.WebApi.Core.Logging
{
    /// <summary>
    /// Logging manager class
    /// </summary>
    public class LoggingManager : ILoggingManager
    {
        #region Member Variables
        
        /// <summary>
        /// The log data format
        /// </summary>
        private const string LogDataFormat = "[{0}]: {1}";

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the additional data.
        /// </summary>
        /// <value>
        /// The additional data.
        /// </value>
        public Dictionary<string, string> AdditionalData { get; set; }
        
        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="LoggingManager"/> class.
        /// </summary>
        public LoggingManager()
        {
            AdditionalData = new Dictionary<string, string>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="request">The request.</param>
        public void LogException(Exception exception, HttpRequestMessage request)
        {
            var logMessage = new StringBuilder();
            logMessage.Append(exception.Message);
            logMessage.Append(Environment.NewLine);
            logMessage.Append(exception.GetStackTrace());
            logMessage.Append(GetAdditionalMessage(exception));
            logMessage.Append(GetRequestData(request));
            LogMessage(logMessage.ToString());
        }

        /// <summary>
        /// Logs the exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <param name="request">The request.</param>
        public void LogException(Exception exception, IOwinRequest request)
        {
            var logMessage = new StringBuilder();
            logMessage.Append(exception.Message);
            logMessage.Append(Environment.NewLine);
            logMessage.Append(exception.GetStackTrace());
            logMessage.Append(GetAdditionalMessage(exception));
            logMessage.Append(GetRequestData(request));
            LogMessage(logMessage.ToString());
        }

        /// <summary>
        /// Gets the request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns request data
        /// </returns>
        private static string GetRequestData(HttpRequestMessage request)
        {
            var data = new StringBuilder();
            if (request != null)
            {
                if (request.RequestUri != null)
                {
                    data.Append(Environment.NewLine + string.Format(CultureInfo.InvariantCulture, LogDataFormat, "Url", request.RequestUri.AbsoluteUri));
                }
                var subSiteCode = request.GetHeader(Headers.SubSiteCode);
                data.Append(Environment.NewLine + string.Format(CultureInfo.InvariantCulture, LogDataFormat, "SubSiteCode", !string.IsNullOrWhiteSpace(subSiteCode) ? subSiteCode : LI.Core.Common.Constants.SubSiteCode.DefaultSubSiteCode));                
            }
            return data.ToString();
        }

        /// <summary>
        /// Gets the request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns request data
        /// </returns>
        private static string GetRequestData(IOwinRequest request)
        {
            var data = new StringBuilder();
            if (request != null)
            {
                if (request.Uri != null)
                {
                    data.Append(Environment.NewLine + string.Format(CultureInfo.InvariantCulture, LogDataFormat, "Url", request.Uri.AbsoluteUri));
                }
                var subSiteCode = request.GetHeader(Headers.SubSiteCode);
                data.Append(Environment.NewLine + string.Format(CultureInfo.InvariantCulture, LogDataFormat, "SubSiteCode", !string.IsNullOrWhiteSpace(subSiteCode) ? subSiteCode : LI.Core.Common.Constants.SubSiteCode.DefaultSubSiteCode));                
            }
            return data.ToString();
        }

        /// <summary>
        /// Gets the additional message.
        /// </summary>
        /// <param name="ex">The exception.</param>
        /// <returns>
        /// Returns additional message
        /// </returns>
        private string GetAdditionalMessage(Exception ex)
        {
            var extraData = string.Empty;
            if (ex.Data.Count > 0)
            {
                extraData = ex.Data.Cast<DictionaryEntry>().Aggregate(extraData, (current, data) => current + Environment.NewLine + string.Format(CultureInfo.InvariantCulture, LogDataFormat, data.Key, data.Value));
            }
            if (AdditionalData.Any())
            {
                extraData = AdditionalData.Aggregate(extraData, (current, data) => current + Environment.NewLine + string.Format(CultureInfo.InvariantCulture, LogDataFormat, data.Key, data.Value));
            }
            return extraData;
        }

        /// <summary>
        /// Logs the message.
        /// </summary>
        /// <param name="logMessage">The log message.</param>
        private static void LogMessage(string logMessage)
        {
            LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(logMessage);
        }
        
        #endregion
    }
}