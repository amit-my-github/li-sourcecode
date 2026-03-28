using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.SearchV2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier pending document class
    /// </summary>
    public class DossierPendingDocument : BusinessBase, IDossierPendingDocument
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier note display property provider
        /// </summary>
        private readonly IDossierNoteDisplayPropertyProvider _dossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The _dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierPendingDocument" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierNoteDisplayPropertyProvider">The dossier note display property provider.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        public DossierPendingDocument(string subSiteCode, IDossierAuthorization dossierAuthorization, IDossierNoteDisplayPropertyProvider dossierNoteDisplayPropertyProvider, IDossierRepository dossierRepository)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierNoteDisplayPropertyProvider = dossierNoteDisplayPropertyProvider;
            _dossierRepository = dossierRepository;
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
            _dossierNoteDisplayPropertyProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _dossierNoteDisplayPropertyProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the pending documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>
        /// Returns pending documents of dossier
        /// </returns>
        public ICollection<Model.BusinessModel.SearchV2.Document> GetPendingDocuments(long dossierId, int userId, ICollection<long> noteIds)
        {
            _dossierRepository.ConnectionString = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (_dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.Access))
            {
                var pendingDocument = _dossierRepository.GetPendingNotes(dossierId, userId, noteIds);
                if (pendingDocument.HasData())
                {
                    return GetDocuments(pendingDocument);
                }
            }
            return new List<Model.BusinessModel.SearchV2.Document>();
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <param name="pendingDocuments">The pending documents.</param>
        /// <returns>
        /// Returns all pending documents
        /// </returns>
        private ICollection<Model.BusinessModel.SearchV2.Document> GetDocuments(DataSet pendingDocuments)
        {
            return (pendingDocuments.Tables[0].Rows.Cast<DataRow>().Select(item => new Model.BusinessModel.SearchV2.Document
            {
                Id = item.Field<string>("ID"),
                Title = item.Field<string>("Title"),
                DisplayTitle = item.Field<string>("Title"),
                DisplaySubtitle = _dossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(item.Field<string>("Subtitle"), item.Field<DateTime>("DateUpdated"), true),
                ResultDocumentType = ResultDocumentType.DossierNote,
                DossierSearchInformation = new DossierSearchInformation
                {
                    NoteId = item.Field<long?>("NoteId"),
                    DossierNoteUrl = item.Field<string>("Url"),
                    DossierDocumentId = item["DossierDocumentId"] != DBNull.Value ? item.Field<long?>("DossierDocumentId") : null,
                    DossierSortingPriority = item.Field<int?>("SortingPriority"),
                    IsPendingNote = true
                }
            })).ToList();
        }

        #endregion
    }
}