using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.ResultSharing;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using System;
using System.Globalization;
using System.Text;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Email sender class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IEmailSender" />
    public class EmailSender : BusinessBase, IEmailSender
    {

        #region Member variables

        /// <summary>
        /// The document share
        /// </summary>
        private readonly IDocumentShare _documentShare;

        /// <summary>
        /// The user email history manager
        /// </summary>
        private readonly IUserEmailHistoryManager _userEmailHistoryManager;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The dossier note management
        /// </summary>
        private readonly IDossierNoteManagement _dossierNoteManagement;

        #endregion

        #region Constructors & Finalizers
        /// <summary>
        /// Initializes a new instance of the <see cref="EmailSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentShare">The document share.</param>
        /// <param name="userEmailHistoryManager">The user email history manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="dossierNoteManagement">The dossier note management.</param>
        public EmailSender(string subSiteCode, IDocumentShare documentShare, IUserEmailHistoryManager userEmailHistoryManager, ILogger logger, ISubSiteInformation subSiteInformation, IDossierNoteManagement dossierNoteManagement)
        {
            _userEmailHistoryManager = userEmailHistoryManager;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _dossierNoteManagement = dossierNoteManagement;
            _documentShare = documentShare;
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
            _documentShare.SubSiteCode = subSiteCode;
            _userEmailHistoryManager.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _dossierNoteManagement.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _documentShare.UiCultureCode = uiCultureCode;
            _userEmailHistoryManager.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _dossierNoteManagement.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResponse">The search response.</param>
        /// <returns>
        /// Returns status of sending status.
        /// </returns>
        public string Send(EmailSearchResultRequest request, SearchResponse searchResponse)
        {
            if (searchResponse.Documents.HasItem())
            {
                SendMail(request, searchResponse);
                UpdateUserEmailHistory(request);
                Log(request);
                return ResponseStatus.Success;
            }
            return ResponseStatus.DocumentNotFound;
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchResponse">The search response.</param>
        private void SendMail(EmailSearchResultRequest request, SearchResponse searchResponse)
        {
            SetEmailTextWithDocumentsPlaceholder(request);
            _documentShare.Share(request, searchResponse.Documents);
        }

        /// <summary>
        /// Sets the email text with documents placeholder.
        /// </summary>
        /// <param name="request">The request.</param>
        private static void SetEmailTextWithDocumentsPlaceholder(EmailSearchResultRequest request)
        {
            request.EmailText = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", string.IsNullOrWhiteSpace(request.EmailGreeting) ? string.Empty : request.EmailGreeting.Replace("\n", "<br>"), "<br><br>", Core.Common.Constants.Placeholder.EmailDocuments, "<br><br>", string.IsNullOrWhiteSpace(request.EmailSignature) ? string.Empty : request.EmailSignature.Replace("\n", "<br>"));
            request.DocumentPlaceholder = Core.Common.Constants.Placeholder.EmailDocuments;
        }

        /// <summary>
        /// Updates the user email history.
        /// </summary>
        /// <param name="request">The request.</param>
        private void UpdateUserEmailHistory(EmailSearchResultRequest request)
        {
            _userEmailHistoryManager.Update(request.Recipients, request.UserId);
        }

        /// <summary>
        /// Logs the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        private void Log(EmailSearchResultRequest request)
        {
            if (request.SelectedDocuments.HasItem())
            {
                foreach (var document in request.SelectedDocuments)
                {
                    var usageData = new ApplicationUsageLog
                    {
                        ChangesMade = GetLoggingDetail(request),
                        EventId = EventType.DocumentShareViaEmail,
                        UserId = request.UserId,
                        CompanyId = request.CompanyId,
                        Department = request.Department,
                        FunctionArea = request.FunctionArea,
                        IsUserDataSet = true,
                        Timestamp = DateTime.Now,
                        SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                        DocumentId = document.DocumentId,
                        Remarks = GetAdditionalRemarks(document),
                        LanguageCode = UiCultureCode
                    };
                    _logger.LogApplicationUsage(usageData);
                }
            }
        }

        /// <summary>
        /// Gets the additional remarks.
        /// </summary>
        /// <param name="emailResultDocumentMetadata">The email result document metadata.</param>
        /// <returns></returns>
        private string GetAdditionalRemarks(EmailResultDocumentMetadata emailResultDocumentMetadata)
        {
            var additionalRemarks = string.Empty;
            if (emailResultDocumentMetadata.IsPendingNote.HasValue && emailResultDocumentMetadata.IsPendingNote.Value)
            {
                additionalRemarks = string.Concat(DocumentShareChangeLog.Uuid, _dossierNoteManagement.GetUuidForPendingNote(Convert.ToInt32(emailResultDocumentMetadata.DocumentId, CultureInfo.InvariantCulture)) ?? string.Empty);
            }
            return additionalRemarks;
        }

        /// <summary>
        /// Gets the logging detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns logging details.</returns>
        private static string GetLoggingDetail(EmailSearchResultRequest request)
        {
            return new StringBuilder()
            .Append(string.Concat(DocumentShareChangeLog.SendOtherEmailAddress, request.HasOtherEmailAddress.ToYesNo(), TextSymbol.Linefeed))
            .Append(string.Concat(DocumentShareChangeLog.SendCopyToMyself, request.IsEmailToOwner.ToYesNo(), TextSymbol.Linefeed))
            .Append(string.Concat(DocumentShareChangeLog.RecentEmailAddresses, request.HasRecentEmailListChecked.ToYesNo(), TextSymbol.Linefeed))
            .Append(string.Concat(DocumentShareChangeLog.EmailSubject, (!string.IsNullOrWhiteSpace(request.EmailSubject)).ToYesNo(), TextSymbol.Linefeed))
            .Append(string.Concat(DocumentShareChangeLog.EmailText, (!string.IsNullOrWhiteSpace(request.EmailGreeting)).ToYesNo(), TextSymbol.Linefeed))
            .Append(string.Concat(DocumentShareChangeLog.EmailSignature, (!string.IsNullOrWhiteSpace(request.EmailSignature)).ToYesNo(), TextSymbol.Linefeed)).ToString();
        }

        #endregion

    }
}
