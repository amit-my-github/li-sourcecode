using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Ecli primary document finder class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IEcliPrimaryDocumentFinder" />
    public class EcliPrimaryDocumentFinder : BusinessBase, IEcliPrimaryDocumentFinder
    {
        #region Member variables

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EcliPrimaryDocumentFinder" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public EcliPrimaryDocumentFinder(string subSiteCode, IAccessCodeFilterProvider accessCodeFilterProvider, ISolrSearcher solrSearcher)
        {
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _solrSearcher = solrSearcher;
            Transactions = new List<TransactionInformation>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        public ICollection<TransactionInformation> Transactions { get; }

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
        /// Finds the primary document of specified group values.
        /// </summary>
        /// <param name="groupValues">The group values.</param>
        /// <returns>
        /// Returns metadata of primary documents
        /// </returns>
        public ICollection<GroupMetadata> Find(ICollection<string> groupValues)
        {
            Transactions.Clear();
            var groups = new List<GroupMetadata>();
            if (groupValues != null && groupValues.Count > 0 && UserId > 0)
            {
                var query = new SolrMultipleValueFieldQuery(SearchIndex.Source, new List<FieldValue>
                {
                    new FieldValue(SourceName.RechtspraakSource) {Factor = 2000},
                    new FieldValue(SourceName.EuCuria) {Factor = 500},
                    new FieldValue(SourceName.Nj) {Factor = 80},
                    new FieldValue(SourceName.Ab) {Factor = 1}
                });
                var queryBuilder = new QueryBuilder(query)
                {
                    Rows = groupValues.Count,
                    Fields = new List<string> {SearchIndex.Id, SearchIndex.Search2Fc, SearchIndex.Source, SearchIndex.SourceId, LanguageField.GetPrimaryTitleField(UiCultureCode), LanguageField.GetSummaryTextField(UiCultureCode), LanguageField.GetSecondaryTitleField(UiCultureCode), SearchIndex.SearchNumber},
                    OrderBy = new List<SortOrder> {new SortOrder(SearchIndex.Score, SortingDirection.Desc)},
                    FilterQueries = new List<ISolrQuery> {new SolrMultipleValueFieldQuery(SearchIndex.Search2Fc, groupValues)},
                    Grouping = new GroupingParameters {Main = true, Format = GroupingFormat.Simple, Fields = new List<string> {SearchIndex.Search2Fc}, Limit = 1}
                };
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(UserId, CompanyId);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
                var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
                {
                    queryBuilder.FilterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
                }
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.EcliGroupSolrCall, ParentTransactionType = SearchTransactionType.DocumentParsing, Duration = result?.Header?.QueryTime ?? 0, Level = 2 });
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    foreach (var document in result.Documents)
                    {
                        var search2Fc = document.GetValue<string>(SearchIndex.Search2Fc);
                        var data = new GroupMetadata
                        {
                            GroupKey = search2Fc,
                            PrimaryDocumentId = document.GetValue<string>(SearchIndex.Id),
                            PrimaryDocumentSource = document.GetValue<string[]>(SearchIndex.Source)[0],
                            PrimaryDocumentSourceId = document.GetValue<int?>(SearchIndex.SourceId)
                        };
                        if (document.Find(SearchIndex.Source, SourceName.RechtspraakSource) != null)
                        {
                            data.Title = document.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode));
                            data.Subtitle = !string.IsNullOrWhiteSpace(document.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode))) ? document.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)) : document.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode));
                        }
                        else
                        {
                            data.Title = search2Fc.Substring(DocumentGroupType.Ecli.Length + 1);
                            data.Subtitle = document.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode));
                        }
                        groups.Add(data);
                    }
                }
            }
            return groups;
        }

        #endregion
    }
}
