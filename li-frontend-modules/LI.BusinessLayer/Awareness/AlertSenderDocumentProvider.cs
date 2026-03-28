using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert sender document provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertSenderDocumentProvider" />
    public class AlertSenderDocumentProvider : BusinessBase, IAlertSenderDocumentProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The dossier note display property provider
        /// </summary>
        private readonly IDossierNoteDisplayPropertyProvider _dossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The alert sender unit of work
        /// </summary>
        private readonly IAlertSenderUnitOfWork _alertSenderUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Alerts the sender document provider.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="dossierNoteDisplayPropertyProvider">The dossier note display property provider.</param>
        /// <param name="alertSenderUnitOfWork">The alert sender unit of work.</param>
        public AlertSenderDocumentProvider(string subSiteCode, ISolrSearcher solrSearcher, ISolrDocumentParser solrDocumentParser, IDossierNoteDisplayPropertyProvider dossierNoteDisplayPropertyProvider, IAlertSenderUnitOfWork alertSenderUnitOfWork)
        {
            _solrSearcher = solrSearcher;
            _solrDocumentParser = solrDocumentParser;
            _dossierNoteDisplayPropertyProvider = dossierNoteDisplayPropertyProvider;
            _alertSenderUnitOfWork = alertSenderUnitOfWork;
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
            _dossierNoteDisplayPropertyProvider.SubSiteCode = subSiteCode;
            _solrDocumentParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierNoteDisplayPropertyProvider.UiCultureCode = uiCultureCode;
            _solrDocumentParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the unsent document count.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="finalCutoffTime">The final cut off time.</param>
        /// <returns>
        /// Returns unsent document count
        /// </returns>
        public int GetUnsentDocumentCount(int awarenessId, int userId, DateTime? finalCutoffTime)
        {
            var documentCount = 0;
            var viewIds = new List<string>();
            var alertViewIds = _alertSenderUnitOfWork.AwarenessSentRepository.GetUnsentViewIds(new AwarenessSentLookupRequest { AlertId = awarenessId, UserId = userId });
            if (alertViewIds != null && alertViewIds.Count > 0)
            {
                viewIds.AddRange(alertViewIds);
            }
            if (viewIds.Count > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queries = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, awarenessId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)) };
                var filters = new List<ISolrQuery> {new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert), new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, viewIds) {Operator = QueryOperator.Or}};
                if (finalCutoffTime.HasValue)
                {
                    filters.Add(new SolrRangeQuery<SolrDate?>(AwarenessBoxIndex.TimeCreated, null, new SolrDate(finalCutoffTime.Value)));
                }
                var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(queries, QueryOperator.And))
                {
                    Start = 0,
                    Rows = 0,
                    FilterQueries = filters
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                documentCount = result?.NumberFound ?? 0;
            }
            return documentCount;
        }

        /// <summary>
        /// Gets the documents count for combined.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns document count.
        /// </returns>
        public int GetDocumentsCountForCombined(AwarenessSentRequest request)
        {
            var documentCount = 0;
            if (request != null)
            {
                var viewIds = new List<string>();
                var awarenessSentLookupRequest = new AwarenessSentLookupRequest { AlertId = request.AlertId, UserId = request.UserId, IsBookshelfDossierAlert = request.IsBookshelfAndDossierAlert };
                if (!string.IsNullOrWhiteSpace(request.Source))
                {
                    awarenessSentLookupRequest.Sources.Add(request.Source);
                }
                var alertViewIds = _alertSenderUnitOfWork.AwarenessSentRepository.GetUnsentViewIds(awarenessSentLookupRequest);
                if (alertViewIds != null && alertViewIds.Count > 0)
                {
                    viewIds.AddRange(alertViewIds);
                }
                if (viewIds.Count > 0)
                {
                    var awarenessBoxCollectionName = SolrUrlProvider.GetAwarenessBoxCollectionName(SubSiteCode);
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    var filters = new List<ISolrQuery> {new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert), new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, request.AlertId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.UserId, request.UserId.ToString(CultureInfo.InvariantCulture)), new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, viewIds) {Operator = QueryOperator.Or}};
                    if (!string.IsNullOrWhiteSpace(request.Source))
                    {
                        filters.Add(new SolrFieldQuery(AwarenessBoxIndex.Source, request.Source));
                    }

                    var queryBuilder = new QueryBuilder(SolrQuery.All)
                    {
                        Start = 0,
                        Rows = 0,
                        FilterQueries = new List<ISolrQuery>
                    {
                        new SolrJoinQuery(new SolrMultipleCriteriaQuery(filters, QueryOperator.And), AwarenessBoxIndex.DocumentId, SearchIndex.Id, awarenessBoxCollectionName) {Score = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrJoinScoreLocalParameter, SubSiteCode)}
                    }
                    };
                    SetSolrShards(queryBuilder);
                    queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    documentCount = result?.NumberFound ?? 0;
                } 
            }
            return documentCount;
        }

        /// <summary>
        /// Gets the documents for awareness item.
        /// </summary>
        /// <param name="awarenessBoxRequest">The awareness box request.</param>
        /// <returns>
        /// Returns Awareness box response
        /// </returns>
        public AwarenessBoxResponse GetDocumentsForAwarenessItem(AwarenessBoxRequest awarenessBoxRequest)
        {
            AwarenessBoxResponse responseData = null;
            if (awarenessBoxRequest != null)
            {
                ICollection<Model.BusinessModel.SearchV2.Document> documents = null;
                var totalSolrResultsFound = 0;
                if (string.Equals(awarenessBoxRequest.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase) && (!awarenessBoxRequest.IsCollection || (awarenessBoxRequest.IsCatalogRequest && !awarenessBoxRequest.Source.HasItem())) && awarenessBoxRequest.DossierId.HasValue)
                {
                    documents = GetDossierDocuments(awarenessBoxRequest.SearchType, awarenessBoxRequest.UserId, awarenessBoxRequest.AlertId, awarenessBoxRequest.DossierId.Value, awarenessBoxRequest.MaxResultThreshold, ref totalSolrResultsFound);
                    if (documents.HasItem())
                    {
                        _alertSenderUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        var attachedNotes = _alertSenderUnitOfWork.DossierNoteRepository.GetAttachedNotes(awarenessBoxRequest.DossierId.Value, awarenessBoxRequest.UserId);
                        if (attachedNotes != null && attachedNotes.Tables[0].Rows.Count > 0)
                        {
                            ParseAndAttachNote(attachedNotes, documents);
                        }
                    }
                }
                else
                {
                    var solrResult = GetDocumentsForAwarenessItem(awarenessBoxRequest.UserId, awarenessBoxRequest.AlertId, awarenessBoxRequest.Source, awarenessBoxRequest.SortBy, awarenessBoxRequest.MaxResultThreshold);
                    if (solrResult?.Documents != null && solrResult.Documents.HasItem())
                    {
                        totalSolrResultsFound = solrResult.NumberFound;
                        documents = Parse(solrResult.Documents, awarenessBoxRequest.SearchType, awarenessBoxRequest.UserId, null);
                        if (string.Equals(awarenessBoxRequest.SearchType, SearchType.Library, StringComparison.OrdinalIgnoreCase) && documents.HasItem())
                        {
                            var isbnSolrResult = GetBookCoverImageIdentifier(documents.Select(x => x.Isbn).ToList());
                            AssignCoverImageIdentifier(isbnSolrResult.Documents, documents);
                        }
                    }
                }
                responseData = new AwarenessBoxResponse
                {
                    TotalResult = totalSolrResultsFound
                };
                responseData.ResultDocuments.AddRange(documents);
            }
            return responseData;
        }
        
        /// <summary>
        /// Gets the dossier note uuids.
        /// </summary>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns Uuid of dossier note
        /// </returns>
        public Dictionary<long, string> GetDossierNoteUuids(ICollection<long> noteIds)
        {
            return noteIds.HasItem() ? _alertSenderUnitOfWork.DossierNoteRepository.GetUuids(noteIds.ToList()) : new Dictionary<long, string>();
        }

        /// <summary>
        /// Gets the name of the sub dossier.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns the name of the sub dossier.
        /// </returns>
        public string GetSubDossierName(long subDossierId)
        {
            return _alertSenderUnitOfWork.DossierHeaderRepository.GetSubDossierName(subDossierId);
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="maxSearchResults">The maximum search results.</param>
        /// <param name="totalSolrResultsFound">The total solr results found.</param>
        /// <returns>
        /// Returns the dossier documents.
        /// </returns>
        private ICollection<Model.BusinessModel.SearchV2.Document> GetDossierDocuments(string searchType, int userId, int awarenessId, long dossierId, int maxSearchResults, ref int totalSolrResultsFound)
        {
            ICollection<Model.BusinessModel.SearchV2.Document> documents = null;
            var documentIds = GetDossierDocumentIds(userId, awarenessId);
            if (documentIds.HasItem())
            {
                totalSolrResultsFound = documentIds.Count;
                var dossierDocumentDetail = _alertSenderUnitOfWork.DossierDocRepository.GetDossierDocumentDetail(documentIds, dossierId);
                documents = GetDossierDocumentDataBySortingPriority(searchType, awarenessId, userId, dossierDocumentDetail, dossierId, maxSearchResults);
            }
            return documents;
        }

        /// <summary>
        /// Gets the dossier document ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the dossier document ids.
        /// </returns>
        private ICollection<string> GetDossierDocumentIds(int userId, int alertId)
        {
            var dossierDocumentIds = new List<string>();
            if (userId > 0 && alertId > 0)
            {
                var viewIds = new List<string>();
                var alertViewIds = _alertSenderUnitOfWork.AwarenessSentRepository.GetUnsentViewIds(new AwarenessSentLookupRequest { AlertId = alertId, UserId = userId });
                if (alertViewIds != null && alertViewIds.Count > 0)
                {
                    viewIds.AddRange(alertViewIds);
                }
                if (viewIds.Count > 0)
                {
                    var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                    var start = 0;
                    var totalDocuments = 0;
                    var documentCount = 0;
                    do
                    {
                        var rows = 100;
                        var filterQueries = new List<ISolrQuery>
                        {
                            new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                            new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, viewIds) { Operator = QueryOperator.Or }
                        };
                        var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertId.ToString(CultureInfo.InvariantCulture)) }, QueryOperator.And))
                        {
                            Start = start,
                            Rows = rows,
                            Fields = new[] { AwarenessBoxIndex.DocumentId },
                            FilterQueries = filterQueries
                        };
                        var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                        if (result?.Documents != null && result.Documents.Count > 0)
                        {
                            dossierDocumentIds.AddRange(result.Documents.SelectMany(x => x.GetValue<string[]>(AwarenessBoxIndex.DocumentId)).ToList());
                            if (start == 0)
                            {
                                totalDocuments = result.NumberFound;
                            }
                            documentCount = documentCount + result.Documents.Count;
                            start = start + rows;
                        }
                    } while (totalDocuments > documentCount);
                }
            }
            return dossierDocumentIds;
        }

        /// <summary>
        /// Gets the dossier document data by sorting priority.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierDocuments">The dossier documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="maxSearchResults">The maximum search results.</param>
        /// <returns>
        /// Returns the dossier document data by sorting priority.
        /// </returns>
        private ICollection<Model.BusinessModel.SearchV2.Document> GetDossierDocumentDataBySortingPriority(string searchType, int awarenessId, int userId, ICollection<DossierDocDTO> dossierDocuments, long dossierId, int maxSearchResults)
        {
            ICollection<Model.BusinessModel.SearchV2.Document> documents = null;
            if (dossierDocuments.HasItem())
            {
                var documentIds = GetDocumentIds(dossierDocuments);
                if (documentIds.HasItem())
                {
                    var solrResult = GetDocumentsForAwarenessItem(userId, awarenessId, null, string.Empty, maxSearchResults);
                    if (solrResult?.Documents != null && solrResult.Documents.HasItem())
                    {
                        documents = Parse(solrResult.Documents, searchType, userId, dossierId);
                        _alertSenderUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        var notes = _alertSenderUnitOfWork.DossierNoteRepository.GetDetachedNotes(dossierId, DossierNoteStatus.Processed, documentIds);
                        foreach (var documentId in documentIds)
                        {
                            var regularDocument = documents.FirstOrDefault(x => x.Id.Equals(documentId));

                            if (regularDocument != null)
                            {
                                var sortingPriority = dossierDocuments.Where(x => string.Equals(x.DocumentID, documentId, StringComparison.OrdinalIgnoreCase) || string.Equals(x.DossNoteDocumentId, documentId, StringComparison.OrdinalIgnoreCase)).Select(x => x.SortingPrio).FirstOrDefault();
                                regularDocument.DossierSearchInformation.DossierSortingPriority = sortingPriority ?? 0;
                                if (string.Equals(regularDocument.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase))
                                {
                                    regularDocument.DossierSearchInformation.IsPendingNote = false;
                                    if (notes != null && notes.Tables[0].Rows.Count > 0)
                                    {
                                        var noteDetail = notes.Tables[0].AsEnumerable().Where(x => string.Equals(x.Field<string>("DocumentID"), documentId, StringComparison.OrdinalIgnoreCase)).ToArray();
                                        if (noteDetail.Length > 0)
                                        {
                                            var note = noteDetail[0];
                                            regularDocument.DossierSearchInformation.NoteUuid = note.Field<string>("UUID");
                                            regularDocument.DossierSearchInformation.NoteId = note.Field<long>("ID");
                                            regularDocument.DossierSearchInformation.NoteDateUpdated = note.Field<DateTime?>("DateUpdated");
                                            regularDocument.DisplayTitle = note.Field<string>("Text");
                                            regularDocument.DisplaySubtitle = note.Field<string>("Title");
                                        }
                                    }

                                }
                            }
                        }
                        documents = documents.OrderBy(x => x.DossierSearchInformation.DossierSortingPriority).ToList();
                    }
                }
            }
            return documents;
        }

        /// <summary>
        /// Gets the documents for awareness item.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="sources">The sources.</param>
        /// <param name="sortBy">The sort by.</param>
        /// <param name="maxResultThreshold">The maximum result threshold.</param>
        /// <returns>
        /// Returns solr result.
        /// </returns>
        private SolrResult GetDocumentsForAwarenessItem(int userId, int awarenessId, ICollection<string> sources, string sortBy, int maxResultThreshold)
        {
            SolrResult solrResult = null;
            var viewIds = new List<string>();
            var awarenessSentLookupRequest = new AwarenessSentLookupRequest { AlertId = awarenessId, UserId = userId };
            if (sources != null && sources.Count > 0)
            {
                awarenessSentLookupRequest.Sources.AddRange(sources);
            }

            var alertViewIds = _alertSenderUnitOfWork.AwarenessSentRepository.GetUnsentViewIds(awarenessSentLookupRequest);
            if (alertViewIds != null && alertViewIds.Count > 0)
            {
                viewIds.AddRange(alertViewIds);
            }

            if (viewIds.Count > 0)
            {
                var awarenessBoxCollectionName = SolrUrlProvider.GetAwarenessBoxCollectionName(SubSiteCode);
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, awarenessId.ToString(CultureInfo.InvariantCulture)),
                    new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)),
                    new SolrFieldQuery(AwarenessBoxIndex.SpecialDocumentType, AwarenessSpecialDocumentType.Weblink).Not(),
                    new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, viewIds) {Operator = QueryOperator.Or}
                };
                if (sources.HasItem())
                {
                    queries.Add(new SolrMultipleValueFieldQuery(AwarenessBoxIndex.Source, sources) { Operator = QueryOperator.Or });
                }

                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = maxResultThreshold,
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrJoinQuery(new SolrMultipleCriteriaQuery(queries, QueryOperator.And), AwarenessBoxIndex.DocumentId, SearchIndex.Id, awarenessBoxCollectionName) {Score = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrJoinScoreLocalParameter, SubSiteCode)}
                    },
                    Fields = SearchField.GetFields(UiCultureCode)
                };
                SetSolrShards(queryBuilder);
                if (!string.IsNullOrWhiteSpace(sortBy))
                {
                    queryBuilder.OrderBy = new List<SortOrder>();
                    queryBuilder.OrderBy.AddRange(SortOrderMapper.GetMapping(sortBy, UiCultureCode));

                }
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                solrResult = _solrSearcher.Search(solrConfiguration, queryBuilder);
            }
            return solrResult;
        }

        /// <summary>
        /// Parses the and attach note.
        /// </summary>
        /// <param name="attachedDocumentNotes">The attached document notes.</param>
        /// <param name="documents">The documents.</param>
        private void ParseAndAttachNote(DataSet attachedDocumentNotes, ICollection<Model.BusinessModel.SearchV2.Document> documents)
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
                    Subtitle = _dossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(dataRow.Field<string>("Text"), dataRow["DateUpdated"] != DBNull.Value ? dataRow.Field<DateTime>("DateUpdated") : DateTime.MaxValue, true),
                    DossierNoteUrl = dataRow.Field<string>("Url"),
                    IsPendingNote = string.Equals(dataRow.Field<string>("Status"), DossierNoteStatus.Pending, StringComparison.OrdinalIgnoreCase)
                }).ToList();
                if (document.DossierSearchInformation == null)
                {
                    document.DossierSearchInformation = new Model.BusinessModel.SearchV2.DossierSearchInformation();
                }
                document.DossierSearchInformation.AttachedNotes.AddRange(notes);
            }
        }

        /// <summary>
        /// Parses the specified documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns documents.
        /// </returns>
        private ICollection<Model.BusinessModel.SearchV2.Document> Parse(ICollection<SolrDocument> documents, string searchType, int userId, long? dossierId)
        {
            _solrDocumentParser.ExpandedResults.Clear();
            _solrDocumentParser.TopResults.Clear();
            _solrDocumentParser.SearchType = searchType;
            _solrDocumentParser.CompanyId = _alertSenderUnitOfWork.AppUserRepository.GetCompanyId(userId) ?? 0;
            _solrDocumentParser.UserId = userId;
            _solrDocumentParser.DossierId = dossierId;
            _solrDocumentParser.IncludeSearchTypeInUrl = true;
            _solrDocumentParser.PreventDocumentLinks = true;
            _solrDocumentParser.PreventAlternativePublications = true;
            return _solrDocumentParser.Parse(documents);
        }

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        /// <returns>
        /// Returns the document ids.
        /// </returns>
        private static ICollection<string> GetDocumentIds(ICollection<DossierDocDTO> dossierDocuments)
        {
            var documentIds = new List<string>();
            foreach (var dossierDocument in dossierDocuments)
            {
                if (!string.IsNullOrWhiteSpace(dossierDocument.DocumentID))
                {
                    documentIds.Add(dossierDocument.DocumentID);
                }
                else if (!string.IsNullOrWhiteSpace(dossierDocument.DossNoteDocumentId))
                {
                    documentIds.Add(dossierDocument.DossNoteDocumentId);
                }
            }
            return documentIds;
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="isbnNumbers">The isbn numbers.</param>
        /// <returns>
        /// book cover image identifier
        /// </returns>
        private SolrResult GetBookCoverImageIdentifier(ICollection<string> isbnNumbers)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queries = new List<ISolrQuery>
            {
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Image),
                new SolrMultipleValueFieldQuery(SearchIndex.IsbnIssn, isbnNumbers) { Operator = QueryOperator.Or }
            };
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = isbnNumbers.Count,
                Fields = new[] { SearchIndex.Id, SearchIndex.IsbnIssn },
                FilterQueries = queries
            };
            SetSolrShards(queryBuilder);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Assigns the cover image document identifier.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="coverImageDocuments">The book documents.</param>
        private static void AssignCoverImageIdentifier(ICollection<SolrDocument> documents, ICollection<Model.BusinessModel.SearchV2.Document> coverImageDocuments)
        {
            if (documents.HasItem() && coverImageDocuments.HasItem())
            {
                foreach (var book in coverImageDocuments)
                {
                    book.CoverImageDocumentId = documents.Where(x => x.GetValue<string>(SearchIndex.IsbnIssn) == book.Isbn).Select(x => x.GetValue<string>(SearchIndex.Id)).FirstOrDefault();
                }
            }
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        private void SetSolrShards(QueryBuilder queryBuilder)
        {
            var shards = SolrUrlProvider.GetSolrShardsForAlertProcess(SubSiteCode);
            if (shards.Count > 0)
            {
                queryBuilder.ShardParameters = new ShardParameters(ShardSeparator.LoadBalance, shards);
            }
        }

        #endregion
    }
}