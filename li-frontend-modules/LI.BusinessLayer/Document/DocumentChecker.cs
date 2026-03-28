using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using System;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document checker class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentChecker" />
    public class DocumentChecker : BusinessBase, IDocumentChecker
    {
        #region Member variables

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;

        /// <summary>
        /// The access checker
        /// </summary>
        private readonly IAccessChecker _accessChecker;

        /// <summary>
        /// The document information provider
        /// </summary>
        private readonly IDocumentInformationProvider _documentInformationProvider;

        /// <summary>
        /// The feature access provider
        /// </summary>
        private readonly IFeatureAccessProvider _featureAccessProvider;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private readonly IUserPreferencesRepository _userPreferencesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentChecker" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        /// <param name="accessChecker">The access checker.</param>
        /// <param name="documentInformationProvider">The document information provider.</param>
        /// <param name="featureAccessProvider">The feature access provider.</param>
        /// <param name="userPreferencesRepository">The user preferences repository.</param>
        public DocumentChecker(string subSiteCode, IFallbackStatusProvider fallbackStatusProvider, IAccessChecker accessChecker, IDocumentInformationProvider documentInformationProvider, IFeatureAccessProvider featureAccessProvider, IUserPreferencesRepository userPreferencesRepository)
        {
            _fallbackStatusProvider = fallbackStatusProvider;
            _accessChecker = accessChecker;
            _documentInformationProvider = documentInformationProvider;
            _featureAccessProvider = featureAccessProvider;
            _userPreferencesRepository = userPreferencesRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        public string DocumentUrl { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _fallbackStatusProvider.SubSiteCode = subSiteCode;
            _accessChecker.SubSiteCode = subSiteCode;
            _documentInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
            _accessChecker.UiCultureCode = uiCultureCode;
            _documentInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Checks the status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document check response
        /// </returns>
        public DocumentCheckResponse CheckStatus(DocumentCheckRequest request)
        {
            var response = new DocumentCheckResponse { Status = ContentResponseStatus.DocumentNotFound };
            DocumentUrl = null;
            if (request != null && (!string.IsNullOrWhiteSpace(request.DocumentId) || !string.IsNullOrWhiteSpace(request.Url)))
            {
                if (string.IsNullOrWhiteSpace(request.DocumentId) && !string.IsNullOrWhiteSpace(request.Url) && DocumentUtility.IsLocalFile(request.Url))
                {
                    response.Status = ContentResponseStatus.Success;
                    response.IsFallbackOn = false;
                    return response;
                }

                var documentAccessCheckResponse = _accessChecker.GetDocumentWithAccessCheck(new DocumentAccessCheckRequest
                {
                    UserId = request.UserId,
                    CompanyId = request.CompanyId,
                    DocumentId = request.DocumentId,
                    Url = request.Url,
                    Publisher = request.Publisher,
                    Source = request.Source,
                    CheckAccessOfUrl = request.IsRequestedFromTree,
                    IsAnonymousUser = request.IsAnonymousUser
                });
                if (documentAccessCheckResponse == null || string.Equals(documentAccessCheckResponse.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) || string.Equals(documentAccessCheckResponse.Status, ResponseStatus.DocumentNotFound, StringComparison.OrdinalIgnoreCase))
                {
                    response.Status = documentAccessCheckResponse == null ? ContentResponseStatus.NoAccess : DocumentContentProvider.MapResponseStatus(documentAccessCheckResponse.Status);
                    response.DocumentId = documentAccessCheckResponse?.DocumentData?.Id;
                    return response;
                }

                var documentData = documentAccessCheckResponse.DocumentData ?? new DocumentData();
                DocumentUrl = GetUrl(documentData.Id, documentData.Url);
                if (DocumentUtility.IsLocalFile(DocumentUrl))
                {
                    response.Status = ContentResponseStatus.Success;
                    response.IsFallbackOn = false;
                    return response;
                }
                SetFallbackRequestData(request, documentData);
                if (IsWettenDocumentOpenPreferenceSet(request, response, documentData))
                {
                    return response;
                }
                else if (IsRechtspraakDocumentOpenPreferenceSet(request, response, documentData))
                {
                    return response;
                }
                else
                {
                    var isFallbackOn = GetFallbackStatus(request, documentData);
                    if (!isFallbackOn && string.IsNullOrWhiteSpace(DocumentUrl))
                    {
                        response.Status = ContentResponseStatus.DocumentNotFound;
                        response.DocumentId = documentData.Id;
                        return response;
                    }
                    response.Status = ContentResponseStatus.Success;
                    response.DocumentId = documentData.Id;
                    response.IsFallbackOn = isFallbackOn;
                    response.DocumentData = documentData;
                    response.IsBook = !string.IsNullOrWhiteSpace(documentData.SourceType) && SourceUtility.IsBook(documentData.SourceType);
                    response.AllowLocalPresentation = response.IsBook || _fallbackStatusProvider.IsLocalPresentationSource();
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="documentUrl">The document URL.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        public string GetUrl(string documentId, string documentUrl)
        {
            if (!string.IsNullOrWhiteSpace(documentUrl))
            {
                if (!string.IsNullOrWhiteSpace(documentId) && documentId.IsNumeric())
                {
                    documentUrl = _documentInformationProvider.GetDocumentUrlById(documentId, documentUrl);
                }
                return documentUrl;
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <returns>
        /// Returns fallback status
        /// </returns>
        private bool GetFallbackStatus(DocumentCheckRequest request, DocumentData documentData)
        {
            var isFallbackOn = false;
            if (request.ForceFallback || request.IsAnonymousUser)
            {
                isFallbackOn = true;
            }
            else if (!string.IsNullOrWhiteSpace(documentData.Id) && (!string.IsNullOrWhiteSpace(documentData.Publisher) || documentData.Sources.HasItem()))
            {
                isFallbackOn = _fallbackStatusProvider.GetStatus();
            }
            return isFallbackOn || DocumentUtility.IsProtectedContentUrl(DocumentUrl);
        }

        /// <summary>
        /// Sets the fallback request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        private void SetFallbackRequestData(DocumentCheckRequest request, DocumentData documentData)
        {
            _fallbackStatusProvider.CompanyId = request.CompanyId;
            _fallbackStatusProvider.Publisher = documentData.Publisher;
            _fallbackStatusProvider.Sources.Clear();
            _fallbackStatusProvider.Sources.AddRange(documentData.Sources);
            _fallbackStatusProvider.DocumentUrl = DocumentUrl;
            _fallbackStatusProvider.IsKluwerEipEnabledForCompany = request.UseKluwerNavigator;
            _fallbackStatusProvider.PublicationDate = documentData.PublicationDate;
        }

        /// <summary>
        /// Determines wetten document open preference.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="documentData">The document data.</param>
        /// <returns>
        ///   <c>true</c> if wetten document open preference is set; otherwise, <c>false</c>.
        /// </returns>
        private bool IsWettenDocumentOpenPreferenceSet(DocumentCheckRequest request, DocumentCheckResponse response, DocumentData documentData)
        {
            var isPreferenceSet = false;
            if (documentData.Sources != null && documentData.Sources.Count > 0 && documentData.Sources.Contains(SourceName.Wetten) && _featureAccessProvider.IsEnable(request.UserId, FeatureCode.LawDocumentOpenPreference))
            {
                var userPreference = _userPreferencesRepository.GetWettenDocumentOpenPreference(request.UserId);
                if (string.Equals(userPreference, DocumentOpenPreferenceType.InView, StringComparison.OrdinalIgnoreCase))
                {
                    var documentSpecialFeatureUrl = _documentInformationProvider.GetSpecialFeatureUrl(request.DocumentId, SpecialFeatureLinkType.LawNavigator);
                    if (!string.IsNullOrWhiteSpace(documentSpecialFeatureUrl))
                    {
                        response.Status = ContentApiResponseStatus.Success;
                        response.WettenDocumentOpenPreference = DocumentOpenPreferenceType.InView;
                        response.DocumentId = documentData.Id;
                        response.DocumentData = documentData;
                        response.DocumentData.Url = documentSpecialFeatureUrl;
                        response.ShowLawBrowser = false;
                        isPreferenceSet = true;
                    }
                }
                else if (string.Equals(userPreference, DocumentOpenPreferenceType.Source, StringComparison.OrdinalIgnoreCase))
                {
                    response.Status = ContentApiResponseStatus.Success;
                    response.WettenDocumentOpenPreference = DocumentOpenPreferenceType.Source;
                    response.DocumentId = documentData.Id;
                    response.DocumentData = documentData;
                    response.ShowLawBrowser = false;
                    isPreferenceSet = true;
                }
            }
            if (!isPreferenceSet && _fallbackStatusProvider.IsLawBrowserSource())
            {
                response.Status = ContentResponseStatus.Success;
                response.DocumentId = documentData.Id;
                response.ShowLawBrowser = true;
                response.DocumentData = documentData;
                isPreferenceSet = true;
            }
            return isPreferenceSet;
        }

        /// <summary>
        /// Determines rechtspraak document open preference.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="documentData">The document data.</param>
        /// <returns>
        ///   <c>true</c>if Rechtspraak.nl document open preference is set; otherwise, <c>false</c>.
        /// </returns>
        private bool IsRechtspraakDocumentOpenPreferenceSet(DocumentCheckRequest request, DocumentCheckResponse response, DocumentData documentData)
        {
            var isPreferenceSet = false;
            if (documentData.Sources != null && documentData.Sources.Count > 0 && documentData.Sources.Contains(SourceName.RechtspraakSource) && _featureAccessProvider.IsEnable(request.UserId, FeatureCode.JurisprudenceDocumentOpenPreference))
            {
                var userPreference = _userPreferencesRepository.GetRechtspraakDocumentOpenPreference(request.UserId);
                if (string.Equals(userPreference, DocumentOpenPreferenceType.Source, StringComparison.OrdinalIgnoreCase))
                {
                    response.Status = ContentApiResponseStatus.Success;
                    response.DocumentId = documentData.Id;
                    response.DocumentData = documentData;
                    isPreferenceSet = true;
                }
            }
            if (!isPreferenceSet && _fallbackStatusProvider.IsEligibleForJurisprudenceViewer())
            {
                response.Status = ContentResponseStatus.Success;
                response.DocumentId = documentData.Id;
                response.ShowJurisprudenceViewer = true;
                response.DocumentData = documentData;
                isPreferenceSet = true;
            }
            return isPreferenceSet;
        }

        #endregion
    }
}
