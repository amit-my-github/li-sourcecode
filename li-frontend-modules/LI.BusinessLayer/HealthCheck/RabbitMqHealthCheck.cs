using LI.BusinessLayer.Messaging.Configuration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.HealthCheck;
using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Rabbit Mq Health check class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IHealthCheck" />
    [ExcludeFromCodeCoverage]
    public class RabbitMqHealthCheck : BusinessBase, IHealthCheck
    {
        #region Member variables

        /// <summary>
        /// The rabbit mq URL
        /// </summary>
        private const string RabbitMqUrl = "api/health/checks/virtual-hosts";

        #endregion

        #region Methods

        /// <summary>
        /// Check the health.
        /// </summary>
        /// <returns>
        /// Return health information of rabbit mq.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public HealthInfo CheckHealth()
        {
            var healthInfo = new HealthInfo { Name = Core.Common.Constants.HealthCheck.RabbitMq };
            var rabbitMqHealthCheckUrl = RabbitMqConfigurationManager.ApiBaseUrl;
            var rabbitMqHealthCheckApiUrl = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", rabbitMqHealthCheckUrl, RabbitMqUrl);
            var request = (HttpWebRequest)WebRequest.Create(new Uri(rabbitMqHealthCheckApiUrl));
            var authorization = "Basic " + GetEncodedCredential();
            request.Headers.Add("Authorization", authorization);
            request.ContentType = ContentType.ApplicationJson;
            var jsonData = string.Empty;
            HttpWebResponse response = null;
            Stream dataStream = null;
            try
            {
                response = (HttpWebResponse)request.GetResponse();
                switch (response.StatusCode)
                {
                    case HttpStatusCode.OK:
                        dataStream = response.GetResponseStream();
                        if (dataStream != null)
                        {
                            using (var reader = new StreamReader(dataStream, Encoding.GetEncoding("ISO-8859-1")))
                            {
                                dataStream = null;
                                jsonData = reader.ReadToEnd();
                            }
                        }
                        if (!string.IsNullOrWhiteSpace(jsonData))
                        {
                            var healthCheckResponse = JsonConvert.DeserializeObject<RabbitMqHealthCheckResponse>(jsonData);
                            healthInfo.Status = string.Equals(healthCheckResponse.Status, HealthCheckStatus.Ok, StringComparison.OrdinalIgnoreCase) ? HealthCheckStatus.Ok : HealthCheckStatus.Dead;
                        }
                        break;
                    default:
                        healthInfo.Status = HealthCheckStatus.Dead;
                        break;
                }
            }
            catch (Exception ex)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex + ErrorLogDetails.RemoteApplicationUrl + rabbitMqHealthCheckApiUrl);
                healthInfo.Status = HealthCheckStatus.Dead;
            }
            finally
            {
                dataStream?.Close();
                response?.Close();
            }
            return healthInfo;
        }

        /// <summary>
        /// Gets the encoded credential.
        /// </summary>
        /// <returns>
        /// Returns encoded credential
        /// </returns>
        private static string GetEncodedCredential()
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{RabbitMqConfigurationManager.UserName}:{RabbitMqConfigurationManager.Password}"));
        }

        #endregion
    }
}
