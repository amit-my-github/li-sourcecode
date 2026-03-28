using LI.Logging.Log4NetLogger;
using LI.Web.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace LI.Web.Core.General
{
    /// <summary>
    /// General class for handling Error and Exception management.
    /// </summary>
    public class LoggingManager : ILoggingManager
    {
        #region Member Variables

        /// <summary>
        /// The error identifier
        /// </summary>
        public const string ErrorId = "ErrorId";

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
        /// <param name="ex">The exception.</param>
        /// <param name="context">The http context.</param>
        public void LogException(Exception ex, HttpContextBase context)
        {
            var exMessage = string.Concat(ex, GetAdditionalMessage(ex));
            var errorId = GetErrorId(ex);
            if (SessionManager.UserId.HasValue && SessionManager.UserId.Value > 0)
            {
                exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Token]: {0}", SessionManager.UserId.Value);
            }
            if (context != null)
            {
                var subSiteCode = SessionManager.UserId.HasValue ? SubSiteManager.GetSubSiteCode() : LI.Core.Common.Constants.SubSiteCode.DefaultSubSiteCode;
                if (!string.IsNullOrWhiteSpace(subSiteCode))
                {
                    exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Site]: {0}", subSiteCode);
                }
                if (!string.IsNullOrWhiteSpace(context.Request.RawUrl))
                {
                    exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[RawUrl]: {0}", context.Request.RawUrl);
                }
                else
                {
                    if (context.Request.Url != null && !string.IsNullOrWhiteSpace(context.Request.Url.AbsoluteUri))
                    {
                        exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[AbsoluteUrl]: {0}", context.Request.Url.AbsoluteUri);
                    }
                }
                if (!string.IsNullOrWhiteSpace(context.Request.UserAgent))
                {
                    exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[UserAgent]: {0}", context.Request.UserAgent);
                }
                if (ex is HttpAntiForgeryException)
                {
                    if (!string.IsNullOrWhiteSpace(context.Request.Headers["RequestVerificationToken"]))
                    {
                        exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Header Request Token]: {0}", context.Request.Headers["RequestVerificationToken"]);
                    }
                    if (!string.IsNullOrWhiteSpace(context.Request.Form["__RequestVerificationToken"]))
                    {
                        exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Form Request Token]: {0}", context.Request.Form["__RequestVerificationToken"]);
                    }
                    var httpCookie = context.Request.Cookies[AntiForgeryConfig.CookieName];
                    if (httpCookie != null && !string.IsNullOrWhiteSpace(httpCookie.Value))
                    {
                        exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Cookie Value]: {0}", httpCookie.Value);
                    }
                    var isAjaxCall = string.Equals("XMLHttpRequest", context.Request.Headers["x-requested-with"], StringComparison.OrdinalIgnoreCase);
                    exMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Ajax Request]: {0}", isAjaxCall ? "Yes" : "No");
                }
            }
            LogError(exMessage, errorId);
        }

        /// <summary>
        /// Logs the exception.
        /// </summary>
        /// <param name="ex">The ex.</param>
        public static void LogException(Exception ex)
        {
            var errorId = GetErrorId(ex);
            LogError(ex.ToString(), errorId);
        }

        /// <summary>
        /// Logs the error message.
        /// </summary>
        /// <param name="errorMessage">The error message.</param>
        /// <param name="context">The context.</param>
        /// <param name="errorId">The error identifier.</param>
        [SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public void LogErrorMessage(string errorMessage, HttpContextBase context, string errorId = null)
        {
            if (SessionManager.UserId.HasValue && SessionManager.UserId.Value > 0)
            {
                errorMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Token]: {0}", SessionManager.UserId.Value);
            }
            if (context != null)
            {
                try
                {
                    var subSiteCode = CommonFunction.GetSubSiteCode(context);
                    if (!string.IsNullOrWhiteSpace(subSiteCode))
                    {
                        errorMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[Site]: {0}", subSiteCode);
                    }
                }
                catch (Exception ex)
                {
                    LogError(ex.ToString(), null);
                }
                //Log RawUrl or AbsoluteUrl.
                if (!string.IsNullOrWhiteSpace(context.Request.RawUrl))
                {
                    errorMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[RawUrl]: {0}", context.Request.RawUrl);
                }
                else
                {
                    if (context.Request.Url != null && !string.IsNullOrWhiteSpace(context.Request.Url.AbsoluteUri))
                    {
                        errorMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[AbsoluteUrl]: {0}", context.Request.Url.AbsoluteUri);
                    }
                }
                if (!string.IsNullOrWhiteSpace(context.Request.UserAgent))
                {
                    errorMessage += Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[UserAgent]: {0}", context.Request.UserAgent);
                }
            }
            LogError(errorMessage, errorId);
        }

        /// <summary>
        /// Writes the document open log.
        /// </summary>
        /// <param name="request">The request.</param>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "ErrorId")]
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "This method used to write error in file and database. So prevent exception throw if unable to write in database.")]
        public static void WriteDocumentOpenLog(WriteDocumentOpenLogRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.MainUrl))
            {
                request.Message = request.Message + Environment.NewLine + "[Url]: " + request.MainUrl;
            }

            if (!string.IsNullOrWhiteSpace(request.DocId))
            {
                request.Message = request.Message + Environment.NewLine + "[Document Id]: " + request.DocId;
            }

            if (!string.IsNullOrWhiteSpace(request.MachineName))
            {
                request.Message = request.Message + Environment.NewLine + "[Machine Name]: " + request.MachineName;
            }
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                if (!string.IsNullOrWhiteSpace(request.SourceFrom))
                {
                    request.Message += Environment.NewLine + "[Search Type]: " + request.SourceFrom;
                }
                request.Message += " [" + request.SearchText + "]";
            }
            if (SessionManager.UserId.HasValue)
            {
                request.Message = request.Message + Environment.NewLine + "[Token]: " + SessionManager.UserId.Value.ToString(CultureInfo.InvariantCulture);
            }
            request.Message = request.Message + Environment.NewLine + "[Site]: " + SubSiteManager.GetSubSiteCode();
            if (!string.IsNullOrWhiteSpace(request.DateAdded))
            {
                request.Message = request.Message + Environment.NewLine + "[Date Added]: " + request.DateAdded;
            }
            if (!string.IsNullOrWhiteSpace(request.ErrorId))
            {
                request.Message = request.Message + Environment.NewLine + "[ErrorId]: " + request.ErrorId;
            }
            LogErrorBasedOnErrorType(request.Message, request.LogType, request.ErrorId);
        }
        
        /// <summary>
        /// Adds the error identifier.
        /// </summary>
        /// <returns>
        /// Returns error id
        /// </returns>
        public static string AddErrorId(Exception ex)
        {
            var errorId = Guid.NewGuid().ToString();
            if (ex.Data.Contains(ErrorId))
            {
                errorId = ex.Data[ErrorId].ToString();
            }
            else
            {
                ex.Data.Add(ErrorId, errorId);
            }
            return errorId;
        }
        
        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="errorMessage">The error message.</param>
        /// <param name="errorId">The error identifier.</param>
        private static void LogError(string errorMessage, string errorId)
        {
            SetErrorId(errorId);
            ApplicationLogManager.Logger.Error(errorMessage);
            RemoveErrorId();
        }

        /// <summary>
        /// Sets the error identifier.
        /// </summary>
        /// <param name="errorId">The error identifier.</param>
        private static void SetErrorId(string errorId)
        {
            log4net.LogicalThreadContext.Properties[ErrorId] = !string.IsNullOrWhiteSpace(errorId) ? errorId : string.Empty;
        }

        /// <summary>
        /// Removes the error identifier.
        /// </summary>
        private static void RemoveErrorId()
        {
            log4net.LogicalThreadContext.Properties.Remove(ErrorId);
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
                extraData = ex.Data.Cast<DictionaryEntry>().Aggregate(extraData, (current, data) => current + Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[{0}]: {1}", data.Key, data.Value));
            }
            if (AdditionalData.Any())
            {
                extraData = AdditionalData.Aggregate(extraData, (current, data) => current + Environment.NewLine + string.Format(CultureInfo.InvariantCulture, "[{0}]: {1}", data.Key, data.Value));
            }
            return extraData;
        }

        private static string GetErrorId(Exception ex)
        {
            return ex!= null && ex.Data.Contains(ErrorId) ? ex.Data[ErrorId].ToString() : null;
        }

        /// <summary>
        /// Logs the type of the error based on error.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="logType">Type of the log.</param>
        /// <param name="errorId">The error identifier.</param>
        private static void LogErrorBasedOnErrorType(string message, LogType logType, string errorId)
        {
            SetErrorId(errorId);
            switch (logType)
            {
                case LogType.Info:
                    ApplicationLogManager.Logger.Info(message);
                    break;
                case LogType.Warning:
                    ApplicationLogManager.Logger.Warn(message);
                    break;
                case LogType.Debug:
                    ApplicationLogManager.Logger.Debug(message);
                    break;
                case LogType.Error:
                    ApplicationLogManager.Logger.Error(message);
                    break;
            }
            RemoveErrorId();
        }

        #endregion
    }
}