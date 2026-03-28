using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier document provider class
    /// </summary>
    public class DossierDocumentProvider : BusinessBase, IDossierDocumentProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier note management
        /// </summary>
        private readonly IDossierNoteManagement _dossierNoteManagement;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        /// <summary>
        /// The dossier note XML generator
        /// </summary>
        private readonly IDossierNoteXmlGenerator _dossierNoteXmlGenerator;

        /// <summary>
        /// The subSite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The indexer
        /// </summary>
        private readonly IIndexer _indexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierDocumentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="indexer">The indexer.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierNoteManagement">The dossier note management.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        /// <param name="dossierNoteXmlGenerator">The dossier note XML generator.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public DossierDocumentProvider(string subSiteCode, IDossierAuthorization dossierAuthorization, IIndexer indexer, IDossierDocRepository dossierDocRepository, IDossierRepository dossierRepository, IDossierNoteRepository dossierNoteRepository, IDossierNoteManagement dossierNoteManagement, IDossierLogger dossierLogger, IDossierNoteXmlGenerator dossierNoteXmlGenerator, ISubSiteInformation subSiteInformation)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierDocRepository = dossierDocRepository;
            _dossierRepository = dossierRepository;
            _dossierNoteRepository = dossierNoteRepository;
            _dossierNoteManagement = dossierNoteManagement;
            _dossierLogger = dossierLogger;
            _dossierNoteXmlGenerator = dossierNoteXmlGenerator;
            _indexer = indexer;
            _subSiteInformation = subSiteInformation;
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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the new document count.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return new document count</returns>
        public int GetNewDocumentCount(ICollection<DossierDocument> documents, long dossierId)
        {
            var newDocumentCount = 0;
            if (documents != null)
            {
                var documentTypes = new List<string> { DossierDocumentType.General, DossierDocumentType.Catalog };
                var documentIds = documents.Where(a => string.IsNullOrWhiteSpace(a.DocumentType) || documentTypes.ContainsWithoutCase(a.DocumentType)).Select(b => b.DocumentId).ToList();
                var noteIds = documents.Where(a => a.DocumentType == DossierDocumentType.Note).Select(b => b.DossierNoteId ?? 0).ToList();
                var currentDocumentCount = documents.Count;
                newDocumentCount = currentDocumentCount - GetTotalUnusedDocumentCount(documentIds, noteIds, dossierId);
            }
            return newDocumentCount;
        }

        /// <summary>
        /// Gets the minimum sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return the minimum sorting priority</returns>
        public int GetMinSortingPriority(long dossierId)
        {
            _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var ds = _dossierDocRepository.GetSortingPriority(dossierId);
            return ds.HasData() && ds.Tables[0].Rows[0]["SortingPrio"] != DBNull.Value
                ? ds.Tables[0].Rows[0].Field<int>("SortingPrio") - 1
                : 0;
        }

        /// <summary>
        /// Gets the total unused document count.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Return total unused document count</returns>
        private int GetTotalUnusedDocumentCount(ICollection<string> documentIds, ICollection<long> noteIds, long dossierId)
        {
            var totalResultCount = 0;
            int count;
            if (noteIds != null && noteIds.Count > 0)
            {
                count = _dossierDocRepository.GetDossierDocumentCountByNoteId(dossierId, noteIds);
                totalResultCount += count;
            }
            if (documentIds != null && documentIds.Count > 0)
            {
                count = _dossierDocRepository.GetDossierDocumentCountByDocumentId(dossierId, documentIds);
                totalResultCount += count;
            }
            return totalResultCount;
        }

        /// <summary>
        /// Creates the dossier note XML.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="uuid">The uu identifier.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="noteId">The note identifier.</param>
        public void CreateDossierNoteXml(long dossierId, string uuid, DossierNoteRequest requestData, long noteId)
        {
            var tempDossierNoteBatch = new List<DossierNoteBatch>();
            if (requestData != null)
            {
                var dossierNoteBatch = new DossierNoteBatch
                {
                    ActionType = requestData.NoteId == 0 ? CrabActionType.Upload : CrabActionType.Update,
                    CompanyId = Convert.ToString(requestData.CompanyId, CultureInfo.InvariantCulture),
                    CompanyName = requestData.CompanyName,
                    UserId = Convert.ToString(requestData.UserId, CultureInfo.InvariantCulture),
                    UserEmail = requestData.UserEmail,
                    DossierId = Convert.ToString(dossierId, CultureInfo.InvariantCulture),
                    IsPublic = requestData.IsPublic,
                    UuId = uuid,
                    NoteId = noteId,
                    Url = requestData.Url,
                    PublicationDate = requestData.PublicationDate,
                    Author = requestData.Authors
                };
                if (requestData.NoteId > 0 && !string.IsNullOrWhiteSpace(requestData.DocumentId))
                {
                    dossierNoteBatch.DocumentId = requestData.DocumentId;
                }
                dossierNoteBatch.NoteTitle = requestData.Title.Trim();
                if (!string.IsNullOrWhiteSpace(requestData.Text))
                {
                    dossierNoteBatch.NoteText = requestData.Text.Trim();
                }
                tempDossierNoteBatch.Add(dossierNoteBatch);
                if (tempDossierNoteBatch.Count > 0)
                {
                    CrabDossierNote(tempDossierNoteBatch);
                }
            }
        }

        /// <summary>
        /// Crabs the dossier note.
        /// </summary>
        /// <param name="dossierNoteBatchData">The dossier note batch data.</param>
        public void CrabDossierNote(ICollection<DossierNoteBatch> dossierNoteBatchData)
        {
            if (dossierNoteBatchData != null && dossierNoteBatchData.Count > 0)
            {
                string dossierNoteXml;
                var customerName = dossierNoteBatchData.First().CompanyName;
                var userId = Convert.ToInt32(dossierNoteBatchData.First().UserId, CultureInfo.InvariantCulture);
                var addDossierNotes = dossierNoteBatchData.Where(f => f.ActionType.Equals(CrabActionType.Upload, StringComparison.OrdinalIgnoreCase)).ToList();
                if (addDossierNotes.HasItem())
                {
                    var dossierNotes = GetDossierNoteCrabData(addDossierNotes);
                    dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForAddDossierNote(dossierNotes);
                    _indexer.PostData(dossierNoteXml, CrabActionType.Upload, customerName, userId);
                }
                var updateDossierNotes = dossierNoteBatchData.Where(f => f.ActionType.Equals(CrabActionType.Update, StringComparison.OrdinalIgnoreCase)).ToList();
                if (updateDossierNotes.HasItem())
                {
                    var dossierNotes = GetDossierNoteCrabData(updateDossierNotes);
                    dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForUpdateDossierNote(dossierNotes);
                    _indexer.PostData(dossierNoteXml, CrabActionType.Update, customerName, userId);
                }
                var deleteDossierNotes = dossierNoteBatchData.Where(f => f.ActionType.Equals(CrabActionType.Delete, StringComparison.OrdinalIgnoreCase)).ToList();
                if (deleteDossierNotes.HasItem())
                {
                    dossierNoteXml = _dossierNoteXmlGenerator.GenerateXmlForDeleteDossierNote(deleteDossierNotes[0].DeleteDocumentIds);
                    _indexer.PostData(dossierNoteXml, CrabActionType.Delete, customerName, userId);
                }
            }
        }

        /// <summary>
        /// Gets the dossier note crab data.
        /// </summary>
        /// <param name="dossierNotes">The dossier notes.</param>
        /// <returns>Return dossier crab data</returns>
        private static List<DossierNoteDocument> GetDossierNoteCrabData(List<DossierNoteBatch> dossierNotes)
        {
            List<DossierNoteDocument> dossierNoteCrabData = null;
            if (dossierNotes.HasItem())
            {
                dossierNoteCrabData = (from item in dossierNotes
                                       select new DossierNoteDocument { Author = item.Author, DossierId = Convert.ToInt64(item.DossierId, CultureInfo.InvariantCulture), IsPublic = item.IsPublic, Link = item.Url, NoteId = item.NoteId, PublicationDate = item.PublicationDate, Text = item.NoteText, Title = item.NoteTitle, UserId = Convert.ToInt32(item.UserId, CultureInfo.InvariantCulture) }).ToList();
            }

            return dossierNoteCrabData;
        }

        /// <summary>
        /// Save note while saving document in dossier
        /// </summary>
        /// <param name="insertedDossierDocumentId"></param>
        /// <param name="requestData"></param>
        /// <returns>Return status</returns>
        public string SaveNoteWhileSavingDocumentInDossier(long insertedDossierDocumentId, SaveDocumentInDossierRequest requestData)
        {
            string status = null;
            // attached note to the document while saving document to dossier
            if (requestData != null && !string.IsNullOrWhiteSpace(requestData.NoteTitle) && requestData.DossierId.HasValue)
            {
                var dossierNoteRequest = new DossierNoteRequest
                {
                    CompanyId = requestData.CompanyId,
                    UserId = requestData.UserId,
                    UserEmail = requestData.UserEmail,
                    CompanyName = requestData.CompanyName,
                    DossierDocumentId = insertedDossierDocumentId,
                    SubDossierDocumentId = requestData.CurrentlyOpenedSubDossierDocumentId,
                    Title = requestData.NoteTitle,
                    Text = requestData.NoteText,
                    NoteId = 0,
                    DossierId = requestData.DossierId.Value
                };
                var saveDossierNoteResponse = SaveDossierNote(dossierNoteRequest);
                if (saveDossierNoteResponse != null)
                {
                    status = saveDossierNoteResponse.Status;
                }
            }
            return status;
        }

        /// <summary>
        /// Save dossier note
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Return save dossier note data</returns>
        public SaveDossierNoteResponse SaveDossierNote(DossierNoteRequest request)
        {
            var dossierNoteId = default(long);
            var dossierDocumentData = new DossierDocumentSaveRequest();
            var responseData = new SaveDossierNoteResponse();
            if (request != null)
            {
                _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                if (request.DossierId > 0 && !_dossierAuthorization.AuthorizeDossierAccess(request.UserId, new List<long> { request.DossierId }, DossierAuthorizationMode.WriteAccess))
                {
                    responseData.Status = ResponseStatus.NoAccess;
                    return responseData;
                }
                var uuId = string.Empty;
                var dossierNoteData = GetDossierNoteData(request);
                if (request.NoteId == 0)
                {
                    // Add data in dossier note table
                    uuId = dossierNoteData.Uuid;
                    var dossierNoteRequest = new DossierNote
                    {
                        UserID = dossierNoteData.UserID,
                        Uuid = dossierNoteData.Uuid,
                        DocumentID = !string.IsNullOrWhiteSpace(dossierNoteData.DocumentID) ? dossierNoteData.DocumentID : null,
                        DossierDocID = dossierNoteData.DossierDocID > 0 ? dossierNoteData.DossierDocID : null,
                        Title = dossierNoteData.Title.RemoveASCIIControlCharacters(),
                        Text = dossierNoteData.Text.RemoveASCIIControlCharacters(),
                        DateAdded = dossierNoteData.DateAdded,
                        Status = dossierNoteData.Status,
                        IsPublic = dossierNoteData.IsPublic,
                        SortPrio = dossierNoteData.SortPrio,
                        Url = !string.IsNullOrWhiteSpace(dossierNoteData.Url) ? dossierNoteData.Url.RemoveASCIIControlCharacters() : null,
                        Authors = !string.IsNullOrWhiteSpace(dossierNoteData.Authors) ? dossierNoteData.Authors.RemoveASCIIControlCharacters() : null,
                        PublicationDate = dossierNoteData.PublicationDate
                    };
                    dossierNoteId = _dossierNoteRepository.SaveDossierNote(dossierNoteRequest);
                }
                else if (request.NoteId > 0)
                {
                    // Update data in dossier note table
                    var ownerId = _dossierNoteRepository.GetDossierNoteOwnerId(request.NoteId);
                    if (ownerId != request.UserId)
                    {
                        dossierNoteData.IsPublic = true;
                        request.IsPublic = true;
                    }
                    _dossierNoteRepository.UpdateDossierNoteDetails(dossierNoteData, request.DossierId);
                    dossierNoteId = dossierNoteData.ID;
                    uuId = _dossierNoteRepository.GetDossierNoteUuid(request.NoteId);
                }
                var sortPriority = 0;
                if (request.SubDossierDocumentId.HasValue && request.SubDossierDocumentId.Value != -2 && request.NoteId == 0)
                {
                    sortPriority = _dossierDocRepository.GetSortingPriorityOfDocumentSection(request.SubDossierDocumentId.Value);
                    _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _dossierDocRepository.ChangeSortingPriority(request.DossierId, sortPriority);
                }
                // for Stand alone note
                if (request.DossierDocumentId.HasValue && request.DossierDocumentId.Value == 0 && request.NoteId == 0)
                {
                    if (dossierNoteId > 0 && request.DossierId > 0)
                    {
                        ProcessStandaloneNote(request, dossierDocumentData, dossierNoteId, sortPriority, uuId);
                    }
                }
                // for attached note
                else if (dossierNoteId > 0)
                {
                    request.DocumentId = _dossierNoteRepository.GetDossierNoteDocumentId(request.NoteId);
                    CreateDossierNoteXml(request.DossierId, uuId, request, dossierNoteId);
                }
                if (request.NoteId > 0)
                {
                    var noteData = _dossierNoteRepository.GetDossierNoteData(request.NoteId);
                    if (noteData.HasData())
                    {
                        if (noteData.Tables[0].Rows[0]["AttachedDossierDocumentId"] != DBNull.Value)
                        {
                            responseData.AttachedNote = _dossierNoteManagement.GetAttachedDossierNoteData(noteData);
                        }
                        else
                        {
                            responseData.DetachedNote = _dossierNoteManagement.GetDetachedDossierNoteData(request.NoteId);
                        }
                    }
                }
                if (request.IsCallFromLibraryViewer)
                {
                    _dossierRepository.UpdateDossierLastChangeDate(request.DossierId);
                }
                responseData.NoteId = dossierNoteId;
                responseData.Status = ResponseStatus.Success;
                return responseData;
            }
            return responseData;
        }

        /// <summary>
        /// Gets the dossier note data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return dossier note</returns>
        private DossierNote GetDossierNoteData(DossierNoteRequest request)
        {
            var dossierNoteData = new DossierNote
            {
                Title = request.Title.Trim(),
                Text = !string.IsNullOrWhiteSpace(request.Text) ? request.Text.Trim() : string.Empty,
                IsPublic = request.IsPublic
            };
            _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (request.NoteId == 0)
            {

                dossierNoteData.UserID = request.UserId;
                dossierNoteData.DocumentID = null;
                if (request.DossierDocumentId.HasValue && request.DossierDocumentId.Value > 0)
                {
                    dossierNoteData.DossierDocID = request.DossierDocumentId.Value;
                    dossierNoteData.SortPrio = _dossierNoteManagement.GetMinimumSortingPriorityForNote(request.DossierDocumentId);
                }
                else
                {
                    dossierNoteData.DossierDocID = null;
                    dossierNoteData.SortPrio = 0;
                }
                dossierNoteData.Uuid = Guid.NewGuid().ToString();
                dossierNoteData.DateAdded = DateTime.Now;
                dossierNoteData.Status = DossierNoteStatus.Pending;
                dossierNoteData.Url = !string.IsNullOrWhiteSpace(request.Url) ? request.Url : null;
                dossierNoteData.Authors = !string.IsNullOrWhiteSpace(request.Authors) ? request.Authors : null;
                dossierNoteData.PublicationDate = request.PublicationDate;
            }
            else if (request.NoteId > 0)
            {
                dossierNoteData.ID = request.NoteId;
                dossierNoteData.DateModified = DateTime.Now;
                dossierNoteData.ModifiedByUserID = request.UserId;
                dossierNoteData.Url = request.Url;
                dossierNoteData.Authors = !string.IsNullOrWhiteSpace(request.Authors) ? request.Authors : null;
                dossierNoteData.PublicationDate = request.PublicationDate;
            }
            return dossierNoteData;
        }

        /// <summary>
        /// Process stand alone note
        /// </summary>
        /// <param name="request"></param>
        /// <param name="dossierDocumentData"></param>
        /// <param name="dossierNoteId"></param>
        /// <param name="sortPriority"></param>
        /// <param name="uuId"></param>
        private void ProcessStandaloneNote(DossierNoteRequest request, DossierDocumentSaveRequest dossierDocumentData, long dossierNoteId, int sortPriority, string uuId)
        {
            dossierDocumentData.DossierId = request.DossierId;
            dossierDocumentData.DocumentId = null;
            dossierDocumentData.DocumentType = DossierDocumentType.Note;
            dossierDocumentData.SortingPriority = request.SubDossierDocumentId.HasValue && request.SubDossierDocumentId.Value != -2
                ? sortPriority + 1
                : GetMinSortingPriority(request.DossierId);
            dossierDocumentData.DossierHeaderId = 0;
            dossierDocumentData.DossierNoteId = dossierNoteId;
            // Add data in dossier doc table
            var saveDocumentId = _dossierDocRepository.SaveDossierDocument(new DossierDoc { DossierHeaderID = dossierDocumentData.DossierHeaderId > 0 ? dossierDocumentData.DossierHeaderId : (long?)null, DossierID = dossierDocumentData.DossierId, DocumentID = string.IsNullOrWhiteSpace(dossierDocumentData.DocumentId) ? null : dossierDocumentData.DocumentId, DocAddedDate = DateTime.Now, DocType = dossierDocumentData.DocumentType, SortingPrio = dossierDocumentData.SortingPriority, DossierNoteID = dossierDocumentData.DossierNoteId > 0 ? dossierDocumentData.DossierNoteId : (long?)null, AddedBy = Convert.ToInt32(request.UserId, CultureInfo.InvariantCulture) });
            if (saveDocumentId > 0)
            {
                CreateDossierNoteXml(request.DossierId, uuId, request, dossierNoteId);
            }
        }

        /// <summary>
        /// Saves the dossier document.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="isEdit">if set to true if is edit.</param>
        /// <param name="dossierNotes">The dossier note data.</param>
        /// <param name="subDossierDocumentId">The sub dossier document identifier.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>Return dossier document id</returns>
        public Tuple<ICollection<DossierNote>, long> SaveDossierDocument(DossierDocumentSaveRequest dossierData, bool isEdit, ICollection<DossierNote> dossierNotes, long? subDossierDocumentId, Stack<string> documents)
        {
            var documentId = dossierData.DocumentId;
            long dossierId;
            if (!isEdit)
            {
                dossierId = GetSaveDossierId(dossierData);
                dossierData.DossierId = dossierId;
            }
            else
            {
                dossierId = dossierData.DossierId;
            }
            if (dossierData.DocumentId == "0")
            {
                dossierData.DocumentId = "";
            }
            var sortingPriorityValue = dossierData.SortingPriority;
            var noteIdInserted = new List<long>();
            var noteIdForQuery = GetNoteId(dossierData);
            if (noteIdForQuery != null && noteIdForQuery.Count > 0)
            {
                // Dossier notes are under consideration (detached or attached)
                _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierNote = _dossierNoteRepository.GetDossierNoteDetails(noteIdForQuery);
                if (dossierNote != null && dossierNote.Tables.Count > 0 && dossierNote.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dossierNote.Tables[0].Rows)
                    {
                        if (dr.Field<int>("UserId") != dossierData.UserId && !dr.Field<bool>("IsPublic"))
                        {
                            continue;
                        }
                        var dossierNoteData = new DossierNote
                        {
                            UserID = Convert.ToInt32(dossierData.UserId, CultureInfo.InvariantCulture),
                            Uuid = Convert.ToString(Guid.NewGuid(), CultureInfo.InvariantCulture),
                            DocumentID = null,
                            DossierDocID = null,
                            Title = dr.Field<string>("Title"),
                            Text = dr.Field<string>("Text"),
                            DateAdded = DateTime.Now,
                            Status = DossierNoteStatus.Pending,
                            IsPublic = false,
                            Url = !string.IsNullOrWhiteSpace(dr.Field<string>("Url")) ? dr.Field<string>("Url") : null,
                            Authors = !string.IsNullOrWhiteSpace(dr.Field<string>("Authors")) ? dr.Field<string>("Authors") : null,
                            PublicationDate = dr.Field<DateTime?>("PublicationDate")
                        };
                        var noteId = _dossierNoteRepository.SaveDossierNote(dossierNoteData);
                        if (noteId > 0)
                        {
                            noteIdInserted.Add(noteId);
                        }
                        dossierNoteData.ID = noteId;
                        dossierNotes.Add(dossierNoteData);
                    }
                }
            }
            var dossierNoteIdValue = new List<long>();
            if (dossierData.DossierNoteId > 0)
            {
                // Detached note
                dossierNoteIdValue.AddRange(noteIdInserted);
            }
            var code = new DossierDoc { DossierID = dossierId, DocumentID = string.IsNullOrWhiteSpace(dossierData.DocumentId) ? null : dossierData.DocumentId, DocAddedDate = DateTime.Now, DocType = dossierData.DocumentType, SortingPrio = sortingPriorityValue, DossierNoteID = dossierNoteIdValue.Count > 0 ? dossierNoteIdValue[0] : (long?)null, AddedBy = Convert.ToInt32(dossierData.UserId, CultureInfo.InvariantCulture) };
            var insertedDocumentId = _dossierDocRepository.SaveDossierDocument(code);
            if (string.Equals(dossierData.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase))
            {
                _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                documentId = _dossierDocRepository.CheckNullAndGetDocumentId(insertedDocumentId ?? 0);
            }
            UpdateDossierNote(dossierData, noteIdInserted, insertedDocumentId);
            documents?.Push(documentId + "ñ0");
            MoveDocumentHeader(subDossierDocumentId, documents, dossierData.DossierId);
            return Tuple.Create(dossierNotes, insertedDocumentId ?? 0);
        }

        /// <summary>
        /// Updates the dossier note.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <param name="noteIdInserted">The note identifier inserted.</param>
        /// <param name="insertedDocumentId">The inserted document identifier.</param>
        private void UpdateDossierNote(DossierDocumentSaveRequest dossierData, ICollection<long> noteIdInserted, long? insertedDocumentId)
        {
            if (dossierData.AttachedNoteIds.Count > 0 && noteIdInserted != null && noteIdInserted.Count > 0)
            {
                // Attached note (We kept DossierDocID zero earlier).. now, we have DossierDoc.ID.. so, update it
                _dossierNoteRepository.UpdateDossierNote(insertedDocumentId ?? 0, noteIdInserted);
            }
        }

        /// <summary>
        /// Gets the note identifier.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>Get note id for query</returns>
        private static ICollection<long> GetNoteId(DossierDocumentSaveRequest dossierData)
        {
            var noteIds = new List<long>();
            if (dossierData.DossierNoteId > 0)
            {
                // Detached note
                noteIds.Add(dossierData.DossierNoteId);
            }
            else if (dossierData.AttachedNoteIds.Count > 0)
            {
                // Doc with attached note
                noteIds.AddRange(dossierData.AttachedNoteIds);
            }
            return noteIds;
        }

        /// <summary>
        /// Gets the save dossier identifier.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>Return save dossier id</returns>
        private long GetSaveDossierId(DossierDocumentSaveRequest dossierData)
        {
            var data = new Data.Entity.Dossier
            {
                UserID = dossierData.UserId,
                Remarks = !string.IsNullOrWhiteSpace(dossierData.DossierRemarks) ? dossierData.DossierRemarks : string.Empty,
                Name = dossierData.DossierName,
                NewsletterDistributionListType = SharingTypes.Private,
                DossierType = !string.IsNullOrWhiteSpace(dossierData.InternalDossierType) ? dossierData.InternalDossierType : DossierType.Dossier,
                SiteID = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                Type = SharingTypes.Private,
                DateCreated = DateTime.Now
            };
            var saveDossierId = _dossierRepository.CreateNewDossier(data);
            if (saveDossierId > 0)
            {
                _dossierLogger.LogDossierCreated(saveDossierId, 0, Convert.ToInt32(dossierData.UserId), dossierData.InternalDossierType);
            }
            return saveDossierId;
        }

        /// <summary>
        /// Moves the document header.
        /// </summary>
        /// <param name="subDossierDocumentId">The sub dossier document identifier.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        private void MoveDocumentHeader(long? subDossierDocumentId, Stack<string> documents, long dossierId)
        {
            if (subDossierDocumentId != null)
            {
                var documentIds = string.Empty;
                if (documents != null && documents.Count > 0)
                {
                    documentIds = string.Join(",", documents);
                }
                MoveDocumentsToHeader(dossierId, documentIds, subDossierDocumentId, false);
            }
        }

        /// <summary>
        /// Moves the documents to header.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documents">The document i ds.</param>
        /// <param name="headerId">The header identifier.</param>
        /// <param name="isUpdateLastChangeDate">if set to <c>true</c> [is update last change date].</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private void MoveDocumentsToHeader(long dossierId, string documents, long? headerId, bool isUpdateLastChangeDate)
        {
            var docIDsArray = documents.Trim().Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            var regDocIDs = GetRegisterDocumentIds(docIDsArray);
            var newSortPriority = 0;
            _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsDossierDocs = _dossierDocRepository.GetDocumentIdForMoveHeader(dossierId);
            if (dsDossierDocs != null && dsDossierDocs.Tables.Count > 0)
            {
                var movedDocsRegularTable = new DataTable { Locale = CultureInfo.InvariantCulture };
                var movedDocsRegular = dsDossierDocs.Tables[0].AsEnumerable().Where(dr => regDocIDs.Contains(dr["DocumentID"].ToString().Trim()));
                if (movedDocsRegular.Any())
                {
                    movedDocsRegularTable = movedDocsRegular.CopyToDataTable();
                    for (int i = dsDossierDocs.Tables[0].Rows.Count - 1; i >= 0; i--)
                    {
                        var dr = dsDossierDocs.Tables[0].Rows[i];
                        if (dr.Field<string>("DocumentID") != null && regDocIDs.Contains(dr.Field<string>("DocumentID").Trim()))
                        {
                            dr.Delete();
                        }
                    }
                    dsDossierDocs.AcceptChanges();
                }
                var isInserted = false;
                var dtFinal = dsDossierDocs.Tables[0].Clone();

                // When Dossier is empty and add new documents.
                if ((dsDossierDocs.Tables[0].Rows.Count == 0 && movedDocsRegularTable.Rows.Count > 0 && headerId == null) || headerId == -1)
                {
                    MoveDocs(docIDsArray, movedDocsRegularTable, ref newSortPriority, ref dtFinal, ref isInserted);
                }
                foreach (DataRow data in dsDossierDocs.Tables[0].Rows)
                {
                    if ((headerId.HasValue && headerId.Value == -1) || headerId == null)
                    {
                        // headerId = -1 : New sub-dossier created from alert add/update light box.
                        // headerId = Nothing : Dossier already have documents and add more.
                        if (!isInserted)
                        {
                            MoveDocs(docIDsArray, movedDocsRegularTable, ref newSortPriority, ref dtFinal, ref isInserted);
                        }
                        newSortPriority += 1;
                        data["SortingPrio"] = newSortPriority;
                        dtFinal.Rows.Add(data.ItemArray); // Insert existing docs/headers as is with new sorting priority
                    }
                    else
                    {
                        // User defined header
                        newSortPriority += 1;
                        data["SortingPrio"] = newSortPriority;
                        dtFinal.Rows.Add(data.ItemArray); // Insert existing docs/headers as is with new sorting priority
                        if (!string.IsNullOrWhiteSpace(Convert.ToString(data["DossierHeaderID"], CultureInfo.InvariantCulture)) && string.Equals(Convert.ToString(data["ID"], CultureInfo.InvariantCulture), Convert.ToString(headerId.Value, CultureInfo.InvariantCulture)))

                        {
                            // This is a header in which documents are moved
                            MoveDocs(docIDsArray, movedDocsRegularTable, ref newSortPriority, ref dtFinal, ref isInserted);
                        }
                    }
                }
                UpdateSortingPriority(dtFinal);
            }
            if (isUpdateLastChangeDate)
            {
                _dossierRepository.UpdateDossierLastChangeDate(dossierId);
            }
        }

        /// <summary>
        /// Update the sorting priority
        /// </summary>
        /// <param name="dataTable"></param>
        private void UpdateSortingPriority(DataTable dataTable)
        {
            _dossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _dossierDocRepository.UpdateSortingPriority(dataTable);
        }

        /// <summary>
        /// get register document ids
        /// </summary>
        /// <param name="documentIds"></param>
        /// <returns>Return the register document ids</returns>
        private static ICollection<string> GetRegisterDocumentIds(IEnumerable<string> documentIds)
        {
            var regDocIDs = new List<string>();
            foreach (var docIdArrayInner in documentIds)
            {
                var tempValue = docIdArrayInner.Split("ñ".ToCharArray());
                if (!(tempValue.Length > 1 && tempValue[1] == "1"))
                {
                    regDocIDs.Add(tempValue.Length > 0 ? tempValue[0] : docIdArrayInner); // Mostly strTmp(0) will be executed but still precaution is taken
                }
            }
            return regDocIDs;
        }

        /// <summary>
        /// Moves the docs.
        /// </summary>
        /// <param name="docIdsArray">The document ids array.</param>
        /// <param name="movedDocsRegularTable">The moved docs regular table.</param>
        /// <param name="newSortPriority">The new sort priority.</param>
        /// <param name="dtFinal">The dt final.</param>
        /// <param name="isInserted">if set to <c>true</c> [is inserted].</param>
        private static void MoveDocs(string[] docIdsArray, DataTable movedDocsRegularTable, ref int newSortPriority, ref DataTable dtFinal, ref bool isInserted)
        {
            foreach (var docIdArray in docIdsArray)
            {
                var tempDoc = docIdArray.Split("ñ".ToCharArray());
                // Regular
                var data = movedDocsRegularTable.AsEnumerable().FirstOrDefault(dr => dr["DocumentID"].ToString() == (tempDoc[0] ?? ""));
                if (data != null)
                {
                    newSortPriority += 1;
                    data["SortingPrio"] = newSortPriority;
                    dtFinal.Rows.Add(data.ItemArray); // Insert moved doc
                    isInserted = true;
                }
            }
        }

        /// <summary>
        /// Moves to sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return true if move to sub dossier</returns>
        public bool MoveToSubDossier(MoveDossierDocumentRequest requestData)
        {
            if (requestData != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long>() { requestData.DossierId }, DossierAuthorizationMode.WriteAccess) || !((requestData.SubDossierDocumentId.HasValue && requestData.SubDossierDocumentId.Value == -1) || (requestData.SubDossierDocumentId.HasValue && requestData.SubDossierDocumentId.Value != -1 && _dossierDocRepository.IsSubDossierExist(requestData.SubDossierDocumentId ?? 0, requestData.DossierId))))
                {
                    return false;
                }
                var documentId = new StringBuilder();
                foreach (var itm in requestData.Documents)
                {
                    if (documentId.Length > 0)
                    {
                        documentId.Append(",");
                    }
                    documentId.Append(itm.Id + "ñ" + "0");
                }
                MoveDocumentsToHeader(requestData.DossierId, documentId.ToString(), requestData.SubDossierDocumentId, true);
                return true;
            }
            return false;
        }

        #endregion
    }
}