using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Reports.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Library report data provider class
    /// </summary>
    public class LibraryReportDataProvider : BusinessBase, ILibraryReportDataProvider
    {
        #region Member variables

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private readonly IBookPurchaseRepository _bookPurchaseRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryReportDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookPurchaseRepository">The book purchase repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public LibraryReportDataProvider(string subSiteCode, IBookPurchaseRepository bookPurchaseRepository, ISolrSearcher solrSearcher)
        {
            _bookPurchaseRepository = bookPurchaseRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data set of shop purchases
        /// </returns>
        public DataSet GetShopPurchases(LibraryShopPurchaseReportRequest request)
        {
            _bookPurchaseRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var libraryShopPurchaseReportRequest = Mapper.Map<LibraryShopPurchaseReportRequest, Data.Repository.Publisher.Request.LibraryShopPurchaseReportRequest>(request);
            var shopPurchases = _bookPurchaseRepository.GetShopPurchases(libraryShopPurchaseReportRequest);
            if (shopPurchases.HasData("PreviousYearShopPurchases") || shopPurchases.HasData("CurrentYearShopPurchases"))
            {
                FillDataFromSolr(shopPurchases);
            }
            return shopPurchases;
        }

        /// <summary>
        /// Fills the data from solr.
        /// </summary>
        /// <param name="shopPurchases">The shop purchases.</param>
        private void FillDataFromSolr(DataSet shopPurchases)
        {
            foreach (DataTable dataTable in shopPurchases.Tables)
            {
                dataTable.Columns.Add("Isbn", typeof(string));
                dataTable.Columns.Add("PublicationNumber", typeof(string));
                dataTable.Columns.Add("Source", typeof(string));
                var sourcesIds = dataTable.AsEnumerable().Select(x => x.Field<int?>("SourceId")).Distinct().ToList();
                if (sourcesIds.HasItem())
                {
                    var solrDocuments = GetSourceDetails(sourcesIds);
                    if (solrDocuments.HasItem())
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            var document = solrDocuments.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == row.Field<int?>("SourceId"));
                            if (document != null)
                            {
                                var isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                                var source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                                var publicationNumber = document.GetValue<string>(SearchIndex.PublicationNumber);
                                row["Isbn"] = isbn ?? string.Empty;
                                row["PublicationNumber"] = publicationNumber ?? string.Empty;
                                row["Source"] = source ?? string.Empty;
                            }
                        }
                    }
                }
                shopPurchases.AcceptChanges();
            }
        }

        /// <summary>
        /// Gets the source details.
        /// </summary>
        /// <param name="sourceIds">The source ids.</param>
        /// <returns>
        /// Returns the source details from solr.
        /// </returns>
        private ICollection<SolrDocument> GetSourceDetails(ICollection<int?> sourceIds)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var documentCount = 0;
            var solrDocuments = new List<SolrDocument>();
            do
            {
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = start,
                    Rows = 100,
                    Fields = new[] { SearchIndex.Source, SearchIndex.IsbnIssn, SearchIndex.PublicationNumber, SearchIndex.SourceId },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourceIds.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))),
                        new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.Documents.HasItem())
                {
                    solrDocuments.AddRange(result.Documents);
                    if (start == 0)
                    {
                        totalDocuments = result.NumberFound;
                    }
                    documentCount += result.Documents.Count;
                    start += queryBuilder.Rows.Value;
                }
                else
                {
                    break;
                }
            } while (totalDocuments > documentCount);
            return solrDocuments;
        }

        #endregion
    }
}
