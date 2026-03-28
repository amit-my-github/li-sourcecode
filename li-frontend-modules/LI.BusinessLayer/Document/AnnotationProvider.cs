using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Core.Xml;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Annotation provider class.
    /// </summary>
    public class AnnotationProvider : BusinessBase, IAnnotationProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The meta data provider
        /// </summary>
        private readonly IMetadataProvider _metaDataProvider;
        
        /// <summary>
        /// The rows
        /// </summary>
        private const int Rows = 50;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="metadataProvider">The meta data provider.</param>
        public AnnotationProvider(string subSiteCode, ISolrSearcher solrSearcher, IMetadataProvider metadataProvider)
        {
            _solrSearcher = solrSearcher;
            _metaDataProvider = metadataProvider;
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
            _metaDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _metaDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the annotations.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns annotation List
        /// </returns>
        public ICollection<Annotation> GetAnnotations(AnnotationListRequest request)
        {
            var start = 0;
            var totalResult = 0;
            var fetchedRecord = 0;
            var documentIds = new List<string>();
            do
            {
                var result = Search(request, start);
                if (result == null || result.NumberFound == 0) break;
                if (start == 0)
                {
                    totalResult = result.NumberFound;
                }
                var documents = ParseResult(result);
                if (documents != null && documents.Count > 0)
                {
                    documentIds.AddRange(documents);
                }
                start += Rows;
                fetchedRecord += result.Documents.Count;
            } while (totalResult > fetchedRecord && fetchedRecord > 0);
            Collection<Annotation> response = null;
            if (documentIds.Count > 0)
            {
                response = new Collection<Annotation>();
                foreach (var annotationResponse in documentIds.Select(documentId => GetAnnotation(new AnnotationRequest { DocumentId = documentId })))
                {
                    response.Add(annotationResponse.Annotation);
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the annotation detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Annotation detail
        /// </returns>
        public AnnotationResponse GetAnnotation(AnnotationRequest request)
        {
            AnnotationResponse response;
            if (request == null)
            {
                return new AnnotationResponse { Status = ResponseStatus.NoAccess };
            }
            var result = GetAnnotationRecord(request);
            if (result != null && result.Status == ResponseStatus.Success)
            {
                response = new AnnotationResponse { Status = ResponseStatus.Success, Annotation = Mapper.Map<Record, Annotation>(result.Record) };
                response.Annotation.DocumentId = request.DocumentId;
            }
            else
            {
                response = new AnnotationResponse { Status = ResponseStatus.NoAccess };
            }
            return response;
        }

        /// <summary>
        /// Gets the annotation record.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns annotation record
        /// </returns>
        public RecordResponse GetAnnotationRecord(AnnotationRequest request)
        {
            RecordResponse response = null;
            if (request == null)
            {
                return new RecordResponse { Status = ResponseStatus.NoAccess };
            }
            if (!request.IsAuthenticationRequired || (request.IsAuthenticationRequired && IsRequestAuthorized(request)))
            {
                var result = _metaDataProvider.GetData(request.DocumentId);
                if (result != null)
                {
                    var parsedResult = XmlParser.Parse<Batch>(result);
                    if (parsedResult != null && parsedResult.Record != null)
                    {
                        response = new RecordResponse { Status = ResponseStatus.Success, Record = parsedResult.Record };
                    }
                }
            }
            else
            {
                response = new RecordResponse { Status = ResponseStatus.NoAccess };
            }
            return response;
        }

        /// <summary>
        /// Determines whether request is authorized.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns true if request is authorized else false</returns>
        public bool IsRequestAuthorized(AnnotationRequest request)
        {
            var isAuthorized = false;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            if (request == null)
            {
                return false;
            }
            var fieldQuery = new List<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Annotation), new SolrFieldQuery(SearchIndex.Id, request.DocumentId), new SolrFieldQuery(SearchIndex.AccessCode, AnnotationAccessCodeProvider.GetAccessCode(request.CompanyId, request.UserId, SubSiteCode)) };
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Id }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.NumberFound > 0)
            {
                var documents = ParseResult(result);
                isAuthorized = documents != null && documents.Count > 0;
            }
            return isAuthorized;
        }


        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="start">The start.</param>
        /// <returns>
        /// Returns solr result including document ids
        /// </returns>
        private SolrResult Search(AnnotationListRequest request, int start)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var fieldQuery = new List<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Annotation), new SolrFieldQuery(SearchIndex.SearchNumber, request.ForDocumentId), new SolrFieldQuery(SearchIndex.AccessCode, AnnotationAccessCodeProvider.GetAccessCode(request.CompanyId, request.UserId, SubSiteCode)) };
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
            {
                Start = start,
                Rows = Rows,
                Fields = new[] { SearchIndex.Id }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            return _solrSearcher.Search(solrConfiguration, queryBuilder);
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns parsed result with document ids
        /// </returns>
        private static ICollection<string> ParseResult(SolrResult result)
        {
            var documentIds = new Collection<string>();
            foreach (var document in result.Documents)
            {
                documentIds.Add(document.GetValue<string>(SearchIndex.Id));
            }
            return documentIds;
        }
        
        #endregion
    }
}
