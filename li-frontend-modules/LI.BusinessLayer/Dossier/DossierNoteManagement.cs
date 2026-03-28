using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;


namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier note management class
    /// </summary>
    public class DossierNoteManagement : BusinessBase, IDossierNoteManagement
    {
        #region Member variables

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier note display property provider
        /// </summary>
        private readonly IDossierNoteDisplayPropertyProvider _dossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The dossier note status updater
        /// </summary>
        private readonly IDossierNoteStatusUpdater _dossierNoteStatusUpdater;

        /// <summary>
        /// The dossier management unit of work
        /// </summary>
        private readonly IDossierManagementUnitOfWork _dossierManagementUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierNoteManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierNoteDisplayPropertyProvider">The dossier note display property provider.</param>
        /// <param name="dossierNoteStatusUpdater">The dossier note status updater.</param>
        /// <param name="dossierManagementUnitOfWork">The dossier management unit of work.</param>
        public DossierNoteManagement(string subSiteCode, IDossierPermalink dossierPermalink, IDossierAuthorization dossierAuthorization, IDossierNoteDisplayPropertyProvider dossierNoteDisplayPropertyProvider, IDossierNoteStatusUpdater dossierNoteStatusUpdater, IDossierManagementUnitOfWork dossierManagementUnitOfWork)
        {
            _dossierNoteDisplayPropertyProvider = dossierNoteDisplayPropertyProvider;
            _dossierPermalink = dossierPermalink;
            _dossierAuthorization = dossierAuthorization;
            SubSiteCode = subSiteCode;
            _dossierNoteStatusUpdater = dossierNoteStatusUpdater;
            _dossierManagementUnitOfWork = dossierManagementUnitOfWork;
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
            _dossierPermalink.SubSiteCode = subSiteCode;
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _dossierNoteDisplayPropertyProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierPermalink.UiCultureCode = uiCultureCode;
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _dossierNoteDisplayPropertyProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the UUID for pending note.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns uuid of pending dossier note
        /// </returns>
        public string GetUuidForPendingNote(long id)
        {
            return _dossierManagementUnitOfWork.DossierNoteRepository.GetUuidForPendingNote(id);
        }

        /// <summary>
        /// Gets the dossier note permalink by note identifier.
        /// </summary>
        /// <param name="dossierNoteId">The dossier note identifier.</param>
        /// <returns>
        /// Returns dossier note permalink by note identifier.
        /// </returns>
        public string GetDossierNotePermalinkByNoteId(long dossierNoteId)
        {
            var uuid = _dossierManagementUnitOfWork.DossierNoteRepository.GetUuid(dossierNoteId);
            return !string.IsNullOrWhiteSpace(uuid) ? _dossierPermalink.GetDossierNotePermalink(uuid) : string.Empty;
        }

        /// <summary>
        /// Detaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        public Model.BusinessModel.SearchV2.Document DetachDossierNote(DossierNoteRequest requestData)
        {
            Model.BusinessModel.SearchV2.Document noteDocument = null;
            if (requestData != null && requestData.NoteId > 0)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess) || !_dossierManagementUnitOfWork.DossierNoteRepository.IsAttachedNoteExist(requestData.NoteId, requestData.DossierId))
                {
                    return null;
                }
                var sortingPriority = _dossierManagementUnitOfWork.DossierNoteRepository.GetDocumentSortingPriorityById(requestData.NoteId);
                _dossierManagementUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _dossierManagementUnitOfWork.DossierNoteRepository.UpdateDossierDocIdByNoteId(requestData.NoteId);
                _dossierManagementUnitOfWork.DossierDocRepository.ShiftDossierDocumentSortingPriority(requestData.DossierId, sortingPriority);
                var dossierDocData = new DossierDoc
                {
                    DossierID = requestData.DossierId,
                    DocumentID = null,
                    DocType = DossierDocumentType.Note,
                    SortingPrio = sortingPriority + 1,
                    DossierHeaderID = null,
                    DossierNoteID = requestData.NoteId,
                    AddedBy = requestData.UserId,
                    DocAddedDate = DateTime.Now
                };
                _dossierManagementUnitOfWork.DossierDocRepository.AddDossierDocument(dossierDocData);
                noteDocument = GetDetachedDossierNoteData(requestData.NoteId);
            }

            return noteDocument;
        }

        /// <summary>
        /// Gets the detached dossier note data
        /// </summary>
        /// <param name="noteId"></param>
        /// <returns>
        /// Return detached dossier note data
        /// </returns>
        public Model.BusinessModel.SearchV2.Document GetDetachedDossierNoteData(long noteId)
        {
            _dossierManagementUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierNoteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetDossierNoteData(noteId);
            var noteDocument = new Model.BusinessModel.SearchV2.Document();
            if (dossierNoteData.HasData())
            {
                var noteData = dossierNoteData.Tables[0].Rows[0];
                var title = noteData.Field<string>("Title");
                var subTitle = noteData.Field<string>("Text");
                noteDocument.Id = noteData.Field<string>("DocumentID");
                noteDocument.Title = title;
                noteDocument.DisplayTitle = title;
                noteDocument.DisplaySubtitle = _dossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(subTitle, noteData.Field<DateTime>("DateUpdated"), true);
                noteDocument.ResultDocumentType = ResultDocumentType.DossierNote;
                noteDocument.DossierSearchInformation = new DossierSearchInformation
                {
                    NoteId = noteData.Field<long>("ID"),
                    IsPendingNote = string.Equals(noteData.Field<string>("Status"), DossierNoteStatus.Pending, StringComparison.OrdinalIgnoreCase),
                    DossierDocumentId = noteData.Field<long>("DossierDocumentId"),
                    DossierNoteUrl = noteData.Field<string>("URL"),
                    NoteUuid = noteData.Field<string>("UUID")
                };
            }
            return noteDocument;
        }

        /// <summary>
        /// Attaches the dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns List of data of note attached
        /// </returns>
        public IList<Model.BusinessModel.Search.DossierNote> AttachDossierNote(DossierNoteRequest requestData)
        {
            var dossierNotes = new List<Model.BusinessModel.Search.DossierNote>();
            if (requestData != null && requestData.NoteId > 0)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long>() { requestData.DossierId }, DossierAuthorizationMode.WriteAccess) || !_dossierManagementUnitOfWork.DossierDocRepository.IsNoteExist(requestData.DossierId, requestData.NoteId))
                {
                    return dossierNotes;
                }
                if (requestData.DocumentId != null)
                {
                    _dossierManagementUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var noteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetDossierNoteData(requestData.NoteId);
                    var sortingPriorityForNote = GetMinimumSortingPriorityForNote(requestData.DossierDocumentId);
                    _dossierManagementUnitOfWork.DossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var documentId = _dossierManagementUnitOfWork.DossierDocRepository.GetIdByDocumentId(requestData.DossierId, requestData.DocumentId);
                    _dossierManagementUnitOfWork.DossierDocTagRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _dossierManagementUnitOfWork.DossierNoteRepository.UpdateDossierNote(documentId, requestData.NoteId, sortingPriorityForNote);
                    _dossierManagementUnitOfWork.DossierDocTagRepository.DeleteByDossierDocId(requestData.NoteId, requestData.DossierId);
                    _dossierManagementUnitOfWork.DossierDocRepository.DeleteByNoteId(requestData.NoteId, requestData.DossierId);

                    Model.BusinessModel.Search.DossierNote attachedNote = GetAttachedDossierNoteData(noteData);
                    if (attachedNote != null)
                    {
                        dossierNotes.Add(attachedNote);
                    }
                }
            }
            return dossierNotes;
        }

        /// <summary>
        /// Gets the attached dossier note data.
        /// </summary>
        /// <param name="noteData">The note data.</param>
        /// <returns>
        /// Returns Dossier note
        /// </returns>
        public Model.BusinessModel.Search.DossierNote GetAttachedDossierNoteData(DataSet noteData)
        {
            var note = new Model.BusinessModel.Search.DossierNote();
            if (noteData != null)
            {
                var dossierNoteData = noteData.Tables[0].Rows[0];
                note.Id = dossierNoteData.Field<long>("ID");
                note.DocumentId = dossierNoteData.Field<string>("DocumentID");
                var subTitle = dossierNoteData.Field<string>("Text");
                note.IsPendingNote = string.Equals(dossierNoteData.Field<string>("Status"), DossierNoteStatus.Pending, StringComparison.OrdinalIgnoreCase);
                note.Title = dossierNoteData.Field<string>("Title");
                note.Subtitle = _dossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(subTitle, dossierNoteData.Field<DateTime>("DateUpdated"), true);
                note.DossierNoteUrl = dossierNoteData.Field<string>("URL");
                note.UniqueId = dossierNoteData.Field<string>("UUID");
            }
            return note;
        }

        /// <summary>
        /// Gets the minimum sorting priority for note.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns minimum sorting priority for note.
        /// </returns>
        public int GetMinimumSortingPriorityForNote(long? dossierDocId)
        {
            var sortingPriorityForNote = 0;
            if (dossierDocId != 0)
            {
                sortingPriorityForNote = _dossierManagementUnitOfWork.DossierNoteRepository.GetMinimumSortingPriorityForNote(dossierDocId);
            }
            sortingPriorityForNote = sortingPriorityForNote - 1;
            return sortingPriorityForNote > 0 ? 0 : sortingPriorityForNote;
        }

        /// <summary>
        /// Gets the Permalink for note.
        /// </summary>
        /// <param name="uuid">The dossier note UUID</param>
        /// <returns>
        /// Returns Dossier note details for permalink
        /// </returns>
        public DossierNoteDetailsForPermalinkResponse GetDossierNoteDetailsForPermalink(string uuid)
        {
            var dossierNoteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetDossierSeparateNoteDetailsForPermalink(uuid);
            var responseData = new DossierNoteDetailsForPermalinkResponse
            {
                Status = ResponseStatus.NotFound
            };
            if (dossierNoteData == null)
            {
                dossierNoteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetDossierAttachedNoteDetailsForPermalink(uuid);
            }

            if (dossierNoteData != null)
            {
                responseData.DossierNoteId = dossierNoteData.DossierNoteID;
                responseData.DossierId = dossierNoteData.DossierID;
                responseData.Status = ResponseStatus.Success;
            }

            return responseData;
        }

        /// <summary>
        /// Gets the dossier note preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns dossier note preview information
        /// </returns>
        public DossierNotePreviewResponse GetDossierNotePreview(DossierNotePreviewRequest requestData)
        {
            var dossierNotePreviewInfo = new DossierNotePreviewResponse();
            if (requestData != null)
            {
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.Access))
                {
                    dossierNotePreviewInfo.Status = ResponseStatus.NoAccess;
                    return dossierNotePreviewInfo;
                }
                var uuid = _dossierManagementUnitOfWork.DossierNoteRepository.GetUuidForPendingNote(requestData.DossierNoteId);
                if (!string.IsNullOrWhiteSpace(uuid))
                {
                    _dossierNoteStatusUpdater.Update(requestData.DossierId);
                }
                _dossierManagementUnitOfWork.DossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsDossiersNote = _dossierManagementUnitOfWork.DossierNoteRepository.GetDossierNoteDetails(requestData.DossierNoteId, requestData.UserId);
                if (dsDossiersNote.HasData())
                {
                    var dataRow = dsDossiersNote.Tables[0].Select().FirstOrDefault();
                    if (dataRow != null)
                    {
                        dossierNotePreviewInfo.Name = dataRow.Field<string>("Text").RemoveHtml();
                        dossierNotePreviewInfo.DateAdded = dataRow.Field<DateTime>("DateAdded");
                        dossierNotePreviewInfo.DateModified = dataRow.Field<DateTime?>("DateModified");
                        dossierNotePreviewInfo.DossierNoteAddedBy = dataRow.Field<string>("AddedBy");
                        dossierNotePreviewInfo.LastModifiedByUser = dataRow.Field<string>("LastModifiedByUser");
                        dossierNotePreviewInfo.DossierNoteUserId = dataRow.Field<int>("UserID");
                        dossierNotePreviewInfo.IsPublicNote = dataRow.Field<bool>("IsPublic");
                        dossierNotePreviewInfo.UniqueId = dataRow.Field<string>("Uuid");
                        dossierNotePreviewInfo.DossierDocDocumentId = dataRow.Field<string>("DossierDocDocumentID");
                        dossierNotePreviewInfo.DossierId = requestData.DossierId;
                        dossierNotePreviewInfo.DossierDocId = dataRow.Field<long?>("DossierDocID");
                        dossierNotePreviewInfo.Status = dataRow.Field<string>("Status");
                        dossierNotePreviewInfo.Url = dataRow.Field<string>("Url");
                    }
                    if (requestData.DossierNoteId > 0)
                    {
                        var tags = _dossierManagementUnitOfWork.DossierNoteRepository.GetTagsForDossierNotePreview(dossierNotePreviewInfo.DossierId, requestData.DossierNoteId);
                        if (tags.HasItem())
                        {
                            dossierNotePreviewInfo.Tags = new List<string>();
                            foreach (var rowInfo in tags)
                            {
                                dossierNotePreviewInfo.Tags.Add(rowInfo.TagName);
                            }
                        }
                    }
                    dossierNotePreviewInfo.AuthorizationStatus = ResponseStatus.Success;
                }
                else
                {
                    dossierNotePreviewInfo.AuthorizationStatus = ResponseStatus.NoAccess;
                }
                return dossierNotePreviewInfo;
            }
            dossierNotePreviewInfo.Status = ResponseStatus.Failure;
            return dossierNotePreviewInfo;
        }

        /// <summary>
        /// Moves the attached dossier note.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns true if attached note is moved otherwise false.
        /// </returns>
        public bool MoveAttachedDossierNote(MoveDossierNoteRequest requestData)
        {
            if (requestData != null)
            {
                if (_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.DossierId }, DossierAuthorizationMode.WriteAccess) && _dossierManagementUnitOfWork.DossierNoteRepository.IsAttachedNoteExist(requestData.NoteId, requestData.DossierId))
                {
                    var dossierNoteData = _dossierManagementUnitOfWork.DossierNoteRepository.GetAttachedNoteDetails(requestData.DossierId, requestData.DocumentId);
                    var dossierDocumentId = _dossierManagementUnitOfWork.DossierDocRepository.GetIdByDocumentId(requestData.DossierId, requestData.DocumentId);
                    int sortingPriority = 0;
                    if (dossierNoteData.HasItem())
                    {
                        foreach (var noteData in dossierNoteData)
                        {
                            if (requestData.PreviousNoteId == null || requestData.PreviousNoteId.Value == 0)
                            {
                                if (noteData.ID == requestData.NoteId)
                                {
                                    var minimumSortingPriorityForNote = GetMinimumSortingPriorityForNote(dossierDocumentId) - 1;
                                    sortingPriority = AddSortingPriorityForNote(noteData, minimumSortingPriorityForNote);
                                }
                                else
                                {
                                    sortingPriority = AddSortingPriorityForNote(noteData, sortingPriority);
                                }
                            }
                            else
                            {
                                if (noteData.ID == requestData.PreviousNoteId.Value)
                                {
                                    sortingPriority = AddSortingPriorityForNote(noteData, sortingPriority);
                                    sortingPriority = AddMovedNote(sortingPriority, dossierNoteData, requestData.NoteId);
                                }
                                else if (noteData.ID != requestData.NoteId)
                                {
                                    sortingPriority = AddSortingPriorityForNote(noteData, sortingPriority);
                                }
                            }
                        }

                        foreach (var note in dossierNoteData)
                        {
                            _dossierManagementUnitOfWork.DossierNoteRepository.UpdateSortingPriority(note.ID, note.SortPrio);
                        }
                    }
                    _dossierManagementUnitOfWork.DossierRepository.UpdateDossierLastChangeDate(requestData.DossierId);
                    return true;
                }
                return false;
            }
            return false;
        }

        /// <summary>
        /// Adds the sorting priority for note.
        /// </summary>
        /// <param name="dossierNoteData">The dossier note data.</param>
        /// <param name="newSortingPriority">The new sorting priority.</param>
        /// <returns>
        /// Returns the sorting priority.
        /// </returns>
        private static int AddSortingPriorityForNote(DossierNoteDTO dossierNoteData, int newSortingPriority)
        {
            newSortingPriority += 1;
            dossierNoteData.SortPrio = newSortingPriority;
            return newSortingPriority;
        }

        /// <summary>
        /// Adds moved note.
        /// </summary>
        /// <param name="sortingPriority">The sorting priority.</param>
        /// <param name="noteData">The note data.</param>
        /// <param name="noteId">The note identifier.</param>
        private static int AddMovedNote(int sortingPriority, ICollection<DossierNoteDTO> noteData, long noteId)
        {
            var data = noteData?.FirstOrDefault(x => x.ID == noteId);
            if (data != null)
            {
                sortingPriority = AddSortingPriorityForNote(data, sortingPriority);
            }

            return sortingPriority;
        }

    }

    #endregion
}