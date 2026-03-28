using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using RestSharp;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Text;
using ResponseStatus = LI.Core.Common.Constants.ResponseStatus;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Law conversion reader class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LawConversionReader : BusinessBase, ILawConversionReader
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionReader"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public LawConversionReader(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Imports the specified law conversion import request.
        /// </summary>
        /// <param name="lawConversionImportJsonRequest">The law conversion import JSON request.</param>
        /// <param name="requestUrl">The request URL.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string Import(string lawConversionImportJsonRequest, string requestUrl)
        {
            HttpStatusCode status;
            try
            {
                using (var client = new RestClient(new Uri(requestUrl)))
                {
                    var request = new RestRequest
                    {
                        Method = Method.Post
                    };
                    request.AddHeader("Content-Type", ContentType.ApplicationJson);
                    request.AddHeader("Accept", ContentType.ApplicationJson);
                    request.AddParameter(ContentType.ApplicationJson, lawConversionImportJsonRequest, ParameterType.RequestBody);
                    var response = client.Execute(request);
                    status = response.StatusCode;
                    if (status != HttpStatusCode.OK)
                    {
                        LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(response.Content + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
                    }
                }
            }
            catch (WebException exception)
            {
                status = HttpStatusCode.InternalServerError;
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
            }
            return status == HttpStatusCode.OK ? ResponseStatus.Success : ResponseStatus.Failure;
        }

        /// <summary>
        /// Executes the specified request URL.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="requestMethod">The request method.</param>
        /// <returns>
        /// Returns law conversion service response.
        /// </returns>
        public LawConversionServiceResponse Execute(string requestUrl, string requestMethod)
        {
            var response = new LawConversionServiceResponse
            {
                Status = HttpStatusCode.BadRequest
            };
            if (!string.IsNullOrWhiteSpace(requestUrl) && !string.IsNullOrWhiteSpace(requestMethod))
            {
                HttpWebResponse resp = null;
                Stream resStream = null;
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
                    req.Method = requestMethod;
                    req.Accept = ContentType.ApplicationJson;
                    req.ContentType = ContentType.ApplicationJson;
                    req.Timeout = 10000;
                    resp = (HttpWebResponse)req.GetResponse();
                    resStream = resp.GetResponseStream();
                    response.Status = resp.StatusCode;
                    response.LocationHeader = resp.StatusCode == HttpStatusCode.Created && resp.Headers != null && !string.IsNullOrWhiteSpace(resp.Headers["Location"]) ? resp.Headers["Location"] : string.Empty;
                    if (resStream != null)
                    {
                        using (var sr = new StreamReader(resStream, Encoding.UTF8, true))
                        {
                            resStream = null;
                            response.Data = sr.ReadToEnd();
                        }
                    }
                }
                catch (WebException exception)
                {
                    response.Status = HttpStatusCode.InternalServerError;
                    LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
                }
                finally
                {
                    resStream?.Close();
                    resp?.Close();
                }
            }
            return response;
        }

        #endregion
    }
}
