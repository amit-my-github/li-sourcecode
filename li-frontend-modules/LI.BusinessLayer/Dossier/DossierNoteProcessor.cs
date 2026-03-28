using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier note processor class
    /// </summary>
    public class DossierNoteProcessor : BusinessBase, IDossierNoteProcessor
    {

        #region Member variables

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The dossier note status updater
        /// </summary>
        private readonly IDossierNoteStatusUpdater _dossierNoteStatusUpdater;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier document provider
        /// </summary>
        private readonly IDossierDocumentProvider _dossierDocumentProvider;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierNoteProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="dossierNoteStatusUpdater">The dossier note status updater.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierDocumentProvider">The dossier document provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        public DossierNoteProcessor(string subSiteCode, IBatchJobProvider batchJobProvider, IDossierNoteStatusUpdater dossierNoteStatusUpdater, IDossierNoteRepository dossierNoteRepository, IDossierDocumentProvider dossierDocumentProvider, IBatchJobManager batchJobManager)
        {
            _batchJobProvider = batchJobProvider;
            _dossierNoteStatusUpdater = dossierNoteStatusUpdater;
            _dossierNoteRepository = dossierNoteRepository;
            _dossierDocumentProvider = dossierDocumentProvider;
            _batchJobManager = batchJobManager;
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
            _batchJobProvider.SubSiteCode = subSiteCode;
            _dossierNoteStatusUpdater.SubSiteCode = subSiteCode;
            _dossierDocumentProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _dossierNoteStatusUpdater.UiCultureCode = uiCultureCode;
            _dossierDocumentProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the dossier note.
        /// </summary>
        /// <returns>
        /// Returns response 
        /// </returns>
        public string ProcessDossierNote()
        {
            _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierNoteDetails = _dossierNoteRepository.GetDossierNoteDetailsForProcessing();
            var status = UpdateDossierNoteStatus(dossierNoteDetails);
            return status;
        }

        /// <summary>
        /// Updates the dossier note status.
        /// </summary>
        /// <param name="dossierNoteDetails">The dossier note details.</param>
        /// <returns>
        /// Returns batch job status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private string UpdateDossierNoteStatus(DataSet dossierNoteDetails)
        {
            string status = null;
            if (dossierNoteDetails.HasData())
            {
                var dossierNotes = _dossierNoteStatusUpdater.UpdateNoteStatus(dossierNoteDetails.Tables[0].AsEnumerable().Select(x => x.Field<string>("Uuid")).ToList());
                foreach (DataRow dossierNoteDetail in dossierNoteDetails.Tables[0].Rows)
                {
                    var noteId = dossierNoteDetail.Field<long>("ID");
                    var dossierId = dossierNoteDetail.Field<long>("DossierId");
                    var userId = dossierNoteDetail.Field<int>("UserID");
                    try
                    {
                        if (!dossierNotes.Select(x => x.Uuid).Contains(dossierNoteDetail.Field<string>("Uuid")))
                        {
                            var noteBatch = new DossierNoteRequest
                            {
                                DocumentId = dossierNoteDetail.Field<string>("DossierDocDocumentID"),
                                UserId = dossierNoteDetail.Field<int>("UserID"),
                                Authors = dossierNoteDetail.Field<string>("Authors").RemoveASCIIControlCharacters(),
                                IsPublic = dossierNoteDetail.Field<bool>("IsPublic"),
                                NoteId = dossierNoteDetail.Field<long>("ID"),
                                Text = dossierNoteDetail.Field<string>("Text").RemoveASCIIControlCharacters(),
                                Title = dossierNoteDetail.Field<string>("Title").RemoveASCIIControlCharacters(),
                                PublicationDate = dossierNoteDetail.Field<DateTime?>("PublicationDate"),
                                Url = dossierNoteDetail.Field<string>("Url").RemoveASCIIControlCharacters(),
                                CompanyName = dossierNoteDetail.Field<string>("CompanyName"),
                                DossierId = dossierNoteDetail.Field<long>("DossierId")
                            };
                            _dossierDocumentProvider.SaveDossierNote(noteBatch);
                            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Crab call for dossier note having NoteId: {0}, DossierId: {1}, UserId: {2} has been requested", noteBatch.NoteId, noteBatch.DossierId, noteBatch.UserId));
                            Thread.Sleep(50);
                        }
                        status = ResponseStatus.Success;
                    }
                    catch (Exception ex)
                    {
                        ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Error while processing dossier note having NoteId: {0}, DossierId: {1}, UserId: {2}. Error Message: {3}", noteId, dossierId, userId, ex.ToString()));
                        status = ResponseStatus.Fail;
                    }
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No pending dossier note found for processing");
                status = ResponseStatus.NoDataFound;
            }
            return status;
        }

        #endregion

    }
}
