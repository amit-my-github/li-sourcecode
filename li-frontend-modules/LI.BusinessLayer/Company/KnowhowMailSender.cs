using HtmlTags;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Resources.Localization;
using System.Collections.Generic;
using System.Text;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Knowhow mail sender class
    /// </summary>
    public class KnowhowMailSender : BusinessBase, IKnowhowMailSender
    {
        #region Member variables

        /// <summary>
        /// The knowhow repository
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The font family
        /// </summary>
        private const string FontFamily = "Arial, Helvetica, sans-serif";

        /// <summary>
        /// The color code33
        /// </summary>
        private const string ColorCode33 = "#333333";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowMailSender"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        public KnowhowMailSender(string subSiteCode, IMailManager mailManager)
        {
            _mailManager = mailManager;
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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the knowhow mail.
        /// </summary>
        /// <param name="mailDetails">The mail details.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SendKnowhowMail(KnowhowMailDetails mailDetails)
        {
            if (mailDetails == null)
            {
                return ResponseStatus.NotFound;
            }
            _mailManager.TemplatePlaceholders = SetTemplatePlaceholder(mailDetails);
            _mailManager.TemplateKey = Core.Common.Constants.Template.KnowhowCustomerInformation;
            _mailManager.SetTemplate();
            var toEmail = mailDetails.ContactPersonEmail + (!string.IsNullOrWhiteSpace(mailDetails.TechnicalPersonEmail) ? "," + mailDetails.TechnicalPersonEmail : string.Empty);
            var mailData = SetMailDetails(toEmail);
            mailData.Cc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FeedbackEmailSendTo, SubSiteCode);
            _mailManager.SendMail(mailData);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Registrations the code available limit mail.
        /// </summary>
        public void RegistrationCodeAvailableLimitMail()
        {
            _mailManager.TemplateKey = Core.Common.Constants.Template.SyncProgramRegistrationLimitReached;
            _mailManager.SetTemplate();
            var mailData = SetMailDetails(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ItDepartmentEmailAddress, SubSiteCode));
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Sets the template placeholder for contact person.
        /// </summary>
        /// <param name="mailDetails">The mail details.</param>
        /// <returns>
        /// Returns template placeholders for contact person
        /// </returns>
        private Dictionary<string, string> SetTemplatePlaceholder(KnowhowMailDetails mailDetails)
        {
            return new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.EmailAddress, mailDetails.ContactPersonEmail},
                    {Core.Common.Constants.Placeholder.Name, mailDetails.ContactPersonName},
                    {Core.Common.Constants.Placeholder.Telephone, mailDetails.ContactPersonTelephone},
                    {Core.Common.Constants.Placeholder.TechnicalPerson, !string.IsNullOrWhiteSpace(mailDetails.TechnicalPersonName) ? mailDetails.TechnicalPersonName : "-" },
                    {Core.Common.Constants.Placeholder.TechnicalPersonEmail, !string.IsNullOrWhiteSpace(mailDetails.TechnicalPersonEmail) ? mailDetails.TechnicalPersonEmail : "-" },
                    {Core.Common.Constants.Placeholder.TechnicalPersonTelephone, !string.IsNullOrWhiteSpace(mailDetails.TechnicalPersonTelephone) ? mailDetails.TechnicalPersonTelephone : "-" },
                    {Core.Common.Constants.Placeholder.Note, mailDetails.Note},
                    {Core.Common.Constants.Placeholder.SyncProgramDownloadPath, mailDetails.SyncProgramDownloadPath},
                    {Core.Common.Constants.Placeholder.RegistrationCode, mailDetails.RegistrationCode},
                    {Core.Common.Constants.Placeholder.RegistrationName, mailDetails.RegistrationName},
                    {Core.Common.Constants.Placeholder.KnowhowCustomerIntegrationDetails, mailDetails.KnowhowCustomerIntegrationData != null ? GetCustomerIntegrationDetailsHtml(mailDetails.KnowhowCustomerIntegrationData) : string.Empty}
                };
        }

        /// <summary>
        /// Sets the mail details.
        /// </summary>
        /// <param name="toEmail">To email.</param>
        /// <returns>
        /// Mail data to send mail
        /// </returns>
        private Model.BusinessModel.Mail.MailData SetMailDetails(string toEmail)
        {
            return new Model.BusinessModel.Mail.MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                ToEmail = toEmail,
                IsHtmlBody = true
            };
        }

        /// <summary>
        /// Gets the customer integration details HTML.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationList">The knowhow customer integration list.</param>
        /// <returns>
        /// Returns html string of customer integration data 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "systeem"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "bibliotheek"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Naam"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Remotepad"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "wachtwoord"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "naam")]
        private string GetCustomerIntegrationDetailsHtml(IEnumerable<KnowhowCustomerIntegrationData> knowhowCustomerIntegrationList)
        {
            var template = new StringBuilder();
            foreach (var knowhowCustomerIntegrationData in knowhowCustomerIntegrationList)
            {
                template.Append(DottedLine());
                template.Append(SpaceRow());
                template.Append(GetDataHtml(TextResourceManager.GetResource(TextResourceKeys.KnowhowMailLibrarySystemName, UiCultureCode), knowhowCustomerIntegrationData.LibrarySystemName));
                template.Append(SpaceRow());
                template.Append(GetDataHtml(TextResourceManager.GetResource(TextResourceKeys.KnowhowMailAccountName, UiCultureCode), knowhowCustomerIntegrationData.AccountName));
                template.Append(SpaceRow());
                template.Append(GetDataHtml(TextResourceManager.GetResource(TextResourceKeys.KnowhowMailAccountPassword, UiCultureCode), knowhowCustomerIntegrationData.AccountPassword));
                template.Append(SpaceRow());
                template.Append(GetDataHtml(TextResourceManager.GetResource(TextResourceKeys.KnowhowMailRemotePath, UiCultureCode), knowhowCustomerIntegrationData.RemotePath));
                template.Append(SpaceRow());
            }
            return template.ToString();
        }

        /// <summary>
        /// Gets the spacer image.
        /// </summary>
        /// <returns>
        /// Returns spacer image tag
        /// </returns>
        private HtmlTag GetSpacerImage()
        {
            var spacerImage = new HtmlTag("img");
            spacerImage.Attr("src", SpacerImagePath()).Attr("align", "top").Attr("alt", string.Empty).Attr("border", "0");
            spacerImage.Style("display", "block");
            return spacerImage;
        }

        /// <summary>
        /// Spacers the image path.
        /// </summary>
        /// <returns>
        /// Returns spacer image path
        /// </returns>
        private string SpacerImagePath()
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/Content/Images/spacer.gif";
        }

        /// <summary>
        /// Spaces the row.
        /// </summary>
        /// <returns>
        /// Returns space row
        /// </returns>
        private HtmlTag SpaceRow()
        {
            var spaceRow = new HtmlTag("tr");
            new HtmlTag("td", spaceRow).Attr("valign", "top").Attr("height", "20").Style("height", "20px").Style("font-size", "0").Style("line-height", "0").Append(GetSpacerImage().Attr("width", "20").Attr("height", "1"));
            return spaceRow;
        }

        /// <summary>
        /// Dotted line.
        /// </summary>
        /// <returns>
        /// Returns html of dottedlines
        /// </returns>
        private static HtmlTag DottedLine()
        {
            var horizontal = new HtmlTag("hr");
            horizontal.Style("border-top", "dotted 1px");
            var dottedLine = new HtmlTag("tr");
            new HtmlTag("td", dottedLine).Attr("colspan", "3").Attr("valign", "top").Attr("height", "20").Style("height", "20px").Style("font-size", "0").Style("line-height", "0").Append(horizontal);
            return dottedLine;
        }

        /// <summary>
        /// Gets the data HTML.
        /// </summary>
        /// <param name="caption">The caption.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns html row of data
        /// </returns>
        private HtmlTag GetDataHtml(string caption, string value)
        {
            var strongTag = new HtmlTag("strong");
            strongTag.AppendHtml(value);
            var tableRow3 = new HtmlTag("tr");
            new HtmlTag("td", tableRow3).Attr("valign", "top").Attr("width", "20%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").AppendHtml(caption);
            new HtmlTag("td", tableRow3).Attr("valign", "top").Attr("width", "5%").Append(GetSpacerImage().Attr("width", "20").Attr("height", "1"));
            new HtmlTag("td", tableRow3).Attr("valign", "top").Attr("width", "75%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").Append(strongTag);
            return tableRow3;
        }

        #endregion
    }
}