using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Source;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Document.HighlightedAnnotation
{
    /// <summary>
    /// Document annotation highlighted text provider class
    /// </summary>
    public class DocumentAnnotationHighlightedTextProvider : BusinessBase, IDocumentAnnotationHighlightedTextProvider
    {
        #region Member variables

        /// <summary>
        /// The document annotation highlighted text repository
        /// </summary>
        private readonly IDocumentAnnotationHighlightedTextRepository _documentAnnotationHighlightedTextRepository;

        /// <summary>
        /// The source provider.
        /// </summary>
        private readonly ISourceProvider _sourceProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationHighlightedTextProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentAnnotationHighlightedTextRepository">The document annotation highlighted text repository.</param>
        /// <param name="sourceProvider">The source provider.</param>
        public DocumentAnnotationHighlightedTextProvider(string subSiteCode, IDocumentAnnotationHighlightedTextRepository documentAnnotationHighlightedTextRepository, ISourceProvider sourceProvider)
        {
            _documentAnnotationHighlightedTextRepository = documentAnnotationHighlightedTextRepository;
            _sourceProvider = sourceProvider;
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
            _sourceProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the source ids by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of source ids.
        /// </returns>
        public ICollection<int> GetSourceIdsByUserId(int userId)
        {
            if (userId <= 0) { return new List<int>(); }
            _documentAnnotationHighlightedTextRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var resultSet = _documentAnnotationHighlightedTextRepository.GetMappedSourceCountByUserId(userId);
            return resultSet.HasData() ? resultSet.Tables[0].AsEnumerable().Select(x => x.Field<int>("SourceId")).ToList() : new List<int>();
        }

        /// <summary>
        /// Gets the source identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the source id.
        /// </returns>
        public int? GetSourceIdBySource(string source)
        {
            return !string.IsNullOrWhiteSpace(source) ? _sourceProvider.GetSourceIdBySource(source) : null;
        }

        /// <summary>
        /// Gets the document annotation highlighted texts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document annotation highlighted text response
        /// </returns>
        public DocumentAnnotationHighlightedTextResponse GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest request)
        {
            var response = new DocumentAnnotationHighlightedTextResponse();
            if (request != null && request.UserId > 0)
            {
                _documentAnnotationHighlightedTextRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var resultSet = _documentAnnotationHighlightedTextRepository.GetMappedSourceCountByUserId(request.UserId);
                if (resultSet.HasData())
                {
                    var sourceIds = resultSet.Tables[0].AsEnumerable().Select(x => x.Field<int>("SourceId")).ToList();
                    var solrDocuments = _sourceProvider.GetSourceDetails(sourceIds);
                    if (solrDocuments.HasItem())
                    {
                        SetNavigations(request.SourceId, response, resultSet, solrDocuments);
                        if (response.Navigation.HasItem())
                        {
                            SetBreadcrumb(request.SearchText, response);
                            var startOffset = request.StartOffset + 1;
                            var rows = request.Rows ?? ConfigurationParameter.PageSizeForSearchResults + request.StartOffset;
                            var data = _documentAnnotationHighlightedTextRepository.GetDocumentAnnotationHighlightedTexts(request.SourceId, request.UserId, request.SearchText, startOffset, rows);
                            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
                            {
                                var documentAnnotationHighlightedTextDetails = GetDocumentAnnotationHighlightedTextDetails(data);
                                response.Count = data.Tables[0].Rows[0].Field<int>("TotalRows");
                                SetSourcesFromSolr(documentAnnotationHighlightedTextDetails, solrDocuments);
                                response.AnnotationHighlightedTexts.AddRange(documentAnnotationHighlightedTextDetails);
                            }
                            response.Status = ResponseStatus.Success;
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the document annotation highlighted text details.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>
        /// Returns list of the document annotation highlighted text detail.
        /// </returns>
        private static ICollection<DocumentAnnotationHighlightedTextDetail> GetDocumentAnnotationHighlightedTextDetails(DataSet data)
        {
            return data.Tables[0].AsEnumerable().Select(x => new DocumentAnnotationHighlightedTextDetail
            {
                AnnotationId = x.Field<string>("AnnotationId"),
                UserId = x.Field<int>("UserId"),
                PageNumber = x.Field<int>("PageNumber"),
                SourceId = x.Field<int>("SourceId"),
                AddedDate = x.Field<DateTime>("AddedDate"),
                HighlightedText = x.Field<string>("HighlightedText"),
                Id = x.Field<long>("Id"),
                DossierNoteId = x.Field<long?>("DossierNoteId"),
                DossierNoteText = x.Field<string>("DossierNoteText").RemoveHtml()
            }).ToList();
        }

        /// <summary>
        /// Sets the sources from solr.
        /// </summary>
        /// <param name="documentAnnotationHighlightedTextDetails">The document annotation highlighted text details.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        private static void SetSourcesFromSolr(ICollection<DocumentAnnotationHighlightedTextDetail> documentAnnotationHighlightedTextDetails, ICollection<SolrDocument> solrDocuments)
        {
            if (documentAnnotationHighlightedTextDetails.HasItem() && solrDocuments.HasItem())
            {
                foreach (var documentAnnotationHighlightedText in documentAnnotationHighlightedTextDetails)
                {
                    var document = solrDocuments.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == documentAnnotationHighlightedText.SourceId);
                    if (document != null)
                    {
                        var source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(source))
                        {
                            documentAnnotationHighlightedText.Source = source;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sets the navigations.
        /// </summary>
        /// <param name="requestSourceId">The request source identifier.</param>
        /// <param name="response">The response.</param>
        /// <param name="resultSet">The result set.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        private static void SetNavigations(int requestSourceId, DocumentAnnotationHighlightedTextResponse response, DataSet resultSet, ICollection<SolrDocument> solrDocuments)
        {
            if (solrDocuments.HasItem() && resultSet.HasData())
            {
                foreach (DataRow sourceItem in resultSet.Tables[0].Rows)
                {
                    var document = solrDocuments.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == sourceItem.Field<int>("SourceId"));
                    if (document != null)
                    {
                        var source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(source))
                        {
                            response.Navigation.Add(new NavigationItem
                            {
                                DisplayText = source,
                                Value = sourceItem.Field<int>("SourceId"),
                                IsSelected = sourceItem.Field<int>("SourceId") == requestSourceId,
                                Count = sourceItem.Field<int>("Counts")
                            });
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sets the breadcrumb.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="response">The response.</param>
        private static void SetBreadcrumb(string searchText, DocumentAnnotationHighlightedTextResponse response)
        {
            if (response.Navigation.HasItem() && response.Navigation.Any(x => x.IsSelected))
            {
                var navigationItem = response.Navigation.Where(x => x.IsSelected).Select(x => x).FirstOrDefault();
                if (navigationItem != null)
                {
                    response.Breadcrumb.Add(new SourceBreadcrumb { Index = 1, Text = navigationItem.DisplayText, IsNegative = false, Type = BreadcrumbType.Navigation });
                }
            }
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                response.Breadcrumb.Add(new SourceBreadcrumb { Index = response.Breadcrumb.Count + 1, Text = searchText, Type = BreadcrumbType.SearchText });
            }
        }

        #endregion
    }
}
