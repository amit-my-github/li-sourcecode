using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.AcademicBookshop;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Book purchased data provider class
    /// </summary>
    public class BookPurchasedDataProvider : BusinessBase, IBookPurchasedDataProvider
    {
        #region Member variables

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookPurchasedDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public BookPurchasedDataProvider(string subSiteCode, IBookshopOrderRepository bookshopOrderRepository, ISolrSearcher solrSearcher)
        {
            _bookshopOrderRepository = bookshopOrderRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the book data.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns the book data.
        /// </returns>
        public DataSet GetBookData(int month, int year, ICollection<string> publishers)
        {
            _bookshopOrderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var books = _bookshopOrderRepository.GetBooksByPublisher(month, year, publishers);
            if (books.HasData("PurchasedBooks") || books.HasData("OpenAccessBooks"))
            {
                FillBookDataFromSolr(books);
            }
            return books;
        }

        /// <summary>
        /// Fills the book data from solr.
        /// </summary>
        /// <param name="books">The books.</param>
        private void FillBookDataFromSolr(DataSet books)
        {
            foreach (DataTable dataTable in books.Tables)
            {
                dataTable.Columns.Add("PublicationNumber", typeof(string));
                var documentIds = dataTable.AsEnumerable().Select(x => x.Field<string>("DocumentId")).Distinct().ToList();
                if (documentIds.HasItem())
                {
                    var solrDocuments = GetBookDetails(documentIds);
                    if (solrDocuments.HasItem())
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            var document = solrDocuments.Where(x => x.GetValue<string>(SearchIndex.Id) == row.Field<string>("DocumentId")).Select(x => x).FirstOrDefault();
                            if (document != null)
                            {
                                var isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                                var source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                                var publicationNumber = document.GetValue<string>(SearchIndex.PublicationNumber);
                                if (isbn != null)
                                {
                                    row["Isbn"] = isbn;
                                }
                                row["PublicationNumber"] = string.Empty;
                                if (publicationNumber != null)
                                {
                                    row["PublicationNumber"] = publicationNumber;
                                }
                                if (source != null)
                                {
                                    row["Source"] = source;
                                }
                            }
                        }
                    }
                }
                books.AcceptChanges();
            }
        }

        /// <summary>
        /// Gets the book details.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Returns the book details from solr.</returns>
        private ICollection<SolrDocument> GetBookDetails(ICollection<string> documentIds)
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
                    Fields = new[] { SearchIndex.Source, SearchIndex.IsbnIssn, SearchIndex.PublicationNumber, SearchIndex.Id },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds) }),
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

