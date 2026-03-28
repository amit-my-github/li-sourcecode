using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Parliament summary provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IParliamentSummaryProvider" />
    public class ParliamentSummaryProvider : BusinessBase, IParliamentSummaryProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The log
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constuctors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ParliamentSummaryProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="log">The log.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public ParliamentSummaryProvider(string subSiteCode, ISolrSearcher solrSearcher, ILogger log, ISubSiteInformation subSiteInformation, IAppUserRepository appUserRepository)
        {
            _solrSearcher = solrSearcher;
            _log = log;
            _subSiteInformation = subSiteInformation;
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the parliament summary.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Parliament summary response
        /// </returns>
        public ParliamentSummaryResponse GetParliamentSummary(ParliamentSummaryRequest request)
        {
            ParliamentSummaryResponse response = null;
            if (request != null)
            {
                var appUserDetails = _appUserRepository.GetBasicInformation(request.UserId);
                if (appUserDetails.CompID > 0)
                {
                    response = GetSolrResultSet(request);
                    if (response != null)
                    {
                        var log = new ApplicationUsageLog {Timestamp = DateTime.Now, SearchTypeId = (int) LoggingSearchType.OpenDocumentAfterParliamentSummary, EventId = EventType.SearchData, ChangesMade = response.DocumentTitle, DocumentUrl = request.DocumentId, UserId = request.UserId, CompanyId = appUserDetails.CompID, Department = appUserDetails.Department, FunctionArea = appUserDetails.FunctionArea, IsUserDataSet = true, SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID, LanguageCode = UiCultureCode};
                        _log.LogApplicationUsage(log);
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the solr result set.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Parliament summary response
        /// </returns>
        private ParliamentSummaryResponse GetSolrResultSet(ParliamentSummaryRequest request)
        {
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, request.DocumentId))
            {
                Start = 0,
                Rows = 1,
                Fields = new List<string> { LanguageField.GetTitleTextField(UiCultureCode), SearchIndex.IssuingInstitution, SearchIndex.LawId },
                Caller = SolrQueryCaller.ParliamentHistorySearch
            };
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result.Documents.HasItem() ? ParseDocument(result) : null;
        }

        /// <summary>
        /// Parses the document.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns Parliament summary response
        /// </returns>
        private ParliamentSummaryResponse ParseDocument(SolrResult result)
        {
            var document = result.Documents[0];
            return new ParliamentSummaryResponse
            {
                DocumentTitle = document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode)),
                IssuingInstitution = document.GetValue<string>(SearchIndex.IssuingInstitution),
                LawId = document.GetValue<string>(SearchIndex.LawId),
                Synonyms = document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode))
            };
        }

        #endregion
    }
}
