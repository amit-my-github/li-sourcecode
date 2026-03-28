using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISpecialFeatureDocumentInformationProvider" />
    public class SpecialFeatureDocumentInformationProvider : BusinessBase, ISpecialFeatureDocumentInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureDocumentInformationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        public SpecialFeatureDocumentInformationProvider(string subSiteCode, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider)
        {
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the document information.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns solr document.
        /// </returns>
        public SolrDocument GetDocumentInformation(string documentId)
        {
            SolrDocument document = null;
            if (!string.IsNullOrWhiteSpace(documentId) && UserId > 0 && CompanyId > 0)
            {
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, documentId))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.Id, LanguageField.GetTitleTextField(UiCultureCode), LanguageField.GetPrimaryTitleField(UiCultureCode), SearchIndex.SearchNumber, SearchIndex.SearchNumbers, SearchIndex.ParlDossierNumber, SearchIndex.LawDocumentType, SearchIndex.LawId, SearchIndex.Url, SearchIndex.SpecialFeatures },
                    FilterQueries = GetFilterQueries(),
                    Caller = SolrQueryCaller.ParliamentHistorySearch
                };
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                document = result?.Documents?.FirstOrDefault();
            }
            return document;
        }

        /// <summary>
        /// Gets the document identifier by law identifier.
        /// </summary>
        /// <param name="lawId">The law identifier.</param>
        /// <returns>Returns document identifier by law identifier.</returns>
        public string GetDocumentIdByLawId(string lawId)
        {
            SolrDocument document = null;
            if (!string.IsNullOrWhiteSpace(lawId) && UserId > 0 && CompanyId > 0)
            {
                var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrFieldQuery(SearchIndex.LawId, lawId), new SolrFieldQuery(SearchIndex.LawDocumentType, LawDocumentType.NLLaw) }, QueryOperator.And))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { SearchIndex.Id },
                    FilterQueries = GetFilterQueries(),
                    Caller = SolrQueryCaller.ParliamentHistorySearch
                };
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                document = result?.Documents?.FirstOrDefault();
            }
            return document?.GetValue<string>(SearchIndex.Id);
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            UserId = 0;
            CompanyId = 0;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <returns>Returns access code filter query list based on request.</returns>
        private ICollection<ISolrQuery> GetFilterQueries()
        {
            var filterQueries = new List<ISolrQuery> { new SolrQuery(ConfigurationParameter.SearchVisibilityFilter) };
            var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(UserId, CompanyId);
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                filterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
            if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
            {
                filterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
            }
            return filterQueries;
        }

        #endregion
    }
}
