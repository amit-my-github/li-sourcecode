using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.TextSearch;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AutoFilter = LI.Model.BusinessModel.Search.AutoFilter;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Dossier search executor class.
    /// </summary>
    public class DossierSearchExecutor : BusinessBase, ISearchExecutor, IDossierDetailProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The document searcher
        /// </summary>
        private readonly IDocumentSearcher _documentSearcher;

        /// <summary>
        /// The dossier information provider
        /// </summary>
        private readonly IDossierInformationProvider _dossierInformationProvider;

        /// <summary>
        /// The dossier document parser
        /// </summary>
        private readonly IDossierDocumentParser _dossierDocumentParser;

        /// <summary>
        /// The document criteria provider
        /// </summary>
        private readonly IDocumentCriteriaProvider _documentCriteriaProvider;

        /// <summary>
        /// The dossier tag navigation provider
        /// </summary>
        private readonly IDossierTagNavigationProvider _dossierTagNavigationProvider;

        /// <summary>
        /// The dossier search logger
        /// </summary>
        private readonly IDossierSearchLogger _dossierSearchLogger;

        /// <summary>
        /// The text searcher
        /// </summary>
        private readonly ITextSearcher _textSearcher;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The navigation parser
        /// </summary>
        private readonly INavigationParser _navigationParser;

        /// <summary>
        /// The power filter generator
        /// </summary>
        private readonly IPowerFilterGenerator _powerFilterGenerator;

        /// <summary>
        /// The dossier widget manager
        /// </summary>
        private readonly IDossierWidgetManager _dossierWidgetManager;

        /// <summary>
        /// The search count
        /// </summary>
        private int _searchCount;

        /// <summary>
        /// The dossier type
        /// </summary>
        private string _dossierType;

        /// <summary>
        /// Gets or sets the tag navigation group.
        /// </summary>
        /// <value>
        /// The tag navigation group.
        /// </value>
        private NavigationGroup TagNavigationGroup { get; set; }

        /// <summary>
        /// Gets or sets the structure dossier.
        /// </summary>
        /// <value>
        /// The structure dossier.
        /// </value>
        private readonly IStructureDossier _structureDossier;

        /// <summary>
        /// The dossier search unit of work
        /// </summary>
        private readonly IDossierSearchUnitOfWork _dossierSearchUnitOfWork;

        #endregion

        #region Constructor & Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierSearchExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="documentSearcher">The document searcher.</param>
        /// <param name="dossierInformationProvider">The dossier information provider.</param>
        /// <param name="dossierDocumentParser">The dossier document parser.</param>
        /// <param name="documentCriteriaProvider">The document criteria provider.</param>
        /// <param name="dossierTagNavigationProvider">The dossier tag navigation provider.</param>
        /// <param name="dossierSearchLogger">The dossier search logger.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="navigationParser">The navigation parser.</param>
        /// <param name="powerFilterGenerator">The power filter generator.</param>
        /// <param name="dossierWidgetManager">The dossier widget manager.</param>
        /// <param name="structureDossier">The structure dossier.</param>
        /// <param name="dossierSearchUnitOfWork">The dossier search unit of work.</param>
        public DossierSearchExecutor(string subSiteCode, IDossierAuthorization dossierAuthorization, IDocumentSearcher documentSearcher, IDossierInformationProvider dossierInformationProvider, IDossierDocumentParser dossierDocumentParser,
            IDocumentCriteriaProvider documentCriteriaProvider, IDossierTagNavigationProvider dossierTagNavigationProvider, IDossierSearchLogger dossierSearchLogger, ITextSearcher textSearcher, ISolrDocumentParser solrDocumentParser,
            INavigationParser navigationParser, IPowerFilterGenerator powerFilterGenerator, IDossierWidgetManager dossierWidgetManager, IStructureDossier structureDossier, IDossierSearchUnitOfWork dossierSearchUnitOfWork)
        {
            _dossierAuthorization = dossierAuthorization;
            _textSearcher = textSearcher;
            _solrDocumentParser = solrDocumentParser;
            _navigationParser = navigationParser;
            _searchCount = 0;
            _dossierWidgetManager = dossierWidgetManager;
            _powerFilterGenerator = powerFilterGenerator;
            _dossierSearchLogger = dossierSearchLogger;
            _documentSearcher = documentSearcher;
            _dossierInformationProvider = dossierInformationProvider;
            _dossierDocumentParser = dossierDocumentParser;
            _documentCriteriaProvider = documentCriteriaProvider;
            _dossierTagNavigationProvider = dossierTagNavigationProvider;
            _structureDossier = structureDossier;
            _dossierSearchUnitOfWork = dossierSearchUnitOfWork;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _documentSearcher.SubSiteCode = subSiteCode;
            _dossierInformationProvider.SubSiteCode = subSiteCode;
            _dossierDocumentParser.SubSiteCode = subSiteCode;
            _documentCriteriaProvider.SubSiteCode = subSiteCode;
            _dossierTagNavigationProvider.SubSiteCode = subSiteCode;
            _dossierSearchLogger.SubSiteCode = subSiteCode;
            _textSearcher.SubSiteCode = subSiteCode;
            _solrDocumentParser.SubSiteCode = subSiteCode;
            _navigationParser.SubSiteCode = subSiteCode;
            _dossierWidgetManager.SubSiteCode = subSiteCode;
            _powerFilterGenerator.SubSiteCode = subSiteCode;
            _structureDossier.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _documentSearcher.UiCultureCode = uiCultureCode;
            _dossierInformationProvider.UiCultureCode = uiCultureCode;
            _dossierDocumentParser.UiCultureCode = uiCultureCode;
            _documentCriteriaProvider.UiCultureCode = uiCultureCode;
            _dossierTagNavigationProvider.UiCultureCode = uiCultureCode;
            _dossierSearchLogger.UiCultureCode = uiCultureCode;
            _textSearcher.UiCultureCode = uiCultureCode;
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _navigationParser.UiCultureCode = uiCultureCode;
            _dossierWidgetManager.UiCultureCode = uiCultureCode;
            _powerFilterGenerator.UiCultureCode = uiCultureCode;
            _structureDossier.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns search result.</returns>
        public SearchResponse Execute(SearchRequest request)
        {
            if (request != null && request.DossierId.HasValue && request.DossierId.Value > 0)
            {
                if (_dossierAuthorization.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId.Value }, DossierAuthorizationMode.Access))
                {
                    var response = new SearchResponse();
                    _searchCount = 0;
                    _textSearcher.Reset();
                    _textSearcher.UserId = request.UserId;
                    _dossierType = string.Empty;
                    TagNavigationGroup = null;
                    if (request.SearchOption != null)
                    {
                        _textSearcher.PreventFaceting = request.SearchOption.PreventNavigation;
                        _solrDocumentParser.IncludeSearchTypeInUrl = request.SearchOption.IncludeSearchTypeInUrl;
                        _solrDocumentParser.PreventDocumentLinks = request.SearchOption.PreventDocumentLinks;
                    }
                    else
                    {
                        request.SearchOption = new SearchOption();
                    }
                    SetDossierData(request, response);
                    _textSearcher.DossierType = _dossierType;
                    var dossierDocuments = GetDossierDocuments(request);
                    if (!string.IsNullOrWhiteSpace(request.SearchText))
                    {
                        GetDocumentsHavingAttachedNotes(request);
                    }
                    GetPendingDocumentCriteria(request, response);
                    _textSearcher.DossierDocuments.Clear();
                    _textSearcher.DossierDocuments.AddRange(dossierDocuments);
                    var userData = _dossierSearchUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId);
                    if (userData != null)
                    {
                        _textSearcher.CompanyId = userData.CompID;
                    }
                    request.SearchOption.PreventGrouping = true;
                    request.SearchOption.PreventScenarioSearch = true;
                    var searchResponse = Execute(request, response, userData);
                    SetAttachedNotes(request, searchResponse);
                    PlugSubDossiers(request, searchResponse);
                    if (!(request.SubDossierId.HasValue && request.SubDossierId.Value == -1))
                    {
                        SetHomepageInformation(request);
                    }
                    if ((string.IsNullOrWhiteSpace(request.Sort) || string.Equals(request.Sort, TextSearchSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase)) && !string.Equals(request.SearchLogging.SearchAction, SearchAction.RemoveNavigation, StringComparison.OrdinalIgnoreCase))
                    {
                        searchResponse.Count += GetTotalPendingNotes(request);
                    }
                    searchResponse.Status = ResponseStatus.Success;
                    return searchResponse;
                }
                return new SearchResponse { Status = ResponseStatus.NoAccess };
            }
            return null;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="userData">The user data.</param>
        /// <returns>Returns search result.</returns>
        private SearchResponse Execute(SearchRequest request, SearchResponse response, AppUserDTO userData)
        {
            _textSearcher.Caller = SolrQueryCaller.DossierSearch;
            var result = _textSearcher.Search(request);
            if (_searchCount == 0 && TextSearchExecutor.HasZeroResultWithAutoFilter(result))
            {
                var autofilters = result.ExtendedResult.AutoFilters.Select(x => x.Filter).ToList();
                request.ExcludedFilters.AddRange(autofilters);
                response.ExcludedFilters.AddRange(autofilters);
                _searchCount++;
                response = Execute(request, response, userData);
            }
            else
            {
                response.Count = result.NumberFound;
                if (!(request.SearchOption != null && request.SearchOption.PreventLogging))
                {
                    DoLogging(request, result, userData);
                }
                ParseAutoFilter(result, response);
                if (result.NumberFound > 0)
                {
                    _solrDocumentParser.SearchType = request.SearchType;
                    _solrDocumentParser.ExpandedResults.Clear();
                    _solrDocumentParser.ExpandedResults.AddRange(result.ExpandedResults);
                    _solrDocumentParser.TopResults.Clear();
                    _solrDocumentParser.TopResults.AddRange(TextSearchExecutor.GetTopResults(result.ExtendedResult));
                    _solrDocumentParser.CompanyId = _textSearcher.CompanyId;
                    _solrDocumentParser.UserId = request.UserId;
                    _solrDocumentParser.ExtendedResult = result.ExtendedResult;
                    _solrDocumentParser.DossierId = request.DossierId;
                    var documents = _solrDocumentParser.Parse(result.Documents);
                    if (request.DossierId != null) _dossierDocumentParser.ParseDossierDocuments(documents, request.DossierId.Value);
                    response.Documents.AddRange(documents);
                    ParsePowerFilter(result, request, response);
                    if (!(request.SearchOption != null && request.SearchOption.PreventNavigation) && request.StartOffset == 0)
                    {
                        var documentsId = request.Filters.HasItem() ? response.Documents.Select(x => x.Id).ToList() : _textSearcher.DossierDocuments.Select(x => x.DocumentId).ToList();
                        GetTagNagivations(request, documentsId);
                    }
                    ParseNavigation(result, request.UserId, response);
                }
            }
            return response;
        }

        /// <summary>
        /// Parses the automatic filter.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        private static void ParseAutoFilter(SolrResult result, SearchResponse response)
        {
            if (result.ExtendedResult?.AutoFilters != null && result.ExtendedResult.AutoFilters.Count > 0)
            {
                response.AutoFilters.Clear();
                response.AutoFilters.AddRange(result.ExtendedResult.AutoFilters.Where(a => a != null).Select(a => new AutoFilter { Filter = a.Filter, DisplayText = a.Value, IsNegative = Profile.Parser.IsNegativeOccur(a.Occur) }).ToList());
            }
        }

        /// <summary>
        /// Parses the power filter.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void ParsePowerFilter(SolrResult result, SearchRequest request, SearchResponse response)
        {
            response.PowerFilters.Clear();
            _powerFilterGenerator.AppliedFilters.Clear();
            _powerFilterGenerator.AppliedFilters.AddRange(request.Filters);
            response.PowerFilters.AddRange(_powerFilterGenerator.Generate(result));
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="response">The response.</param>
        private void ParseNavigation(SolrResult result, int? userId, SearchResponse response)
        {
            if (_navigationParser.GroupSortingPriority.Count == 0)
            {
                _navigationParser.GroupSortingPriority.AddRange(NavigationUtility.GetGroupSortingPriority());
            }
            response.NavigationGroups.Clear();
            var navigationParseResult = _navigationParser.Parse(result, userId);
            if (navigationParseResult != null)
            {
                response.NavigationGroups.AddRange(navigationParseResult.NavigationGroups);
            }
            if (TagNavigationGroup?.NavigationItems != null && TagNavigationGroup.NavigationItems.Any() && !(TagNavigationGroup.NavigationItems.Count == 1 && TagNavigationGroup.NavigationItems.Count == response.Count))
            {
                response.NavigationGroups.Add(TagNavigationGroup);
                var navigationGroups = response.NavigationGroups.OrderBy(x => x.SortingPriority).ToList();
                response.NavigationGroups.Clear();
                response.NavigationGroups.AddRange(navigationGroups);
            }
        }

        /// <summary>
        /// Sets the dossier data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        public void SetDossierData(SearchRequest request, SearchResponse response)
        {
            if (request != null && response != null && request.DossierId.HasValue && request.DossierId.Value > 0)
            {
                if (request.StartOffset == 0)
                {
                    var dossierId = request.DossierId.Value;
                    var subDossierId = request.SubDossierId.HasValue && request.SubDossierId.Value > 0 ? request.SubDossierId.Value : 0;
                    _dossierInformationProvider.GetDossierInformation(request.UserId, dossierId, subDossierId);
                    response.DossierData = _dossierInformationProvider.DossierData;
                    response.SubDossierData = _dossierInformationProvider.SubDossierData;
                    response.SubDossiers.AddRange(_dossierInformationProvider.SubDossiers);
                    if (_dossierInformationProvider.DossierData != null)
                    {
                        _dossierType = _dossierInformationProvider.DossierData.DossierType;
                    }
                }
                else
                {
                    _dossierType = _dossierInformationProvider.GetDossierType(request.DossierId.Value);
                }
            }
        }

        /// <summary>
        /// Does the logging.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="result">The result.</param>
        /// <param name="userData">The user data.</param>
        private void DoLogging(SearchRequest request, SolrResult result, AppUserDTO userData)
        {
            if (result != null && request.StartOffset == 0)
            {
                LogUsage(request, result.NumberFound, userData, result.Header?.QueryTime);
            }
        }

        /// <summary>
        /// Adds the unpinned document on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetHomepageInformation(SearchRequest request)
        {
            if (request.DossierId.HasValue && request.DossierId.Value > 0 && _dossierSearchUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(request.UserId))
            {
                var homepageDossier = new HomepageDossier
                {
                    UserId = request.UserId,
                    DossierId = request.DossierId.Value,
                    SubDossierDocId = request.SubDossierId,
                    IsPinned = false,
                    ModifiedDate = DateTime.Now

                };
                _dossierWidgetManager.AddUnpinnedDossier(homepageDossier);
                if (request.StartOffset == 0)
                {
                    homepageDossier.LastSearchDate = DateTime.Now;
                    _dossierWidgetManager.UpdateDossierLastSearchDate(homepageDossier);
                }
            }
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns dossier documents.</returns>
        public ICollection<DossierDocument> GetDossierDocuments(SearchRequest request)
        {
            var dossierDocument = new List<DossierDocument>();
            if (request != null && request.DossierId.HasValue && request.DossierId > 0)
            {
                var dossierDocumentSearchRequest = new DossierDocumentSearchRequest
                {
                    DossierId = request.DossierId.Value,
                    SubDossierId = request.SubDossierId,
                    UserId = request.UserId,
                    SearchText = request.SearchText,
                    IsExportDossierCall = request.SearchOption.IsExportDossierCall,
                    IsSendNewsletterCall = request.SearchOption.IsSendNewsletterCall,
                    IsExportSubDossierCall = request.SearchOption.IsExportSubDossierCall,
                    SortBy = request.Sort
                };
                dossierDocumentSearchRequest.Filters.Clear();
                dossierDocumentSearchRequest.Filters.AddRange(request.Filters);
                var documents = _documentSearcher.GetDossierDocuments(dossierDocumentSearchRequest);
                if (documents != null && documents.Count > 0)
                {
                    return documents;
                }
            }
            return dossierDocument;
        }

        /// <summary>
        /// Gets the documents having attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns documents having attached notes.</returns>
        private void GetDocumentsHavingAttachedNotes(SearchRequest request)
        {
            if (request != null && request.DossierId.HasValue && request.DossierId > 0)
            {
                var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = request.DossierId.Value, SubDossierId = request.SubDossierId, IsExportDossierCall = request.SearchOption.IsExportDossierCall, UserId = request.UserId, SearchText = request.SearchText };
                var documents = _documentSearcher.GetDocumentsHavingAttachedNotes(dossierDocumentSearchRequest);
                if (documents != null && documents.Count > 0)
                {
                    _textSearcher.DocumentHavingAttachedNotes.Clear();
                    _textSearcher.DocumentHavingAttachedNotes.AddRange(documents);
                }
            }
        }

        /// <summary>
        /// Gets the pending document criteria.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void GetPendingDocumentCriteria(SearchRequest request, SearchResponse response)
        {
            if (request.StartOffset == 0 && request.DossierId.HasValue)
            {
                _documentCriteriaProvider.DossierId = request.DossierId.Value;
                _documentCriteriaProvider.SubDossierId = request.SubDossierId;
                var documentCriteria = _documentCriteriaProvider.GetDocumentCriteria();
                response.PendingDocumentCriteria = new PendingDocumentCriteria { MinimumSortingPriority = documentCriteria.MinimumSortingPriority, MaximumSortingPriority = documentCriteria.MaximumSortingPriority };
            }
        }

        /// <summary>
        /// Sets the dossier header.
        /// </summary>
        /// <param name="dsDossierHeaderDetails">The ds dossier header details.</param>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        private static void SetDossierHeader(DataSet dsDossierHeaderDetails, SearchResponse response, SearchRequest request)
        {
            if (dsDossierHeaderDetails != null && dsDossierHeaderDetails.HasData() && dsDossierHeaderDetails.Tables[0].Rows.Count > 0)
            {
                SetSubDossiers(dsDossierHeaderDetails, response);
            }
            if ((string.IsNullOrWhiteSpace(request.Sort) || string.Equals(request.Sort, TextSearchSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase)) && response.Documents != null && response.Documents.Count > 0)
            {
                var sortedDocuments = response.Documents.OrderBy(x => x.DossierSearchInformation?.DossierSortingPriority ?? 0).ToList();
                response.Documents.Clear();
                if (request.SearchOption.IsExportSubDossierCall)
                {
                    var subDossierDetails = sortedDocuments.Where(x => x.Id == "-1").ToList();
                    var actualStartElement = sortedDocuments.Find(x => x.DossierSearchInformation.DossierDocumentId == request.SubDossierId);
                    var actualStartIndex = sortedDocuments.FindIndex(x => x.DossierSearchInformation.DossierDocumentId == request.SubDossierId);
                    var actualEndElement = actualStartElement != null ? subDossierDetails.Find(x => x.DossierSearchInformation.DossierDocumentId != request.SubDossierId && x.DossierSearchInformation.SubDossierLevelId <= actualStartElement.DossierSearchInformation.SubDossierLevelId && x.DossierSearchInformation.DossierSortingPriority > actualStartElement.DossierSearchInformation.DossierSortingPriority) : null;
                    if (actualEndElement == null)
                    {
                        response.Documents.AddRange(sortedDocuments.Skip(actualStartIndex).ToList());
                    }
                    else
                    {
                        var actualEndIndex =  sortedDocuments.FindIndex(x => x.DossierSearchInformation.DossierDocumentId == actualEndElement.DossierSearchInformation.DossierDocumentId);
                        response.Documents.AddRange(sortedDocuments.Skip(actualStartIndex).Take(actualEndIndex == -1 ? actualEndIndex + 1 : actualEndIndex - actualStartIndex).ToList());
                    }
                }
                else
                {
                    response.Documents.Clear();
                    response.Documents.AddRange(sortedDocuments);
                }
            }
        }

        /// <summary>
        /// Sets the sub dossiers.
        /// </summary>
        /// <param name="dsDossierHeaderDetails">The ds dossier header details.</param>
        /// <param name="response">The response.</param>
        public static void SetSubDossiers(DataSet dsDossierHeaderDetails, SearchResponse response)
        {
            var subDossiers = new List<Model.BusinessModel.SearchV2.Document>();
            foreach (DataRow dataRow in dsDossierHeaderDetails.Tables[0].Rows)
            {
                var subDossier = new Model.BusinessModel.SearchV2.Document
                {
                    Title = dataRow.Field<string>("Name"),
                    DisplayTitle = dataRow.Field<string>("Name"),
                    DossierSearchInformation = new DossierSearchInformation
                    {
                        DossierDocumentId = dataRow.Field<long?>("DID"),
                        SubDossierId = dataRow.Field<long>("ID"),
                        SubDossierLevelId = dataRow.Field<int>("Level"),
                        DossierSortingPriority = dataRow.Field<int>("SortingPrio"),
                        NewsletterNewResultCount = dataRow["NewResults"] != DBNull.Value ? dataRow.Field<int>("NewResults") : 0
                    },
                    Id = SpecialDossierValues.RootOfDossier,
                    ResultDocumentType = ResultDocumentType.SubDossier
                };
                if (dataRow["LinkedAlertCount"] != null)
                {
                    subDossier.DossierSearchInformation.LinkedAlertCount = dataRow.Field<int>("LinkedAlertCount");
                }
                subDossiers.Add(subDossier);
            }
            if (subDossiers.Count > 0)
            {
                response.Documents.AddRange(subDossiers);
            }
        }

        /// <summary>
        /// Plugs the sub dossiers.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        public void PlugSubDossiers(SearchRequest request, SearchResponse response)
        {
            if (request != null && response != null && request.DossierId.HasValue && request.DossierId > 0)
            {
                var isLastPage = request.StartOffset + ConfigurationParameter.PageSizeForSearchResults >= response.Count;
                var documentSearchRequest = new DossierDocumentSearchRequest { UserId = request.UserId, DossierId = request.DossierId.Value, SubDossierId = request.SubDossierId, IsExportDossierCall = request.SearchOption.IsExportDossierCall };
                if (response.Documents != null && response.Documents.Count > 0)
                {
                    if ((!string.Equals(request.AlertSearch?.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase) && isLastPage) || request.SearchOption.IsExportDossierCall)
                    {
                        var dossierHeaders = _documentSearcher.GetDossierHeaders(documentSearchRequest);
                        dossierHeaders = _structureDossier.RemoveEmptySubDossier(request.SearchOption.IsExportDossierCall, dossierHeaders, response.Documents);
                        SetDossierHeader(dossierHeaders, response, request);
                    }
                }
                else
                {
                    if (!string.Equals(request.AlertSearch?.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
                    {
                        var dossierHeaders = _documentSearcher.GetDossierHeaders(documentSearchRequest);
                        SetDossierHeader(dossierHeaders, response, request);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the tag nagivations.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentsId">The documents identifier.</param>
        private void GetTagNagivations(SearchRequest request, ICollection<string> documentsId)
        {
            if (request.DossierId.HasValue && request.DossierId > 0 && documentsId.Count > 0)
            {
                var dossierTagNavigationRequest = new DossierTagNavigationRequest { DossierId = request.DossierId.Value, SearchText = request.SearchText };
                dossierTagNavigationRequest.Documents.Clear();
                dossierTagNavigationRequest.Documents.AddRange(documentsId);
                dossierTagNavigationRequest.Filters.Clear();
                dossierTagNavigationRequest.Filters.AddRange(request.Filters);
                var tagNavigationGroup = _dossierTagNavigationProvider.GetTagNavigations(dossierTagNavigationRequest, new List<long>());
                if (tagNavigationGroup != null && tagNavigationGroup.NavigationItems != null && tagNavigationGroup.NavigationItems.Count > 0)
                {
                    TagNavigationGroup = tagNavigationGroup;
                }
            }
        }

        /// <summary>
        /// Sets the attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        public void SetAttachedNotes(SearchRequest request, SearchResponse response)
        {
            if (request != null && response != null && request.DossierId.HasValue && request.DossierId > 0 && response.Documents != null && response.Documents.Count > 0)
            {
                var documentSearchRequest = new DossierDocumentSearchRequest
                {
                    UserId = request.UserId,
                    DossierId = request.DossierId.Value,
                    IsExportDossierCall = request.SearchOption.IsExportDossierCall,
                    IsSendNewsletterCall = request.SearchOption.IsSendNewsletterCall
                };
                documentSearchRequest.Documents.Clear();
                documentSearchRequest.Documents.AddRange(response.Documents);
                _documentSearcher.SetAttachedNotes(documentSearchRequest);
            }
        }

        /// <summary>
        /// Gets the total pending notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns total number of pending notes.</returns>
        private int GetTotalPendingNotes(SearchRequest request)
        {
            return request.DossierId.HasValue && request.DossierId.Value > 0 && string.IsNullOrWhiteSpace(request.SearchText) && (request.Filters == null || request.Filters.Count == 0) && (request.ExcludedFilters == null || request.ExcludedFilters.Count == 0) ? _dossierInformationProvider.GetTotalPendingNotes(request.UserId, request.DossierId.Value, request.SubDossierId) : 0;
        }

        /// <summary>
        /// Logs the action usage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="totalResults">The total results.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="responseTime">The response time.</param>
        private void LogUsage(SearchRequest request, int totalResults, AppUserDTO userData, int? responseTime)
        {
            if (request.SearchLogging != null && !string.IsNullOrWhiteSpace(request.SearchLogging.SearchAction))
            {
                _dossierSearchLogger.SearchType = request.SearchType;
                _dossierSearchLogger.SearchAction = request.SearchLogging.SearchAction;
                _dossierSearchLogger.SearchText = request.SearchText;
                _dossierSearchLogger.UserId = request.UserId;
                _dossierSearchLogger.UserData = userData;
                _dossierSearchLogger.DossierId = request.DossierId ?? 0;
                _dossierSearchLogger.NavigationFilters.Clear();
                _dossierSearchLogger.NavigationFilters.AddRange(request.Filters);
                _dossierSearchLogger.TotalResult = totalResults;
                _dossierSearchLogger.ResponseTime = responseTime;
                _dossierSearchLogger.LogUsage();
            }
        }
    }

    #endregion
}