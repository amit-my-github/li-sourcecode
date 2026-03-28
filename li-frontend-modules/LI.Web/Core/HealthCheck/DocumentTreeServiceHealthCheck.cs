using LI.Core.Common.Constants;
using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using System;
using System.Net;
using LI.Web.ViewModel;

namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Document tree service health check class
    /// </summary>
    public class DocumentTreeServiceHealthCheck : IHealthCheck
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

        #region Method

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Return health info model class with name and status for document tree service
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Call of this function never throw exception but it set status to dead."), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        public HealthInfoViewModel CheckHealth(System.Web.HttpContextBase httpContext)
        {
            var healthInfo = new HealthInfoViewModel { Name = LI.Core.Common.Constants.HealthCheck.DocumentTreeService };
            var localPresentationHealthCheckUrl = AppSettingManager.LocalPresentationHealthCheckUrl;

            var req = (HttpWebRequest)WebRequest.Create(localPresentationHealthCheckUrl);
            HttpWebResponse resp = null;
            try
            {
                resp = (HttpWebResponse)req.GetResponse();
                switch (resp.StatusCode)
                {
                    case HttpStatusCode.OK:
                        healthInfo.Status = HealthCheckStatus.Ok;
                        break;
                    default:
                        healthInfo.Status = HealthCheckStatus.Dead;
                        break;
                }
            }
            catch (Exception ex)
            {
                ex.Data.Add("RemoteApplicationUrl", localPresentationHealthCheckUrl);
                LogManager.LogException(ex, httpContext);
                healthInfo.Status = HealthCheckStatus.Dead;
            }
            finally
            {
                resp?.Close();
            }
            return healthInfo;
        }

        #endregion
    }
}