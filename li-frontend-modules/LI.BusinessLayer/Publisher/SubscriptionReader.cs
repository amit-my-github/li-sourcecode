using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Exceptions;
using LI.BusinessLayer.Publisher.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Subscription reader class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class SubscriptionReader : BusinessBase, ISubscriptionReader
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the Subscription reader class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SubscriptionReader(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets user subscription details.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// Return user subscription details
        /// </returns>
        public Subscription GetSubscription(string customerId)
        {
            var token = GetSubscriptionsToken();
            return GetSubscriptionByEmail(token, customerId);
        }

        /// <summary>
        /// Gets the subscriptions token.
        /// </summary>
        /// <returns>Return subscriptions token</returns>
        private string GetSubscriptionsToken()
        {
            HttpWebResponse response = default;
            StreamReader streamReader = null;
            try
            {
                var tokenUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ScimTokenUrl, SubSiteCode);
                var request = (HttpWebRequest)WebRequest.Create(new Uri(tokenUrl));
                request.Timeout = ConfigurationParameter.DocumentDownloadRequestTimeout;
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidation;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.Expect100Continue = false;
                var data = new StringBuilder();
                request.Method = "POST";
                var grantType = "client_credentials";
                data.Append("grant_type=" + grantType.ToUrlEncode());
                data.Append("&client_id=" + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ScimClientId, SubSiteCode));
                data.Append("&client_secret=" + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ScimClientSecret, SubSiteCode));
                data.Append("&scope=" + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ScimScope, SubSiteCode).ToUrlEncode());
                var postBytes = Encoding.UTF8.GetBytes(data.ToString());
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = postBytes.Length;
                var dataStream = request.GetRequestStream();
                dataStream.Write(postBytes, 0, postBytes.Length);
                dataStream.Close();
                response = (HttpWebResponse)request.GetResponse();
                var stream = response.GetResponseStream();
                if (stream != null) streamReader = new StreamReader(stream);
                var token = string.Empty;
                if (streamReader != null)
                {
                    var responseText = streamReader.ReadToEnd();
                    token = JsonConvert.DeserializeObject<dynamic>(responseText)["access_token"];
                }
                return token;
            }
            catch (WebException exception)
            {
                var exceptionResponse = exception.Response;
                var responseTextException = string.Empty;
                if (exceptionResponse != null)
                {
                    var responseStream = exceptionResponse.GetResponseStream();
                    if (responseStream != null)
                    {
                        using (var reader = new StreamReader(responseStream))
                        {
                            responseTextException = reader.ReadToEnd();
                        }
                    }
                    exceptionResponse.Close();
                }
                if (!string.IsNullOrWhiteSpace(responseTextException))
                {
                    throw new SubscriptionServiceException(responseTextException);
                }
                throw new SubscriptionServiceException(exception.Message, exception);
            }
            finally
            {
                streamReader?.Close();
                response?.Close();
            }
        }

        /// <summary>
        ///  Gets the subscription by email.
        /// </summary>
        /// <param name="token"></param>
        /// <param name="customerId"></param>
        /// <returns>Return subscription by email</returns>
        private Subscription GetSubscriptionByEmail(string token, string customerId)
        {
            var subscription = new Subscription();
            if (!string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(customerId))
            {
                var emailUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ScimEmailUrl, SubSiteCode);
                var requestUrl = Regex.Replace(emailUrl, "{subject}", customerId.Trim(), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                var response = RequestForSubscriptionDetail(token, requestUrl);
                if (!string.IsNullOrWhiteSpace(response))
                {
                    subscription = JsonConvert.DeserializeObject<Subscription>(response);
                }
            }
            return subscription;
        }

        /// <summary>
        /// RequestForSubscriptionDetail
        /// </summary>
        /// <param name="token"></param>
        /// <param name="requestUrl"></param>
        /// <returns>Return the subscription detail</returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private static string RequestForSubscriptionDetail(string token, string requestUrl)
        {
            using (var clients = new HttpClient())
            {
                try
                {
                    var url = new Uri(requestUrl);
                    clients.DefaultRequestHeaders.Add("cache-control", "no-cache");
                    clients.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    clients.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var response = clients.GetStringAsync(url).Result;
                    return response;
                }
                catch (Exception exception)
                {
                    ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
                    return string.Empty;
                }
            }
        }

        /// <summary>
        /// Remotes the certificate validation.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="certificate">The certificate.</param>
        /// <param name="chain">The chain.</param>
        /// <param name="sslPolicyErrors">The SSL policy errors.</param>
        /// <returns>Return true if certificate is valid otherwise, false </returns>
        private bool RemoteCertificateValidation(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        #endregion
    }
}