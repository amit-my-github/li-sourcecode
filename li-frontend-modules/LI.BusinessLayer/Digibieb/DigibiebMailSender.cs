using HtmlTags;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Digibieb mail sender class
    /// </summary>
    public class DigibiebMailSender : BusinessBase, IDigibiebMailSender
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The _spacer image path
        /// </summary>
        private string _spacerImagePath = string.Empty;

        /// <summary>
        /// The text resource mapping
        /// </summary>
        private Dictionary<string, string> _textResourceMapping;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookshopProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        public DigibiebMailSender(string subSiteCode, IMailManager mailManager)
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
        /// Sends the specified eamil.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="digibiebBook">The digibieb book.</param>
        /// <param name="emailTemplate">The email template.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        public void SendMailtoCustomer(string email, DigibiebBookEmail digibiebBook, EmailTemplate emailTemplate, string publisherName)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = email,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            if (emailTemplate != null && emailTemplate.GlobalPlaceholders.HasItem())
            {
                _mailManager.GlobalPlaceholders = emailTemplate.GlobalPlaceholders;
                _spacerImagePath = emailTemplate.GlobalPlaceholders[Core.Common.Constants.Placeholder.GlobalBasicImagePath];
            }
            _mailManager.TemplateKey = Core.Common.Constants.Template.DigibiebBookOrder;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string>
            {
                {Core.Common.Constants.Placeholder.PurchasedBook, GenerateHtml(digibiebBook)},
                {Core.Common.Constants.Placeholder.PublisherName, publisherName}
            };
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Sends to publisher.
        /// </summary>
        /// <param name="publisherEmail">The publisher email.</param>
        /// <param name="digibiebBook">The digibieb book.</param>
        /// <param name="emailTemplate">The email template.</param>
        public void SendMailtoPublisher(string publisherEmail, DigibiebBookEmail digibiebBook, EmailTemplate emailTemplate)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = publisherEmail,
                Cc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            if (emailTemplate != null && emailTemplate.GlobalPlaceholders.HasItem())
            {
                _mailManager.GlobalPlaceholders = emailTemplate.GlobalPlaceholders;
                _spacerImagePath = emailTemplate.GlobalPlaceholders[Core.Common.Constants.Placeholder.GlobalBasicImagePath];
            }
            _mailManager.TemplateKey = Core.Common.Constants.Template.DigibiebBookOrderPublisher;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string>
            {
                {Core.Common.Constants.Placeholder.PurchasedBook, GenerateHtml(digibiebBook)}
            };
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }


        /// <summary>
        /// Sends the report to publisher.
        /// </summary>
        /// <param name="publisherEmail">The publisher email.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="monthlySaleReport">The CSV attachment.</param>
        public void SendReportToPublisher(string publisherEmail, string cultureCode, byte[] monthlySaleReport)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = publisherEmail,
                Cc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.UiCultureCode = cultureCode;
            _mailManager.TemplateKey = Core.Common.Constants.Template.DigibiebMonthlyBookOrderReport;
            _mailManager.TemplatePlaceholders = null;
            string fileName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", "LILibrary_Monthly_BookOrder_Report", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), ".xlsx");
            using (var stream = new MemoryStream(monthlySaleReport))
            {
                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Gets the purchased book HTML.
        /// </summary>
        /// <param name="digibiebBook">The digibieb book.</param>
        /// <returns>
        /// construct of html
        /// </returns>
        private string GenerateHtml(DigibiebBookEmail digibiebBook)
        {
            InitilizeMapping();
            var bookTable = new HtmlTag("table");
            bookTable.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            var tbody = new HtmlTag("tbody");
            var trSpacer = new HtmlTag("tr", tbody);
            new HtmlTag("td", trSpacer).Attr("valign", "top").Attr("height", "10").Style("height", "10px").Style("font-size", "0").Style("line-height", "0").Append(
            new HtmlTag("img").Attr("src", _spacerImagePath).Attr("align", "top").Attr("width", "1").Attr("height", "10").Attr("alt", string.Empty).Attr("border", "0").Style("display", "block"));
            tbody.Append(trSpacer);
            foreach (var prop in digibiebBook.GetType().GetProperties())
            {
                var objValue = prop.Name == "BookPrice" || prop.Name == "TotalAmount" || prop.Name == "CreditUsed" || prop.Name == "NetAmount"
                    ? CultureHelper.FormatNumber(UiCultureCode, Convert.ToDecimal(prop.GetValue(digibiebBook), CultureInfo.InvariantCulture))
                    : prop.GetValue(digibiebBook)?.ToString();
                if (!string.IsNullOrWhiteSpace(objValue))
                {
                    tbody.Append(GetBookTableRow(_textResourceMapping[prop.Name], objValue)).Append(trSpacer);
                }
            }
            bookTable.Append(tbody);
            return bookTable.ToHtmlString();
        }

        /// <summary>
        /// Gets the book table row.
        /// </summary>
        /// <param name="label">The label.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns HTML tag
        /// </returns>
        private HtmlTag GetBookTableRow(string label, string value)
        {
            var spacerImgTag = new HtmlTag("img").Attr("src", _spacerImagePath).Attr("align", "top").Attr("alt", string.Empty).Attr("border", "0").Style("display", "block").Attr("width", "20").Attr("height", "1");
            var tr = new HtmlTag("tr");
            new HtmlTag("td", tr).Attr("valign", "top").Attr("width", "20%").Style("font-family", "Arial, Helvetica, sans-serif").Style("font-size", "12px").Style("line-height", "16px").Style("color", "#333333").Style("text-align", "left").Text(label);
            new HtmlTag("td", tr).Attr("valign", "top").Attr("width", "5%").Append(spacerImgTag);
            new HtmlTag("td", tr).Attr("valign", "top").Attr("width", "75%").Style("font-family", "Arial, Helvetica, sans-serif").Style("font-size", "12px").Style("line-height", "16px").Style("color", "#333333").Style("text-align", "left").Style("font-weight", "bold").AppendHtml(value);
            return tr;
        }

        /// <summary>
        /// Initilizes this instance.
        /// </summary>
        private void InitilizeMapping()
        {
            if (_textResourceMapping?.Count > 0) return;
            _textResourceMapping = new Dictionary<string, string>
            {
                {"Author", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebAuthor, UiCultureCode)},
                {"Isbn", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebIsbn, UiCultureCode)},
                {"Publisher", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPublisher, UiCultureCode)},
                {"License", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebLicenseAmount, UiCultureCode)},
                {"Source", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebTitle, UiCultureCode)},
                {"BookPrice", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPrice, UiCultureCode)},
                {"Reference", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryOrderReference, UiCultureCode)},
                {"CompanyName", TextResourceManager.GetResource(TextResourceKeys.Customer, UiCultureCode)},
                {"UserName", TextResourceManager.GetResource(TextResourceKeys.CompanySettingContactPerson, UiCultureCode)},
                {"Postcode", TextResourceManager.GetResource(TextResourceKeys.CompanySettingPostcode, UiCultureCode)},
                {"City", TextResourceManager.GetResource(TextResourceKeys.City, UiCultureCode)},
                {"Email", TextResourceManager.GetResource(TextResourceKeys.AdminCompanyDetailEmail, UiCultureCode)},
                {"TotalAmount", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebTotalAmount, UiCultureCode)},
                {"CreditUsed", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebCreditUsed, UiCultureCode)},
                {"NetAmount", TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebNetAmount, UiCultureCode)}
            };
        }

        #endregion
    }
}
