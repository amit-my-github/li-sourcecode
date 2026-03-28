using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Exceptions;
using LI.Core.Common.Constants;
using RestSharp;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;

namespace LI.BusinessLayer.Integrations.OpenAI
{
    /// <summary>
    /// Query assistant service class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IQueryAssistantService" />
    [ExcludeFromCodeCoverage]
    public class QueryAssistantService : BusinessBase, IQueryAssistantService
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryAssistantService"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public QueryAssistantService(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chat completions.
        /// </summary>
        /// <param name="requestBody">The request body.</param>
        /// <returns>
        /// Returns chat completions response
        /// </returns>
        public string GetChatCompletions(string requestBody)
        {
            var response = string.Empty;
            if (!string.IsNullOrWhiteSpace(requestBody))
            {
                var apiUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.QueryAssistantApiUrl, SubSiteCode);
                var timer = new System.Diagnostics.Stopwatch();
                timer.Start();
                try
                {
                    using (var client = new RestClient(new Uri(apiUrl)))
                    {
                        var request = new RestRequest
                        {
                            Method = Method.Post,
                            Timeout = 60000
                        };
                        request.AddHeader("Content-Type", ContentType.ApplicationJson);
                        request.AddHeader("Ocp-Apim-Subscription-Key", ApplicationConfigurationManager.GetKey<string>(ConfigKeys.QueryAssistantSubscriptionKey, SubSiteCode));
                        request.AddHeader("Cache-Control", "no-cache");
                        request.AddParameter(ContentType.ApplicationJson, requestBody, ParameterType.RequestBody);
                        var restResponse = client.Execute(request);
                        timer.Stop();
                        if (restResponse != null && restResponse.StatusCode == HttpStatusCode.OK)
                        {
                            response = restResponse.Content;
                        }
                        else
                        {
                            QueryAssistantException queryAssistantException;
                            var exception = string.Empty;
                            if (restResponse?.ErrorException != null)
                            {
                                queryAssistantException = new QueryAssistantException(restResponse.ErrorException);
                                exception = restResponse.ErrorException.ToString();
                            }
                            else
                            {
                                var otherMessage = !string.IsNullOrWhiteSpace(restResponse?.Content) ? restResponse.Content : "Error while calling query assistant api";
                                var message = !string.IsNullOrWhiteSpace(restResponse?.ErrorMessage) ? restResponse.ErrorMessage : otherMessage;
                                queryAssistantException = new QueryAssistantException(message);
                                exception = message;
                            }
                            queryAssistantException.Data.Add("ApiUrl", apiUrl);
                            LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[RemoteApplicationUrl]: " + apiUrl + Environment.NewLine + "[ElapsedMilliseconds]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture) + Environment.NewLine + "[Body]: " + requestBody);
                            throw queryAssistantException;
                        }
                    }
                }
                finally
                {
                    if (timer.IsRunning)
                    {
                        timer.Stop();
                    }
                }
            }
            return response;
        }

        #endregion
    }
}
