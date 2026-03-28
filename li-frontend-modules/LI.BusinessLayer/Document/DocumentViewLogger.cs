using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document view logger class
    /// </summary>
    public class DocumentViewLogger : BusinessBase, IDocumentViewLogger
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentViewLogger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public DocumentViewLogger(string subSiteCode, ISolrSearcher solrSearcher, ILogger logger, ISubSiteInformation subSiteInformation, IAccessCodeFilterProvider accessCodeFilterProvider, IAppUserRepository appUserRepository)
        {
            _solrSearcher = solrSearcher;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _appUserRepository = appUserRepository;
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
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Documents the view log usage.
        /// </summary>
        /// <param name="request">The request.</param>
        public void DocumentViewLogUsage(DocumentViewLoggerRequest request)
        {
            if (request != null && request.UserId > 0)
            {
                var companyId = _appUserRepository.GetBasicInformation(request.UserId).CompID;
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, request.DocumentId))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.Id, SearchIndex.Url, SearchIndex.Source, SearchIndex.Publisher, SearchIndex.SourceType, SearchIndex.IsbnIssn },
                    FilterQueries = request.IsLibraryDocumentOpenFromChapter ? new Collection<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Default) } : new Collection<ISolrQuery> { new SolrMultipleValueFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source, DocumentVisibility.Default) }
                };
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(request.UserId, companyId);
                var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
                if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
                {
                    queryBuilder.FilterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
                }
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result.Documents.HasItem())
                {
                    var logData = new ApplicationUsageLog
                    {
                        UserId = request.UserId,
                        EventId = request.IsLibraryBookOpenEvent ? EventType.OpenLibraryBook : EventType.DocumentAccessed,
                        Timestamp = DateTime.Now,
                        SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                        DocumentId = request.DocumentId,
                        CompanyId = companyId,
                        LanguageCode = UiCultureCode,
                        DocumentSource = result.Documents.FirstOrDefault().GetValue<string[]>(SearchIndex.Source).FirstOrDefault(),
                        DocumentUrl = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Url),
                        Publisher = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Publisher),
                        SourceType = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.SourceType)
                    };
                    if(logData.EventId == EventType.DocumentAccessed)
                    {
                        logData.PresentationType = PresentationType.Original;
                    }
                    var isbnIssn = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.IsbnIssn);
                    if (!string.IsNullOrWhiteSpace(isbnIssn))
                    {
                        logData.IsbnIssn.Add(isbnIssn);
                    }
                    _logger.ApplicationUsageLog(logData);
                }
            }
        }

        #endregion
    }
}