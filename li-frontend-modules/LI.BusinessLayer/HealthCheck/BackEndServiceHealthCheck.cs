using LI.Core.Common.Constants;
using LI.Model.BusinessModel.HealthCheck;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Backend service health check class
    /// </summary>
    public class BackEndServiceHealthCheck : BusinessBase, IHealthCheck
    {
        #region Member variables

        /// <summary>
        /// The document download time out
        /// </summary>
        private readonly int _documentDownloadTimeOut;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BackEndServiceHealthCheck"/> class.
        /// </summary>
        /// <param name="documentDownloadTimeout">The document download timeout.</param>
        [ExcludeFromCodeCoverage]
        public BackEndServiceHealthCheck(int documentDownloadTimeout)
        {
            _documentDownloadTimeOut = documentDownloadTimeout;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Check the health.
        /// </summary>
        /// <returns>
        /// Return health info model for backend content service dependency
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [ExcludeFromCodeCoverage]
        public HealthInfo CheckHealth()
        {
            var healthInfo = new HealthInfo { Name = Core.Common.Constants.HealthCheck.ContentService };
            var localPresentationHealthCheckUrl = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LocalPresentationHealthCheckUrl, SubSiteCode);

            var req = (HttpWebRequest)WebRequest.Create(new Uri(localPresentationHealthCheckUrl));
            req.Timeout = _documentDownloadTimeOut == 0 ? System.Threading.Timeout.Infinite : _documentDownloadTimeOut;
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
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex + ErrorLogDetails.RemoteApplicationUrl + localPresentationHealthCheckUrl);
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
