using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Alert executor helper class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public class AlertExecutorHelper : BusinessBase, IAlertExecutorHelper
    {

        #region Member variables
        
        /// <summary>
        /// The document searcher
        /// </summary>
        private readonly IDocumentSearcher _documentSearcher;
        
        /// <summary>
        /// The dossier information provider
        /// </summary>
        private readonly IDossierInformationProvider _dossierInformationProvider;
        
        /// <summary>
        /// The dossier note status updater
        /// </summary>
        private readonly IDossierNoteStatusUpdater _dossierNoteStatusUpdater;

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;
        
        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;
        
        /// <summary>
        /// The dossier search logger
        /// </summary>
        private readonly IDossierSearchLogger _dossierSearchLogger;

        /// <summary>
        /// The dossier tag navigation provider
        /// </summary>
        private readonly IDossierTagNavigationProvider _dossierTagNavigationProvider;
        
        /// <summary>
        /// The dossier document parser
        /// </summary>
        private readonly IDossierDocumentParser _dossierDocumentParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertExecutorHelper" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentSearcher">The document searcher.</param>
        /// <param name="dossierInformationProvider">The dossier information provider.</param>
        /// <param name="dossierNoteStatusUpdater">The dossier note status updater.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="dossierSearchLogger">The dossier search logger.</param>
        /// <param name="dossierTagNavigationProvider">The dossier tag navigation provider.</param>
        /// <param name="dossierDocumentParser">The dossier document parser.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        public AlertExecutorHelper(string subSiteCode, IDocumentSearcher documentSearcher, IDossierInformationProvider dossierInformationProvider, IDossierNoteStatusUpdater dossierNoteStatusUpdater, IAwarenessSentProvider awarenessSentProvider, IDossierSearchLogger dossierSearchLogger, IDossierTagNavigationProvider dossierTagNavigationProvider, IDossierDocumentParser dossierDocumentParser, IAwarenessSentRepository awarenessSentRepository)
        {
            _documentSearcher = documentSearcher;
            _dossierInformationProvider = dossierInformationProvider;
            _dossierNoteStatusUpdater = dossierNoteStatusUpdater;
            _awarenessSentProvider = awarenessSentProvider;
            _dossierSearchLogger = dossierSearchLogger;
            _dossierTagNavigationProvider = dossierTagNavigationProvider;
            _dossierDocumentParser = dossierDocumentParser;
            _awarenessSentRepository = awarenessSentRepository;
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
            _documentSearcher.SubSiteCode = subSiteCode;
            _dossierInformationProvider.SubSiteCode = subSiteCode;
            _dossierNoteStatusUpdater.SubSiteCode = subSiteCode;
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _dossierSearchLogger.SubSiteCode = subSiteCode;
            _dossierTagNavigationProvider.SubSiteCode = subSiteCode;
            _dossierDocumentParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _documentSearcher.UiCultureCode = uiCultureCode;
            _dossierInformationProvider.UiCultureCode = uiCultureCode;
            _dossierInformationProvider.UiCultureCode = uiCultureCode;
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _dossierSearchLogger.UiCultureCode = uiCultureCode;
            _dossierTagNavigationProvider.UiCultureCode = uiCultureCode;
            _dossierDocumentParser.UiCultureCode = uiCultureCode;
        }
        
        /// <summary>
        /// Sets the dossier detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        public void SetDossierDetail(SearchRequest request, SearchResponse response)
        {
            if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase)) return;
            if (string.Equals(request.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
            {
                SetDossierData(request, response);
                SetAttachedNotes(request, response);
            }
        }

        /// <summary>
        /// Updates the dossier note status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void UpdateDossierNoteStatus(long dossierId)
        {
            _dossierNoteStatusUpdater.Update(dossierId);
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>
        /// Returns Dossier information
        /// </returns>
        public DossierInformation GetDossierInformation(SearchRequest request, Alert alertInfo)
        {
            var dossierInformation = new DossierInformation();
            var dossierDocumentSearchRequest = GetDossierDocumentSearchRequest(request, alertInfo);
            if (dossierDocumentSearchRequest != null)
            {   
                var documents = _documentSearcher.GetDossierDocuments(dossierDocumentSearchRequest);
                if (documents != null && documents.Count > 0)
                {
                    dossierInformation.Documents.AddRange(documents);
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    documents = _documentSearcher.GetDocumentsHavingAttachedNotes(dossierDocumentSearchRequest);
                    if (documents != null && documents.Count > 0)
                    {
                        dossierInformation.DocumentHavingAttachedNotes.AddRange(documents);
                    }
                }
            }
            return dossierInformation;
        }

        /// <summary>
        /// Gets the tag navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentsId">The documents identifier.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>
        /// Returns Navigation group
        /// </returns>
        public NavigationGroup GetTagNavigation(SearchRequest request, ICollection<string> documentsId, Alert alertInfo)
        {
            NavigationGroup navigationGroup = null;
            if (request.DossierId.HasValue && request.DossierId > 0 && documentsId.Count > 0)
            {
                var dossierTagNavigationRequest = new DossierTagNavigationRequest { DossierId = request.DossierId.Value, SearchText = request.SearchText };
                dossierTagNavigationRequest.Documents.Clear();
                dossierTagNavigationRequest.Documents.AddRange(documentsId);
                dossierTagNavigationRequest.Filters.Clear();
                dossierTagNavigationRequest.Filters.AddRange(request.Filters);
                var clickedTagIds = new List<long>();
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ClickedTagIds))
                {
                    var clickedTags = alertInfo.SearchInfo.ClickedTagIds.Split('|');
                    foreach (var clickedTag in clickedTags)
                    {
                        if (clickedTag.Contains(','))
                        {
                            clickedTagIds.AddRange(clickedTag.Split(',').Select(x => Convert.ToInt64(x, CultureInfo.InvariantCulture)).ToList());
                        }
                        else
                        {
                            var tagId = Convert.ToInt64(clickedTag, CultureInfo.InvariantCulture);
                            clickedTagIds.Add(tagId);
                        }
                    }
                }
                var tagNavigationGroup = _dossierTagNavigationProvider.GetTagNavigations(dossierTagNavigationRequest, clickedTagIds);
                if (tagNavigationGroup?.NavigationItems != null && tagNavigationGroup.NavigationItems.Count > 0)
                {
                    navigationGroup = tagNavigationGroup;
                }
            }
            return navigationGroup;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertExecutorHelper" /> class.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void ParseDossierDocuments(ICollection<Model.BusinessModel.SearchV2.Document> documents, long dossierId)
        {
            _dossierDocumentParser.ParseDossierDocuments(documents, dossierId);
        }

        /// <summary>
        /// Sets the dossier data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetDossierData(SearchRequest request, SearchResponse response)
        {
            if (request.DossierId.HasValue && request.DossierId.Value > 0 && request.StartOffset == 0)
            {
                var dossierId = request.DossierId.Value;
                var subDossierId = request.SubDossierId.HasValue && request.SubDossierId.Value > 0 ? request.SubDossierId.Value : 0;
                _dossierInformationProvider.GetDossierInformation(request.UserId, dossierId, subDossierId);
                response.DossierData = _dossierInformationProvider.DossierData;
                response.SubDossierData = _dossierInformationProvider.SubDossierData;
            }
        }

        /// <summary>
        /// Sets the attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetAttachedNotes(SearchRequest request, SearchResponse response)
        {
            if (request.DossierId.HasValue && request.DossierId > 0 && response.Documents != null && response.Documents.Count > 0)
            {
                var documentSearchRequest = new DossierDocumentSearchRequest { UserId = request.UserId, DossierId = request.DossierId.Value, IsExportDossierCall = request.SearchOption.IsExportDossierCall };
                documentSearchRequest.Documents.Clear();
                documentSearchRequest.Documents.AddRange(response.Documents);
                _documentSearcher.SetAttachedNotes(documentSearchRequest);
            }
        }

        /// <summary>
        /// Gets the dossier document search request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>
        /// Returns Dossier document search request
        /// </returns>
        private DossierDocumentSearchRequest GetDossierDocumentSearchRequest(SearchRequest request, Alert alertInfo)
        {
            DossierDocumentSearchRequest dossierDocumentSearchRequest = null;
            if (request.DossierId.HasValue && request.DossierId.Value > 0)
            {
                dossierDocumentSearchRequest = new DossierDocumentSearchRequest {DossierId = request.DossierId.Value, SubDossierId = request.SubDossierId, IsExportDossierCall = request.SearchOption.IsExportDossierCall, UserId = request.UserId, SearchText = request.SearchText, IsRequestForCatalogDocuments = string.Equals(request.SearchType, SearchType.Collection, StringComparison.OrdinalIgnoreCase) && request.Sources.Count == 0};
                if (!string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
                {
                    dossierDocumentSearchRequest.IsAlertExecutorCall = true;
                }
                if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
                {
                    dossierDocumentSearchRequest.IsAlertSelectorCall = true;
                }
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ClickedTagIds))
                {
                    var clickedTagIds = alertInfo.SearchInfo.ClickedTagIds.Split('|');
                    foreach (var clickedTagId in clickedTagIds)
                    {
                        var tagIds = new List<long>();
                        if (clickedTagId.Contains(','))
                        {
                            tagIds.AddRange(clickedTagId.Split(',').Select(x => Convert.ToInt64(x, CultureInfo.InvariantCulture)).ToList());
                        }
                        else
                        {
                            var tagId = Convert.ToInt64(clickedTagId, CultureInfo.InvariantCulture);
                            tagIds.Add(tagId);
                        }
                        dossierDocumentSearchRequest.IncludedTags.Add(tagIds);
                    }
                }
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo.ExcludedTagIds))
                {
                    dossierDocumentSearchRequest.ExcludedTags.AddRange(alertInfo.SearchInfo.ExcludedTagIds.Split(',').Select(x => Convert.ToInt64(x, CultureInfo.InvariantCulture)).ToList());
                }
                var tagFilters = _dossierTagNavigationProvider.ParseTagsSelectionFilter(request.Filters);
                var includedTags = tagFilters.IncludedTags.Count > 0 ? tagFilters.IncludedTags : new List<ICollection<long>>();
                var excludedTags = tagFilters.ExcludedTags.Count > 0 ? tagFilters.ExcludedTags : new List<long>();
                if (includedTags.HasItem())
                {
                    dossierDocumentSearchRequest.IncludedTags.AddRange(includedTags);
                }
                if (excludedTags.HasItem())
                {
                    dossierDocumentSearchRequest.ExcludedTags.AddRange(excludedTags);
                }
                SetDossierSearchDateFilter(request, alertInfo, dossierDocumentSearchRequest);
            }
            return dossierDocumentSearchRequest;
        }

        /// <summary>
        /// Sets the dossier search date filter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="dossierDocumentSearchRequest">The dossier document search request.</param>
        private void SetDossierSearchDateFilter(SearchRequest request, Alert alertInfo, DossierDocumentSearchRequest dossierDocumentSearchRequest)
        {
            if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
            {
                var lastDocumentAddedOn = _awarenessSentProvider.GetLastDocumentAddedDate(alertInfo.AlertId);
                if (lastDocumentAddedOn.HasValue)
                {
                    dossierDocumentSearchRequest.LastSearchDate = lastDocumentAddedOn.Value;
                }
                else if (request.AlertSearch.LastCheckDate.HasValue)
                {
                    dossierDocumentSearchRequest.LastSearchDate = request.AlertSearch.LastCheckDate.Value;
                }
            }
            else if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) || string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase))
            {
                var searchDate = DateTime.Now;
                if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase) && request.AlertSearch.Days.HasValue)
                {
                    dossierDocumentSearchRequest.LastSearchDate = DateTime.Now.AddDays(request.AlertSearch.Days.Value * -1);
                }
                else if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase))
                {
                    if (!request.AlertSearch.LastSearchDate.HasValue && alertInfo.LastSearchDate != null)
                    {
                        searchDate = alertInfo.LastSearchDate.Value;
                    }
                    if (request.AlertSearch.IsCallFromPhp)
                    {
                        searchDate = alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value > searchDate ? alertInfo.LastSearchDate.Value : searchDate;
                        if (request.AlertSearch.LastSearchDate.HasValue)
                        {
                            searchDate = request.AlertSearch.LastSearchDate.Value;
                        }
                    }
                    dossierDocumentSearchRequest.LastSearchDate = searchDate;
                }
            }
            else if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.NewSinceLastAlertSent, StringComparison.OrdinalIgnoreCase))
            {
                if (request.AlertSearch.LastSearchDate.HasValue)
                {
                    dossierDocumentSearchRequest.LastSearchDate = request.AlertSearch.LastSearchDate.Value;
                }
                else
                {
                    var dateCreatedOrModified = alertInfo.DateCreated;
                    if (request.AlertSearch.IsCallFromPhp)
                    {
                        dateCreatedOrModified = alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value > dateCreatedOrModified ? alertInfo.LastSearchDate.Value : dateCreatedOrModified;
                    }
                    var lastView = _awarenessSentRepository.GetLatestViewId(request.UserId, alertInfo.AlertId);
                    var response = !string.IsNullOrWhiteSpace(lastView?.ViewId) ? _awarenessSentProvider.GetAwarenessLastTimeChecked(lastView.ViewId) : _awarenessSentProvider.GetOldAwarenessLastTimeChecked(request.UserId, alertInfo.AlertId);
                    dossierDocumentSearchRequest.LastSearchDate = response.HasValue && response.Value > dateCreatedOrModified ? response.Value.AddMilliseconds(1) : dateCreatedOrModified;
                }
                dossierDocumentSearchRequest.IsTimeCheck = true;
            }
        }

        #endregion

    }
}
