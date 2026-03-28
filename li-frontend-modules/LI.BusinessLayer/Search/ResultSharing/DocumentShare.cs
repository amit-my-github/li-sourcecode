using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Search;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.ResultSharing
{
    /// <summary>
    /// Document share class
    /// </summary>
    public class DocumentShare : BusinessBase, IDocumentShare
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The HTML generator
        /// </summary>
        private readonly IHtmlGenerator _htmlGenerator;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentShare" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="htmlGenerator">The HTML generator.</param>
        public DocumentShare(string subSiteCode, IAppUserRepository appUserRepository, IMailManager mailManager, ISubSiteInformation subSiteInformation, IHtmlGenerator htmlGenerator)
        {
            _appUserRepository = appUserRepository;
            _mailManager = mailManager;
            _subSiteInformation = subSiteInformation;
            _htmlGenerator = htmlGenerator;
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
            _mailManager.SubSiteCode = subSiteCode;
            _htmlGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
            _htmlGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Shares the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documents">The documents.</param>
        public void Share(EmailSearchResultRequest request, ICollection<Model.BusinessModel.SearchV2.Document> documents)
        {
            if (request != null)
            {
                var userData = _appUserRepository.GetUserDetailsByUserId(request.UserId);
                _mailManager.GlobalPlaceholders = request.EmailTemplateData?.GlobalPlaceholders;
                _mailManager.TemplateKey = Core.Common.Constants.Template.SearchResultsEmail;
                var emailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    FromName = userData.FullName,
                    ReplyToEmail = userData.Email,
                    ReplyToName = userData.FullName,
                    IsHtmlBody = true
                };
                var subject = GetEmailSubject(request.EmailSubject, request.SearchType);
                var recipients = request.Recipients.HasItem() ? request.Recipients : new Collection<string>();
                if (request.IsEmailToOwner && !recipients.Contains(userData.Email))
                {
                    recipients.Add(userData.Email);
                }
                foreach (var email in recipients)
                {
                    var data = new DocumentShareData
                    {
                        EmailSearchResultRequest = request,
                        Email = email,
                        EmailData = emailData,
                        Subject = subject
                    };
                    data.Documents.AddRange(documents);
                    SendMail(data);
                }
            }
        }
        
        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="shareData">The share data.</param>
        private void SendMail(DocumentShareData shareData)
        {
            if (shareData != null)
            {
                var emailContent = _htmlGenerator.Generate(shareData);
                var finalResult = shareData.EmailSearchResultRequest.EmailText.Replace(shareData.EmailSearchResultRequest.DocumentPlaceholder, emailContent);
                var templatePlaceholder = new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.CompanyThemePath,  shareData.EmailSearchResultRequest.CompanyThemePath},
                    {Core.Common.Constants.Placeholder.Results, finalResult}
                };
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.SetTemplate();
                _mailManager.Subject = shareData.Subject;
                shareData.EmailData.ToEmail = shareData.Email;
                _mailManager.SendMail(shareData.EmailData);
                _mailManager.TemplatePlaceholders = null;
                _mailManager.TemplateText = null;
                shareData.EmailData.ToEmail = string.Empty;
            }
        }

        /// <summary>
        /// Gets the email subject.
        /// </summary>
        /// <param name="topic">The topic.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns email subject
        /// </returns>
        private string GetEmailSubject(string topic, string searchType)
        {
#pragma warning disable S3358 // Ternary operators should not be nested
            string subject = !string.IsNullOrWhiteSpace(topic)
                ? topic.Trim()
                : string.Equals(searchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase)
                    ? TextResourceManager.GetResource(TextResourceKeys.DocumentShareEmailDossierResultSubject, UiCultureCode)
                    : TextResourceManager.GetResource(TextResourceKeys.DocumentShareEmailSubject, UiCultureCode);
#pragma warning restore S3358 // Ternary operators should not be nested
            if (!string.IsNullOrWhiteSpace(subject))
            {
                subject = Regex.Replace(subject, "@SiteName@", _subSiteInformation.GetSiteNameByCode(SubSiteCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            return subject;
        }

        #endregion

    }
}