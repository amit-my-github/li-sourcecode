using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Integrations.Itext;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.IO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.HelpCenter.Email;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.HelpCenter.Email
{
    /// <summary>
    /// Help center email provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IHelpCenterEmailProvider" />
    public class HelpCenterEmailProvider : BusinessBase, IHelpCenterEmailProvider
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The help center HTML generator
        /// </summary>
        private readonly IHelpCenterHtmlGenerator _helpCenterHtmlGenerator;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpCenterEmailProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="helpCenterHtmlGenerator">The help center HTML generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public HelpCenterEmailProvider(string subSiteCode, IAppUserRepository appUserRepository, IHelpCenterHtmlGenerator helpCenterHtmlGenerator, IMailManager mailManager, IFileWrapper fileWrapper)
        {
            _appUserRepository = appUserRepository;
            _helpCenterHtmlGenerator = helpCenterHtmlGenerator;
            _mailManager = mailManager;
            _fileWrapper = fileWrapper;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The HTML content
        /// </summary>
        private string _htmlContent = string.Empty;

        /// <summary>
        /// The PDF help center version2
        /// </summary>
        private const string PdfHelpCenterVersion2 = "Content\\PdfHelpCenter_v2.html";

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _helpCenterHtmlGenerator.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _helpCenterHtmlGenerator.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the email.
        /// </summary>
        /// <param name="helpCenterDetails">The help center details.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public bool SendEmail(DataSet helpCenterDetails, int userId)
        {
            var isMailSent = false;
            if (!helpCenterDetails.HasData() || userId == 0) return false;
            var generatedHtmlContent = _helpCenterHtmlGenerator.Generate(helpCenterDetails);
            if (generatedHtmlContent.GeneratedHtmlList.HasItem())
            {
                isMailSent = Send(generatedHtmlContent, userId);
            }
            return isMailSent;
        }

        /// <summary>
        /// Sends the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns status</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private bool Send(EmailHtmlProvider requestData, int userId)
        {
            var userEmail = _appUserRepository.GetEmailByUserId(userId);
            if (string.IsNullOrWhiteSpace(userEmail)) return false;
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = userEmail,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.Subject = TextResourceManager.GetResource(TextResourceKeys.HelpCenterMailSubject, UiCultureCode);
            _mailManager.TemplateKey = Core.Common.Constants.Template.HelpCenterExport;
            _mailManager.TemplatePlaceholders = null;
            if (requestData != null && requestData.GeneratedHtmlList.Count > 0)
            {
                foreach (var item in requestData.GeneratedHtmlList.Where(item => !string.IsNullOrWhiteSpace(item.GeneratedHtml)))
                {
                    item.HtmlTitle = string.IsNullOrWhiteSpace(item.HtmlTitle) ? PdfPageSetup.PdfDefaultHeader : item.HtmlTitle;
                    var fileName = PathFormatter.RemoveInvalidCharsFromFileName(item.HtmlTitle.Replace(" ", "_")) + ".pdf";
                    var byteArray = GetPdf(item);
                    mailData.MailAttachment.Add(new Attachment(new MemoryStream(byteArray), fileName, "application/pdf"));
                }
            }
            _mailManager.SetTemplate();
            return _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Gets the PDF.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns binary array
        /// </returns>
        private byte[] GetPdf(EmailHtmlDetails requestData)
        {
            var pdfData = new byte[0];
            var htmlTemplate = GetHtmlTemplateContent();
            if (!string.IsNullOrWhiteSpace(htmlTemplate))
            {
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{HELPCENTER_DATE\}", CultureHelper.GetShortDate(UiCultureCode, DateTime.Now), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{HELPCENTER_COMPANY\}", PdfPageSetup.PdfDefaultHeader, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{HELPCENTER_BODY\}", requestData.GeneratedHtml, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                ItextConfigurationManager.Initialize();
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{HELPCENTER_PDF_PAGE\}", TextResourceManager.GetResource(TextResourceKeys.PdfPageNumber, UiCultureCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{OF\}", TextResourceManager.GetResource(TextResourceKeys.PdfFooterOfText, UiCultureCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                pdfData = PdfGenerator.Generate(htmlTemplate);
            }
            return pdfData;
        }

        /// <summary>
        /// Gets the content of the HTML template.
        /// </summary>
        /// <returns>
        /// Returns the HTML template content
        /// </returns>
        private string GetHtmlTemplateContent()
        {
            if (string.IsNullOrWhiteSpace(_htmlContent))
            {
                _htmlContent = _fileWrapper.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PdfHelpCenterVersion2));
            }
            return _htmlContent;
        }

        #endregion
    }
}
