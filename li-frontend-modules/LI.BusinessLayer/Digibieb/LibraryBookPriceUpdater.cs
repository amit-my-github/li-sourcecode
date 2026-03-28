using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Library book price updater class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LibraryBookPriceUpdater : BusinessBase, ILibraryBookPriceUpdater
    {
        #region Methods

        /// <summary>
        /// Updates the price.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="price">The price.</param>
        /// <param name="publishingStatus">The publishing status.</param>
        /// <returns>
        /// Returns status code
        /// </returns>
        /// <exception cref="Exception"></exception>
        public string UpdatePrice(string documentId, string publisher, string price, string publishingStatus)
        {
            HttpWebResponse resp = null;
            string statusCode = null;
            HttpStatusCode? httpStatusCode;
            var requestUrl = string.Format(CultureInfo.InvariantCulture, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LibraryBookPriceUpdateApiUrl, SubSiteCode), documentId);
            try
            {
                if (!string.IsNullOrWhiteSpace(publisher) && !string.IsNullOrWhiteSpace(price) && !string.IsNullOrWhiteSpace(publishingStatus))
                {
                    var libraryBookEditPriceRequest = new LibraryBookEditPriceRequest
                    {
                        Publisher = publisher,
                        Price = price,
                        Status = publishingStatus
                    };
                    var serializerSettings = new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() };
                    var byteArray = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(libraryBookEditPriceRequest, serializerSettings));
                    var req = (HttpWebRequest) WebRequest.Create(new Uri(requestUrl));
                    req.Method = "POST";
                    req.Accept = "application/json";
                    req.ContentType = "application/json;charset=UTF-8";
                    req.ContentLength = byteArray.Length;
                    req.Timeout = ConfigurationParameter.LibraryBookPriceUpdateApiRequestTimeout;
                    req.Headers.Add("Authorization", "Basic " + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LibraryBookPriceUpdateServiceAuthorizationToken, SubSiteCode));
                    Stream resStream;
                    using (resStream = req.GetRequestStream())
                    {
                        resStream.Write(byteArray, 0, byteArray.Length);
                    }
                    resp = (HttpWebResponse) req.GetResponse();
                    httpStatusCode = resp.StatusCode;
                    if (httpStatusCode.Equals(HttpStatusCode.OK))
                    {
                        statusCode = ResponseStatus.Success;
                    }
                }
            }
            catch (WebException exception)
            {
                httpStatusCode = (exception.Response as HttpWebResponse)?.StatusCode;
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[StatusCode]: " + httpStatusCode + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
                return ResponseStatus.Failure;
            }
            finally
            {
                resp?.Close();
            }
            return statusCode;
        }

        #endregion
    }
}

