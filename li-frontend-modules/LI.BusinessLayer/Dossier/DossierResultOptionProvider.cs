using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier result option provider class
    /// </summary>
    /// <seealso cref="IDossierResultOptionProvider" />
    public class DossierResultOptionProvider : BusinessBase, IDossierResultOptionProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The document option provider
        /// </summary>
        private readonly IDocumentOptionProvider _documentOptionProvider;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        #endregion

        #region Constructors & Finalizers 

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierResultOptionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="documentOptionProvider">The document option provider.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        public DossierResultOptionProvider(string subSiteCode, IDossierAuthorization dossierAuthorization, IDocumentOptionProvider documentOptionProvider, IDossierNoteRepository dossierNoteRepository)
        {
            _dossierAuthorization = dossierAuthorization;
            _documentOptionProvider = documentOptionProvider;
            _dossierNoteRepository = dossierNoteRepository;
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
            _documentOptionProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _documentOptionProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the dossier result option.
        /// </summary>
        /// <param name="dossierResultOptionRequest">The dossier result option request.</param>
        /// <returns>
        /// Returns dossier result option response.
        /// </returns>
        public DossierResultOptionResponse GetDossierResultOption(DossierResultOptionRequest dossierResultOptionRequest)
        {
            DossierResultOptionResponse dossierResultOptionResponse = null;
            if (dossierResultOptionRequest != null && dossierResultOptionRequest.DossierId > 0 && dossierResultOptionRequest.UserId > 0 && _dossierAuthorization.AuthorizeDossierAccess(dossierResultOptionRequest.UserId, new List<long> { dossierResultOptionRequest.DossierId }, DossierAuthorizationMode.Access))
            {
                dossierResultOptionResponse = new DossierResultOptionResponse();
                Parallel.Invoke(
                        () => { dossierResultOptionResponse.DocumentOptionResponse = GetDocumentAndSourceOption(dossierResultOptionRequest); },
                        () => { dossierResultOptionResponse.DossierNoteOptionResponse = GetDossierNoteOption(dossierResultOptionRequest); });
            }
            return dossierResultOptionResponse;
        }

        /// <summary>
        /// Gets the document and source option response.
        /// </summary>
        /// <param name="dossierResultOptionRequest">The dossier result option request.</param>
        /// <returns>
        /// Returns document and source options as response.
        /// </returns>
        private DocumentOptionResponse GetDocumentAndSourceOption(DossierResultOptionRequest dossierResultOptionRequest)
        {
            if (dossierResultOptionRequest.Documents.Any())
            {
                var documentOptionRequest = new DocumentOptionRequest { UserId = dossierResultOptionRequest.UserId, CompanyId = dossierResultOptionRequest.CompanyId, SearchType = SearchType.Dossier, DossierId = dossierResultOptionRequest.DossierId };
                documentOptionRequest.DocumentOptionRequestMetadata.AddRange(dossierResultOptionRequest.Documents);
                return _documentOptionProvider.GetOption(documentOptionRequest);
            }
            return null;
        }

        /// <summary>
        /// Gets the dossier note option.
        /// </summary>
        /// <param name="dossierResultOptionRequest">The dossier result option request.</param>
        /// <returns>
        /// Returns dossier note option response.
        /// </returns>
        private DossierNoteOptionResponse GetDossierNoteOption(DossierResultOptionRequest dossierResultOptionRequest)
        {
            DossierNoteOptionResponse dossierNoteOptionResponse = null;
            if (dossierResultOptionRequest.DossierNoteIds.Any())
            {
                _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierNoteData = _dossierNoteRepository.GetDossierNoteDetail(dossierResultOptionRequest.DossierNoteIds, dossierResultOptionRequest.UserId);
                if (dossierNoteData.HasData())
                {
                    dossierNoteOptionResponse = new DossierNoteOptionResponse();
                    foreach (DataRow dossietNote in dossierNoteData.Tables[0].Rows)
                    {
                        var dossierNoteOptionResponseMetadata = new DossierNoteOptionResponseMetadata
                        {
                            DossierNoteId = dossietNote.Field<long>("DossierNoteId"),
                            UniqueId = dossietNote.Field<string>("Uuid"),
                            NoteUrl = dossietNote.Field<string>("Url"),
                            Status = dossietNote.Field<string>("Status")
                        };
                        dossierNoteOptionResponse.DossierNoteOptionResponseMetadata.Add(dossierNoteOptionResponseMetadata);
                    }
                }
            }
            return dossierNoteOptionResponse;
        }

        #endregion
    }
}