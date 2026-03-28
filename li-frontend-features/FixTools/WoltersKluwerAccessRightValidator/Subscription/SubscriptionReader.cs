using LI.Core.Extensions;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using WoltersKluwerAccessRightValidator.Configuration;

namespace WoltersKluwerAccessRightValidator.Subscription
{
    /// <summary>
    /// Subscription reader class
    /// </summary>
    public class SubscriptionReader
    {
        #region Methods

        /// <summary>
        /// Gets the subscriptions from ping federate.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>Return subscription information</returns>
        public static string GetSubscriptionsFromPingFederate(string customerId)
        {
            var requestUrl = Regex.Replace(ApplicationSetting.WoltersKluwerPingFederateUrl, "{subject}", customerId.Trim(), RegexOptions.IgnoreCase);
            var responseText = string.Empty;
            var request = (HttpWebRequest)WebRequest.Create(requestUrl);
            ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, ssl) => true;
            HttpWebResponse response = null;
            var trial = 0;
            do
            {
                try
                {
                    trial++;
                    response = (HttpWebResponse) request.GetResponse();
                    var responseStream = response.GetResponseStream();
                    if (responseStream != null)
                    {
                        using (var sr = new StreamReader(responseStream, Encoding.UTF8, true))
                        {
                            responseText = sr.ReadToEnd();
                            break;
                        }
                    }
                }
                catch (WebException)
                {
                    if (trial >= 2)
                    {
                        throw;
                    }
                }
                finally
                {
                    response?.Close();
                }
            } while (trial < 2);
            return responseText;
        }

        /// <summary>
        /// Gets user subscription details from scim.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// Return user subscription details
        /// </returns>
        public WoltersKluwerExternalCodeValidator.Data.Subscription GetSubscriptionFromScim(string customerId)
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
            var token = string.Empty;
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(new Uri(ApplicationSetting.ScimTokenUrl));
                request.Timeout = 45000;
                ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidation;
                ServicePointManager.Expect100Continue = false;
                var data = new StringBuilder();
                request.Method = "POST";
                var grantType = "client_credentials";
                data.Append("grant_type=" + grantType.ToUrlEncode());
                data.Append("&client_id=" + ApplicationSetting.ScimClientId);
                data.Append("&client_secret=" + ApplicationSetting.ScimClientSecret);
                data.Append("&scope=" + ApplicationSetting.ScimScope.ToUrlEncode());
                var postBytes = Encoding.UTF8.GetBytes(data.ToString());
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = postBytes.Length;
                var dataStream = request.GetRequestStream();
                dataStream.Write(postBytes, 0, postBytes.Length);
                dataStream.Close();
                response = (HttpWebResponse)request.GetResponse();
                var stream = response.GetResponseStream();
                if (stream != null) streamReader = new StreamReader(stream);
                if (streamReader != null)
                {
                    var responseText = streamReader.ReadToEnd();
                    token = JsonConvert.DeserializeObject<dynamic>(responseText)["access_token"];
                }
            }
            finally
            {
                streamReader?.Close();
                response?.Close();
            }
            return token;
        }

        /// <summary>
        ///  Gets the subscription by email.
        /// </summary>
        /// <param name="token"></param>
        /// <param name="customerId"></param>
        /// <returns>Return subscription by email</returns>
        private static WoltersKluwerExternalCodeValidator.Data.Subscription GetSubscriptionByEmail(string token, string customerId)
        {
            var subscription = new WoltersKluwerExternalCodeValidator.Data.Subscription();
            if (!string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(customerId))
            {

                var requestUrl = Regex.Replace(ApplicationSetting.ScimEmailUrl, "{subject}", customerId.Trim(), RegexOptions.IgnoreCase);
                var response = RequestForSubscriptionDetail(token, requestUrl);
                if (!string.IsNullOrWhiteSpace(response))
                {
                    subscription = JsonConvert.DeserializeObject<WoltersKluwerExternalCodeValidator.Data.Subscription>(response);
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
        private static string RequestForSubscriptionDetail(string token, string requestUrl)
        {
            using (var clients = new HttpClient())
            {
                string response;
                try
                {
                    var url = new Uri(requestUrl);
                    clients.DefaultRequestHeaders.Add("cache-control", "no-cache");
                    clients.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    clients.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    response = clients.GetStringAsync(url).Result;
                }
                catch (Exception exception)
                {
                    return string.Empty + exception.Message;
                }
                return response;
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
        private static bool RemoteCertificateValidation(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        } 
 
        #endregion
    }
}