using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;
using IDossierDocumentProvider = LI.BusinessLayer.Document.IDossierDocumentProvider;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Result sender class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IResultSender" />
    public class ResultSender : BusinessBase, IResultSender
    {

        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The document provider
        /// </summary>
        private readonly IDocumentProvider _documentProvider;

        /// <summary>
        /// The dossier document provider
        /// </summary>
        private readonly IDossierDocumentProvider _dossierDocumentProvider;

        /// <summary>
        /// The email sender
        /// </summary>
        private readonly IEmailSender _emailSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="documentProvider">The document provider.</param>
        /// <param name="dossierDocumentProvider">The dossier document provider.</param>
        /// <param name="emailSender">The email sender.</param>
        public ResultSender(string subSiteCode, IDossierAuthorization dossierAuthorization, IDocumentProvider documentProvider, IDossierDocumentProvider dossierDocumentProvider, IEmailSender emailSender)
        {
            _dossierAuthorization = dossierAuthorization;
            _documentProvider = documentProvider;
            _dossierDocumentProvider = dossierDocumentProvider;
            _emailSender = emailSender;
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
            _documentProvider.SubSiteCode = subSiteCode;
            _dossierDocumentProvider.SubSiteCode = subSiteCode;
            _emailSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _documentProvider.UiCultureCode = uiCultureCode;
            _dossierDocumentProvider.UiCultureCode = uiCultureCode;
            _emailSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the specified email search result request.
        /// </summary>
        /// <param name="request">The email search result request.</param>
        /// <returns>
        /// Returns the status of sending result email.
        /// </returns>
        public string Send(EmailSearchResultRequest request)
        {
            if (request != null && request.SelectedDocuments.HasItem())
            {
                if (request.DossierId.HasValue && request.DossierId.Value > 0 && !IsAuthorizeDossierAccess(request.UserId, request.DossierId.Value))
                {
                    return ResponseStatus.NoAccess;
                }
                var response = _documentProvider.Search(request);
                _dossierDocumentProvider.Process(request, response);
                return _emailSender.Send(request, response);
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Determines whether is authorize dossier access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// True, if is authorize dossier access; otherwise, false.
        /// </returns>
        private bool IsAuthorizeDossierAccess(int userId, long dossierId)
        {
            return _dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { dossierId }, DossierAuthorizationMode.Access);
        }

        #endregion

    }
}