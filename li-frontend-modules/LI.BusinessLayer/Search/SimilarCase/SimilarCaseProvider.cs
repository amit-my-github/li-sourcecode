using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Exceptions;
using LI.BusinessLayer.Search.SimilarCase.Data;
using LI.Core.Common.Constants;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using static System.FormattableString;

namespace LI.BusinessLayer.Search.SimilarCase
{
    /// <summary>
    /// Similar case provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISimilarCaseProvider" />
    [ExcludeFromCodeCoverage]
    public class SimilarCaseProvider : BusinessBase, ISimilarCaseProvider
    {
        #region Member variables

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SimilarCaseProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SimilarCaseProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the similar cases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Similar case service response
        /// </returns>
        public SimilarCaseServiceResponse GetSimilarCases(SimilarCaseServiceRequest request)
        {
            var response = new SimilarCaseServiceResponse();
            if (request != null)
            {
                var isGetRequest = request.ChunkIds.Count == 0;
                var documentIdURLSegment = isGetRequest ? $"/{request.SourceDocumentId}" : string.Empty;
                var apiUrl = Invariant($"{ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SimilarDocumentsServiceUrl, SubSiteCode)}{documentIdURLSegment}?page={request.PageNumber}&size={request.Rows}");
                using (var client = new RestClient(new Uri(apiUrl)))
                {
                    var restRequest = new RestRequest
                    {
                        Timeout = 10000
                    };                    
                    restRequest.AddHeader("Accept", ContentType.ApplicationJson);
                    var requestBody = string.Empty;
                    if (!isGetRequest)
                    {
                        restRequest.AddHeader("Content-Type", ContentType.ApplicationJson);
                        requestBody = JsonConvert.SerializeObject(request);
                        restRequest.AddParameter(ContentType.ApplicationJson, requestBody, ParameterType.RequestBody);
                    }
                    var restResponse = isGetRequest ? client.ExecuteGet(restRequest) : client.ExecutePost(restRequest);
                    if (restResponse != null && restResponse.StatusCode == HttpStatusCode.OK)
                    {
                        var responseText = restResponse.Content;
                        if (!string.IsNullOrWhiteSpace(responseText))
                        {
                            response = JsonConvert.DeserializeObject<SimilarCaseServiceResponse>(responseText);
                        }
                    }
                    else
                    {
                        SimilarCaseServiceException similarCaseServiceException;
                        var exception = string.Empty;
                        if (restResponse?.ErrorException != null)
                        {
                            similarCaseServiceException = new SimilarCaseServiceException(restResponse.ErrorException);
                            exception = restResponse.ErrorException.ToString();
                        }
                        else
                        {
                            var otherMessage = !string.IsNullOrWhiteSpace(restResponse?.Content) ? restResponse.Content : "Error while calling similar cases api";
                            var message = !string.IsNullOrWhiteSpace(restResponse?.ErrorMessage) ? restResponse.ErrorMessage : otherMessage;
                            similarCaseServiceException = new SimilarCaseServiceException(message);
                            exception = message;
                        }
                        similarCaseServiceException.Data.Add("ApiUrl", apiUrl);
                        LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(Invariant($"{exception}{Environment.NewLine}[RemoteApplicationUrl]: {apiUrl}{Environment.NewLine}[Method]: {(isGetRequest ? "Get" : "Post")}{Environment.NewLine}[Body]: {requestBody}"));
                        throw similarCaseServiceException;
                    }
                }
            }
            return response;
        }

        #endregion
    }
}
