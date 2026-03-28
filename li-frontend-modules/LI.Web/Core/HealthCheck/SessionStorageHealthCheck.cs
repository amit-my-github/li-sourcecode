using LI.Core.Common.Constants;
using LI.Web.Core.General;
using LI.Web.ViewModel;
using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Session storage health check class
    /// </summary>
    public class SessionStorageHealthCheck : IHealthCheck
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The health check session storage controller
        /// </summary>
        private const string HealthCheckSessionStorageController = "healthchecksession";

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

        #region Method

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Return health info model class with name and status for session database
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Call of this function never throw exception but it set status to dead."), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        public HealthInfoViewModel CheckHealth(HttpContextBase httpContext)
        {
            var healthInfo = new HealthInfoViewModel { Name = LI.Core.Common.Constants.HealthCheck.SessionDatabase };
            var targetController = string.Concat(WebsiteUrlManager.SessionHealthCheckUrl, HealthCheckSessionStorageController);
            var req = (HttpWebRequest)WebRequest.Create(targetController + "/setsession");
            HttpWebResponse resp = null;
            try
            {
                req.CookieContainer = new CookieContainer();
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidationCb;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections
                resp = (HttpWebResponse)req.GetResponse();
                switch (resp.StatusCode)
                {
                    case HttpStatusCode.OK:
                        var cookie = resp.Cookies[General.WebConstants.GeneralCookieKeyName.SessionCookieName];
                        healthInfo.Status = cookie != null && !string.IsNullOrWhiteSpace(cookie.Value) ? HealthCheckStatus.Ok : HealthCheckStatus.Ill;
                        break;
                    case HttpStatusCode.Conflict:
                        healthInfo.Status = HealthCheckStatus.Ill;
                        break;
                    default:
                        healthInfo.Status = HealthCheckStatus.Dead;
                        break;
                }
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex, httpContext);
                healthInfo.Status = HealthCheckStatus.Dead;
            }
            finally
            {
                resp?.Close();
            }
            return healthInfo;
        }

        /// <summary>
        /// Remotes the certificate validation cb.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="certificate">The certificate.</param>
        /// <param name="chain">The chain.</param>
        /// <param name="sslPolicyErrors">The SSL policy errors.</param>
        /// <returns>
        /// Return Boolean
        /// </returns>
        private static bool RemoteCertificateValidationCb(object sender, X509Certificate certificate, X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
        #endregion
    }
}