using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.SearchV2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using IDossierNoteDisplayPropertyProvider = LI.BusinessLayer.Dossier.IDossierNoteDisplayPropertyProvider;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Dossier document parser class.
    /// </summary>
    public class DossierDocumentParser : BusinessBase, IDossierDocumentParser
    {
        #region Member variables

        /// <summary>
        /// Gets or sets the dossier note repository.
        /// </summary>
        /// <value>
        /// The dossier note repository.
        /// </value>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierDocRepository _dossierDocRepository;

        /// <summary>
        /// The dossier note display property provider
        /// </summary>
        private readonly IDossierNoteDisplayPropertyProvider _dossierNoteDisplayPropertyProvider;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierDocumentParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="dossierDocRepository">The dossier document repository.</param>
        /// <param name="dossierNoteDisplayPropertyProvider">The dossier note display property provider.</param>
        public DossierDocumentParser(string subSiteCode, IDossierNoteRepository dossierNoteRepository, IDossierDocRepository dossierDocRepository, IDossierNoteDisplayPropertyProvider dossierNoteDisplayPropertyProvider)
        {
            _dossierNoteRepository = dossierNoteRepository;
            _dossierDocRepository = dossierDocRepository;
            _dossierNoteDisplayPropertyProvider = dossierNoteDisplayPropertyProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is dossier export call.
        /// </summary>
        /// <value>
        /// True, if this instance is dossier export call; otherwise, false.
        /// </value>
        public bool IsDossierExportCall { get; set; }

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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierNoteDisplayPropertyProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses the dossier documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void ParseDossierDocuments(ICollection<Model.BusinessModel.SearchV2.Document> documents, long dossierId)
        {
            if (documents != null && documents.Count > 0)
            {
                var dossierNoteDocuments = documents.Where(x => string.Equals(x.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase)).Select(x => x.Id).ToList();
                _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierNoteDetail = _dossierNoteRepository.GetDossierNoteDetail(dossierNoteDocuments);
                var dossierDocDetails = new List<LI.Data.Entity.DTO.DossierDocDTO>();
                if (dossierId > 0)
                {
                    var documentIds = documents.Where(x => !string.Equals(x.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase)).Select(x => x.Id).ToList();
                    dossierDocDetails = _dossierDocRepository.GetDossierDocDetail(documentIds, dossierId) as List<LI.Data.Entity.DTO.DossierDocDTO>;
                }
                ParseDocuments(documents, dossierDocDetails, dossierNoteDetail);
            }
        }

        /// <summary>
        /// Parses the documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierDocDetails">The dossier document details.</param>
        /// <param name="dossierNoteDetail">The dossier note detail.</param>
        private void ParseDocuments(ICollection<Model.BusinessModel.SearchV2.Document> documents, ICollection<LI.Data.Entity.DTO.DossierDocDTO> dossierDocDetails, DataSet dossierNoteDetail)
        {
            foreach (var document in documents)
            {
                if (document.DossierSearchInformation == null)
                {
                    document.DossierSearchInformation = new DossierSearchInformation();
                }
                if (string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase))
                {
                    var noteText = string.Empty;
                    if (dossierNoteDetail != null && dossierNoteDetail.Tables[0].Rows.Count > 0)
                    {
                        var document1 = document;
                        var noteDetail = dossierNoteDetail.Tables[0].AsEnumerable().Where(x => string.Equals(x.Field<string>("DocumentID"), document1.Id, StringComparison.OrdinalIgnoreCase)).ToArray();
                        if (noteDetail.Length > 0)
                        {
                            var note = noteDetail[0];
                            document.DossierSearchInformation.NoteUuid = note.Field<string>("UUID");
                            document.DossierSearchInformation.NoteId = note.Field<long>("ID");
                            document.DossierSearchInformation.NoteDateUpdated = note.Field<DateTime>("DateUpdated");
                            document.DossierSearchInformation.DossierSortingPriority = note.Field<int?>("SortingPrio");
                            document.DossierSearchInformation.DossierNoteUrl = note.Field<string>("URL");
                            noteText = note.Field<string>("Text");
                            document.DossierSearchInformation.DossierDocumentId = note.Field<long>("DossierDocId");
                            document.DossierSearchInformation.DocumentAddedDate = note.Field<DateTime>("DocAddedDate");
                        }
                    }
                    document.DisplaySubtitle = _dossierNoteDisplayPropertyProvider.GetDossierNoteSubtitle(noteText, document.DossierSearchInformation.NoteDateUpdated ?? DateTime.MinValue, !IsDossierExportCall);
                    document.DisplaySummary = _dossierNoteDisplayPropertyProvider.GetDossierNoteSummary(noteText, document.DossierSearchInformation.NoteDateUpdated ?? DateTime.MinValue, !IsDossierExportCall);
                }
                else
                {
                    if (dossierDocDetails != null && dossierDocDetails.Count > 0)
                    {
                        var doc = document;
                        var dossierDocDetail = dossierDocDetails.FirstOrDefault(x => x.DocumentID == doc.Id);
                        if (dossierDocDetail != null)
                        {
                            document.DossierSearchInformation.DossierSortingPriority = dossierDocDetail.SortingPrio;
                            document.DossierSearchInformation.DossierDocumentId = dossierDocDetail.ID;
                            document.DossierSearchInformation.DocumentAddedDate = dossierDocDetail.DocAddedDate;
                        }
                    }
                }
            }
        }

        #endregion
    }
}
