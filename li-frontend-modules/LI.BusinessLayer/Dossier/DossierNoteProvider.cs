using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier note provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDossierNoteProvider" />
    public class DossierNoteProvider : BusinessBase, IDossierNoteProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierNoteProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        public DossierNoteProvider(string subSiteCode, IDossierAuthorization dossierAuthorization, IDossierRepository dossierRepository, IDossierNoteRepository dossierNoteRepository)
        {
            _dossierAuthorization = dossierAuthorization;
            _dossierRepository = dossierRepository;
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
        /// Gets the dossier note details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the dossier note details</returns>
        public DossierNoteResponse GetDossierNoteDetails(DossierNoteDetailRequest request)
        {
            DossierNoteResponse response = null;
            if (request != null)
            {
                response = new DossierNoteResponse();
                if (!_dossierAuthorization.AuthorizeDossierAccess(request.UserId, new List<long>(new[] { request.DossierId }), DossierAuthorizationMode.Access))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                var isEnableSharingWithExternalCompany = _dossierRepository.IsEnableSharingWithExternalCompany(request.DossierId);
                _dossierNoteRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierNote = _dossierNoteRepository.GetDossierNoteDetailsById(request.NoteId, request.UserId, request.CompanyId, request.DossierId, isEnableSharingWithExternalCompany);
                if (dossierNote.HasData())
                {
                    var dossierNoteDetail = dossierNote.Tables[0];
                    if (string.Equals(request.Mode, DossierNoteAccessType.Write, StringComparison.OrdinalIgnoreCase))
                    {
                        response.Title = dossierNoteDetail.Rows[0].Field<string>("Title");
                        response.Text = string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("Text")) ? string.Empty : dossierNoteDetail.Rows[0].Field<string>("Text");
                        response.Uuid = dossierNoteDetail.Rows[0].Field<string>("Uuid");
                        response.UserId = dossierNoteDetail.Rows[0].Field<int>("UserID");
                        response.DossierDocumentId = dossierNoteDetail.Rows[0].Field<long?>("DossierDocID") ?? 0;
                        response.DocumentId = !string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("DocumentID")) ? dossierNoteDetail.Rows[0].Field<string>("DocumentID") : string.Empty;
                        response.IsPublic = dossierNoteDetail.Rows[0].Field<bool>("IsPublic");
                        response.Url = !string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("Url")) ? dossierNoteDetail.Rows[0].Field<string>("Url") : string.Empty;
                        response.Authors = !string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("Authors")) ? dossierNoteDetail.Rows[0].Field<string>("Authors") : string.Empty;
                        response.PublicationDate = dossierNoteDetail.Rows[0].Field<DateTime?>("PublicationDate");
                    }
                    else
                    {
                        response.Title = dossierNoteDetail.Rows[0].Field<string>("Title");
                        response.UserId = dossierNoteDetail.Rows[0].Field<int>("UserID");
                        response.IsPublic = dossierNoteDetail.Rows[0].Field<bool>("IsPublic");
                        var informationDate = !dossierNoteDetail.Rows[0].IsNull("DateModified") ? dossierNoteDetail.Rows[0].Field<DateTime>("DateModified") : dossierNoteDetail.Rows[0].Field<DateTime>("DateAdded");
                        var userName = !string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("FullName")) ? dossierNoteDetail.Rows[0].Field<string>("FullName") : dossierNoteDetail.Rows[0].Field<string>("UserName");
                        response.AdditionalText = string.Format(CultureInfo.InvariantCulture, "{0} {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.DossierResultNotePreviewLastUpdatedBy, UiCultureCode), userName, CultureHelper.GetShortDate(UiCultureCode, informationDate));
                        response.Text = string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("Text")) ? string.Empty : dossierNoteDetail.Rows[0].Field<string>("Text");
                        response.Url = !string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("Url")) ? dossierNoteDetail.Rows[0].Field<string>("Url") : string.Empty;
                        response.Authors = !string.IsNullOrWhiteSpace(dossierNoteDetail.Rows[0].Field<string>("Authors")) ? dossierNoteDetail.Rows[0].Field<string>("Authors") : string.Empty;
                        response.PublicationDate = dossierNoteDetail.Rows[0].Field<DateTime?>("PublicationDate");
                    }
                    if (response.UserId == request.UserId)
                    {
                        response.IsOwner = true;
                    }
                    response.Status = ResponseStatus.Success;
                }
            }
            return response;
        }

        #endregion
    }
}