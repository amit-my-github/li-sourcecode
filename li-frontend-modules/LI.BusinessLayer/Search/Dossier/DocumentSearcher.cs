using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Document searcher class.
    /// </summary>
    public class DocumentSearcher : BusinessBase, IDocumentSearcher
    {
        #region Member variables

        /// <summary>
        /// The dossier search unit of work
        /// </summary>
        private readonly IDossierSearchUnitOfWork _dossierSearchUnitOfWork;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The dossier note display property provider
        /// </summary>
        private readonly IDossierNoteDisplayPropertyProvider _dossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The document criteria provider
        /// </summary>
        private readonly IDocumentCriteriaProvider _documentCriteriaProvider;

        /// <summary>
        /// The dossier tag navigation provider
        /// </summary>
        private readonly IDossierTagNavigationProvider _dossierTagNavigationProvider;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierSearchUnitOfWork">The dossier search unit of work.</param>
        /// <param name="dossierNoteDisplayPropertyProvider">The dossier note display property provider.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="documentCriteriaProvider">The document criteria provider.</param>
        /// <param name="dossierTagNavigationProvider">The dossier tag navigation provider.</param>
        public DocumentSearcher(string subSiteCode, IDossierSearchUnitOfWork dossierSearchUnitOfWork, IDossierNoteDisplayPropertyProvider dossierNoteDisplayPropertyProvider, ISolrSearcher solrSearcher, IDocumentCriteriaProvider documentCriteriaProvider, IDossierTagNavigationProvider dossierTagNavigationProvider)
        {
            _dossierSearchUnitOfWork = dossierSearchUnitOfWork;
            _dossierNoteDisplayPropertyProvider = dossierNoteDisplayPropertyProvider;
            _documentCriteriaProvider = documentCriteriaProvider;
            _dossierTagNavigationProvider = dossierTagNavigationProvider;
            _solrSearcher = solrSearcher;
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
            _documentCriteriaProvider.SubSiteCode = subSiteCode;
            _dossierNoteDisplayPropertyProvider.SubSiteCode = subSiteCode;
            _dossierTagNavigationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _documentCriteriaProvider.UiCultureCode = uiCultureCode;
            _dossierNoteDisplayPropertyProvider.UiCultureCode = uiCultureCode;
            _dossierTagNavigationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the documents having attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the documents having attached notes.</returns>
        public ICollection<DossierDocument> GetDocumentsHavingAttachedNotes(DossierDocumentSearchRequest request)
        {
            var dossierDocuments = new List<DossierDocument>();
            if (request != null && request.UserId > 0 && request.DossierId > 0)
            {
                _dossierSearchUnitOfWork.DossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var documentHavingAttachedNotes = _dossierSearchUnitOfWork.DossierDocRepository.GetDocumentsHavingAttachedNotes(request.DossierId, request.UserId);
                if (documentHavingAttachedNotes != null && documentHavingAttachedNotes.Tables[0].Rows.Count > 0)
                {
                    var dossierNoteDocumentIds = documentHavingAttachedNotes.Tables[0].AsEnumerable().Where(x => !string.IsNullOrWhiteSpace(x.Field<string>("DossierNoteDocumentId"))).Select(x => x.Field<string>("DossierNoteDocumentId")).ToList();
                    if (dossierNoteDocumentIds.Count > 0)
                    {
                        var documentIds = GetDocumentSolrSearch(dossierNoteDocumentIds, request.SearchText);
                        var dossierAttachedNoteDocuments = documentHavingAttachedNotes.Tables[0].AsEnumerable().Where(x => documentIds.Contains(x.Field<string>("DossierNoteDocumentId")) && !string.IsNullOrWhiteSpace(x.Field<string>("DocumentId"))).GroupBy(x => x.Field<string>("DocumentId")).Select(note => new DossierDocument
                        {
                            DocumentId = note.Key,
                            SortingPriority = note.First().Field<int>("SortingPrio")
                        }).ToList();
                        if (dossierAttachedNoteDocuments.Any())
                        {
                            dossierDocuments.AddRange(dossierAttachedNoteDocuments);
                        }
                    }
                }
            }
            return dossierDocuments;
        }

        /// <summary>
        /// Gets the dossier headers.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns dossier headers.</returns>
        public DataSet GetDossierHeaders(DossierDocumentSearchRequest request)
        {
            if (request != null && request.DossierId > 0)
            {
                _dossierSearchUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierHeaders = _dossierSearchUnitOfWork.DossierRepository.GetDossierHeaders(request.DossierId);
                if (dossierHeaders != null && dossierHeaders.Tables[0].Rows.Count > 0)
                {
                    if (request.IsExportDossierCall)
                    {
                        return dossierHeaders;
                    }
                    var filterString = string.Empty;
                    if (request.SubDossierId.HasValue)
                    {
                        if (request.SubDossierId.Value == -1)
                        {
                            filterString = "1<>1";
                        }
                        else
                        {
                            var selectedSubDossier = dossierHeaders.Tables[0].Select("DID='" + request.SubDossierId.Value.ToString(CultureInfo.InvariantCulture) + "'");
                            if (selectedSubDossier.Length > 0)
                            {
                                var selectedSubDossierRow = selectedSubDossier[0];
                                var selectedSubDossierLevel = selectedSubDossierRow.Field<int>("Level");
                                var selectedSubDossierSortingPriority = selectedSubDossierRow.Field<int>("SortingPrio");
                                var nextSubDossiers = dossierHeaders.Tables[0].Select("Level <= " + selectedSubDossierLevel.ToString(CultureInfo.InvariantCulture) + " AND SortingPrio > " + selectedSubDossierSortingPriority.ToString(CultureInfo.InvariantCulture), "SortingPrio");
                                if (nextSubDossiers.Length > 0)
                                {
                                    var nextSiblingSortingPriority = nextSubDossiers[0].Field<int>("SortingPrio");
                                    filterString = "SortingPrio > " + selectedSubDossierSortingPriority.ToString(CultureInfo.InvariantCulture) + " AND SortingPrio < " + nextSiblingSortingPriority.ToString(CultureInfo.InvariantCulture) + " AND Level = " + (selectedSubDossierLevel + 1).ToString(CultureInfo.InvariantCulture);
                                }
                                else
                                {
                                    filterString = "SortingPrio > " + selectedSubDossierSortingPriority.ToString(CultureInfo.InvariantCulture) + " AND Level = " + (selectedSubDossierLevel + 1).ToString(CultureInfo.InvariantCulture);
                                }
                            }
                        }
                    }
                    else
                    {
                        filterString = "Level=1";
                    }
                    if (!string.IsNullOrWhiteSpace(filterString))
                    {
                        var childSubDossiers = dossierHeaders.Tables[0].Select(filterString, "SortingPrio");
                        var dataSetTemp = new DataSet
                        {
                            Locale = CultureInfo.InvariantCulture
                        };
                        if (childSubDossiers.Length > 0)
                        {
                            dataSetTemp.Merge(childSubDossiers.CopyToDataTable());
                        }
                        return dataSetTemp;
                    }
                }
                return dossierHeaders;
            }
            return null;
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns dossier documents.</returns>
        public ICollection<DossierDocument> GetDossierDocuments(DossierDocumentSearchRequest request)
        {
            var documents = new List<DossierDocument>();
            if (request != null && request.DossierId > 0)
            {
                int? minimumSortingPriority = null;
                int? maximumSortingPriority = null;
                if (!request.IsExportDossierCall && !request.IsReplayAlertCall && !request.IsAlertExecutorCall && !request.IsAlertSelectorCall)
                {
                    _documentCriteriaProvider.DossierId = request.DossierId;
                    _documentCriteriaProvider.SubDossierId = request.SubDossierId;
                    var pendingDocumentFilterCriteria = _documentCriteriaProvider.GetDocumentCriteria();
                    minimumSortingPriority = pendingDocumentFilterCriteria.MinimumSortingPriority;
                    maximumSortingPriority = pendingDocumentFilterCriteria.MaximumSortingPriority;
                }
                if (request.IsAlertSelectorCall && request.SubDossierId.HasValue && request.SubDossierId.Value > 0)
                {
                    _documentCriteriaProvider.DossierId = request.DossierId;
                    _documentCriteriaProvider.SubDossierId = request.SubDossierId;
                    var pendingDocumentFilterCriteria = _documentCriteriaProvider.GetDocumentCriteriaForSubDossier();
                    minimumSortingPriority = pendingDocumentFilterCriteria.MinimumSortingPriority;
                    maximumSortingPriority = pendingDocumentFilterCriteria.MaximumSortingPriority;
                }
                var tagFilters = _dossierTagNavigationProvider.ParseTagsSelectionFilter(request.Filters);
                var includedTags = tagFilters.IncludedTags.Count > 0 ? tagFilters.IncludedTags : new List<ICollection<long>>();
                var excludedTags = tagFilters.ExcludedTags.Count > 0 ? tagFilters.ExcludedTags : new List<long>();
                if (request.IncludedTags.Count > 0)
                {
                    includedTags.AddRange(request.IncludedTags);
                }
                if (request.ExcludedTags.Count > 0)
                {
                    excludedTags.AddRange(request.ExcludedTags);
                }
                _dossierSearchUnitOfWork.DossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierDocumentCriteria = new DossierDocumentCriteria
                {
                    DossierId = request.DossierId,
                    UserId = request.UserId,
                    LastSearchDate = request.LastSearchDate,
                    MinSortingPriority = minimumSortingPriority,
                    MaxSortingPriority = maximumSortingPriority,
                    IsTimeCheck = request.IsTimeCheck,
                    DocumentIds = request.DocumentFilter,
                    IsSendNewsletterCall = request.IsSendNewsletterCall,
                    IsRequestForCatalogDocuments = request.IsRequestForCatalogDocuments,
                    SortBy = request.SortBy
                };
                var dossierDocuments = _dossierSearchUnitOfWork.DossierDocRepository.GetDocumentsByDossier(dossierDocumentCriteria, excludedTags, includedTags);
                if (dossierDocuments != null && dossierDocuments.Tables[0].Rows.Count > 0)
                {
                    documents.AddRange(dossierDocuments.Tables[0].AsEnumerable().Select(item => new DossierDocument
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
        /// Sets the attached notes.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SetAttachedNotes(DossierDocumentSearchRequest request)
        {
            if (request != null && request.Documents != null && request.Documents.Count > 0)
            {
                var documentIds = request.Documents.Select(x => x.Id).ToList();
                _dossierSearchUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var attachedDocumentNotes = _dossierSearchUnitOfWork.DossierNoteRepository.GetAttachedNotes(request.DossierId, request.UserId, documentIds, request.IsSendNewsletterCall);
                ParseAndAttachNote(attachedDocumentNotes, request.Documents, request.IsExportDossierCall);
            }
        }

        /// <summary>
        /// Parses the and attach note.
        /// </summary>
        /// <param name="attachedDocumentNotes">The attached document notes.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="isExportDossierCall">True if export dossier call.</param>
        private void ParseAndAttachNote(DataSet attachedDocumentNotes, ICollection<Model.BusinessModel.SearchV2.Document> documents, bool isExportDossierCall)
        {
            if (attachedDocumentNotes != null && attachedDocumentNotes.Tables[0].Rows.Count > 0)
            {
                foreach (var document in documents)
                {
                    var item = document;
                    var attachedNotes = attachedDocumentNotes.Tables[0].AsEnumerable().Where(x => string.Equals(x.Field<string>("DocumentID"), item.Id, StringComparison.OrdinalIgnoreCase)).OrderBy(x => x.Field<int>("SortPrio")).ToList();
                    var notes = attachedNotes.Select(dataRow => new DossierNote
                    {
                        Id = dataRow.Field<long>("DossierNoteID"),
                        DocumentId = dataRow.Field<string>("DossierNoteDocID"),
                        UniqueId = dataRow.Field<string>("UUID"),
                        Title = dataRow.Field<string>("Title"),
                        Subtitle = _dossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(dataRow.Field<string>("Text"), dataRow["DateUpdated"] != DBNull.Value ? dataRow.Field<DateTime>("DateUpdated") : DateTime.MaxValue, !isExportDossierCall),
                        DossierNoteUrl = dataRow.Field<string>("Url"),
                        IsPendingNote = string.Equals(dataRow.Field<string>("Status"), DossierNoteStatus.Pending, StringComparison.OrdinalIgnoreCase),
                        DisplaySummary = _dossierNoteDisplayPropertyProvider.GetDossierNoteSummary(dataRow.Field<string>("Text"), dataRow["DateUpdated"] != DBNull.Value ? dataRow.Field<DateTime>("DateUpdated") : DateTime.MaxValue, !isExportDossierCall)
                    }).ToList();
                    if (document.DossierSearchInformation == null)
                    {
                        document.DossierSearchInformation = new Model.BusinessModel.SearchV2.DossierSearchInformation();
                    }
                    document.DossierSearchInformation.AttachedNotes.AddRange(notes);
                }
            }
        }

        /// <summary>
        /// Gets the document solr search.
        /// </summary>
        /// <param name="dossierNoteDocumentIds">The dossier note document ids.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns all documents having notes.
        /// </returns>
        private ICollection<string> GetDocumentSolrSearch(ICollection<string> dossierNoteDocumentIds, string searchText)
        {
            var documentIds = new List<string>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = searchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
            var queryBuilder = new QueryBuilder(new SolrMultipleValueFieldQuery(SearchIndex.Id, dossierNoteDocumentIds))
            {
                Start = 0,
                Rows = 0,
                Fields = new[] { SearchIndex.Id },
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[]
                    {
                        new SolrFacetField(SearchIndex.Id) {MinCount = 1, Limit = -1}
                    }
                },
                ExtraParams = new List<KeyValuePair<string, string>>(),
                FilterQueries = new List<ISolrQuery> { new SolrQuery(queryConstructor.Query) }
            };
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
            queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.FacetFields != null && result.FacetFields.Keys.Contains(SearchIndex.Id))
            {
                documentIds.AddRange(result.FacetFields[SearchIndex.Id].Select(item => item.Key).ToList());
            }
            return documentIds;
        }


        #endregion
    }
}
