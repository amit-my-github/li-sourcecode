using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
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
    ///  Dossier filler class.
    /// </summary>
    public class DossierFiller : BusinessBase, IDossierFiller
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier document provider
        /// </summary>
        private readonly IDossierDocumentProvider _dossierDocumentProvider;

        /// <summary>
        /// The dossier feature assistant
        /// </summary>
        private readonly IDossierFeatureAssistant _dossierFeatureAssistant;

        /// <summary>
        /// The dossier management unit of work
        /// </summary>
        private readonly IDossierManagementUnitOfWork _dossierManagementUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierFiller" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierDocumentProvider">The dossier document provider.</param>
        /// <param name="dossierFeatureAssistant">The dossier feature assistant.</param>
        /// <param name="dossierManagementUnitOfWork">The dossier management unit of work.</param>
        public DossierFiller(string subSiteCode, IDossierAuthorization dossierAuthorization, IDossierDocumentProvider dossierDocumentProvider, IDossierFeatureAssistant dossierFeatureAssistant, IDossierManagementUnitOfWork dossierManagementUnitOfWork)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierDocumentProvider = dossierDocumentProvider;
            _dossierFeatureAssistant = dossierFeatureAssistant;
            _dossierManagementUnitOfWork = dossierManagementUnitOfWork;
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
            _dossierDocumentProvider.SubSiteCode = subSiteCode;
            _dossierFeatureAssistant.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _dossierDocumentProvider.UiCultureCode = uiCultureCode;
            _dossierFeatureAssistant.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Adds the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return the response
        /// </returns>
        public AddDocumentInDossierResponse Add(SaveDocumentInDossierRequest request)
        {
            var response = new AddDocumentInDossierResponse();
            if (request != null)
            {
                var existingCount = 0;
                if (request.DossierId > 0 && !_dossierAuthorization.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId ?? 0 }, DossierAuthorizationMode.Access))
                {
                    response.Status = ResponseStatus.NoAccess;
                    response.DossierId = request.DossierId;
                    return response;
                }
                int newCount;
                if (!request.DossierId.HasValue || request.DossierId.Value <= 0)
                {
                    if (_dossierManagementUnitOfWork.DossierRepository.GetDossierCountByUserId(request.UserId) >= ConfigurationParameter.MaxAllowedDossiers)
                    {
                        response.Status = ResponseStatus.MaxDossiersReached;
                        response.DossierId = request.DossierId;
                        return response;
                    }
                    newCount = request.DossierDocuments.Count;
                }
                else
                {
                    existingCount = _dossierManagementUnitOfWork.DossierDocRepository.GetDossierDocumentCount(request.DossierId.Value);
                    newCount = _dossierDocumentProvider.GetNewDocumentCount(request.DossierDocuments, request.DossierId ?? 0);
                }
                response.Status = existingCount + newCount > ConfigurationParameter.MaxDossierDocuments ? ResponseStatus.MaxDocumentsReached : ProcessData(request);
                response.DossierId = request.DossierId;
                return response;
            }

            response.Status = ResponseStatus.Invalid;
            return response;
        }

        /// <summary>
        /// Processes the data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the status</returns>
        private string ProcessData(SaveDocumentInDossierRequest request)
        {
            var count = 1;
            var documents = new Stack<string>();
            var isSourceNotSaved = false;
            var lastDocument = request.DossierDocuments[request.DossierDocuments.Count - 1];
            var duplicateDocuments = new List<string>();
            var isAdd = !request.DossierId.HasValue || request.DossierId.Value <= 0;
            var dossierNoteDataBatches = new List<DossierNoteBatch>();
            foreach (var document in request.DossierDocuments)
            {
                if (string.Equals(document.DocumentType, DossierDocumentType.Source, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(document.DocumentId))
                {
                    isSourceNotSaved = true;
                    continue;
                }
                var documentType = !string.IsNullOrWhiteSpace(document.DocumentType) ? document.DocumentType : DossierDocumentType.General;
                var attachedNoteIds = GetAttachedNotes(request, documentType, document.DocumentId);
                var noteIds = FillNoteId(attachedNoteIds, documentType, document.DossierNoteId ?? 0);
                var isNoteAttached = IsAttachedNote(attachedNoteIds);
                var existDossierDocumentId = !isAdd ? GetExistingDocumentId(request, document) : 0;
                if (existDossierDocumentId > 0)
                {
                    if (request.DossierDocuments.Count == 1)
                    {
                        return CheckDocumentIsDuplicate(existDossierDocumentId, request); //single document and which is duplicated
                    }
                    duplicateDocuments.Add(document.DocumentId);
                }
                else
                {
                    var sortingPriority = isAdd ? count : _dossierDocumentProvider.GetMinSortingPriority(request.DossierId.Value);
                    var dossierData = SetRequestData(request, noteIds, document.DocumentId, documentType, sortingPriority, isNoteAttached);
                    var dossierNoteData = new List<DossierNote>();
                    long insertedDossierDocumentId = 0;
                    if ((!request.DossierId.HasValue || request.DossierId.Value <= 0) && count == 1)
                    {
                        dossierData.DossierName = request.DossierName;
                        dossierData.DossierRemarks = request.DossierRemarks;
                        dossierData.InternalDossierType = request.DossierType;
                        var data = _dossierDocumentProvider.SaveDossierDocument(dossierData, false, dossierNoteData, null, null);
                        if (data != null)
                        {
                            dossierNoteData = data.Item1 as List<DossierNote>;
                            insertedDossierDocumentId = data.Item2;
                        }
                        request.DossierId = dossierData.DossierId;
                    }
                    else
                    {
                        if (request.DossierId != null) dossierData.DossierId = request.DossierId.Value;
                        var data = _dossierDocumentProvider.SaveDossierDocument(dossierData, true, dossierNoteData, lastDocument != null && lastDocument.DocumentId == document.DocumentId ? request.SubDossierDocumentId : null, documents);
                        if (data != null)
                        {
                            dossierNoteData = data.Item1 as List<DossierNote>;
                            insertedDossierDocumentId = data.Item2;
                        }
                    }
                    UpdateLastChangeDate(request, count);
                    // attached note to the document while saving document to dossier
                    _dossierDocumentProvider.SaveNoteWhileSavingDocumentInDossier(insertedDossierDocumentId, request);
                    dossierNoteDataBatches.AddRange(GetDossierNoteBatch(request, dossierNoteData, dossierData.UserId));
                    count += 1;
                }
            }
            CallCrabDossierNoteAndAddUnpinnedDossierOnHomepage(dossierNoteDataBatches, request);
            if (!isAdd && duplicateDocuments.Count > 0 && request.DossierDocuments.Count > 1)
            {
                return ResponseStatus.DuplicateDocumentAllowed; // more than one documents to be saved and has some/all duplicated
            }
            return isSourceNotSaved ? ResponseStatus.Invalid : ResponseStatus.Success;
        }

        /// <summary>
        /// Fills the note identifier.
        /// </summary>
        /// <param name="attachedNoteIds">The attached note ids.</param>
        /// <param name="documentType">Type of the document.</param>
        /// <param name="dossierNoteId">The dossier note identifier.</param>
        /// <returns>Return noteId</returns>
        private static ICollection<long> FillNoteId(ICollection<long> attachedNoteIds, string documentType, long dossierNoteId)
        {
            var noteIds = new List<long>();
            if (attachedNoteIds != null && attachedNoteIds.Count > 0)
            {
                noteIds.AddRange(attachedNoteIds);
            }
            if (string.Equals(documentType, DossierDocumentType.Note, StringComparison.Ordinal))
            {
                noteIds.Add(dossierNoteId);
            }
            return noteIds;
        }

        /// <summary>
        /// Determines whether is attached note.
        /// </summary>
        /// <param name="attachedNoteIds">The attached note ids.</param>
        /// <returns>
        ///   true ,if is attached note, otherwise, false.
        /// </returns>
        private static bool IsAttachedNote(ICollection<long> attachedNoteIds)
        {
            return attachedNoteIds != null && attachedNoteIds.Count > 0;
        }

        /// <summary>
        /// Updates the last change date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="count">The count.</param>
        private void UpdateLastChangeDate(SaveDocumentInDossierRequest request, int count)
        {
            if (request.DossierId.HasValue && request.DossierId.Value > 0 && count == 1)
            {
                _dossierManagementUnitOfWork.DossierRepository.UpdateDossierLastChangeDate(request.DossierId.Value);
            }
        }

        /// <summary>
        /// Sets the request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="noteIds">The note identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="docType">Type of the document.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        /// <param name="isNoteAttached">if set to <c>true</c> [is note attached].</param>
        /// <returns>Return requested data</returns>
        private static DossierDocumentSaveRequest SetRequestData(SaveDocumentInDossierRequest request, ICollection<long> noteIds, string documentId, string docType, int sortingPriority, bool isNoteAttached)
        {
            var dossierData = new DossierDocumentSaveRequest();
            {
                dossierData.UserId = request.UserId;
                if (!string.Equals(docType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase))
                {
                    dossierData.DocumentId = documentId; // NOT a detached note or uploaded document
                }
                dossierData.DossierRemarks = string.Empty;
                dossierData.DossierId = request.DossierId ?? 0;
                dossierData.DocumentType = DossierDocumentType.General;
                dossierData.SortingPriority = sortingPriority;
                if (string.Equals(docType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase) && noteIds != null && noteIds.Count > 0)
                {
                    dossierData.DocumentType = DossierDocumentType.Note;
                    dossierData.DossierNoteId = noteIds.First();
                }
                else if (string.Equals(docType, DossierDocumentType.Source, StringComparison.OrdinalIgnoreCase))
                {
                    dossierData.DocumentType = DossierDocumentType.Source;
                }
                else if (string.Equals(docType, DossierDocumentType.Catalog, StringComparison.OrdinalIgnoreCase))
                {
                    dossierData.DocumentType = DossierDocumentType.Catalog;
                }
                if (isNoteAttached)
                {
                    dossierData.AttachedNoteIds.AddRange(noteIds); // Document with attached note
                }
            }
            return dossierData;
        }

        /// <summary>
        /// Checks the is attached note.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="docType">Type of the document.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Return check is attached note or not</returns>
        private ICollection<long> GetAttachedNotes(SaveDocumentInDossierRequest request, string docType, string documentId)
        {
            var noteData = GetNoteData(request);
            var attachedNoteData = new List<long>();
            if (!string.Equals(docType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase) && noteData.HasData())
            {
                DataRow[] noteRows = null;
                var documentTypes = new List<string> { DossierDocumentType.General, DossierDocumentType.Source, DossierDocumentType.Catalog };
                if (documentTypes.ContainsWithoutCase(docType))
                {
                    noteRows = noteData.Tables[0].Select("DocumentID = '" + documentId + "'");
                }
                if (noteRows != null && noteRows.Length > 0)
                {
                    foreach (var dataRow in noteRows)
                    {
                        if (dataRow["ID"] != DBNull.Value)
                        {
                            attachedNoteData.Add(Convert.ToInt64(dataRow["ID"], CultureInfo.InvariantCulture));
                        }
                    }
                }
            }
            return attachedNoteData;
        }

        /// <summary>
        /// Gets the dossier note batch.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="dossierNoteData">The dossier note data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return dossier batch data</returns>
        private ICollection<DossierNoteBatch> GetDossierNoteBatch(SaveDocumentInDossierRequest request, ICollection<DossierNote> dossierNoteData, int userId)
        {
            var dossierNoteDataBatches = new List<DossierNoteBatch>();
            if (dossierNoteData.Count > 0)
            {
                _dossierManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userEmailData = _dossierManagementUnitOfWork.AppUserRepository.GetUserEmailAddress(Convert.ToString(userId, CultureInfo.InvariantCulture));
                foreach (var dossNoteItem in dossierNoteData)
                {
                    if (!string.IsNullOrWhiteSpace(dossNoteItem.Title))
                    {
                        var dossierNotDataBatch = new DossierNoteBatch
                        {
                            ActionType = Convert.ToString(CrabActionType.Upload, CultureInfo.InvariantCulture),
                            CompanyId = Convert.ToString(request.CompanyId, CultureInfo.InvariantCulture),
                            UserId = Convert.ToString(dossNoteItem.UserID, CultureInfo.InvariantCulture),
                            UserEmail = userEmailData.HasData() ? userEmailData.Tables[0].Rows[0].Field<string>("Email") : string.Empty,
                            DossierId = Convert.ToString(request.DossierId ?? 0, CultureInfo.InvariantCulture),
                            IsPublic = dossNoteItem.IsPublic,
                            UuId = dossNoteItem.Uuid,
                            NoteTitle = dossNoteItem.Title,
                            NoteText = dossNoteItem.Text,
                            NoteId = dossNoteItem.ID,
                            CompanyName = _dossierManagementUnitOfWork.CompanyRepository.GetCompanyNameById(request.CompanyId)
                        };
                        dossierNoteDataBatches.Add(dossierNotDataBatch);
                    }
                }
            }
            return dossierNoteDataBatches;
        }

        /// <summary>
        /// Gets the existing document identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="document">The document.</param>
        /// <returns>Return existing document id</returns>
        private long GetExistingDocumentId(SaveDocumentInDossierRequest request, DossierDocument document)
        {
            long existDossierDocumentId = 0;
            var existingDossierDocuments = GetExistingDossierDocuments(request);
            var existingDossierNotes = GeExistingDossierNotes(request);
            if (string.Equals(document.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase) && existingDossierNotes.HasItem())
            {
                existDossierDocumentId = existingDossierNotes.Where(item => item.DossierNoteID.Equals(document.DossierNoteId)).Select(item => item.ID).FirstOrDefault();
            }
            else if (existingDossierDocuments.HasItem())
            {
                existDossierDocumentId = existingDossierDocuments.Where(item => item.DocumentID.Equals(document.DocumentId)).Select(item => item.ID).FirstOrDefault();
            }
            return existDossierDocumentId;
        }

        /// <summary>
        /// Checks the document is duplicate.
        /// </summary>
        /// <param name="existDossierDocumentId">The exist dossier document identifier.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return true if document is duplicate otherwise return false</returns>
        private string CheckDocumentIsDuplicate(long existDossierDocumentId, SaveDocumentInDossierRequest request)
        {
            var saveNoteResponse = _dossierDocumentProvider.SaveNoteWhileSavingDocumentInDossier(existDossierDocumentId, request);
            return !string.IsNullOrWhiteSpace(saveNoteResponse) && string.Equals(saveNoteResponse, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                ? ResponseStatus.DocumentExistButNoteAttached
                : ResponseStatus.DuplicateDocumentNotAllowed;
        }

        /// <summary>
        /// Calls the crab dossier note and add unpinned dossier on homepage.
        /// </summary>
        /// <param name="dossierNoteDataBatches">The dossier note data batches.</param>
        /// <param name="request">The request.</param>
        private void CallCrabDossierNoteAndAddUnpinnedDossierOnHomepage(ICollection<DossierNoteBatch> dossierNoteDataBatches, SaveDocumentInDossierRequest request)
        {
            _dossierFeatureAssistant.AddUnpinnedDossierOnHomepage(new ChangeDossierRequest { UserId = request.UserId, DossierId = request.DossierId ?? 0, SubDossierDocId = request.SubDossierDocumentId });
            if (dossierNoteDataBatches != null && dossierNoteDataBatches.Count > 0)
            {
                _dossierDocumentProvider.CrabDossierNote(dossierNoteDataBatches as List<DossierNoteBatch>);
            }
        }

        /// <summary>
        /// Checks the name of the duplicate dossier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return existing document</returns>
        private ICollection<DossierDocDTO> GetExistingDossierDocuments(SaveDocumentInDossierRequest request)
        {
            var existingDossierDocuments = new List<DossierDocDTO>();
            if (request.DossierDocuments.HasItem() && request.DossierDocuments.Exists(b => !string.Equals(b.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase)))
            {
                existingDossierDocuments = _dossierManagementUnitOfWork.DossierDocRepository.GetExistingDossierDocuments(request.DossierDocuments.Where(b => !string.Equals(b.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase) && b.DocumentId != null).Select(a => a.DocumentId).ToList(), request.DossierId) as List<DossierDocDTO>;
            }
            return existingDossierDocuments;
        }

        /// <summary>
        /// Ges the existing dossier notes.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return Existing notes</returns>
        private ICollection<DossierDocDTO> GeExistingDossierNotes(SaveDocumentInDossierRequest request)
        {
            var existingDossierNotes = new List<DossierDocDTO>();
            if (request.DossierDocuments.HasItem() && request.DossierDocuments.Exists(b => string.Equals(b.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase)))
            {
                existingDossierNotes = _dossierManagementUnitOfWork.DossierNoteRepository.GetExistingDossierNotes(request.DossierDocuments.Where(b => string.Equals(b.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase)).Select(a => a.DossierNoteId ?? 0).ToList(), request.DossierId) as List<DossierDocDTO>;
            }
            return existingDossierNotes;
        }

        /// <summary>
        /// Gets the note data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private DataSet GetNoteData(SaveDocumentInDossierRequest request)
        {
            var noteData = new DataSet { Locale = CultureInfo.InvariantCulture };
            if (request.CurrentlyOpenedDossierId.HasValue)
            {
                var documentIds = new List<string>();
                var documentTypes = new List<string> { DossierDocumentType.Catalog };
                if (string.Equals(request.DossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase))
                {
                    documentTypes.Add(DossierDocumentType.Source);
                    documentIds.AddRange(request.DossierDocuments.Where(b => documentTypes.ContainsWithoutCase(b.DocumentType)).Select(a => a.DocumentId).ToList());
                }
                else
                {
                    documentTypes.Add(DossierDocumentType.General);
                    documentIds.AddRange(request.DossierDocuments.Where(b => string.IsNullOrWhiteSpace(b.DocumentType) || documentTypes.ContainsWithoutCase(b.DocumentType)).Select(a => a.DocumentId).ToList());
                }
                _dossierManagementUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                noteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetAttachedNoteData(request.CurrentlyOpenedDossierId.Value, documentIds);
            }
            return noteData;
        }

        #endregion
    }
}