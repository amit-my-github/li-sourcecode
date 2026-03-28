using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert selector dossier manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertSelectorDossierManager" />
    public class AlertSelectorDossierManager : BusinessBase, IAlertSelectorDossierManager
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSelectorDossierManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        public AlertSelectorDossierManager(string subSiteCode, IDossierRepository dossierRepository, IDossierDocRepository dossierDocRepository, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository)
        {
            _dossierRepository = dossierRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Fills the dossier document with alert document.
        /// </summary>
        /// <param name="dossierHeaderAlertMappings">The dossier header alert mappings.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="totalResult">The total result.</param>
        /// <param name="searchType">Type of the search.</param>
        public void FillDossierDocumentWithAlertDocument(ICollection<DossierHeaderAlertMappingDTO> dossierHeaderAlertMappings, ICollection<Model.BusinessModel.SearchV2.Document> documents, int totalResult, string searchType)
        {
            if (dossierHeaderAlertMappings != null && dossierHeaderAlertMappings.Count > 0)
            {
                var refinedDocuments = RefineDocuments(documents, searchType);
                foreach (var dossierHeaderAlertMapping in dossierHeaderAlertMappings)
                {
                    var dossierDocumentIds = _dossierDocRepository.GetDocumentIds(dossierHeaderAlertMapping.DossierID);
                    var currentDossierDocumentCount = _dossierDocRepository.GetDossierDocumentCount(dossierHeaderAlertMapping.DossierID);
                    var dossierCapacity = ConfigurationParameter.MaxDossierDocuments - currentDossierDocumentCount;
                    var finalCapacity = dossierCapacity > 0 ? dossierCapacity : 0;
                    var dossierDocuments = ParseDossierDocuments(refinedDocuments, dossierDocumentIds, dossierHeaderAlertMapping, finalCapacity);
                    if (dossierDocuments.HasItem())
                    {
                        _dossierDocRepository.AddDossierDocument(dossierDocuments);
                        var ids = dossierDocuments.Select(dossierDocument => dossierDocument.DocumentID).ToList();
                        MoveDocumentsToHeader(dossierHeaderAlertMapping.DossierID, ids, dossierHeaderAlertMapping.HeaderDocumentId, true);
                        if (finalCapacity != 0)
                        {
                            totalResult = dossierDocuments.Count;
                        }
                    }
                    _dossierHeaderAlertMappingRepository.UpdateNewResultCount(dossierHeaderAlertMapping.ID, totalResult);
                }
            }
        }
        
        /// <summary>
        /// Determines whether dossier type is collection or not.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        public bool IsDossierTypeCollection(long dossierId)
        {
            return _dossierRepository.IsDossierCollectionType(dossierId);
        }

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the dossier alert mapping.
        /// </returns>
        public ICollection<DossierHeaderAlertMappingDTO> GetDossierAlertMapping(int alertId)
        {
            return _dossierHeaderAlertMappingRepository.GetDossierAlertMapping(alertId);
        }

        /// <summary>
        /// Parses the dossier documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="headerItem">The header item.</param>
        /// <param name="capacity">The capacity.</param>
        /// <returns>
        /// Returns the dossier documents.
        /// </returns>
        private ICollection<DossierDoc> ParseDossierDocuments(ICollection<Model.BusinessModel.SearchV2.Document> documents, ICollection<string> documentIds, DossierHeaderAlertMappingDTO headerItem, int capacity)
        {
            var dossierDocuments = new List<DossierDoc>();
            var minimumSortingPriority = _dossierDocRepository.GetMinimumSortingPriorityForDossier(headerItem.DossierID) ?? 0;
            foreach (var document in documents)
            {
                if (capacity != 0)
                {
                    var isDuplicate = documentIds.Contains(document.Id);
                    if (!isDuplicate)
                    {
                        var dossierDocument = new DossierDoc
                        {
                            DossierID = headerItem.DossierID,
                            DocumentID = document.Id,
                            DocAddedDate = DateTime.Now,
                            RefDossierHeaderAlertMappingID = headerItem.ID,
                            DocType = DossierDocumentType.General,
                            SortingPrio = minimumSortingPriority - 1 - capacity
                        };
                        dossierDocuments.Add(dossierDocument);
                        capacity--;
                    }
                }
                else
                {
                    break;
                }
            }
            return dossierDocuments;
        }

        /// <summary>
        /// Moves the documents to header.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="headerId">The header identifier.</param>
        /// <param name="isUpdateLastChangeDate">if set to <c>true</c> [is update last change date].</param>
        private void MoveDocumentsToHeader(long dossierId, ICollection<string> documentIds, long? headerId, bool isUpdateLastChangeDate)
        {
            var isInserted = false;
            var newSortingPriority = 0;
            _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierDocuments = _dossierDocRepository.GetDocumentsByDossierId(dossierId);
            var documents = ParseDossierDocuments(dossierDocuments);
            if (documents.HasItem())
            {
                var movedDocumentsRegular = documents.Where(x => documentIds.Contains(x.DocumentID, StringComparer.OrdinalIgnoreCase)).ToList();
                if (movedDocumentsRegular.HasItem())
                {
                    foreach (var movedDocumentRegular in movedDocumentsRegular)
                    {
                        documents.Remove(movedDocumentRegular);
                    }
                }
                var finalDocuments = new List<DossierDoc>();
                if (documents.Count == 0 && movedDocumentsRegular.Count > 0 && !headerId.HasValue)
                {
                    MoveDossierDocument(documentIds, movedDocumentsRegular, ref newSortingPriority, finalDocuments, ref isInserted);
                }
                if (documents.HasItem())
                {
                    foreach (var document in documents)
                    {
                        if ((headerId.HasValue && headerId.Value == -1) || !headerId.HasValue)
                        {
                            if (!isInserted)
                            {
                                MoveDossierDocument(documentIds, movedDocumentsRegular, ref newSortingPriority, finalDocuments, ref isInserted);
                            }
                            newSortingPriority++;
                            document.SortingPrio = newSortingPriority;
                            finalDocuments.Add(document);
                        }
                        else
                        {
                            newSortingPriority++;
                            document.SortingPrio = newSortingPriority;
                            finalDocuments.Add(document);
                            if (document.DossierHeaderID.HasValue && document.ID == headerId.Value)
                            {
                                MoveDossierDocument(documentIds, movedDocumentsRegular, ref newSortingPriority, finalDocuments, ref isInserted);
                            }
                        }
                    }
                    UpdateDossierSortingPriority(finalDocuments);
                }
                if (isUpdateLastChangeDate)
                {
                    _dossierRepository.UpdateDossierLastChangeDate(dossierId);
                }
            }
        }

        /// <summary>
        /// Parses the dossier documents.
        /// </summary>
        /// <param name="dossierDocument">The dossier document.</param>
        /// <returns>
        /// Returns the dossier documents.
        /// </returns>
        private static ICollection<DossierDoc> ParseDossierDocuments(DataSet dossierDocument)
        {
            var documents = new List<DossierDoc>();
            if (dossierDocument != null && dossierDocument.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow item in dossierDocument.Tables[0].Rows)
                {
                    var document = new DossierDoc
                    {
                        ID = item.Field<long>("ID"),
                        DocumentID = item.Field<string>("DocumentID"),
                        DossierHeaderID = item.Field<long?>("DossierHeaderID"),
                        SortingPrio = item.Field<int?>("SortingPrio")
                    };
                    documents.Add(document);
                }
            }
            return documents;
        }

        /// <summary>
        /// Moves the dossier document.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="movedDocsRegularTable">The moved docs regular table.</param>
        /// <param name="newSortingPriority">The new sorting priority.</param>
        /// <param name="dtFinal">The dt final.</param>
        /// <param name="isInserted">if set to <c>true</c> is inserted.</param>
        private static void MoveDossierDocument(ICollection<string> documentIds, ICollection<DossierDoc> movedDocsRegularTable, ref int newSortingPriority, ICollection<DossierDoc> dtFinal, ref bool isInserted)
        {
            foreach (var documentId in documentIds)
            {
                var data = movedDocsRegularTable.FirstOrDefault(x => documentId.Equals(x.DocumentID));
                if (data != null)
                {
                    newSortingPriority += 1;
                    data.SortingPrio = newSortingPriority;
                    dtFinal.Add(data);
                    isInserted = true;
                }
            }
        }

        /// <summary>
        /// Refines the documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>Filter catalog type document's based on searchType parameter</returns>
        private static ICollection<Model.BusinessModel.SearchV2.Document> RefineDocuments(ICollection<Model.BusinessModel.SearchV2.Document> documents, string searchType)
        {
            return string.Equals(searchType, Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase) ? documents.ToList() : documents.Where(x => !string.Equals(x.ResultDocumentType, ResultDocumentType.Catalog, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        /// <summary>
        /// Updates the dossier sorting priority.
        /// </summary>
        /// <param name="finalDocuments">The final documents.</param>
        private void UpdateDossierSortingPriority(ICollection<DossierDoc> finalDocuments)
        {
            if (finalDocuments.HasItem())
            {
                var maxBatchLimit = finalDocuments.Count > 1000 ? 100 : 50;
                var bunchDocuments = new List<DossierDoc>();
                foreach (var document in finalDocuments)
                {
                    bunchDocuments.Add(document);
                    if (bunchDocuments.Count == maxBatchLimit)
                    {
                        _dossierDocRepository.UpdateDossierSortingPriority(bunchDocuments);
                        bunchDocuments.Clear();
                    }
                }
                if (bunchDocuments.HasItem())
                {
                    _dossierDocRepository.UpdateDossierSortingPriority(bunchDocuments);
                }
            }
        }

        #endregion
    }
}
