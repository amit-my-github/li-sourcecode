using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.AccessCode;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Report.ProductOverview
{
    /// <summary>
    /// Product overview data provider class.
    /// </summary>
    public class ProductOverviewDataProvider : BusinessBase, IProductOverviewDataProvider
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public ProductOverviewDataProvider(string subSiteCode, ISolrSearcher solrIndexSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, IAccessCodeRepository accessCodeRepository, ISubSiteInformation subSiteInformation)
        {
            _solrSearcher = solrIndexSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _accessCodeRepository = accessCodeRepository;
            _subSiteInformation = subSiteInformation;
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
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode= uiCultureCode;
        }

        /// <summary>
        /// Gets the product overview details.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        /// <returns>
        /// Returns product details.
        /// </returns>
        public ProductOverviewReportResponse GetProductOverviewDetails(ProductOverviewReportRequest productOverviewReportRequest)
        {
            var response = new ProductOverviewReportResponse();
            if (productOverviewReportRequest != null && productOverviewReportRequest.CompanyId > 0)
            {
                var start = 0;
                var totalDocuments = 0;
                var documentCount = 0;

                _accessCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var freeAccessCode = _accessCodeRepository.GetFreeAccessCodeWithSubSite(productOverviewReportRequest.CompanyId);
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Fields = new[] { SearchIndex.PrimaryTitle, SearchIndex.Publisher, SearchIndex.SourceType, SearchIndex.LawArea, SearchIndex.AccessCode, SearchIndex.SourceId, SearchIndex.Id, LanguageField.GetSecondaryTitleField(UiCultureCode), SearchIndex.Authors, SearchIndex.IsbnIssn, SearchIndex.DatePublication, SearchIndex.IssueNumber, LanguageField.GetSummaryTextField(UiCultureCode), SearchIndex.IssueYear },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                    },
                    OrderBy = new List<SortOrder> { new SortOrder(SearchIndex.Publisher, SortingDirection.Asc), new SortOrder(LanguageField.GetLowercaseTitleField(UiCultureCode), SortingDirection.Asc) }
                };
                SetFilterQueries(productOverviewReportRequest, queryBuilder, freeAccessCode);

                do
                {
                    var rows = productOverviewReportRequest.IsExportReport ? 100 : productOverviewReportRequest.PageSize;
                    queryBuilder.Start = productOverviewReportRequest.IsExportReport ? start : productOverviewReportRequest.StartOffset;
                    queryBuilder.Rows = rows;
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result?.Documents != null && result.Documents.Count > 0)
                    {
                        var reportResponse = ParseSolrResult(result, freeAccessCode);
                        response.ProductOverviewReportData.AddRange(reportResponse);
                        response.TotalRows = result.NumberFound;
                        if (start == 0)
                        {
                            totalDocuments = result.NumberFound;
                        }

                        documentCount += result.Documents.Count;
                        start += rows;
                    }
                    else
                    {
                        break;
                    }
                } while (totalDocuments > documentCount && productOverviewReportRequest.IsExportReport);
            }
            return response;
        }

        /// <summary>
        /// Sets the filter queries.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="freeAccessCode">The free access code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        private void SetFilterQueries(ProductOverviewReportRequest productOverviewReportRequest, QueryBuilder queryBuilder, DataSet freeAccessCode)
        {
            if (productOverviewReportRequest.SubSiteId.HasValue)
            {
                var subSiteInfo = _subSiteInformation.GetSiteById(productOverviewReportRequest.SubSiteId.Value);
                _accessCodeFilterProvider.SubSiteCode = subSiteInfo != null ? subSiteInfo.Code : SubSiteCode;
            }
            var accessCodeFilter = !productOverviewReportRequest.SubSiteId.HasValue ? _accessCodeFilterProvider.GetAllSubSiteFilterByCompany(productOverviewReportRequest.CompanyId) : _accessCodeFilterProvider.GetFilterByCompany(productOverviewReportRequest.CompanyId);
            var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
            }
            if (string.Equals(productOverviewReportRequest.AccessType, ProductAccessType.Library, StringComparison.OrdinalIgnoreCase))
            {
                queryBuilder.FilterQueries.Add(new SolrStartWithQuery(SearchIndex.AccessCode, DigibiebAccessCode.DigibiebAccessCodePrefix));
            }
            else if (string.Equals(productOverviewReportRequest.AccessType, ProductAccessType.Free, StringComparison.OrdinalIgnoreCase))
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, freeAccessCode.HasData() ? freeAccessCode.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")).ToList() : new List<string> { Guid.NewGuid().ToString() }));
            }
            else if (string.Equals(productOverviewReportRequest.AccessType, ProductAccessType.Paid, StringComparison.OrdinalIgnoreCase))
            {
                var query1 = new SolrMultipleCriteriaQuery(new List<ISolrQuery> {SolrQuery.All, new SolrStartWithQuery(SearchIndex.AccessCode, DigibiebAccessCode.DigibiebAccessCodePrefix).Not()}, QueryOperator.And);
                var query2 = new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, freeAccessCode.HasData() ? freeAccessCode.Tables[0].AsEnumerable().Select(x => x.Field<string>("AccessCode")).ToList() : new List<string> { Guid.NewGuid().ToString() }).Not() }, QueryOperator.And);
                queryBuilder.FilterQueries.Add(new SolrMultipleCriteriaQuery(new List<ISolrQuery> {query1, query2}, QueryOperator.And));
            }
            if (!string.IsNullOrWhiteSpace(productOverviewReportRequest.SourceType))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, productOverviewReportRequest.SourceType));
            }

            if (!string.IsNullOrWhiteSpace(productOverviewReportRequest.LawArea))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.LawArea, productOverviewReportRequest.LawArea));
            }
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="freeAccessCode">The free access code.</param>
        /// <returns>
        /// Returns product overview report response.
        /// </returns>
        private List<ProductOverviewReportData> ParseSolrResult(SolrResult result, DataSet freeAccessCode)
        {
            var reportData = new List<ProductOverviewReportData>();
            foreach (var document in result.Documents)
            {
                var lawAreas = document.GetValue<string[]>(SearchIndex.LawArea);
                var publication = document.GetValue<string>(SearchIndex.PrimaryTitle);
                var productOverviewReportData = new ProductOverviewReportData
                {
                    SourceType = SourceUtility.GetText(document.GetValue<string>(SearchIndex.SourceType), UiCultureCode),
                    PublisherName = document.GetValue<string>(SearchIndex.Publisher),
                    LawArea = lawAreas.HasItem() ? string.Join(", ", lawAreas) : null,
                    PublicationName = publication,
                    AccessType = GetAccessType(freeAccessCode, document),
                    SourceId = document.GetValue<int?>(SearchIndex.SourceId),
                    Id = document.GetValue<string>(SearchIndex.Id),
                    SecondaryTitle = document.GetValue<string>(LanguageField.GetSecondaryTitleField(UiCultureCode)),
                    Isbn = document.GetValue<string>(SearchIndex.IsbnIssn),
                    IssueNumber = document.GetValue<string>(SearchIndex.IssueNumber),
                    Summary = document.GetValue<string>(LanguageField.GetSummaryTextField(UiCultureCode)),
                    IssueYear = document.GetValue<string>(SearchIndex.IssueYear),
                    Permalink = $"{ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray())}/{DocumentUtility.GetSourcePermalink(document.GetValue<string>(SearchIndex.Id))}"
                };
                var datePublication = document.GetValue<DateTime?>(SearchIndex.DatePublication);
                if (datePublication.HasValue)
                {
                    productOverviewReportData.PublicationDate = CultureHelper.GetLongDateTime(UiCultureCode, datePublication.Value.ToUniversalTime());
                }
                var authors = document.GetValue<string[]>(SearchIndex.Authors);
                if (authors.HasItem())
                {
                    productOverviewReportData.Authors = string.Join(", ", authors);
                }
                reportData.Add(productOverviewReportData);
            }
            return reportData;
        }

        /// <summary>
        /// Gets the type of the access.
        /// </summary>
        /// <param name="freeAccessCode">The free access code.</param>
        /// <param name="document">The document.</param>
        /// <returns>
        /// Returns access type
        /// </returns>
        private string GetAccessType(DataSet freeAccessCode, SolrDocument document)
        {
#pragma warning disable S3358 // Ternary operators should not be nested
            return Array.Exists(document.GetValue<string[]>(SearchIndex.AccessCode), x => x.StartsWith(DigibiebAccessCode.DigibiebAccessCodePrefix, StringComparison.OrdinalIgnoreCase))
                ? TextResourceManager.GetResource(TextResourceKeys.LibraryAccessType, UiCultureCode)
                : freeAccessCode.Tables[0].AsEnumerable().Any(dr => document.GetValue<string[]>(SearchIndex.AccessCode).Contains(dr.Field<string>("AccessCode")))
                    ? TextResourceManager.GetResource(TextResourceKeys.FreeAccessType, UiCultureCode)
                    : TextResourceManager.GetResource(TextResourceKeys.PaidAccessType, UiCultureCode);
#pragma warning restore S3358 // Ternary operators should not be nested
        }

        #endregion
    }
}
