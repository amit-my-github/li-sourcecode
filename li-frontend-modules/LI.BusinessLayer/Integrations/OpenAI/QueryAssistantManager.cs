using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Integrations.OpenAI.Data;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.OpenAI;
using LI.Model.BusinessModel.Search.QueryAssistant;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace LI.BusinessLayer.Integrations.OpenAI
{
    /// <summary>
    /// Query assistant manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IQueryAssistantManager" />
    public class QueryAssistantManager : BusinessBase, IQueryAssistantManager
    {
        #region Member variables

        /// <summary>
        /// The query assistant service
        /// </summary>
        private readonly IQueryAssistantService _queryAssistantService;

        /// <summary>
        /// The chat response parser
        /// </summary>
        private readonly IChatResponseParser _chatResponseParser;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _log;

        /// <summary>
        /// The sub-site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The query assistant configuration repository
        /// </summary>
        private readonly IQueryAssistantConfigurationRepository _queryAssistantConfigurationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryAssistantManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="queryAssistantService">The query assistant service.</param>
        /// <param name="chatResponseParser">The chat response parser.</param>
        /// <param name="log">The log.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="queryAssistantConfigurationRepository">The query assistant configuration repository.</param>
        public QueryAssistantManager(string subSiteCode, IQueryAssistantService queryAssistantService, IChatResponseParser chatResponseParser, Logging.ILogger log, ISubSiteInformation subSiteInformation, IQueryAssistantConfigurationRepository queryAssistantConfigurationRepository)
        {
            _queryAssistantService = queryAssistantService;
            _chatResponseParser = chatResponseParser;
            _log = log;
            _subSiteInformation = subSiteInformation;
            _queryAssistantConfigurationRepository = queryAssistantConfigurationRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _queryAssistantService.SubSiteCode = subSiteCode;
            _chatResponseParser.SubSiteCode = subSiteCode;
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _queryAssistantService.UiCultureCode = uiCultureCode;
            _chatResponseParser.UiCultureCode = uiCultureCode;
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns query assistant response
        /// </returns>
        public QueryAssistantResponse GetQuery(QueryAssistantRequest request)
        {
            var queryAssistantResponse = new QueryAssistantResponse { SessionId = Guid.NewGuid().ToString() };
            if (request != null && !string.IsNullOrWhiteSpace(request.Text))
            {
                var configuration = _queryAssistantConfigurationRepository.GetActiveConfiguration();
                if (configuration != null)
                {
                    var chatRequest = GetChatRequest(configuration, request);
                    var requestBody = JsonConvert.SerializeObject(chatRequest);
                    var responseText = _queryAssistantService.GetChatCompletions(requestBody);
                    if (!string.IsNullOrWhiteSpace(responseText))
                    {
                        var chatResponse = JsonConvert.DeserializeObject<ChatResponse>(responseText);
                        ParseResponse(queryAssistantResponse, chatResponse);
                        Log(request, chatResponse, queryAssistantResponse.SessionId, configuration.Id, responseText);
                    }
                }
            }
            return queryAssistantResponse;
        }

        /// <summary>
        /// Gets the chat request.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Chat request
        /// </returns>
        private ChatRequest GetChatRequest(QueryAssistantConfiguration configuration, QueryAssistantRequest request)
        {
            var chatRequest = new ChatRequest
            {
                User = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.QueryAssistantUserId, SubSiteCode),
                Model = configuration.ModelName,
                MaxTokens = configuration.MaxTokens,
                Temperature = configuration.Temperature,
                FrequencyPenalty = configuration.FrequencyPenalty,
                PresencePenalty = configuration.PresencePenalty,
                TopP = configuration.TopP
            };
            chatRequest.Messages.Add(new ChatMessage
            {
                Role = "system",
                Content = configuration.SystemContent
            });
            chatRequest.Messages.Add(new ChatMessage
            {
                Role = "user",
                Content = request.Text
            });
            if (!string.IsNullOrWhiteSpace(configuration.AssistantContent))
            {
                chatRequest.Messages.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = configuration.AssistantContent
                });
            }
            return chatRequest;
        }

        /// <summary>
        /// Parses the response.
        /// </summary>
        /// <param name="queryAssistantResponse">The query assistant response.</param>
        /// <param name="chatResponse">The chat response.</param>
        private void ParseResponse(QueryAssistantResponse queryAssistantResponse, ChatResponse chatResponse)
        {
            if (chatResponse?.Choices != null && chatResponse.Choices.Count > 0)
            {
                var choice = chatResponse.Choices.First();
                if (!string.IsNullOrWhiteSpace(choice.Message?.Content))
                {
                    queryAssistantResponse.Query = _chatResponseParser.ExtractQuery(choice.Message.Content);
                    queryAssistantResponse.LawAreas.AddRange(_chatResponseParser.ExtractLawAreas(choice.Message.Content));
                }                
            }
        }

        /// <summary>
        /// Logs the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="chatResponse">The chat response.</param>
        /// <param name="sessionId">The session identifier.</param>
        /// <param name="configurationId">The configuration identifier.</param>
        /// <param name="responseText">The response text.</param>
        private void Log(QueryAssistantRequest request, ChatResponse chatResponse, string sessionId, long configurationId, string responseText)
        {
            var applicationUsageLog = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = EventType.QueryAssistantGenerateQuery,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                UserId = request.UserId,
                ConfigurationId = configurationId,
                SearchSessionId = sessionId,
                Input = request.Text,
                Output = responseText
            };
            if (chatResponse != null)
            {
                applicationUsageLog.CompletionTokens = chatResponse.Usage?.CompletionTokens;
                applicationUsageLog.PromptTokens = chatResponse.Usage?.PromptTokens;
                applicationUsageLog.TotalTokens = chatResponse.Usage?.TotalTokens;
            }
            _log.LogApplicationUsage(applicationUsageLog);
        }

        #endregion
    }
}
