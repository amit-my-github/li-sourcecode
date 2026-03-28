using LI.Core.Common.Constants;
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
    /// Tree path controller class
    /// </summary>
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class GetTreePathController : Controller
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

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <param name="sfx">The SFX.</param>
        /// <returns>Returns action result.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception and return status=TECH_ERROR")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "crabUrl"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sfx")]
        public ActionResult Index(string sfx)
        {
            sfx = CommonFunction.RemoveUnsafeCharacters(sfx);
            var responseResult = string.Empty;
            var backEndUrl = string.Empty;
            try
            {
                var crabUrl = AppSettingManager.CrabBaseUrl;

                if (!SessionManager.UserId.HasValue && Request != null && string.IsNullOrWhiteSpace(Request.Headers["token"]))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
                }
                if (string.IsNullOrWhiteSpace(sfx))
                {
                    throw new ArgumentNullException(nameof(sfx));
                }
                
                HttpWebResponse resp = null;
                //Compose backend URL and http request
                backEndUrl = crabUrl + "/content/viewer/tree/path/document/" + sfx;
                //Do the call to the backend URL and write the output when succesful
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
                            if (!string.IsNullOrWhiteSpace(results))
                            {
                                responseResult = results;
                            }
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
                var errMessageVal = "Error in GetTreePath. ErrorId:" + errorId + " DocID: " + (!string.IsNullOrWhiteSpace(sfx) ? sfx : string.Empty) + ErrorLogDetails.RemoteApplicationUrl + backEndUrl + Environment.NewLine + wex.Message + Environment.NewLine + " [Stack]:" + wex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext, errorId: errorId);
                responseResult = "{\"errorId\":\"" + errorId + "\",\"error\":\"ERROR requesting content from backend!\"}";
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid().ToString();
                var errMessageVal = "Error in GetTreePath. ErrorId:" + errorId + " DocID: " + (!string.IsNullOrWhiteSpace(sfx) ? sfx : string.Empty) + ErrorLogDetails.RemoteApplicationUrl + Environment.NewLine + ex.Message + Environment.NewLine + " [Stack]:" + ex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext, errorId: errorId);
                responseResult = "{\"errorId\":\"" + errorId + "\",\"error\":\"ERROR while processing request!\"}";
            }
            return Content(responseResult, ContentType.ApplicationJson);
        }



        #endregion
        
    }
}