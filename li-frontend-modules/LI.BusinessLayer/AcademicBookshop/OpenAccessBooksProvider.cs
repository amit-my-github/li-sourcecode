using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Open access books provider class
    /// </summary>
    public class OpenAccessBooksProvider : BusinessBase, IOpenAccessBooksProvider
    {
        #region Member variables

        /// <summary>
        /// The open access book repository
        /// </summary>
        private readonly IOpenAccessBookRepository _openAccessBookRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAccessBooksProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="openAccessBookRepository">The open access book repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        public OpenAccessBooksProvider(string subSiteCode, IOpenAccessBookRepository openAccessBookRepository, ISolrSearcher solrSearcher, IPublisherRepository publisherRepository)
        {
            _openAccessBookRepository = openAccessBookRepository;
            _solrSearcher = solrSearcher;
            _publisherRepository = publisherRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Open access book list response.
        /// </returns>
        public OpenAccessBookListResponse GetOpenAccessBooks(OpenAccessBookRequest request)
        {
            var response = new OpenAccessBookListResponse();
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                request.SearchText = request.SearchText.Trim();
            }
            var openAccessBooks = _openAccessBookRepository.GetOpenAccessBooks();
            if (openAccessBooks != null && openAccessBooks.HasItem())
            {
                var isbns = openAccessBooks.DistinctBy(x => x.Isbn).Select(x => x.Isbn).ToList();
                var publisher = string.Empty;
                if (request.IsPublisherAdmin)
                {
                    publisher = _publisherRepository.GetPublisherByUserId(request.UserId)?.Name;
                }
                var bookDetails = GetBookDetails(isbns, publisher, request.SearchText);
                var isbnList = bookDetails.Select(data => data.Isbn).ToList();
                var openAccessBookList = openAccessBooks.Where(x => isbnList.Contains(x.Isbn));
                foreach (var book in openAccessBookList.Skip(request.StartOffset).Take(ConfigurationParameter.PageSizeForAdminModule))
                {
                    var openAccessBook = new OpenAccessBook
                    {
                        Id = book.Id,
                        Isbn = book.Isbn,
                        AccessType = book.AccessType
                    };
                    var bookData = bookDetails.FirstOrDefault(x => x.Isbn == book.Isbn);
                    if (bookData != null)
                    {
                        openAccessBook.BookTitle = bookData.BookTitle;
                    }
                    response.OpenAccessBooks.Add(openAccessBook);
                }
                response.TotalResult = openAccessBookList.ToList().Count;
            }
            return response;
        }

        /// <summary>
        /// Gets the open access book detail list.
        /// </summary>
        /// <param name="isbns">The isbns.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns open access book detail list.
        /// </returns>
        private ICollection<OpenAccessBook> GetBookDetails(ICollection<string> isbns, string publisher, string searchText)
        {
            var response = new List<OpenAccessBook>();
            if (isbns != null && isbns.Count > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = isbns.Count,
                    FilterQueries = GetFilterQueries(isbns, searchText, publisher),
                    Fields = new List<string> { SearchIndex.IsbnIssn, SearchIndex.PrimaryTitle }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents != null && result.Documents.HasItem())
                {
                    response.AddRange(result.Documents.Select(document => new OpenAccessBook { Isbn = document.GetValue<string>(SearchIndex.IsbnIssn), BookTitle = document.GetValue<string>(SearchIndex.PrimaryTitle) }).ToList());
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="isbns">The isbns.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns filter queries
        /// </returns>
        private static ICollection<ISolrQuery> GetFilterQueries(ICollection<string> isbns, string searchText, string publisher)
        {
            var filterQueries = new List<ISolrQuery>
            {
                new SolrMultipleValueFieldQuery(SearchIndex.IsbnIssn, isbns) { Operator = QueryOperator.Or },
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb)
            };
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filterQueries.Add(new SolrContainQuery(SearchIndex.IsbnIssn, searchText));
            }
            if (!string.IsNullOrWhiteSpace(publisher))
            {
                filterQueries.Add(new SolrFieldQuery(SearchIndex.Publisher, publisher));
            }
            return filterQueries;
        }

        #endregion
    }
}