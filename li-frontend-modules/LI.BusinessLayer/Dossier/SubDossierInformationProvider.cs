using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.TextSearch;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AlertSearchInformation = LI.Core.Common.Constants.AlertSearchInformation;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Sub dossier information provider class.
    /// </summary>
    public class SubDossierInformationProvider : BusinessBase, ISubDossierInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The sub dossier unit of work
        /// </summary>
        private readonly ISubDossierUnitOfWork _subDossierUnitOfWork;

        /// <summary>
        /// The text searcher
        /// </summary>
        private readonly ITextSearcher _textSearcher;

        /// <summary>
        /// The document searcher
        /// </summary>
        private readonly IDocumentSearcher _documentSearcher;

        /// <summary>
        /// The dossier information provider
        /// </summary>
        private readonly IDossierInformationProvider _dossierInformationProvider;

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The alert provider
        /// </summary>
        private readonly IAlertProvider _alertProvider;

        /// <summary>
        /// The alert search information parser
        /// </summary>
        private readonly IAlertSearchInformationParser _alertSearchInformationParser;

        /// <summary>
        /// The dossier tag navigation provider
        /// </summary>
        private readonly IDossierTagNavigationProvider _dossierTagNavigationProvider;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private readonly INavigationRequestProcessor _navigationRequestProcessor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="documentSearcher">The document searcher.</param>
        /// <param name="dossierInformationProvider">The dossier information provider.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="alertProvider">The alert provider.</param>
        /// <param name="alertSearchInformationParser">The alert search information parser.</param>
        /// <param name="subDossierUnitOfWork">The sub dossier unit of work.</param>
        /// <param name="dossierTagNavigationProvider">The dossier tag navigation provider.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="navigationRequestProcessor">The navigation request processor.</param>
        public SubDossierInformationProvider(string subSiteCode, ITextSearcher textSearcher, IDocumentSearcher documentSearcher, IDossierInformationProvider dossierInformationProvider, IDossierPermalink dossierPermalink, IDossierAuthorization dossierAuthorization, IAlertProvider alertProvider, IAlertSearchInformationParser alertSearchInformationParser, ISubDossierUnitOfWork subDossierUnitOfWork, IDossierTagNavigationProvider dossierTagNavigationProvider, IAccessCodeFilterProvider accessCodeFilterProvider, ICompanyRepository companyRepository, ISolrIndexSearcher solrIndexSearcher, INavigationRequestProcessor navigationRequestProcessor)
        {
            _subDossierUnitOfWork = subDossierUnitOfWork;
            _textSearcher = textSearcher;
            _documentSearcher = documentSearcher;
            _dossierInformationProvider = dossierInformationProvider;
            _dossierPermalink = dossierPermalink;
            _dossierAuthorization = dossierAuthorization;
            _alertProvider = alertProvider;
            _alertSearchInformationParser = alertSearchInformationParser;
            _dossierTagNavigationProvider = dossierTagNavigationProvider;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _companyRepository = companyRepository;
            _solrIndexSearcher = solrIndexSearcher;
            _navigationRequestProcessor = navigationRequestProcessor;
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
            _textSearcher.SubSiteCode = subSiteCode;
            _documentSearcher.SubSiteCode = subSiteCode;
            _dossierInformationProvider.SubSiteCode = subSiteCode;
            _dossierPermalink.SubSiteCode = subSiteCode;
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _alertProvider.SubSiteCode = subSiteCode;
            _alertSearchInformationParser.SubSiteCode = subSiteCode;
            _dossierTagNavigationProvider.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _solrIndexSearcher.SubSiteCode = subSiteCode;
            _navigationRequestProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _textSearcher.UiCultureCode = uiCultureCode;
            _documentSearcher.UiCultureCode = uiCultureCode;
            _dossierInformationProvider.UiCultureCode = uiCultureCode;
            _dossierPermalink.UiCultureCode = uiCultureCode;
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _alertProvider.UiCultureCode = uiCultureCode;
            _alertSearchInformationParser.UiCultureCode = uiCultureCode;
            _dossierTagNavigationProvider.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _navigationRequestProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the sub dossier document count.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>Returns sub dossier document count, linked alert and sub dossiers in given sub dossier id.</returns>
        public SubDossierDocumentCountResponse GetSubDossierDocumentCount(SearchRequest searchRequest)
        {
            if (searchRequest != null && searchRequest.DossierId.HasValue && searchRequest.DossierId.Value > 0 && searchRequest.SubDossierId.HasValue && searchRequest.SubDossierId.Value > 0 && searchRequest.UserId > 0)
            {
                var subDossierData = GetSubDossierData(searchRequest.SubDossierId ?? 0);
                if (subDossierData != null)
                {
                    var dossierDocumentSearchRequest = new DossierDocumentSearchRequest
                    {
                        DossierId = subDossierData.DossierID,
                        UserId = searchRequest.UserId,
                        SubDossierId = subDossierData.DossierHeaderID,
                        SearchText = searchRequest.SearchText
                    };
                    dossierDocumentSearchRequest.Filters.AddRange(searchRequest.Filters);
                    var maximumSortingPriority = GetMaximumSortingPriority(subDossierData.DossierID, subDossierData.DossierHeaderID ?? 0, subDossierData);
                    var dossierDocuments = GetTotalDocumentCount(dossierDocumentSearchRequest, subDossierData.SortingPrio, maximumSortingPriority?.Tables[0].Rows[0].Field<int>("SortingPriority"));
                    var subDossierCount = _subDossierUnitOfWork.DossierHeaderRepository.GetSubDossierCount(subDossierData.DossierID, subDossierData.SortingPrio ?? 0, maximumSortingPriority?.Tables[0].Rows[0].Field<int>("SortingPriority"));
                    var totalPendingDocuments = GetTotalPendingDocuments(searchRequest.UserId, subDossierData, maximumSortingPriority);
                    return new SubDossierDocumentCountResponse { Status = ResponseStatus.Success, DocumentCount = GetSubDossierDocumentsCount(dossierDocuments) + totalPendingDocuments, SubDossierCount = subDossierCount };
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the sub dossier documents count.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        /// <returns>
        /// Returns sub dossier documents count.
        /// </returns>
        private static int GetSubDossierDocumentsCount(IDictionary<string, ICollection<KeyValuePair<string, int>>> dossierDocuments)
        {
            var subDossierDocumentCount = 0;
            var subDossierSourceCount = 0;
            var subDossierNoteCount = 0;
            var subDossierCatalogCount = 0;
            if (dossierDocuments != null)
            {
                subDossierDocumentCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.Default)).Select(x => x.Value).FirstOrDefault();
                subDossierSourceCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.Source)).Select(x => x.Value).FirstOrDefault();
                subDossierNoteCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.DossierNote)).Select(x => x.Value).FirstOrDefault();
                subDossierCatalogCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.Catalog)).Select(x => x.Value).FirstOrDefault();
            }
            return subDossierDocumentCount + subDossierNoteCount + subDossierSourceCount + subDossierCatalogCount;
        }

        /// <summary>
        /// Gets the total pending documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subDossierData">The sub dossier data.</param>
        /// <param name="maximumSortingPriority">The maximum sorting priority.</param>
        /// <returns>
        /// Returns total pending documents
        /// </returns>
        private int GetTotalPendingDocuments(int userId, DossierDocDTO subDossierData, DataSet maximumSortingPriority)
        {
            return _subDossierUnitOfWork.DossierNoteRepository.GetPendingDocumentCount(subDossierData.DossierID, userId, subDossierData.SortingPrio, maximumSortingPriority?.Tables[0].Rows[0].Field<int>("SortingPriority"));
        }

        /// <summary>
        /// Gets the sub dossier preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return sub dossier preview information
        /// </returns>
        public SubDossierPreviewResponse GetSubDossierPreview(SubDossierPreviewRequest requestData)
        {
            var dossierHeaderPreviewInfo = new SubDossierPreviewResponse();
            if (requestData != null)
            {
                var subDossierData = GetSubDossierData(requestData.SubDossierDocumentId);
                if (subDossierData != null)
                {
                    var dossierId = subDossierData.DossierID;
                    var dossierType = subDossierData.DocType;
                    var subDossierId = subDossierData.DossierHeaderID ?? 0;
                    if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new[] { dossierId }, DossierAuthorizationMode.Access))
                    {
                        dossierHeaderPreviewInfo.Status = ResponseStatus.NoAccess;
                        return dossierHeaderPreviewInfo;
                    }
                    dossierHeaderPreviewInfo.PermalinkUrl = _dossierPermalink.GetSubDossierPermalink(dossierId, requestData.SubDossierDocumentId);
                    dossierHeaderPreviewInfo.DossierId = dossierId;
                    dossierHeaderPreviewInfo.SubDossierId = subDossierId;
                    var maximumSortingPriority = GetMaximumSortingPriority(dossierId, subDossierId, subDossierData);
                    var dossierDocumentSearchRequest = new DossierDocumentSearchRequest
                    {
                        DossierId = dossierId,
                        UserId = requestData.UserId,
                        SubDossierId = subDossierId,
                        SearchText = requestData.SearchText
                    };
                    dossierDocumentSearchRequest.Filters.AddRange(requestData.Filters);
                    var dossierDocuments = GetTotalDocumentCount(dossierDocumentSearchRequest, subDossierData.SortingPrio, maximumSortingPriority?.Tables[0].Rows[0].Field<int>("SortingPriority"));
                    var subDossierCount = _subDossierUnitOfWork.DossierHeaderRepository.GetSubDossierCount(dossierId, subDossierData.SortingPrio ?? 0, maximumSortingPriority?.Tables[0].Rows[0].Field<int>("SortingPriority"));
                    if (subDossierCount > 0)
                    {
                        dossierHeaderPreviewInfo.SubDossierCount = subDossierCount;
                    }
                    var totalPendingNotesCount = GetTotalPendingDocuments(requestData.UserId, subDossierData, maximumSortingPriority);
                    SetSubDossierDocumentsCount(dossierDocuments, dossierHeaderPreviewInfo);
                    dossierHeaderPreviewInfo.SubDossierNoteCount += totalPendingNotesCount;
                    GetAlertDetails(dossierType, dossierId, subDossierId, dossierHeaderPreviewInfo);
                }
                dossierHeaderPreviewInfo.Status = ResponseStatus.Success;
            }
            return dossierHeaderPreviewInfo;
        }

        /// <summary>
        /// Sets the sub dossier documents count.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        /// <param name="dossierHeaderPreviewInfo">The dossier header preview information.</param>
        private static void SetSubDossierDocumentsCount(IDictionary<string, ICollection<KeyValuePair<string, int>>> dossierDocuments, SubDossierPreviewResponse dossierHeaderPreviewInfo)
        {
            if (dossierDocuments != null)
            {
                dossierHeaderPreviewInfo.SubDossierDocumentCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.Default)).Select(x => x.Value).FirstOrDefault();
                dossierHeaderPreviewInfo.SubDossierSourceCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.Source)).Select(x => x.Value).FirstOrDefault();
                dossierHeaderPreviewInfo.SubDossierCatalogCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.Catalog)).Select(x => x.Value).FirstOrDefault();
                dossierHeaderPreviewInfo.SubDossierNoteCount = dossierDocuments[SearchIndex.DocumentVisibility].Where(item => string.Equals(item.Key, DocumentVisibility.DossierNote)).Select(x => x.Value).FirstOrDefault();
            }
        }

        /// <summary>
        /// Maximums the sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="subDossierData">The sub dossier data.</param>
        /// <returns>
        /// Returns maximum sorting priority
        /// </returns>
        private DataSet GetMaximumSortingPriority(long dossierId, long subDossierId, DossierDocDTO subDossierData)
        {
            DataSet maximumSortingPriority = null;
            var nextSubDossierId = _subDossierUnitOfWork.DossierHeaderRepository.GetNextSubDossierId(dossierId, subDossierId, subDossierData.Level ?? 0, subDossierData.SortingPrio ?? 0);
            if (nextSubDossierId > 0)
            {
                _subDossierUnitOfWork.DossierHeaderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                maximumSortingPriority = _subDossierUnitOfWork.DossierHeaderRepository.GetMaxSortingPriority(dossierId, nextSubDossierId);
            }
            return maximumSortingPriority;
        }

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns sub dossier detail
        /// </returns>
        private DossierDocDTO GetSubDossierData(long subDossierId)
        {
            return _subDossierUnitOfWork.DossierRepository.GetSubDossierData(subDossierId);
        }

        /// <summary>
        /// Sets the alert details.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="dossierHeaderPreviewInfo">The dossier header preview information.</param>
        private void GetAlertDetails(string dossierType, long dossierId, long subDossierId, SubDossierPreviewResponse dossierHeaderPreviewInfo)
        {
            if (string.Equals(dossierType, DossierType.Dossier, StringComparison.OrdinalIgnoreCase))
            {
                var dossierAlertMappingDetails = _subDossierUnitOfWork.DossierHeaderAlertMappingRepository.GetDossierAlertMappingDetail(dossierId, subDossierId);
                if (dossierAlertMappingDetails != null)
                {
                    var lastConnectedAlert = dossierAlertMappingDetails.OrderBy(p => p.ConnectedOn).FirstOrDefault();
                    if (lastConnectedAlert != null)
                    {
                        dossierHeaderPreviewInfo.LinkedOnDate = lastConnectedAlert.ConnectedOn;
                        if (lastConnectedAlert.LastNewsletterSentOn.HasValue)
                        {
                            dossierHeaderPreviewInfo.LastNewsletterSentOn = lastConnectedAlert.LastNewsletterSentOn;
                        }
                    }
                    foreach (var dossierAlertMappingDetail in dossierAlertMappingDetails)
                    {
                        var alerts = new List<int>
                                {
                                    dossierAlertMappingDetail.AlertID
                                };
                        SetAlertDetails(dossierHeaderPreviewInfo, alerts, dossierAlertMappingDetail);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the alert details.
        /// </summary>
        /// <param name="dossierHeaderPreviewInfo">The dossier header preview information.</param>
        /// <param name="alerts">The alerts.</param>
        /// <param name="dossierAlertMappingDetail">The dossier alert mapping detail.</param>
        private void SetAlertDetails(SubDossierPreviewResponse dossierHeaderPreviewInfo, ICollection<int> alerts, DossierHeaderAlertMappingDTO dossierAlertMappingDetail)
        {
            var alertDetails = _alertProvider.GetAlerts(alerts);
            if (alertDetails.HasData())
            {
                var alertDataRow = alertDetails.Tables[0].Rows[0];
                var linkedAlert = new DossierLinkedAlert
                {
                    AlertName = alertDataRow.Field<string>("Name")
                };
                var alertSearchInformation = _alertSearchInformationParser.Parse(alertDataRow.Field<string>("SearchInfo"), alertDataRow.Field<string>("SearchType"));
                var userName = _subDossierUnitOfWork.AppUserRepository.GetUserName(dossierAlertMappingDetail.MappedBy);
                var alertInfo = new Dictionary<string, ICollection<string>>();
                var alertDetail = _alertProvider.SetAlertDetails(alertDataRow.Field<string>("SearchType"), alertSearchInformation, UiCultureCode);
                alertInfo.AddRange(alertDetail);
                alertInfo.Add(AlertSearchInformation.MappedBy, new[] { userName });
                linkedAlert.AlertInfo.AddRange(alertInfo);
                dossierHeaderPreviewInfo.LinkedAlerts.Add(linkedAlert);
            }
        }

        /// <summary>
        /// Gets the total document count.
        /// </summary>
        /// <param name="dossierDocumentSearchRequest">The dossier document search request.</param>
        /// <param name="minimumSortingPriority">The minimum sorting priority.</param>
        /// <param name="maximumSortingPriority">The maximum sorting priority.</param>
        /// <returns>
        /// Returns documents count
        /// </returns>
        private IDictionary<string, ICollection<KeyValuePair<string, int>>> GetTotalDocumentCount(DossierDocumentSearchRequest dossierDocumentSearchRequest, int? minimumSortingPriority, int? maximumSortingPriority)
        {
            IDictionary<string, ICollection<KeyValuePair<string, int>>> resultFaceFields = null;
            if (dossierDocumentSearchRequest.DossierId > 0 && dossierDocumentSearchRequest.SubDossierId.HasValue && dossierDocumentSearchRequest.SubDossierId.Value > 0)
            {
                _solrIndexSearcher.FilterQueries.Clear();
                var dossierDocuments = GetDossierDocuments(dossierDocumentSearchRequest, minimumSortingPriority, maximumSortingPriority);
                var companyId = _companyRepository.GetCompanyId(dossierDocumentSearchRequest.UserId);
                var accessCode = _accessCodeFilterProvider.GetAllSubSiteFilterForDossierByUser(dossierDocumentSearchRequest.UserId, companyId, dossierDocumentSearchRequest.DossierId);
                var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
                if (dossierDocuments != null && dossierDocuments.Count > 0)
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCode));
                    if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
                    {
                        _solrIndexSearcher.FilterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
                    }
                    if (!string.IsNullOrWhiteSpace(dossierDocumentSearchRequest.SearchText))
                    {
                        var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = dossierDocumentSearchRequest.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
                        if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                        {
                            _solrIndexSearcher.ExtraParams.AddRange(queryConstructor.QueryParameters);
                        }
                        _solrIndexSearcher.FilterQueries.Add(new SolrQuery(queryConstructor.Query));
                    }
                    _navigationRequestProcessor.Navigations.Clear();
                    _navigationRequestProcessor.Navigations.AddRange(dossierDocumentSearchRequest.Filters);
                    _navigationRequestProcessor.PreventFaceting = true;
                    _navigationRequestProcessor.Process();
                    if (_navigationRequestProcessor.Filters != null)
                    {
                        ((List<ISolrQuery>)_solrIndexSearcher.FilterQueries).AddRange(_navigationRequestProcessor.Filters);
                    }
                    _solrIndexSearcher.Facet = new FacetParameters
                    {
                        Facets = new List<ISolrFacet>
                        {
                            new SolrFacetField(SearchIndex.DocumentVisibility)
                        }
                    };
                    _solrIndexSearcher.Query = new SolrMultipleValueFieldQuery(SearchIndex.Id, dossierDocuments.Select(x => x.DocumentId)) { Operator = QueryOperator.Or };
                    _solrIndexSearcher.Rows = 0;
                    var result = _solrIndexSearcher.Execute();
                    if (result != null && result.NumberFound > 0)
                    {
                        resultFaceFields = result.FacetFields;
                    }
                }
            }
            return resultFaceFields;
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="minimumSortingPriority">The minimum sorting priority.</param>
        /// <param name="maximumSortingPriority">The maximum sorting priority.</param>
        /// <returns>
        /// Returns dossier documents
        /// </returns>
        private ICollection<Search.Data.DossierDocument> GetDossierDocuments(DossierDocumentSearchRequest request, int? minimumSortingPriority, int? maximumSortingPriority)
        {
            var documents = new List<Search.Data.DossierDocument>();
            if (request != null && request.DossierId > 0)
            {
                var tagFilters = _dossierTagNavigationProvider.ParseTagsSelectionFilter(request.Filters);
                var includedTags = tagFilters.IncludedTags.Count > 0 ? tagFilters.IncludedTags : new List<ICollection<long>>();
                var excludedTags = tagFilters.ExcludedTags.Count > 0 ? tagFilters.ExcludedTags : new List<long>();
                _subDossierUnitOfWork.DossierHeaderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierDocuments = _subDossierUnitOfWork.DossierHeaderRepository.GetDocumentsByDossier(request.DossierId, excludedTags, includedTags, request.UserId, minimumSortingPriority, maximumSortingPriority, request.DocumentFilter);
                if (dossierDocuments != null && dossierDocuments.Tables[0].Rows.Count > 0)
                {
                    documents.AddRange(dossierDocuments.Tables[0].AsEnumerable().Select(item => new Search.Data.DossierDocument
                    {
                        DocumentId = item.Field<string>("DocumentID"),
                        SortingPriority = item.Field<int>("SortingPrio"),
                        DateAdded = item.Field<DateTime?>("DocAddedDate")
                    }));
                }
            }
            return documents;
        }


        /// <summary>
        /// Gets the sub dossier name.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier</param>
        /// <param name="dossierId">The dossier identifier</param>
        /// <param name="userId">The user identifier</param>
        /// <returns>
        /// Returns sub dossier name.
        /// </returns>
        public string GetSubDossierName(long subDossierId, long dossierId, int userId)
        {
            return !_dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.WriteAccess)
                ? ResponseStatus.NoAccess
                : _subDossierUnitOfWork.DossierHeaderRepository.GetSubDossierName(subDossierId);
        }

        /// <summary>
        /// Gets sub dossiers for save alert.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the sub dossier details.</returns>
        public SubDossierDetailsResponse GetSubDossiersForSaveAlert(long dossierId, int userId)
        {
            var responseData = new SubDossierDetailsResponse();
            if (!_dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.WriteAccess))
            {
                responseData.Status = ResponseStatus.NoAccess;
                return responseData;
            }
            var dossierHeader = _subDossierUnitOfWork.DossierHeaderRepository.GetSubDossiersDetailForSaveAlert(dossierId);
            if (dossierHeader != null && dossierHeader.Count > 0)
            {
                foreach (var item in dossierHeader)
                {
                    if (!responseData.SubDossierDetails.ContainsKey(item.ID))
                    {
                        responseData.SubDossierDetails.Add(item.ID, item.Name);
                    }
                }
            }
            return responseData;
        }

        #endregion
    }
}
