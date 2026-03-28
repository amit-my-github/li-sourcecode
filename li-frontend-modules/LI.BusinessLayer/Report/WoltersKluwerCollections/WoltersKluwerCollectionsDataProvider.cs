using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.Source;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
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

namespace LI.BusinessLayer.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections data provider class
    /// </summary>
    public class WoltersKluwerCollectionsDataProvider : BusinessBase, IWoltersKluwerCollectionsDataProvider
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
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerCollectionsDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        public WoltersKluwerCollectionsDataProvider(string subSiteCode, ISolrSearcher solrIndexSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, IPublicationTitlesRepository publicationTitlesRepository)
        {
            _solrSearcher = solrIndexSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _publicationTitlesRepository = publicationTitlesRepository;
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
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the wolters kluwer collections details.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        /// <returns>
        /// Returns wolters kluwer collections report response
        /// </returns>
        public WoltersKluwerCollectionsReportResponse GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest)
        {
            var response = new WoltersKluwerCollectionsReportResponse();
            if (woltersKluwerCollectionsReportRequest != null && woltersKluwerCollectionsReportRequest.CompanyId > 0)
            {
                var start = 0;
                var totalDocuments = 0;
                var documentCount = 0;
                var kluwerPublisherIds = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.KluwerPublisherIds, SubSiteCode);
                var publisherIds = new List<int>();
                var accessCodes = new List<string>();
                if (!string.IsNullOrWhiteSpace(kluwerPublisherIds))
                {
                    publisherIds = kluwerPublisherIds.Split(',').Select(int.Parse).ToList();
                }
                _publicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);

                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Fields = new[] { SearchIndex.PrimaryTitle, SearchIndex.SourceType, SearchIndex.LawArea, SearchIndex.AccessCode },
                    FilterQueries = new List<ISolrQuery>
                        {
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                        }
                };

                var woltersKluwerReportDetails = GetReportDetails(woltersKluwerCollectionsReportRequest, publisherIds, accessCodes);
                SetFilterQueries(woltersKluwerCollectionsReportRequest, queryBuilder, accessCodes);
                var pageSize = woltersKluwerCollectionsReportRequest.PageNumber > 0 ? ((woltersKluwerCollectionsReportRequest.PageNumber - 1) * ConfigurationParameter.PageSizeForAdminModule) : 1;
                do
                {
                    var rows = woltersKluwerCollectionsReportRequest.IsExportReport ? 100 : ConfigurationParameter.PageSizeForAdminModule;
                    queryBuilder.Start = woltersKluwerCollectionsReportRequest.IsExportReport ? start : pageSize;
                    queryBuilder.Rows = rows;
                    queryBuilder.OrderBy = new List<SortOrder> { new SortOrder(LanguageField.GetLowercaseTitleField(UiCultureCode), SortingDirection.Asc) };
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result?.Documents != null && result.Documents.Count > 0)
                    {
                        var reportResponse = ParseSolrResult(result, woltersKluwerReportDetails);
                        response.WoltersKluwerCollectionsReportData.AddRange(reportResponse);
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
                } while (totalDocuments > documentCount && woltersKluwerCollectionsReportRequest.IsExportReport);
            }
            return response;
        }

        /// <summary>
        /// Gets the report details.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns collection of report details.
        /// </returns>
        private ICollection<WoltersKluwerReportDetails> GetReportDetails(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest, List<int> publisherIds, List<string> accessCodes)
        {
            var woltersKluwerReportDetails = new List<WoltersKluwerReportDetails>();
            if (woltersKluwerCollectionsReportRequest.PublicationTitleId > 0)
            {
                var collectionDetails = _publicationTitlesRepository.GetPublicationTitlesData(publisherIds, woltersKluwerCollectionsReportRequest.CompanyId, woltersKluwerCollectionsReportRequest.PublicationTitleId, woltersKluwerCollectionsReportRequest.SubSiteId ?? 0);
                if (collectionDetails.HasData())
                {
                    foreach (DataRow dataRow in collectionDetails.Tables[0].Rows)
                    {
                        accessCodes.Add(dataRow.Field<string>("AccessCode"));
                        var woltersKluwerCollectionDetails = new WoltersKluwerReportDetails
                        {
                            AccessCode = dataRow.Field<string>("AccessCode"),
                            CollectionName = dataRow.Field<string>("Name")
                        };
                        woltersKluwerReportDetails.Add(woltersKluwerCollectionDetails);
                    }
                }
            }
            else
            {
                var publicationTitlesDetails = _publicationTitlesRepository.GetPublicationTitlesData(publisherIds, woltersKluwerCollectionsReportRequest.CompanyId, 0, woltersKluwerCollectionsReportRequest.SubSiteId ?? 0);
                if (publicationTitlesDetails.HasData())
                {
                    foreach (DataRow dataRow in publicationTitlesDetails.Tables[0].Rows)
                    {
                        var publicationDetails = new WoltersKluwerReportDetails
                        {
                            AccessCode = dataRow.Field<string>("AccessCode"),
                            CollectionName = dataRow.Field<string>("Name")
                        };
                        woltersKluwerReportDetails.Add(publicationDetails);
                    }
                    if (woltersKluwerReportDetails.HasItem())
                    {
                        accessCodes.AddRange(woltersKluwerReportDetails.Where(x => !string.IsNullOrWhiteSpace(x.AccessCode)).Select(x => x.AccessCode).ToList());
                    }
                }
            }
            return woltersKluwerReportDetails;
        }

        /// <summary>
        /// Sets the filter queries.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="accessCodes">The access codes.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        private static void SetFilterQueries(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest, QueryBuilder queryBuilder, ICollection<string> accessCodes)
        {
            if (!string.IsNullOrWhiteSpace(woltersKluwerCollectionsReportRequest.SourceType))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, woltersKluwerCollectionsReportRequest.SourceType));
            }
            if (!string.IsNullOrWhiteSpace(woltersKluwerCollectionsReportRequest.LawArea))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.LawArea, woltersKluwerCollectionsReportRequest.LawArea));
            }
            if (accessCodes.HasItem())
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes) { Operator = QueryOperator.Or });
            }
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="reportDetails">The report details.</param>
        /// <returns>
        /// Returns list of collections report data.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "code")]
        private List<WoltersKluwerCollectionsReportData> ParseSolrResult(SolrResult result, ICollection<WoltersKluwerReportDetails> reportDetails)
        {
            var reportData = new List<WoltersKluwerCollectionsReportData>();
            foreach (var document in result.Documents)
            {
                var lawAreas = document.GetValue<string[]>(SearchIndex.LawArea);
                var publication = document.GetValue<string>(SearchIndex.PrimaryTitle);
                var accessCodes = document.GetValue<string[]>(SearchIndex.AccessCode);
                foreach (var data in reportDetails.Where(details => accessCodes.Contains(details.AccessCode)))
                {
                    foreach (var code in accessCodes.Where(code => string.Equals(data.AccessCode, code, StringComparison.OrdinalIgnoreCase)))
                    {
                        var woltersKluwerCollectionsReportData = new WoltersKluwerCollectionsReportData
                        {
                            SourceType = SourceUtility.GetText(document.GetValue<string>(SearchIndex.SourceType), UiCultureCode),
                            LawArea = lawAreas.HasItem() ? string.Join(", ", lawAreas) : null,
                            Publication = publication,
                            CollectionName = data.CollectionName
                        };
                        reportData.Add(woltersKluwerCollectionsReportData);
                    }
                }
            }
            return reportData;
        }

        #endregion
    }
}
