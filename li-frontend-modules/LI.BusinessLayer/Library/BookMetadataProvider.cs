using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Book metadata provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookMetadataProvider" />
    public class BookMetadataProvider : BusinessBase, IBookMetadataProvider
    {

        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookMetadataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public BookMetadataProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Book metadata
        /// </returns>
        public BookMetadata GetBookMetadata(string isbn)
        {
            BookMetadata bookMetadata = null;
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                var result = SearchBook(isbn, true);
                if (result == null || result.NumberFound == 0)
                {
                    result = SearchBook(isbn, false);
                }
                bookMetadata = ParseResult(result);
            }
            return bookMetadata;
        }

        /// <summary>
        /// Searches the book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="checkLibraryBook">if set to <c>true</c> need to check in library books sources.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult SearchBook(string isbn, bool checkLibraryBook)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new List<string>
                {
                    SearchIndex.PrimaryTitle, SearchIndex.Authors, SearchIndex.SourceFc, SearchIndex.PublicationNumber, SearchIndex.Publisher, SearchIndex.IsbnIssn, SearchIndex.DatePublication, SearchIndex.LawArea, SearchIndex.DocumentTypes, SearchIndex.Topic, SearchIndex.Keyword, SearchIndex.SummaryText
                },
                FilterQueries = new List<ISolrQuery> {new SolrFieldQuery(SearchIndex.IsbnIssn, isbn), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)}
            };
            queryBuilder.FilterQueries.Add(checkLibraryBook ? new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb) : new SolrMultipleValueFieldQuery(SearchIndex.SourceType, new List<string> { SourceType.Digibieb, SourceType.Internal }).Not());
            return _solrSearcher.Search(solrConfiguration, queryBuilder);
        }

        /// <summary>
        /// Gets the document identifier.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns image documents id.
        /// </returns>
        public string GetImageDocumentId(string isbn)
        {
            string documentId = null;
            if(!string.IsNullOrWhiteSpace(isbn))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new List<string>
                    {
                        SearchIndex.Id
                    },
                    FilterQueries = new List<ISolrQuery> {new SolrFieldQuery(SearchIndex.IsbnIssn, isbn), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Image)}
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.NumberFound > 0 && result.Documents != null && result.Documents.Count > 0)
                {
                    documentId = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.Id);
                }
            }
            return documentId;
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns Book metadata
        /// </returns>
        private BookMetadata ParseResult(SolrResult result)
        {
            BookMetadata bookMetadata = null;
            if (result != null && result.NumberFound > 0 && result.Documents != null && result.Documents.Count > 0)
            {
                var solrDocument = result.Documents.FirstOrDefault();
                if (solrDocument != null)
                {
                    bookMetadata = new BookMetadata
                    {
                        PublicationNumber = solrDocument.GetValue<string>(SearchIndex.PublicationNumber),
                        Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher),
                        Isbn = solrDocument.GetValue<string>(SearchIndex.IsbnIssn),
                        Summary = solrDocument.GetValue<string>(SearchIndex.SummaryText)
                    };
                    bookMetadata.Authors.AddRange(solrDocument.GetValue<string[]>(SearchIndex.Authors));
                    bookMetadata.LawAreas.AddRange(solrDocument.GetValue<string[]>(SearchIndex.LawArea));
                    bookMetadata.DocumentTypes.AddRange(solrDocument.GetValue<string[]>(SearchIndex.DocumentTypes));
                    bookMetadata.Keywords.AddRange(solrDocument.GetValue<string[]>(SearchIndex.Keyword));
                    var primaryTitle = solrDocument.GetValue<string>(SearchIndex.PrimaryTitle);
                    if (!string.IsNullOrWhiteSpace(primaryTitle))
                    {
                        bookMetadata.Title = primaryTitle.Trim();
                        var regex = new Regex("\\s-\\sdruk", RegexOptions.None, TimeSpan.FromSeconds(60));
                        var match = regex.Match(bookMetadata.Title);
                        if (match.Success && match.Index > 0)
                        {
                            bookMetadata.Title = bookMetadata.Title.Substring(0, match.Index);
                        }

                        regex = new Regex("druk:\\s+(\\d+)", RegexOptions.None, TimeSpan.FromSeconds(60));
                        match = regex.Match(primaryTitle);
                        if (match.Success && match.Groups.Count > 0)
                        {
                            bookMetadata.Edition = match.Groups[1].Value;
                        }
                    }
                    bookMetadata.Topics.AddRange(solrDocument.GetValue<string[]>(SearchIndex.Topic));
                    var datePublication = solrDocument.GetValue<DateTime?>(SearchIndex.DatePublication);
                    if (datePublication.HasValue)
                    {
                        bookMetadata.PublicationDate = datePublication.Value.ToUniversalTime().Date;
                        bookMetadata.IssueYear = bookMetadata.PublicationDate?.Year;
                    }
                    var tempSeriesName = solrDocument.GetValue<string>(SearchIndex.SourceFc);
                    if (!string.IsNullOrWhiteSpace(tempSeriesName))
                    {
                        var startIndex = tempSeriesName.LastIndexOf("_", StringComparison.Ordinal) + 1;
                        if(startIndex <= tempSeriesName.Length)
                        {
                            bookMetadata.SeriesName = tempSeriesName.Substring(startIndex).Replace("(serie)", "").Trim();
                        }
                    }
                    bookMetadata.LibraryBookCoverImageDocumentId = GetImageDocumentId(solrDocument.GetValue<string>(SearchIndex.IsbnIssn));
                }
            }
            return bookMetadata;
        }

        #endregion

    }
}
