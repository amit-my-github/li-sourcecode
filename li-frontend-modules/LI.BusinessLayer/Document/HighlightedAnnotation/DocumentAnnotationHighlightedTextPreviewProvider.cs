using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document.HighlightedAnnotation
{
    /// <summary>
    /// Document annotation highlighted text preview provider class
    /// </summary>
    public class DocumentAnnotationHighlightedTextPreviewProvider : BusinessBase, IDocumentAnnotationHighlightedTextPreviewProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The document annotation highlighted text repository
        /// </summary>
        private readonly IDocumentAnnotationHighlightedTextRepository _documentAnnotationHighlightedTextRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationHighlightedTextPreviewProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="documentAnnotationHighlightedTextRepository">The document annotation highlighted text repository.</param>
        public DocumentAnnotationHighlightedTextPreviewProvider(string subSiteCode, ISolrSearcher solrSearcher, IDocumentAnnotationHighlightedTextRepository documentAnnotationHighlightedTextRepository)
        {
            _solrSearcher = solrSearcher;
            _documentAnnotationHighlightedTextRepository = documentAnnotationHighlightedTextRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document annotation highlighted text preview response
        /// </returns>
        public DocumentAnnotationHighlightedTextPreviewResponse GetPreview(DocumentAnnotationHighlightedTextPreviewRequest request)
        {
            DocumentAnnotationHighlightedTextPreviewResponse response = null;
            if (request != null && request.SourceId > 0 && request.UserId > 0 && !string.IsNullOrWhiteSpace(request.AnnotationId))
            {
                var documentAnnotationHighlightedText = _documentAnnotationHighlightedTextRepository.GetDocumentAnnotationHighlightedText(request.SourceId, request.UserId, request.AnnotationId);
                if (documentAnnotationHighlightedText != null)
                {
                    response = new DocumentAnnotationHighlightedTextPreviewResponse
                    {
                        AddedDate = CultureHelper.GetShortDate(UiCultureCode, documentAnnotationHighlightedText.AddedDate)
                    };
                    var result = GetSourceFromSolr(documentAnnotationHighlightedText.SourceId);
                    if (result?.Documents != null && result.Documents.Count > 0)
                    {
                        var document = result.Documents.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == documentAnnotationHighlightedText.SourceId);
                        if (document != null)
                        {
                            ParseResult(document, response, UiCultureCode);
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the source from solr.
        /// </summary>
        /// <param name="sourceId">The source identifier.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetSourceFromSolr(int sourceId)
        {
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Source, SearchIndex.SourceId, SearchIndex.DatePublication, SearchIndex.Publisher, SearchIndex.IsbnIssn,
                    SearchIndex.Authors, LanguageField.GetTitleTextField(UiCultureCode) },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.SourceId, sourceId.ToString(CultureInfo.InvariantCulture)),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            return _solrSearcher.Search(solrConfiguration, queryBuilder);
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="response">The response.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void ParseResult(SolrDocument document, DocumentAnnotationHighlightedTextPreviewResponse response, string uiCultureCode)
        {
            response.Title = document.GetValue<string>(LanguageField.GetTitleTextField(uiCultureCode)).Trim();
            response.DisplayCode = document.GetValue<string[]>(SearchIndex.Source)[0];
            response.Publisher = document.GetValue<string>(SearchIndex.Publisher);
            response.IsbnIssn = document.GetValue<string>(SearchIndex.IsbnIssn);
            response.Authors = document.GetValue<string[]>(SearchIndex.Authors);
            var datePublication = document.GetValue<DateTime?>(SearchIndex.DatePublication);
            if (datePublication.HasValue)
            {
                response.FormattedPublicationDate = CultureHelper.GetShortDate(uiCultureCode, datePublication.Value.ToUniversalTime());
            }
        }

        #endregion
    }
}
