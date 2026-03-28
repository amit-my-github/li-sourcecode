using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using System;
using System.IO;
using System.Net;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Get tree root controller class
    /// </summary>
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class GetTreeRootController : Controller
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        #endregion

        #region Action


        /// <summary>
        /// Indexes the specified SFX.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="sourceName">Name of the source.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ActionResult Index(string sourceId, string sourceName)
        {
            sourceId = CommonFunction.RemoveUnsafeCharacters(sourceId);
            sourceName = CommonFunction.RemoveUnsafeCharacters(sourceName);
            var responseResult = string.Empty;
            var backEndUrl = string.Empty;
            try
            {
                if (!SessionManager.UserId.HasValue && Request != null && string.IsNullOrWhiteSpace(Request.Headers["token"]))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
                }
                if (string.IsNullOrWhiteSpace(sourceId) && string.IsNullOrWhiteSpace(sourceName))
                {
                    throw new ArgumentNullException("sourceId");
                }
                HttpWebResponse resp = null;
                string queryString = string.Empty;
                if (!string.IsNullOrWhiteSpace(sourceId))
                {
                    queryString = "sourceId=" + sourceId.ToUrlEncode();
                }
                if (!string.IsNullOrWhiteSpace(sourceName))
                {
                    if (!string.IsNullOrWhiteSpace(queryString))
                    {
                        queryString += "&";
                    }
                    queryString += "sourceName=" + sourceName.ToUrlEncode();
                }
                backEndUrl = AppSettingManager.CrabBaseUrl + "/content/viewer/tree/root?" + queryString;
                try
                {
                    var serviceUri = new Uri(backEndUrl);
                    var req = (HttpWebRequest)WebRequest.Create(serviceUri);
                    req.Accept = "application/json";
                    resp = (HttpWebResponse)req.GetResponse();
                    var resStream = resp.GetResponseStream();
                    if (resStream != null)
                    {
                        using (var sr = new StreamReader(resStream))
                        {
                            var results = sr.ReadToEnd();
                            responseResult = results;
                        }
                    }
                }
                finally
                {
                    if (resp != null)
                    {
                        resp.Close();
                    }
                }
            }
            catch (WebException wex)
            {
                var errorId = Guid.NewGuid().ToString();
                var errMessageVal = ConstructErrorMessage(sourceId, sourceName, errorId);
                errMessageVal = errMessageVal + " CrabUrl: " + backEndUrl + Environment.NewLine + wex.Message + Environment.NewLine + " [Stack]:" + wex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext, errorId: errorId);
                responseResult = "{\"errorId\":\"" + errorId + "\",\"error\":\"ERROR requesting content from backend!\"}";
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid().ToString();
                var errMessageVal = ConstructErrorMessage(sourceId, sourceName, errorId);
                errMessageVal = errMessageVal + " CrabUrl: " + backEndUrl + Environment.NewLine + ex.Message + Environment.NewLine + " [Stack]:" + ex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext, errorId: errorId);
                responseResult = "{\"errorId\":\"" + errorId + "\",\"error\":\"ERROR while processing request!\"}";
            }
            return Content(responseResult, ContentType.ApplicationJson);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Constructs the error message.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="sourceName">Name of the source.</param>
        /// <param name="errorId">The error identifier.</param>
        /// <returns>
        /// Returns error message 
        /// </returns>
        private static string ConstructErrorMessage(string sourceId, string sourceName, string errorId)
        {
            var errMessageVal = string.Empty;
            if (!string.IsNullOrWhiteSpace(sourceId))
            {
                errMessageVal = " sourceId: " + sourceId;
            }
            if (!string.IsNullOrWhiteSpace(sourceName))
            {
                if (!string.IsNullOrWhiteSpace(errMessageVal))
                {
                    errMessageVal += " & ";
                }
                errMessageVal += " sourceName: " + sourceName;
            }
            return "Error in GetTreeRoot. ErrorId:" + errorId + errMessageVal;
        }

        #endregion

    }
}