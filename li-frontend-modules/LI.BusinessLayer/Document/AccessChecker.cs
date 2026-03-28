using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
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

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Access checker class.
    /// </summary>
    public class AccessChecker : BusinessBase, IAccessChecker
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;
        
        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The access check unit of work
        /// </summary>
        private readonly IAccessCheckUnitOfWork _accessCheckUnitOfWork;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessChecker" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="accessCheckUnitOfWork">The access check unit of work.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        public AccessChecker(string subSiteCode, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, IAccessCheckUnitOfWork accessCheckUnitOfWork, ISourceInformationProvider sourceInformationProvider)
        {
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _accessCheckUnitOfWork = accessCheckUnitOfWork;
            _sourceInformationProvider = sourceInformationProvider;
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
            _sourceInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Determines whether the specified document identifier has access.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Check document access based solr.
        /// </returns>
        public bool HasAccess(string documentId, int userId)
        {
            return HasAccess(documentId, userId, null);
        }

        /// <summary>
        /// Determines whether is allow to use document API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is allow to use document API; otherwise, False.
        /// </returns>
        public bool IsAllowToUseDocumentApi(int userId)
        {
            return _accessCheckUnitOfWork.CompanyRepository.IsAllowToUseDocumentApi(userId);
        }

        /// <summary>
        /// Determines whether the specified user identifier is allow to use content API.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="clientIpAddress">The client ip address.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is allow to use content API; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAllowToUseContentApi(int userId, string clientIpAddress)
        {
            return _accessCheckUnitOfWork.CompanyRepository.IsAllowAccessToContentApi(userId) && _accessCheckUnitOfWork.ContentApiWhitelistedIpAddressRepository.IsWhitelisted(userId, clientIpAddress);
        }

        /// <summary>
        /// Determines whether the specified document identifier is accessible via content API.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified document identifier is accessible via content API; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAccessibleViaContentApi(string documentId, int userId)
        {
            var isAccessible = false;
            var publishers = _accessCheckUnitOfWork.ContentApiPublisherAccessRepository.GetPublisherAccessByUserId(userId);
            if (publishers != null && publishers.Count > 0)
            {
                var filter = new SolrMultipleValueFieldQuery(SearchIndex.Publisher, publishers) { Operator = QueryOperator.Or };
                isAccessible = HasAccess(documentId, userId, filter);
            }
            return isAccessible;
        }

        /// <summary>
        /// Determines whether the specified document identifier has access.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filter">The filter.</param>
        /// <returns>
        /// Check document access based solr.
        /// </returns>
        private bool HasAccess(string documentId, int userId, ISolrQuery filter)
        {
            var companyId = _accessCheckUnitOfWork.AppUserRepository.GetBasicInformation(userId).CompID;
            var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
            var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, documentId))
            {
                Start = 0,
                Rows = 0,
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrQuery(accessCodeFilter),
                    new SolrQuery(excludedSourcesSolrFilter),
                    new SolrQuery(ConfigurationParameter.SearchVisibilityFilter)
                }
            };
            if (filter != null)
            {
                queryBuilder.FilterQueries.Add(filter);
            }

            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result.NumberFound > 0;
        }

        /// <summary>
        /// Gets the document with access check.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public DocumentAccessCheckResponse GetDocumentWithAccessCheck(DocumentAccessCheckRequest requestData)
        {
            var accessCheckResponse = new DocumentAccessCheckResponse
            {
                Status = ResponseStatus.NoAccess
            };
            if (requestData != null && (requestData.UserId > 0 || requestData.IsAnonymousUser)) 
            {
                var accessCodeFilter = string.Empty;
                var excludeSourceFilter = string.Empty;
                if (!requestData.IsAnonymousUser)
                {
                    accessCodeFilter = _accessCodeFilterProvider.GetAllSubSiteFilterByUser(requestData.UserId, requestData.CompanyId);
                    excludeSourceFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                }

                if (!string.IsNullOrWhiteSpace(requestData.DocumentId))
                {
                    var solrQuery = new SolrFieldQuery(SearchIndex.Id, requestData.DocumentId);
                    var document = GetSolrResult(excludeSourceFilter, accessCodeFilter, solrQuery);
                    if (document != null && document.Fields.Count > 0)
                    {
                        accessCheckResponse.DocumentData = SetDocumentDetails(document);
                    }
                    else
                    {
                        accessCheckResponse.Status = CheckStatusOfDocument(solrQuery);
                        return accessCheckResponse;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(requestData.Url))
                {
                    if (requestData.CheckAccessOfUrl)
                    {
                        var url1 = requestData.Url;
                        var rxHttp = new Regex("^http://", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                        var rxHttps = new Regex("^https://", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                        var url2 = rxHttp.IsMatch(url1) ? rxHttp.Replace(url1, "https://") : rxHttps.Replace(url1, "http://");

                        var solrQuery = new SolrMultipleValueFieldQuery(SearchIndex.Url, url1, url2) { Operator = QueryOperator.Or };
                        var document = GetSolrResult(excludeSourceFilter, accessCodeFilter, solrQuery);
                        if (document != null && document.Fields.Count > 0)
                        {
                            accessCheckResponse.DocumentData = SetDocumentDetails(document);
                        }
                        else
                        {
                            accessCheckResponse.Status = CheckStatusOfDocument(solrQuery);
                            return accessCheckResponse;
                        }
                    }
                    else
                    {
                        accessCheckResponse.DocumentData = new DocumentData
                        {
                            Url = requestData.Url
                        };
                        ValidateSource(requestData.Publisher, requestData.Source, accessCheckResponse.DocumentData);
                    }
                }
                accessCheckResponse.Status = ResponseStatus.Success;
            }
            return accessCheckResponse;
        }

        /// <summary>
        /// Gets the document by URL with access check.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document by URL with access check response
        /// </returns>
        public DocumentByUrlWithAccessCheckResponse GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest requestData)
        {
            var response = new DocumentByUrlWithAccessCheckResponse
            {
                AccessStatus = ResponseStatus.NoAccess
            };
            if (requestData != null)
            {
                var accessCheckRequest = new DocumentAccessCheckRequest
                {
                    UserId = requestData.UserId,
                    CompanyId = requestData.CompanyId,
                    Url = requestData.DocumentUrl,
                    CheckAccessOfUrl = true
                };
                var accessCheckResponse = GetDocumentWithAccessCheck(accessCheckRequest);
                response.AccessStatus = accessCheckResponse.Status;
                if (accessCheckResponse.DocumentData != null)
                {
                    response.DocumentId = accessCheckResponse.DocumentData.Id;
                }
            }
            return response;
        }

        /// <summary>
        /// Validates the source.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <param name="source">The source.</param>
        /// <param name="documentData">The document data.</param>
        private void ValidateSource(string publisher, string source, DocumentData documentData)
        {
            SolrDocument document = null;
            if (!string.IsNullOrWhiteSpace(publisher) || !string.IsNullOrWhiteSpace(source))
            {
                document = _sourceInformationProvider.GetSourceByCodeOrPublisher(source, publisher);
            }
            if (document != null)
            {
                documentData.Publisher = publisher;
                if (!string.IsNullOrWhiteSpace(source))
                {
                    documentData.Sources.Add(source);
                    documentData.IsbnIssn = document.GetValue<string>(SearchIndex.IsbnIssn);
                    documentData.SourceType = document.GetValue<string>(SearchIndex.SourceType);
                }
            }
        }

        /// <summary>
        /// Checks the status of document.
        /// </summary>
        /// <param name="solrQuery">The solr query.</param>
        /// <returns>
        /// Returns status of the document.
        /// </returns>
        private string CheckStatusOfDocument(ISolrQuery solrQuery)
        {
            return IsDocumentFound(solrQuery) ? ResponseStatus.NoAccess : ResponseStatus.DocumentNotFound;
        }

        /// <summary>
        /// Determines whether the document is found or not.
        /// </summary>
        /// <param name="solrQuery">The solr query.</param>
        /// <returns>
        ///   <c>true</c> if document is found; otherwise, <c>false</c>.
        /// </returns>
        private bool IsDocumentFound(ISolrQuery solrQuery)
        {
            var solrFields = new List<string> { SearchIndex.Id };
            var document = GetSolrResults(solrFields, null, null, solrQuery);
            return document != null && document.Fields.Count > 0;
        }

        /// <summary>
        /// Sets the document details.
        /// </summary>
        /// <param name="document">The document.</param>
        private DocumentData SetDocumentDetails(SolrDocument document)
        {
            var documentData = new DocumentData
            {
                Id = document.GetValue<string>(SearchIndex.Id),
                Url = document.GetValue<string>(SearchIndex.Url),
                Publisher = document.GetValue<string>(SearchIndex.Publisher)
            };
            var sources = document.GetValue<string[]>(SearchIndex.Source);
            if (sources != null)
            {
                documentData.Sources.AddRange(sources);
            }

            documentData.LawId = document.GetValue<string>(SearchIndex.LawId);
            documentData.LawDocumentType = document.GetValue<string>(SearchIndex.LawDocumentType);
            documentData.PublicationNumber = document.GetValue<string>(SearchIndex.PublicationNumber);
            var accessCodes = document.GetValue<string[]>(SearchIndex.AccessCode);
            if (accessCodes != null)
            {
                documentData.AccessCodes.AddRange(accessCodes);
            }
            documentData.SourceType = document.GetValue<string>(SearchIndex.SourceType);
            documentData.TitleText = document.GetValue<string>(LanguageField.GetTitleTextField(UiCultureCode));
            documentData.PrimaryTitle = document.GetValue<string>(LanguageField.GetPrimaryTitleField(UiCultureCode));
            documentData.DocumentVisibility = document.GetValue<string[]>(SearchIndex.DocumentVisibility).FirstOrDefault();
            documentData.IsbnIssn = document.GetValue<string>(SearchIndex.IsbnIssn);
            var datePublication = document.GetValue<DateTime?>(SearchIndex.DatePublication);
            if (datePublication.HasValue)
            {
                documentData.PublicationDate = datePublication.Value.ToUniversalTime();
            }
            return documentData;
        }

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <param name="excludeSourceFilter">The exclude source filter.</param>
        /// <param name="accessCodeFilter">The access code filter.</param>
        /// <param name="solrQuery">The solr query.</param>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private SolrDocument GetSolrResult(string excludeSourceFilter, string accessCodeFilter, ISolrQuery solrQuery)
        {
            var solrFields = new List<string> { SearchIndex.Id, SearchIndex.Url, SearchIndex.Source, SearchIndex.Publisher, SearchIndex.LawId, SearchIndex.LawDocumentType, SearchIndex.PublicationNumber, SearchIndex.AccessCode, SearchIndex.SourceType, LanguageField.GetTitleTextField(UiCultureCode), SearchIndex.DocumentVisibility, SearchIndex.IsbnIssn, SearchIndex.DatePublication, LanguageField.GetPrimaryTitleField(UiCultureCode) };
            return GetSolrResults(solrFields, accessCodeFilter, excludeSourceFilter, solrQuery);
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="solrFields">The solr fields.</param>
        /// <param name="accessCodeFilter">The access code filter.</param>
        /// <param name="excludeSourceFilter">The exclude source filter.</param>
        /// <param name="solrQuery">The solr query.</param>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private SolrDocument GetSolrResults(ICollection<string> solrFields, string accessCodeFilter, string excludeSourceFilter, ISolrQuery solrQuery)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(solrQuery)
            {
                Start = 0,
                Rows = 1,
                Fields = solrFields,
                FilterQueries = new List<ISolrQuery>(),
                Caller = SolrQueryCaller.DocumentOpen
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            if (!string.IsNullOrWhiteSpace(excludeSourceFilter))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(excludeSourceFilter));
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            SolrDocument document = null;
            if (result != null && result.NumberFound > 0 && result.Documents != null && result.Documents.Count > 0)
            {
                document = result.Documents?.FirstOrDefault();
            }
            return document;
        }

        #endregion
    }
}
