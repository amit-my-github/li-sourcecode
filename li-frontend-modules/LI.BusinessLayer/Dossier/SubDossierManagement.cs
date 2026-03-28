using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Dossier;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using DossierHeader = LI.Core.Database.Tables.DossierHeader;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Sub dossier management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISubDossierManagement" />
    public class SubDossierManagement : BusinessBase, ISubDossierManagement
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The sub dossier unit of work
        /// </summary>
        private readonly ISubDossierUnitOfWork _subDossierUnitOfWork;

        /// <summary>
        /// The sub dossier data structure provider
        /// </summary>
        private readonly ISubDossierDataStructureProvider _subDossierDataStructureProvider;

        /// <summary>
        /// The sub dossier data structure updater
        /// </summary>
        private readonly ISubDossierDataStructureUpdater _subDossierDataStructureUpdater;

        /// <summary>
        /// The sub dossier data structure remover
        /// </summary>
        private readonly ISubDossierDataStructureRemover _subDossierDataStructureRemover;

        /// <summary>
        /// The dossier note XML generator
        /// </summary>
        private readonly IDossierNoteXmlGenerator _dossierNoteXmlGenerator;

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SubDossierManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="subDossierUnitOfWork">The sub dossier unit of work.</param>
        /// <param name="subDossierDataStructureProvider">The sub dossier data structure provider.</param>
        /// <param name="subDossierDataStructureUpdater">The sub dossier data structure updater.</param>
        /// <param name="subDossierDataStructureRemover">The sub dossier data structure remover.</param>
        /// <param name="dossierNoteXmlGenerator">The dossier note XML generator.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public SubDossierManagement(string subSiteCode, IDossierAuthorization dossierAuthorization, ISubDossierUnitOfWork subDossierUnitOfWork, ISubDossierDataStructureProvider subDossierDataStructureProvider, ISubDossierDataStructureUpdater subDossierDataStructureUpdater, ISubDossierDataStructureRemover subDossierDataStructureRemover, IDossierNoteXmlGenerator dossierNoteXmlGenerator, IIndexer indexer, IDossierLogger dossierLogger)
        {
            _dossierAuthorization = dossierAuthorization;
            _subDossierUnitOfWork = subDossierUnitOfWork;
            _subDossierDataStructureProvider = subDossierDataStructureProvider;
            _subDossierDataStructureUpdater = subDossierDataStructureUpdater;
            _subDossierDataStructureRemover = subDossierDataStructureRemover;
            _dossierNoteXmlGenerator = dossierNoteXmlGenerator;
            _indexer = indexer;
            _dossierLogger = dossierLogger;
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
            _subDossierDataStructureProvider.SubSiteCode = subSiteCode;
            _subDossierDataStructureUpdater.SubSiteCode = subSiteCode;
            _subDossierDataStructureRemover.SubSiteCode = subSiteCode;
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _dossierNoteXmlGenerator.SubSiteCode = subSiteCode;
            _indexer.SubSiteCode = subSiteCode;
            _dossierLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _subDossierDataStructureProvider.UiCultureCode = uiCultureCode;
            _subDossierDataStructureUpdater.UiCultureCode = uiCultureCode;
            _subDossierDataStructureRemover.UiCultureCode = uiCultureCode;
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _dossierNoteXmlGenerator.UiCultureCode = uiCultureCode;
            _indexer.UiCultureCode = uiCultureCode;
            _dossierLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Creates the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns sub dossier response.
        /// </returns>
        public CreateSubDossierResponse CreateSubDossier(CreateSubDossierRequest requestData)
        {
            var response = new CreateSubDossierResponse();
            if (requestData != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                var headerName = GetHeaderName(requestData.SubDossierName);
                var dossierData = GetStructuredDossierData(requestData.DossierId);
                var dossierDetails = _subDossierDataStructureProvider.PrepareSubDossierDataStructure(requestData, dossierData, headerName);
                if (dossierDetails.HasItem() && !CheckDuplicateDossier(dossierDetails, headerName))
                {
                    var dossierDocumentId = SaveDossierData(requestData.DossierId, dossierDetails, requestData.UserId);
                    if (dossierDocumentId.HasValue)
                    {
                        response.DossierDocumentId = dossierDocumentId.Value;
                        response.DossierHeaderId = _subDossierUnitOfWork.DossierDocRepository.GetSubDossierId(dossierDocumentId.Value);
                    }
                    response.Status = ResponseStatus.Success;
                }
                else
                {
                    response.Status = ResponseStatus.DuplicateDossierName;
                }
            }
            return response;
        }

        /// <summary>
        /// Moves the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string MoveSubDossier(MoveSubDossierRequest requestData)
        {
            if (requestData != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                var dossierData = GetStructuredDossierData(requestData.DossierId);
                if (dossierData.HasItem() && requestData.DossierDocumentId > 0)
                {
                    var dossierDetails = _subDossierDataStructureUpdater.PrepareSubDossierDataStructure(requestData, dossierData);
                    if (dossierDetails.HasItem())
                    {
                        var headerName = dossierDetails.Where(x => x.DossierDocumentId == requestData.DossierDocumentId).Select(x => x.HeaderName).FirstOrDefault();
                        if (!CheckDuplicateDossier(dossierDetails, headerName))
                        {
                            SaveDossierData(requestData.DossierId, dossierDetails, requestData.UserId);
                            return ResponseStatus.Success;
                        }

                        return ResponseStatus.DuplicateDossierName;
                    }
                }
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Deletes the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string DeleteSubDossier(DeleteSubDossierRequest requestData)
        {
            if (requestData != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                var dossierData = GetStructuredDossierData(requestData.DossierId);
                if (dossierData.HasItem())
                {
                    var dossierDetails = _subDossierDataStructureRemover.PrepareSubDossierDataStructure(requestData, dossierData);
                    if (dossierDetails.HasItem())
                    {
                        SaveDossierData(requestData.DossierId, dossierDetails, requestData.UserId);
                        return ResponseStatus.Success;
                    }
                }
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Renames the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Rename sub dossier response
        /// </returns>
        public RenameSubDossierResponse RenameSubDossier(RenameSubDossierRequest requestData)
        {
            if (requestData != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    return new RenameSubDossierResponse { Status = ResponseStatus.NoAccess };
                }
                var headerName = GetHeaderName(requestData.Name);
                var dossierData = GetStructuredDossierData(requestData.DossierId);
                var dossierHeaderDetails = dossierData.Where(x => x.DossierDocumentId == requestData.DossierDocumentId).Select(x => new { x.Level, x.SortingPriority }).FirstOrDefault();
                if (dossierHeaderDetails != null)
                {
                    var dossierDetail = new DossierData
                    {
                        DossierDocumentId = requestData.DossierDocumentId,
                        Level = dossierHeaderDetails.Level,
                        HeaderName = headerName,
                        SortingPriority = dossierHeaderDetails.SortingPriority
                    };
                    dossierData.Add(dossierDetail);
                    var response = new RenameSubDossierResponse();
                    if (dossierData.HasItem() && requestData.DossierId > 0)
                    {
                        if (!CheckDuplicateDossier(dossierData, headerName) && requestData.DossierDocumentId > 0)
                        {
                            _subDossierUnitOfWork.DossierHeaderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                            _subDossierUnitOfWork.DossierHeaderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                            var dossierHeaderId = _subDossierUnitOfWork.DossierHeaderRepository.GetId(headerName, dossierHeaderDetails.Level) ?? AddDossierHeader(dossierDetail);
                            var oldDossierHeaderId = _subDossierUnitOfWork.DossierDocRepository.GetDossierHeaderId(requestData.DossierDocumentId);
                            if (oldDossierHeaderId.HasValue)
                            {
                                var dossierHeaderAlertMappings = _subDossierUnitOfWork.DossierHeaderAlertMappingRepository.UpdateDossierHeaderId(requestData.DossierId, dossierHeaderId, oldDossierHeaderId.Value);
                                if (dossierHeaderAlertMappings.Count > 0)
                                {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                                    foreach (var mapping in dossierHeaderAlertMappings)
                                    {
                                        _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.LinkAlertToDossier, DossierId = requestData.DossierId, DossierHeaderId = dossierHeaderId, AlertId = mapping.AlertID, UserId = requestData.UserId, Reason = DossierHeaderAlertMappingReason.SubDossierRename });
                                        _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = requestData.DossierId, DossierHeaderId = oldDossierHeaderId.Value, AlertId = mapping.AlertID, UserId = requestData.UserId, Reason = DossierHeaderAlertMappingReason.SubDossierRename });
                                    }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
                                }

                            }
                            UpdateDossierDocument(dossierDetail, dossierHeaderId);
                            response.Status = ResponseStatus.Success;
                            response.Document = GetSubDossierData(requestData.DossierDocumentId);
                            return response;
                        }
                        response.Status = ResponseStatus.DuplicateDossierName;
                    }
                    return response;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the name of the header.
        /// </summary>
        /// <param name="headerName">Name of the header.</param>
        /// <returns>
        /// Returns the name of the header.
        /// </returns>
        private static string GetHeaderName(string headerName) => headerName.Length > DossierHeader.Name ? headerName.Substring(0, DossierHeader.Name) : headerName;

        /// <summary>
        /// Gets the structured dossier data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the structured dossier data.
        /// </returns>
        private ICollection<DossierData> GetStructuredDossierData(long dossierId)
        {
            _subDossierUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierData = _subDossierUnitOfWork.DossierRepository.GetStructuredDossierData(dossierId);
            ICollection<DossierData> dossierDocuments = null;
            if (dossierData?.Tables[0] != null && dossierData.Tables[0].Rows.Count > 0)
            {
                dossierDocuments = Parse(dossierData.Tables[0]);
            }

            return dossierDocuments;
        }

        /// <summary>
        /// Checks the duplicate dossier.
        /// </summary>
        /// <param name="dossierDetails">The dossier details.</param>
        /// <param name="headerName">Name of the header.</param>
        /// <returns>
        /// Returns true if duplicate found else false.
        /// </returns>
        private static bool CheckDuplicateDossier(ICollection<DossierData> dossierDetails, string headerName)
        {
            var dossierData = dossierDetails.Where(x => !string.IsNullOrWhiteSpace(x.HeaderName)).ToList();
            foreach (var dossierDetail in dossierData)
            {
                long parentId = 0;
                var dossierDocumentId = dossierDetail.DossierDocumentId;
                var level = dossierDetail.Level;
                var sortingPriority = dossierDetail.SortingPriority;
                if (level > 1 && dossierDetails.Any(x => x.DossierDocumentId == dossierDocumentId))
                {
                    var previousDossierDocumentIds = dossierDetails.Where(x => x.Level == level - 1 && x.SortingPriority < sortingPriority).OrderByDescending(x => x.SortingPriority).Select(x => x.DossierDocumentId).ToList();
                    if (previousDossierDocumentIds.HasItem())
                    {
                        parentId = previousDossierDocumentIds[0];
                    }
                }
                dossierDetail.ParentId = parentId;
            }
            return dossierDetails.GroupBy(c => new { c.ParentId, c.HeaderName }).Where(c => c.Count() > 1).Any(i => i.Key.HeaderName.Equals(headerName));
        }

        /// <summary>
        /// Saves the dossier data.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierDetails">The dossier details.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns dossier document identifier.
        /// </returns>
        private long? SaveDossierData(long dossierId, ICollection<DossierData> dossierDetails, int userId)
        {
            long? dossierDocumentId = null;
            if (dossierDetails.HasItem())
            {
                var batchCounter = 0;
                var maxBatchSize = dossierDetails.Count > 1000 ? 100 : 50;
                var dossierNotes = new List<DossierDoc>();
                var dossierDocuments = new List<DossierDoc>();
                var deleteSubDossierDocumentIds = new List<string>();
                var deleteSubDossierNoteIds = new List<long>();
                foreach (var dossierDetail in dossierDetails)
                {
                    if (dossierDetail.Level == 0)
                    {
                        if (string.Equals(dossierDetail.Operation, SubDossierOperation.Update, StringComparison.OrdinalIgnoreCase))
                        {
                            if (!string.IsNullOrWhiteSpace(dossierDetail.DocumentType) && string.Equals(dossierDetail.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase))
                            {
                                AddDossierNote(dossierId, dossierDetail, dossierNotes);
                            }
                            else
                            {
                                AddDossierDocument(dossierId, dossierDetail, dossierDocuments);
                            }
                            if (batchCounter == maxBatchSize)
                            {
                                UpdateDossierSortingPriorityByDossierNoteId(dossierNotes);
                                UpdateDossierSortingPriorityByDocumentId(dossierDocuments);
                                batchCounter = 0;
                                dossierNotes.Clear();
                                dossierDocuments.Clear();
                            }
                            batchCounter += 1;
                        }
                        else if (string.Equals(dossierDetail.Operation, SubDossierOperation.Delete, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(dossierDetail.DossierItemId))
                        {
                            AssignDossierItemIdsForGeneralDocuments(dossierDetail, deleteSubDossierDocumentIds, deleteSubDossierNoteIds);
                        }
                    }
                    else if (string.Equals(dossierDetail.Operation, SubDossierOperation.Update, StringComparison.OrdinalIgnoreCase) || string.Equals(dossierDetail.Operation, SubDossierOperation.Create, StringComparison.OrdinalIgnoreCase))
                    {
                        _subDossierUnitOfWork.DossierHeaderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        var dossierHeaderId = _subDossierUnitOfWork.DossierHeaderRepository.GetId(dossierDetail.HeaderName, dossierDetail.Level) ?? AddDossierHeader(dossierDetail);
                        if (string.Equals(dossierDetail.Operation, SubDossierOperation.Update, StringComparison.OrdinalIgnoreCase))
                        {
                            var oldDossierHeaderId = _subDossierUnitOfWork.DossierDocRepository.GetDossierHeaderId(dossierDetail.DossierDocumentId);
                            if (oldDossierHeaderId.HasValue)
                            {
                                var dossierHeaderAlertMappings = _subDossierUnitOfWork.DossierHeaderAlertMappingRepository.UpdateDossierHeaderId(dossierId, dossierHeaderId, oldDossierHeaderId.Value);
                                LogUpdateDossierHeaderId(dossierHeaderAlertMappings, dossierId, dossierHeaderId, oldDossierHeaderId.Value, userId);
                            }

                            UpdateDossierDocument(dossierDetail, dossierHeaderId);
                        }
                        else
                        {
                            dossierDocumentId = AddDossierDocument(dossierId, userId, dossierDetail, dossierHeaderId);
                        }
                    }
                    else if (string.Equals(dossierDetail.Operation, SubDossierOperation.Delete, StringComparison.OrdinalIgnoreCase))//Delete data except normal documents.
                    {
                        _subDossierUnitOfWork.HomepageDossierRepository.DeleteBySubDossierDocId(dossierId, dossierDetail.DossierDocumentId);
                        _subDossierUnitOfWork.HomepageTemplateDossierRepository.DeleteBySubDossierDocId(dossierId, dossierDetail.DossierDocumentId);
                        _subDossierUnitOfWork.DossierDocRepository.DeleteDossierHeaderById(dossierId, dossierDetail.DossierDocumentId);
                        _subDossierUnitOfWork.DossierHeaderAlertMappingRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        var dossierHeaderAlertMappings = _subDossierUnitOfWork.DossierHeaderAlertMappingRepository.DeleteByDossierHeaderId(dossierId, dossierDetail.HeaderName, dossierDetail.Level);
                        LogDeleteByDossierHeaderId(dossierHeaderAlertMappings, dossierId, userId);

                    }
                }

                UpdateDossierSortingPriorityByDossierNoteId(dossierNotes);
                UpdateDossierSortingPriorityByDocumentId(dossierDocuments);
                DeleteGeneralDocuments(dossierId, userId, deleteSubDossierDocumentIds, deleteSubDossierNoteIds);
            }

            return dossierDocumentId;
        }

        /// <summary>
        /// Adds the dossier document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierDetail">The dossier detail.</param>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        /// <returns>
        /// Returns dossier document identifier.
        /// </returns>
        private long? AddDossierDocument(long dossierId, int userId, DossierData dossierDetail, long? dossierHeaderId)
        {
            var dossierDocument = new DossierDoc
            {
                DossierID = dossierId,
                DocAddedDate = DateTime.Now,
                DocType = DossierDocumentType.Header,
                SortingPrio = dossierDetail.SortingPriority,
                DossierHeaderID = dossierHeaderId,
                AddedBy = userId
            };
            return _subDossierUnitOfWork.DossierDocRepository.Add(dossierDocument);
        }

        /// <summary>
        /// Updates the dossier document.
        /// </summary>
        /// <param name="dossierDetail">The dossier detail.</param>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        private void UpdateDossierDocument(DossierData dossierDetail, long? dossierHeaderId)
        {
            var dossierDocument = new DossierDoc
            {
                ID = dossierDetail.DossierDocumentId,
                DossierHeaderID = dossierHeaderId,
                SortingPrio = dossierDetail.SortingPriority
            };
            _subDossierUnitOfWork.DossierDocRepository.UpdateById(dossierDocument);
        }

        /// <summary>
        /// Adds the dossier header.
        /// </summary>
        /// <param name="dossierDetail">The dossier detail.</param>
        /// <returns>
        /// Returns dossier header identifier.
        /// </returns>
        private long? AddDossierHeader(DossierData dossierDetail)
        {
            var dossierHeader = new Data.Entity.DossierHeader
            {
                Name = dossierDetail.HeaderName,
                Level = dossierDetail.Level
            };
            return _subDossierUnitOfWork.DossierHeaderRepository.Add(dossierHeader);
        }

        /// <summary>
        /// Updates the dossier sorting priority by document identifier.
        /// </summary>
        /// <param name="dossierDocuments">The dossier documents.</param>
        private void UpdateDossierSortingPriorityByDocumentId(ICollection<DossierDoc> dossierDocuments)
        {
            if (dossierDocuments.HasItem())
            {
                _subDossierUnitOfWork.DossierDocRepository.UpdateDossierSortingPriorityByDocumentId(dossierDocuments);
            }
        }

        /// <summary>
        /// Updates the dossier sorting priority by dossier note identifier.
        /// </summary>
        /// <param name="dossierNotes">The dossier notes.</param>
        private void UpdateDossierSortingPriorityByDossierNoteId(ICollection<DossierDoc> dossierNotes)
        {
            if (dossierNotes.HasItem())
            {
                _subDossierUnitOfWork.DossierDocRepository.UpdateDossierSortingPriorityByDossierNoteId(dossierNotes);
            }
        }

        /// <summary>
        /// Deletes the general documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="deleteSubDossierDocumentIds">The delete sub dossier document ids.</param>
        /// <param name="deleteSubDossierNoteIds">The delete sub dossier note ids.</param>
        private void DeleteGeneralDocuments(long dossierId, int userId, ICollection<string> deleteSubDossierDocumentIds, ICollection<long> deleteSubDossierNoteIds)
        {
            var isUpdateDossierData = false;
            if (deleteSubDossierDocumentIds.HasItem()) //Delete normal documents with attached notes.
            {
                isUpdateDossierData = true;
                DeleteSubDossierDocuments(dossierId, deleteSubDossierDocumentIds, userId);
            }

            if (deleteSubDossierNoteIds.HasItem()) //Delete detached notes.
            {
                isUpdateDossierData = true;
                DeleteSubDossierDetachedNotes(dossierId, deleteSubDossierNoteIds, userId);
            }

            if (isUpdateDossierData)
            {
                _subDossierUnitOfWork.DossierRepository.UpdateDossierLastChangeDate(dossierId);
            }
        }

        /// <summary>
        /// Assigns the dossier item ids for general documents.
        /// </summary>
        /// <param name="dossierDetail">The dossier detail.</param>
        /// <param name="deleteSubDossierDocumentIds">The delete sub dossier document ids.</param>
        /// <param name="deleteSubDossierNoteIds">The delete sub dossier note ids.</param>
        private static void AssignDossierItemIdsForGeneralDocuments(DossierData dossierDetail, ICollection<string> deleteSubDossierDocumentIds, ICollection<long> deleteSubDossierNoteIds)
        {
            if (dossierDetail.DocumentType == DossierDocumentType.General)
            {
                deleteSubDossierDocumentIds.Add(dossierDetail.DossierItemId);
            }
            if (dossierDetail.DocumentType == DossierDocumentType.Note)
            {
                deleteSubDossierNoteIds.Add(Convert.ToInt64(dossierDetail.DossierItemId, CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Adds the dossier document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierDetail">The dossier detail.</param>
        /// <param name="dossierDocuments">The dossier documents.</param>
        private static void AddDossierDocument(long dossierId, DossierData dossierDetail, ICollection<DossierDoc> dossierDocuments)
        {
            var dossierNote = new DossierDoc
            {
                SortingPrio = dossierDetail.SortingPriority,
                DossierID = dossierId,
                DocumentID = dossierDetail.DossierItemId
            };
            dossierDocuments.Add(dossierNote);
        }

        /// <summary>
        /// Adds the dossier note.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierDetail">The dossier detail.</param>
        /// <param name="dossierNotes">The dossier notes.</param>
        private static void AddDossierNote(long dossierId, DossierData dossierDetail, ICollection<DossierDoc> dossierNotes)
        {
            var dossierNote = new DossierDoc
            {
                SortingPrio = dossierDetail.SortingPriority,
                DossierID = dossierId,
                DossierNoteID = Convert.ToInt64(dossierDetail.DossierItemId, CultureInfo.InvariantCulture)
            };
            dossierNotes.Add(dossierNote);
        }

        /// <summary>
        /// Parses the specified dossier data.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>
        /// Returns dossier documents.
        /// </returns>
        private static ICollection<DossierData> Parse(DataTable dossierData)
        {
            var structuredDossierData = new List<DossierData>();
            if (dossierData != null && dossierData.Rows.Count > 0)
            {
                structuredDossierData.AddRange(from DataRow dataRow in dossierData.Rows select ParseDossierData(dataRow));
            }

            return structuredDossierData;
        }

        /// <summary>
        /// Parses the dossier data.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns Dossier data
        /// </returns>
        private static DossierData ParseDossierData(DataRow row)
        {
            var dossierData = new DossierData
            {
                SortingPriority = row.Field<int>("SortingPriority"),
                HeaderName = row.Field<string>("HeaderName"),
                Level = row.Field<int>("Level"),
                DossierItemId = row.Field<string>("DossierItemId"),
                DocumentType = row.Field<string>("DocumentType"),
                DossierDocumentId = row.Field<long>("DossierDocumentId")
            };
            return dossierData;
        }

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <param name="dossierDocumentId">The dossier document identifier.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        private Model.BusinessModel.Search.Document GetSubDossierData(long dossierDocumentId)
        {
            _subDossierUnitOfWork.DossierHeaderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var subDossierData = _subDossierUnitOfWork.DossierHeaderRepository.GetSubDossierData(dossierDocumentId);

            if (subDossierData.HasData())
            {
                var dossierData = subDossierData.Tables[0].Rows[0];
                var subDossierDocument = new Model.BusinessModel.Search.Document
                {
                    Id = "-1",
                    SubDossierId = dossierData.Field<long>("DossierHeaderID"),
                    DossierDocumentId = dossierData.Field<long>("ID"),
                    Title = dossierData.Field<string>("SubDossierName"),
                    SpecialType = DossierDocumentType.Header
                };
                var newsLetterData = new DossierHeaderData
                {
                    LinkedAlertCount = dossierData.Field<int>("LinkedAlertCount")
                };
                subDossierDocument.NewsletterHeaderData = newsLetterData;
                return subDossierDocument;
            }

            return null;
        }

        /// <summary>
        /// Deletes the sub dossier documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="deleteSubDossierDocumentIds">The delete sub dossier document ids.</param>
        /// <param name="userId">The user identifier.</param>
        private void DeleteSubDossierDocuments(long dossierId, ICollection<string> deleteSubDossierDocumentIds, int userId)
        {
            var solrDocumentIds = new List<string>();
            var deleteAttachedNoteIds = new List<long>();
            if (deleteSubDossierDocumentIds.HasItem())
            {
                var attachedNoteData = _subDossierUnitOfWork.DossierDocRepository.GetAttachedNoteData(dossierId, deleteSubDossierDocumentIds);
                if (attachedNoteData.HasItem())
                {
                    foreach (var deleteSubDossierDocumentId in deleteSubDossierDocumentIds)
                    {
                        var attachedNotes = attachedNoteData.Where(x => x.DocumentID == deleteSubDossierDocumentId).ToList();
                        if (attachedNotes.HasItem())
                        {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                            foreach (var attachedNote in attachedNotes)
                            {
                                if (attachedNote.DossierNoteID.HasValue)
                                {
                                    deleteAttachedNoteIds.Add(attachedNote.DossierNoteID.Value);
                                }
                            }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
                            AssignDeleteIdsForAttachNotes(attachedNotes, solrDocumentIds);
                        }
                    }
                }
            }
            if (deleteAttachedNoteIds.HasItem())
            {
                _subDossierUnitOfWork.DocumentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(deleteAttachedNoteIds);
                _subDossierUnitOfWork.DossierNoteRepository.DeleteByIds(deleteAttachedNoteIds);
            }
            if (deleteSubDossierDocumentIds.HasItem())
            {
                DeleteByDocumentIds(dossierId, deleteSubDossierDocumentIds);
            }
            if (solrDocumentIds.HasItem())
            {
                CrabDossierNote(userId, solrDocumentIds);
            }
        }

        /// <summary>
        /// Deletes the sub dossier detached notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="deleteSubDossierNoteIds">The delete sub dossier note ids.</param>
        /// <param name="userId">The user identifier.</param>
        private void DeleteSubDossierDetachedNotes(long dossierId, ICollection<long> deleteSubDossierNoteIds, int userId)
        {
            var solrDocumentIds = new List<string>();
            var deleteDetachedNoteIds = new List<long>();
            if (deleteSubDossierNoteIds.HasItem())
            {
                _subDossierUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var detachedNoteData = _subDossierUnitOfWork.DossierNoteRepository.GetDetachedNoteData(dossierId, deleteSubDossierNoteIds);
                AssignDeleteIdsForDetachedNotes(deleteDetachedNoteIds, detachedNoteData, solrDocumentIds);
            }
            if (deleteDetachedNoteIds.HasItem())
            {
                DeleteDossierNotes(dossierId, deleteDetachedNoteIds);
            }
            if (solrDocumentIds.HasItem())
            {
                CrabDossierNote(userId, solrDocumentIds);
            }
        }

        /// <summary>
        /// Deletes the dossier notes.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        private void DeleteDossierNotes(long dossierId, ICollection<long> noteIds)
        {
            if (noteIds.HasItem())
            {
                var dossierNoteData = _subDossierUnitOfWork.DossierNoteRepository.GetDossierNoteData(dossierId, noteIds);
                if (dossierNoteData.HasData())
                {
                    var finalNoteIds = dossierNoteData.Tables[0].AsEnumerable().Select(x => x.Field<long>("ID")).ToList();
                    _subDossierUnitOfWork.DossierDocTagRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _subDossierUnitOfWork.DossierDocTagRepository.DeleteByDossierNoteIds(finalNoteIds, dossierId);
                    _subDossierUnitOfWork.DossierDocRepository.DeleteByDossierNoteIds(dossierId, finalNoteIds);
                    _subDossierUnitOfWork.DocumentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(finalNoteIds);
                    _subDossierUnitOfWork.DossierNoteRepository.DeleteByIds(finalNoteIds);
                }
            }
        }

        /// <summary>
        /// Crabs the dossier note.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="solrDocumentIds">The solr document ids.</param>
        private void CrabDossierNote(int userId, ICollection<string> solrDocumentIds)
        {
            var dossierNoteBatch = new DossierNoteBatch
            {
                ActionType = CrabActionType.Delete,
                DeleteDocumentIds = solrDocumentIds.ToList(),
                CompanyName = _subDossierUnitOfWork.AppUserRepository.GetCompanyNameByUser(userId),
                UserId = Convert.ToString(userId, CultureInfo.InvariantCulture)
            };
            CrabDossierNote(dossierNoteBatch);
        }

        /// <summary>
        /// Crabs the dossier note.
        /// </summary>
        /// <param name="dossierNoteBatch">The dossier note batch.</param>
        private void CrabDossierNote(DossierNoteBatch dossierNoteBatch)
        {
            if (dossierNoteBatch != null)
            {
                var customerName = dossierNoteBatch.CompanyName;
                var userId = dossierNoteBatch.UserId;
                var dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForDeleteDossierNote(dossierNoteBatch.DeleteDocumentIds);
                _indexer.PostData(dossierNoteXml, CrabActionType.Delete, customerName, Convert.ToInt32(userId, CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Delete by document ids.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="deleteDocumentIds">The delete document ids.</param>
        private void DeleteByDocumentIds(long dossierId, ICollection<string> deleteDocumentIds)
        {
            _subDossierUnitOfWork.DossierDocTagRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            const int batchSize = 1000;
            if (deleteDocumentIds.Count > batchSize)
            {
                var numberOfLists = deleteDocumentIds.Count / batchSize;
                for (var i = 0; i <= numberOfLists; i++)
                {
                    var documentIds = deleteDocumentIds.Skip(i * batchSize).Take(batchSize).ToList();
                    _subDossierUnitOfWork.DossierDocTagRepository.DeleteByDocumentIds(documentIds, dossierId);
                }
            }
            else
            {
                _subDossierUnitOfWork.DossierDocTagRepository.DeleteByDocumentIds(deleteDocumentIds, dossierId);
            }
            _subDossierUnitOfWork.DossierDocRepository.DeleteByDocumentIds(dossierId, deleteDocumentIds);
        }

        /// <summary>
        /// Assigns the delete ids for detached notes.
        /// </summary>
        /// <param name="deleteDetachedNoteIds">The delete detached note ids.</param>
        /// <param name="detachNote">The detach note.</param>
        /// <param name="solrDocumentIds">The solr document ids.</param>
        private static void AssignDeleteIdsForDetachedNotes(ICollection<long> deleteDetachedNoteIds, DataSet detachNote, ICollection<string> solrDocumentIds)
        {
            if (detachNote.HasData())
            {
                foreach (DataRow item in detachNote.Tables[0].Rows)
                {
                    deleteDetachedNoteIds.Add(item.Field<long>("NoteId"));
                    if (!string.IsNullOrWhiteSpace(item.Field<string>("NoteDocId")))
                    {
                        solrDocumentIds.Add(item.Field<string>("NoteDocId"));
                    }
                }
            }
        }

        /// <summary>
        /// Assigns the delete ids for attach notes.
        /// </summary>
        /// <param name="attachedNotes">The attached notes.</param>
        /// <param name="solrDocumentIds">The solr document ids.</param>
        private void AssignDeleteIdsForAttachNotes(ICollection<DossierDocDTO> attachedNotes, ICollection<string> solrDocumentIds)
        {
            var noteDocumentIds = _subDossierUnitOfWork.DossierNoteRepository.GetDocumentIdsByDossierDocId(attachedNotes.ElementAt(0).ID).ToList();
            foreach (var noteDocumentId in noteDocumentIds)
            {
                if (!string.IsNullOrWhiteSpace(noteDocumentId))
                {
                    solrDocumentIds.AddRange(noteDocumentIds);
                }
            }
        }

        private void LogUpdateDossierHeaderId(ICollection<DossierHeaderAlertMappingDTO> dossierHeaderAlertMappings, long dossierId, long? dossierHeaderId, long oldDossierHeaderId, int userId)
        {
            if (dossierHeaderAlertMappings.Count > 0)
            {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                foreach (var mapping in dossierHeaderAlertMappings)
                {
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.LinkAlertToDossier, DossierId = dossierId, DossierHeaderId = dossierHeaderId, AlertId = mapping.AlertID, UserId = userId, Reason = DossierHeaderAlertMappingReason.ModifySubDossier });
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = dossierId, DossierHeaderId = oldDossierHeaderId, AlertId = mapping.AlertID, UserId = userId, Reason = DossierHeaderAlertMappingReason.ModifySubDossier });
                }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
            }
        }

        /// <summary>
        /// Logs the delete by dossier header identifier.
        /// </summary>
        /// <param name="dossierHeaderAlertMappings">The dossier header alert mappings.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void LogDeleteByDossierHeaderId(ICollection<DossierHeaderAlertMappingDTO> dossierHeaderAlertMappings, long dossierId, int userId)
        {
            if (dossierHeaderAlertMappings.Count > 0)
            {
                foreach (var mapping in dossierHeaderAlertMappings)
                {
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = dossierId, DossierHeaderId = mapping.DossierHeaderID, AlertId = mapping.AlertID, UserId = userId, Reason = DossierHeaderAlertMappingReason.MappedSubDossierDeleted });
                }
            }
        }

        #endregion

    }
}
