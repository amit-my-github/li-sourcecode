using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier management class.
    /// </summary>
    public class DossierManagement : BusinessBase, IDossierManagement
    {
        #region Member variables

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        /// <summary>
        /// The dossier management unit of work
        /// </summary>
        private readonly IDossierManagementUnitOfWork _dossierManagementUnitOfWork;

        /// <summary>
        /// The dossier note XML generator
        /// </summary>
        private readonly IDossierNoteXmlGenerator _dossierNoteXmlGenerator;

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        /// <summary>
        /// The dossier feature assistant
        /// </summary>
        private readonly IDossierFeatureAssistant _dossierFeatureAssistant;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        /// <param name="dossierNoteXmlGenerator">The dossier note XML generator.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="dossierFeatureAssistant">The dossier feature assistant.</param>
        /// <param name="dossierManagementUnitOfWork">The dossier management unit of work.</param>
        public DossierManagement(string subSiteCode, ISubSiteInformation subSiteInformation, IDossierLogger dossierLogger, IDossierNoteXmlGenerator dossierNoteXmlGenerator, IIndexer indexer, IDossierFeatureAssistant dossierFeatureAssistant, IDossierManagementUnitOfWork dossierManagementUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _dossierLogger = dossierLogger;
            _dossierManagementUnitOfWork = dossierManagementUnitOfWork;
            _dossierNoteXmlGenerator = dossierNoteXmlGenerator;
            _indexer = indexer;
            _dossierFeatureAssistant = dossierFeatureAssistant;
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
            _dossierLogger.SubSiteCode = subSiteCode;
            _dossierNoteXmlGenerator.SubSiteCode = subSiteCode;
            _indexer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierLogger.UiCultureCode = uiCultureCode;
            _dossierNoteXmlGenerator.UiCultureCode = uiCultureCode;
            _indexer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Updates the dossier.
        /// </summary>
        /// <param name="changeDossierRequest">The change dossier request.</param>
        /// <returns>Returns the result status.</returns>
        public string UpdateDossier(ChangeDossierRequest changeDossierRequest)
        {
            if (changeDossierRequest == null)
            {
                return ResponseStatus.NoAccess;
            }
            if (_dossierFeatureAssistant.AuthorizeDossierAccess(changeDossierRequest.UserId, new List<long> { changeDossierRequest.DossierId }, DossierAuthorizationMode.WriteAccess))
            {
                var dossierRequestData = Mapper.Map<ChangeDossierRequest, Data.Entity.Dossier>(changeDossierRequest);
                dossierRequestData.DossierType = _dossierManagementUnitOfWork.DossierRepository.GetDossierType(dossierRequestData.ID);
                if (!_dossierManagementUnitOfWork.DossierRepository.UpdateDossier(dossierRequestData))
                {
                    return ResponseStatus.NotFound;
                }
                _dossierFeatureAssistant.AddUnpinnedDossierOnHomepage(changeDossierRequest);
                return ResponseStatus.Success;
            }
            return ResponseStatus.NoAccess;
        }

        /// <summary>
        /// Validates the dossier or create new dossier
        /// </summary>
        /// <param name="shareViaLinkRequest">The share via link request.</param>
        /// <returns>
        /// Returns ShareViaLink Response contains valid DossierId and Status
        /// </returns>
        public ShareViaLinkResponse SaveContentInDossier(ShareViaLinkRequest shareViaLinkRequest)
        {
            long dossierId = 0;
            if (shareViaLinkRequest != null && !shareViaLinkRequest.SelectDossier)
            {
                if (shareViaLinkRequest.DossierId == 0) { return new ShareViaLinkResponse { Status = ResponseStatus.Invalid }; }
                if (shareViaLinkRequest.DossierId.HasValue && !_dossierFeatureAssistant.AuthorizeDossierAccess(shareViaLinkRequest.UserId, new List<long> { Convert.ToInt64(shareViaLinkRequest.DossierId, CultureInfo.InvariantCulture) }, DossierAuthorizationMode.WriteAccess))
                {
                    return new ShareViaLinkResponse { Status = ResponseStatus.Invalid };
                }
                var shareRequestData = Mapper.Map<ShareViaLinkRequest, Data.Entity.Dossier>(shareViaLinkRequest);
                dossierId = _dossierManagementUnitOfWork.DossierRepository.GetDossierByNameOrId(shareRequestData);
                if (dossierId > 0)
                {
                    _dossierFeatureAssistant.AddUnpinnedDossierOnHomepage(new ChangeDossierRequest { UserId = shareViaLinkRequest.UserId, DossierId = dossierId, OwnerId = shareViaLinkRequest.UserId });
                    _dossierLogger.LogCampaignEvent(shareViaLinkRequest);
                    return new ShareViaLinkResponse { DossierId = dossierId, Status = ResponseStatus.Success };
                }
                if (_dossierManagementUnitOfWork.DossierRepository.TotalDossiersByUserId(shareViaLinkRequest.UserId) >= ConfigurationParameter.MaxAllowedDossiers) { return new ShareViaLinkResponse { Status = ResponseStatus.MaxDossiersReached }; }
                var dossierRequestData = Mapper.Map<DossierRequest, Data.Entity.Dossier>(DossierRequestData(shareViaLinkRequest.Dossier, shareViaLinkRequest.UserId));
                dossierRequestData.SiteID = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                dossierRequestData.LastChangedDate = DateTime.Now;
                dossierRequestData.SendNotification = false;
                dossierRequestData.Type = dossierRequestData.NewsletterDistributionListType = SharingTypes.Private;
                dossierId = _dossierManagementUnitOfWork.DossierRepository.CreateNewDossier(dossierRequestData);
                _dossierFeatureAssistant.AddUnpinnedDossierOnHomepage(new ChangeDossierRequest { UserId = shareViaLinkRequest.UserId, DossierId = dossierId, OwnerId = shareViaLinkRequest.UserId });
                _dossierLogger.LogDossierCreated(Convert.ToInt32(dossierId), shareViaLinkRequest.CompanyId, shareViaLinkRequest.UserId, dossierRequestData.DossierType);
            }
            _dossierLogger.LogCampaignEvent(shareViaLinkRequest);
            return new ShareViaLinkResponse { DossierId = dossierId, Status = ResponseStatus.Success };
        }

        /// <summary>
        /// Creates the dossier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// return create dossier response object
        /// </returns>
        public CreateDossierResponse CreateDossier(DossierRequest request)
        {
            return request == null ? null : CreateEmptyDossier(request);
        }

        /// <summary>
        /// Updates the shared dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the status.</returns>
        public string UpdateShareDossier(int userId, long dossierId)
        {
            if (!_dossierFeatureAssistant.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.Access))
            {
                return ResponseStatus.NoAccess;
            }
            _dossierManagementUnitOfWork.SharedDossierRepository.AddSharedDossier(userId, dossierId);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Deletes the dossier document.
        /// </summary>
        /// <param name="deleteDocumentRequest">The delete document request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string DeleteDossierDocument(DeleteDocumentRequest deleteDocumentRequest)
        {
            if (deleteDocumentRequest != null)
            {
                if (!_dossierFeatureAssistant.AuthorizeDossierAccess(deleteDocumentRequest.UserId, new List<long> { deleteDocumentRequest.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    return ResponseStatus.NoAccess;
                }
                _dossierManagementUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _dossierManagementUnitOfWork.DossierDocTagRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);

                var documentTypes = new List<string> { DossierDocumentType.General, DossierDocumentType.Source, DossierDocumentType.Catalog };
                var deleteDossierDocumentIds = deleteDocumentRequest.DossierDocuments.Where(x => string.IsNullOrWhiteSpace(x.DocumentType) || documentTypes.ContainsWithoutCase(x.DocumentType)).Select(x => x.DocumentId).ToList();
                var deleteDossierNoteIds = deleteDocumentRequest.DossierDocuments.Where(x => string.Equals(x.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase)).Select(x => x.DocumentId).ToList();
                var documentIdsToDelete = new List<string>();
                var solrDocumentIds = new List<string>();
                var attachedNotesToDelete = new List<long>();
                var detachedNoteIdsToDelete = new List<long>();
                var detachedNoteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetDetachedNoteData(deleteDocumentRequest.UserId, deleteDocumentRequest.DossierId, deleteDossierNoteIds);
                var attachedNoteData = _dossierManagementUnitOfWork.DossierDocRepository.GetAttachedNoteDetail(deleteDocumentRequest.DossierId, deleteDossierDocumentIds);
                DeleteDossierDetachedNotes(detachedNoteData, detachedNoteIdsToDelete, solrDocumentIds);
                foreach (var documents in deleteDocumentRequest.DossierDocuments)
                {
                    if (string.Equals(documents.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase))
                    {
                        DeleteDossierDetachedNotes(detachedNoteData, documents, detachedNoteIdsToDelete, solrDocumentIds);
                    }
                    else
                    {
                        documentIdsToDelete.Add(documents.DocumentId);
                        DeleteDossierDocuments(attachedNoteData, documents, solrDocumentIds, attachedNotesToDelete);
                    }
                }
                if (detachedNoteIdsToDelete.Count > 0)
                {
                    DeleteDossierNote(detachedNoteIdsToDelete, deleteDocumentRequest.DossierId);
                }
                if (attachedNotesToDelete.Count > 0)
                {
                    _dossierManagementUnitOfWork.DocumentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(attachedNotesToDelete);
                    _dossierManagementUnitOfWork.DossierNoteRepository.DeleteByIds(attachedNotesToDelete);
                }
                if (documentIdsToDelete.Count > 0)
                {
                    _dossierManagementUnitOfWork.DossierDocTagRepository.DeleteByDocumentIds(documentIdsToDelete, deleteDocumentRequest.DossierId);
                    _dossierManagementUnitOfWork.DossierDocRepository.DeleteByDocumentIds(deleteDocumentRequest.DossierId, documentIdsToDelete);
                }
                _dossierManagementUnitOfWork.DossierRepository.UpdateDossierLastChangeDate(deleteDocumentRequest.DossierId);
                _dossierFeatureAssistant.AddUnpinnedDossierOnHomepage(new ChangeDossierRequest { UserId = deleteDocumentRequest.UserId, DossierId = deleteDocumentRequest.DossierId });
                if (solrDocumentIds.Count > 0)
                {
                    CreateDossierNoteXml(deleteDocumentRequest, solrDocumentIds);
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Validates the dossier creation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// return response status 
        /// </returns>
        private CreateDossierResponse CreateEmptyDossier(DossierRequest request)
        {
            var response = new CreateDossierResponse();
            _dossierManagementUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var totalDossiers = _dossierManagementUnitOfWork.DossierRepository.TotalDossiersByUserId(request.ParentNewsletterId.HasValue && request.NewsletterOwnerId.HasValue ? request.NewsletterOwnerId.Value : request.UserId);
            if (totalDossiers > ConfigurationParameter.MaxAllowedDossiers && request.ParentNewsletterId == null)
            {
                response.Status = ResponseStatus.MaxDossiersReached;
            }

            if (string.IsNullOrWhiteSpace(response.Status))
            {
                var dossier = new Data.Entity.Dossier
                {
                    UserID = request.ParentNewsletterId.HasValue && request.NewsletterOwnerId.HasValue ? request.NewsletterOwnerId.Value : request.UserId,
                    Name = request.DossierName,
                    Remarks = !string.IsNullOrWhiteSpace(request.DossierRemarks) ? request.DossierRemarks : string.Empty,
                    SiteID = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    ParentNewsletterId = request.ParentNewsletterId,
                    ArchiveCreatedBy = request.ParentNewsletterId.HasValue && request.NewsletterOwnerId.HasValue ? request.UserId : request.NewsletterOwnerId,
                    DossierType = string.Equals(request.DossierType, DossierType.Citation, StringComparison.OrdinalIgnoreCase) ? DossierType.Citation : DossierType.Dossier,
                    IsDefaultNotesDossier = request.IsDefaultNotesDossier,
                    Type = SharingTypes.Private,
                    DateCreated = DateTime.Now,
                    NewsletterDistributionListType = SharingTypes.Private,
                    IsAllowDeletionAfterNewsletterSent = true
                };
                var dossierId = _dossierManagementUnitOfWork.DossierRepository.CreateNewDossier(dossier);
                if (dossierId > 0)
                {
                    response.DossierId = dossierId;
                    _dossierLogger.LogDossierCreated(dossierId, 0, dossier.UserID, dossier.DossierType);
                    _dossierFeatureAssistant.AddUnpinnedDossierOnHomepage(new ChangeDossierRequest
                    {
                        UserId = dossier.UserID,
                        DossierId = response.DossierId
                    });
                    response.Status = ResponseStatus.Success;
                }
            }
            return response;
        }

        /// <summary>
        /// Deletes the dossier documents.
        /// </summary>
        /// <param name="attachedNoteData">The attached note data.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="solrDocumentIds">The solr document ids.</param>
        /// <param name="attachedNotesToDelete">The attached notes to delete.</param>
        private void DeleteDossierDocuments(ICollection<DossierDocDTO> attachedNoteData, DossierDocument documents, ICollection<string> solrDocumentIds, ICollection<long> attachedNotesToDelete)
        {
            if (attachedNoteData != null && attachedNoteData.Count > 0 && documents != null)
            {
                var attachedNotes = attachedNoteData.Where(x => x.DocumentID == documents.DocumentId).ToList();
                if (attachedNotes.Count > 0)
                {
                    attachedNotesToDelete.AddRange(attachedNotes.Where(x => x.DossierNoteID.HasValue).Select(x => x.DossierNoteID.Value).ToList());
                    var documentIds = _dossierManagementUnitOfWork.DossierNoteRepository.GetDocumentIdByDossierDocId(attachedNotes[0].ID);
                    solrDocumentIds.AddRange(documentIds.Where(x => !string.IsNullOrWhiteSpace(x)).ToList());
                }
            }
        }

        /// <summary>
        /// Deletes the dossier detached notes.
        /// </summary>
        /// <param name="detachedNoteData">The detached note data.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="detachedNoteIdsToDelete">The detached note ids to delete.</param>
        /// <param name="solrDocumentIds">The solr document ids.</param>
        private static void DeleteDossierDetachedNotes(ICollection<DossierNoteDTO> detachedNoteData, DossierDocument documents, ICollection<long> detachedNoteIdsToDelete, ICollection<string> solrDocumentIds)
        {
            if (detachedNoteData.Count == 0)
            {
                detachedNoteIdsToDelete.Add(documents.DossierNoteId ?? 0);
                solrDocumentIds.Add(documents.DocumentId);
            }
        }

        /// <summary>
        /// Deletes the dossier detached notes.
        /// </summary>
        /// <param name="detachedNoteData">The detached note data.</param>
        /// <param name="detachedNoteIdsToDelete">The detached note ids to delete.</param>
        /// <param name="solrDocumentIds">The solr document ids.</param>
        private static void DeleteDossierDetachedNotes(ICollection<DossierNoteDTO> detachedNoteData, ICollection<long> detachedNoteIdsToDelete, ICollection<string> solrDocumentIds)
        {
            if (detachedNoteData != null && detachedNoteData.Count > 0)
            {
                foreach (var detachedNote in detachedNoteData)
                {
                    var documentId = detachedNote.DocumentID;
                    if (documentId != null)
                    {
                        detachedNoteIdsToDelete.Add(detachedNote.ID);
                        solrDocumentIds.Add(documentId);
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the dossier note.
        /// </summary>
        /// <param name="noteIdsToRemove">The note identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        private void DeleteDossierNote(ICollection<long> noteIdsToRemove, long dossierId)
        {
            var dossierNoteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetDossierNoteData(dossierId, noteIdsToRemove);
            if (dossierNoteData.HasData())
            {
                var noteIds = dossierNoteData.Tables[0].AsEnumerable().Select(x => x.Field<long>("ID")).ToList();
                if (noteIds.Count > 0)
                {
                    _dossierManagementUnitOfWork.DossierDocTagRepository.DeleteByDossierNoteIds(noteIds, dossierId);
                    _dossierManagementUnitOfWork.DossierDocRepository.DeleteByDossierNoteIds(dossierId, noteIds);
                    _dossierManagementUnitOfWork.DocumentAnnotationRepository.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(noteIds);
                    _dossierManagementUnitOfWork.DossierNoteRepository.DeleteByIds(noteIds);
                }
            }
        }

        /// <summary>
        /// Creates the dossier note XML.
        /// </summary>
        /// <param name="deleteDocumentRequest">The delete document request.</param>
        /// <param name="documentIDs">The document i ds.</param>
        private void CreateDossierNoteXml(DeleteDocumentRequest deleteDocumentRequest, List<string> documentIDs)
        {
            var dossierNoteBatch = new DossierNoteBatch
            {
                ActionType = CrabActionType.Delete,
                CompanyName = _dossierManagementUnitOfWork.CompanyRepository.GetCompanyNameById(deleteDocumentRequest.CompanyId),
                UserId = deleteDocumentRequest.UserId.ToString(CultureInfo.InvariantCulture),
                DeleteDocumentIds = documentIDs
            };
            RemoveDossierNoteFromSolr(dossierNoteBatch);
        }

        /// <summary>
        /// Removes the dossier note from solr.
        /// </summary>
        /// <param name="dossierNoteBatchData">The dossier note batch data.</param>
        private void RemoveDossierNoteFromSolr(DossierNoteBatch dossierNoteBatchData)
        {
            if (dossierNoteBatchData != null)
            {
                var customerName = dossierNoteBatchData.CompanyName;
                var userId = Convert.ToInt32(dossierNoteBatchData.UserId, CultureInfo.InvariantCulture);
                var dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForDeleteDossierNote(dossierNoteBatchData.DeleteDocumentIds);
                _indexer.PostData(dossierNoteXml, CrabActionType.Delete, customerName, userId);
            }
        }

        /// <summary>
        /// Dossiers the request data.
        /// </summary>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the DossierRequestData to create new dossier</returns>
        private static DossierRequest DossierRequestData(string dossierName, int userId)
        {
            return new DossierRequest { UserId = userId, DossierName = string.IsNullOrWhiteSpace(dossierName) ? DefaultDossierName.NoteDossier : dossierName, DossierRemarks = null, DossierType = DossierType.Dossier, NewsletterOwnerId = null, ParentNewsletterId = null, IsDefaultNotesDossier = true };
        }

        #endregion
    }
}