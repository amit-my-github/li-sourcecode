using LI.Core.Common.Constants;
using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Tree neighbors controller class
    /// </summary>
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class GetTreeNeighborsController : Controller
    {
        #region Member variables

        /// <summary>
        /// The _log manager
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
        /// Indexes the specified tree identifier.
        /// </summary>
        /// <param name="treeId">The tree identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="neighborsAbove">The neighbors above.</param>
        /// <param name="neighborsBelow">The neighbors below.</param>
        /// <returns>return json result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception and return status=TECH_ERROR")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "crabUrl"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sfx")]
        public ActionResult Index(string treeId, string source, string neighborsAbove, string neighborsBelow)
        {
            treeId = CommonFunction.RemoveUnsafeCharacters(treeId);
            source = CommonFunction.RemoveUnsafeCharacters(source);
            var responseResult = string.Empty;
            var backEndUrl = string.Empty;

            try
            {
                var crabUrl = AppSettingManager.CrabBaseUrl;
                if (!SessionManager.UserId.HasValue && Request != null && string.IsNullOrWhiteSpace(Request.Headers["token"]))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
                }
                if (string.IsNullOrWhiteSpace(treeId))
                {
                    throw new ArgumentNullException(nameof(treeId));
                }
                if (string.IsNullOrWhiteSpace(source))
                {
                    throw new ArgumentNullException(nameof(source));
                }
                
                var negAbove = 0;
                var negBelow = 0;
                var negBelowResult = false;
                var negAboveResult = false;
                if (!string.IsNullOrWhiteSpace(neighborsAbove))
                {
                    negAboveResult = int.TryParse(neighborsAbove, out negAbove);
                }
                if (!string.IsNullOrWhiteSpace(neighborsBelow))
                {
                    negBelowResult = int.TryParse(neighborsBelow, out negBelow);
                }
                HttpWebResponse resp = null;

                //Compose backend URL and http request
                backEndUrl = crabUrl + "/content/viewer/tree/neighborhood/" + HttpUtility.UrlPathEncode(source) + "/" + treeId + "?neighborsAbove=" + (negAboveResult ? negAbove : 0).ToString(CultureInfo.InvariantCulture) + "&neighborsBelow=" + (negBelowResult ? negBelow : 0).ToString(CultureInfo.InvariantCulture);

                //Do the call to the backend URL and write the output when successful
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
                var errMessageVal = "Error in GetTreeNeighbors. ErrorId:" + errorId + " DocID: " + (!string.IsNullOrWhiteSpace(treeId) ? treeId : string.Empty) + " CrabUrl: " + backEndUrl + Environment.NewLine + wex.Message + Environment.NewLine + " [Stack]:" + wex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext, errorId: errorId);
                responseResult = "{\"errorId\":\"" + errorId + "\",\"error\":\"ERROR requesting content from backend!\"}";
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid().ToString();
                var errMessageVal = "Error in GetTreeNeighbors. ErrorId:" + errorId + " DocID: " + (!string.IsNullOrWhiteSpace(treeId) ? treeId : string.Empty) + " CrabUrl: " + backEndUrl + Environment.NewLine + ex.Message + Environment.NewLine + " [Stack]:" + ex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext, errorId: errorId);
                responseResult = "{\"errorId\":\"" + errorId + "\",\"error\":\"ERROR while processing request!\"}";
            }
            return Content(responseResult, ContentType.ApplicationJson);
        }

        #endregion
        
    }

}

