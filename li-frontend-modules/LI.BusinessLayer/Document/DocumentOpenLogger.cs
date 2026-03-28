using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Data.Entity;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using System;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document open logger class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentOpenLogger" />
    public class DocumentOpenLogger : BusinessBase, IDocumentOpenLogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        /// <summary>
        /// The source widget manager
        /// </summary>
        private readonly ISourceWidgetManager _sourceWidgetManager;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOpenLogger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sourceWidgetManager">The source widget manager.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        public DocumentOpenLogger(string subSiteCode, Logging.ILogger logger, ISourceWidgetManager sourceWidgetManager, ISubSiteInformation subSiteInformation, ISourceInformationProvider sourceInformationProvider, IUserPreferencesRepository userPreferencesRepository)
        {
            _logger = logger;
            _sourceWidgetManager = sourceWidgetManager;
            _subSiteInformation = subSiteInformation;
            _sourceInformationProvider = sourceInformationProvider;
            _userPreferencesRepository = userPreferencesRepository;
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
            _logger.SubSiteCode = subSiteCode;
            _sourceWidgetManager.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _sourceWidgetManager.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        public void LogRequest(LogRequest request, DocumentData documentData)
        {
            if (request != null && documentData != null)
            {
                if (request.OpenFrom == null)
                {
                    request.OpenFrom = "";
                }
                var sourceName = string.Empty;
                if (!string.IsNullOrWhiteSpace(request.Source))
                {
                    sourceName = request.Source;
                }
                else if (documentData.Sources != null && documentData.Sources.Count > 0)
                {
                    sourceName = documentData.Sources.First();
                }
                var url = string.Empty;
                if (!string.IsNullOrWhiteSpace(request.RequestUrl))
                {
                    url = request.RequestUrl;
                }
                else if (!string.IsNullOrWhiteSpace(documentData.Url))
                {
                    url = documentData.Url;
                }
                var publisher = string.Empty;
                if (!string.IsNullOrWhiteSpace(request.Publisher))
                {
                    publisher = request.Publisher;
                }
                else if (!string.IsNullOrWhiteSpace(documentData.Publisher))
                {
                    publisher = documentData.Publisher;
                }
                var sourceType = string.Empty;
                if (!string.IsNullOrWhiteSpace(documentData.SourceType))
                {
                    sourceType = documentData.SourceType;
                }
                var isbnIssn = string.Empty;
                if (!string.IsNullOrWhiteSpace(documentData.IsbnIssn))
                {
                    isbnIssn = documentData.IsbnIssn;
                }
                if ((request.IsFromAwareness.HasValue && request.IsFromAwareness.Value) || (request.AlertId != null && request.AlertId > 0) || string.Equals(request.OpenFrom, DocumentOpenFrom.Php, StringComparison.OrdinalIgnoreCase))
                {
                    var documentLogRequest = new DocumentLogRequest { UserId = request.UserId, EventId = EventType.DocumentAccessedViaAwareness, DocumentId = documentData.Id, Publisher = publisher, DocumentPosition = request.DocumentIndex, PresentationType = request.PresentationType };
                    LogUsageDetails(documentLogRequest);
                }
                var logDetail = new DocumentLogDetail { DocumentId = documentData.Id, Url = url, Publisher = publisher, Source = sourceName, SourceType = sourceType, IsbnIssn = isbnIssn };
                LoggingProcess(request, logDetail);
            }
        }

        /// <summary>
        /// Logging the process.
        /// </summary>
        /// <param name="documentOpen">The document open.</param>
        /// <param name="logDetail">The log detail.</param>
        private void LoggingProcess(LogRequest documentOpen, DocumentLogDetail logDetail)
        {
            if (!string.IsNullOrWhiteSpace(logDetail.Source) || !string.IsNullOrWhiteSpace(logDetail.Url))
            {
                var documentAccessedEventId = string.Equals(documentOpen.ApplicationName, Core.Common.Constants.Application.Api, StringComparison.OrdinalIgnoreCase) ? EventType.DocumentAccessedFromApi : EventType.DocumentAccessed;
                Logging(documentOpen, logDetail, documentAccessedEventId);
            }
        }

        /// <summary>
        /// Logging the specified document open.
        /// </summary>
        /// <param name="documentOpen">The document open.</param>
        /// <param name="logDetail">The log detail.</param>
        /// <param name="documentAccessedEventId">The document accessed event identifier.</param>
        private void Logging(LogRequest documentOpen, DocumentLogDetail logDetail, int documentAccessedEventId)
        {
            switch (documentOpen.OpenFrom.ToLower(CultureInfo.CurrentCulture))
            {
                case DocumentOpenFrom.BasicSearch:
                case DocumentOpenFrom.ComprehensiveSearch:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentFromSimpleSearch, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, RunId = documentOpen.RequestId, SearchSessionId = documentOpen.RequestId, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                case DocumentOpenFrom.ParallelPrecedentsSearch:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.ParallelPrecedentsSearch, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SearchSessionId = documentOpen.RequestId, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                case DocumentOpenFrom.QueryAssistantSearch:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.QueryAssistantSearch, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SearchSessionId = documentOpen.RequestId, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                case DocumentOpenFrom.DocumentBrowserWithBron:
                case DocumentOpenFrom.DocumentBrowser:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentFromDocumentBrowser, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        AddUnpinnedSourceOnHomepage(documentOpen.UserId, logDetail.Source, documentOpen.CompanyId);
                        break;
                    }
                case DocumentOpenFrom.CurrentContent:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentFromDocumentBrowser, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                case DocumentOpenFrom.Dossiers:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentDossier, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                case DocumentOpenFrom.ParliamentHistory:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentAfterParliamentHistory, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                default:
                    {
                        LogOther(documentOpen, logDetail, documentAccessedEventId);
                        break;
                    }
            }
        }

        /// <summary>
        /// Logs the other.
        /// </summary>
        /// <param name="documentOpen">The document open.</param>
        /// <param name="logDetail">The log detail.</param>
        /// <param name="documentAccessedEventId">The document accessed event identifier.</param>
        private void LogOther(LogRequest documentOpen, DocumentLogDetail logDetail, int documentAccessedEventId)
        {
            switch (documentOpen.OpenFrom.ToLower(CultureInfo.CurrentCulture))
            {
                case DocumentOpenFrom.ReferenceDocument:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentFromReferenceBrowser, EventId = EventType.DocumentAccessed, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                case DocumentOpenFrom.PhResult:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentFromParliamentHistory, EventId = EventType.DocumentAccessed, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                case DocumentOpenFrom.ParliamentHistorySummary:
                    {
                        LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, SearchTypeId = (int?)LoggingSearchType.OpenDocumentAfterOverview, EventId = EventType.DocumentAccessed, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        break;
                    }
                default:
                    {
                        if (!documentOpen.IsRequestedFromPdfTron)
                        {
                            LogUsageDetails(new DocumentLogRequest { UserId = documentOpen.UserId, EventId = documentAccessedEventId, DocumentUrl = logDetail.Url, Source = logDetail.Source, SearchText = documentOpen.SearchText, DocumentId = logDetail.DocumentId, Publisher = logDetail.Publisher, DocumentPosition = documentOpen.DocumentIndex, RunId = documentOpen.RequestId, SearchSessionId = documentOpen.RequestId, SourceType = logDetail.SourceType, IsbnIssn = logDetail.IsbnIssn, PresentationType = documentOpen.PresentationType });
                        }
                        break;
                    }
            }
        }

        /// <summary>
        /// Logs the usage details.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogUsageDetails(DocumentLogRequest request)
        {
            var applicationUsageLog = new ApplicationUsageLog
            {
                EventId = request.EventId,
                Timestamp = DateTime.Now,
                SearchTypeId = request.SearchTypeId,
                DocumentSource = request.Source,
                DocumentUrl = request.DocumentUrl,
                ChangesMade = request.ChangesMade,
                SearchText = request.SearchText,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                UserId = request.UserId,
                DocumentId = request.DocumentId,
                Publisher = request.Publisher,
                DocumentPosition = request.DocumentPosition,
                RunId = request.RunId,
                LanguageCode = UiCultureCode,
                SourceType = request.SourceType,
                PresentationType = request.PresentationType,
                SearchSessionId = request.SearchSessionId
            };
            if (!string.IsNullOrWhiteSpace(request.IsbnIssn))
            {
                applicationUsageLog.IsbnIssn.Add(request.IsbnIssn);
            }
            _logger.LogApplicationUsage(applicationUsageLog);
        }

        /// <summary>
        /// Adds the unpinned source on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="companyId">The company identifier.</param>
        private void AddUnpinnedSourceOnHomepage(int userId, string source, int? companyId)
        {
            if (_userPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var titleId = GetSourceId(userId, source, companyId);
                if (titleId > 0)
                {
                    var homepageSource = new HomepageBronnen
                    {
                        UserId = userId,
                        TitleId = titleId,
                        SiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                        IsPinned = false,
                        ModifiedDate = DateTime.Now
                    };
                    _sourceWidgetManager.AddUnpinnedSource(homepageSource);
                }
            }
        }

        /// <summary>
        /// Gets the source identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return sourceId</returns>
        private int GetSourceId(int userId, string source, int? companyId)
        {
            _sourceInformationProvider.UserId = userId;
            _sourceInformationProvider.CompanyId = companyId;
            _sourceInformationProvider.Sources.Clear();
            _sourceInformationProvider.Sources.Add(source);
            _sourceInformationProvider.PreventAccessCodeFilter = true;
            return _sourceInformationProvider.GetSourceId();
        }

        #endregion
    }
}