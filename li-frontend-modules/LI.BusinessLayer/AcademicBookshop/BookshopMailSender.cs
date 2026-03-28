using HtmlTags;
using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Academic bookshop mail sender class.
    /// </summary>
    public class BookshopMailSender :BusinessBase, IBookshopMailSender
    {

        #region Member variables

        /// <summary>
        /// The mail manager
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
        /// Initializes a new instance of the <see cref="BookshopMailSender"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        public BookshopMailSender(string subSiteCode, IMailManager mailManager)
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
        /// Sends the order confirmation mail.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        public void SendOrderConfirmationMail(BookshopOrderDetails bookshopOrderDetails)
        {
            if (bookshopOrderDetails != null)
            {
                _mailManager.TemplateKey = Core.Common.Constants.Template.AcademicBookshopOrderConfirmation;
                bookshopOrderDetails.ShowPermalink = true;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.OrderNumber, bookshopOrderDetails.OrderNumber},
                    {Core.Common.Constants.Placeholder.OrderDetails, GenerateHtml(bookshopOrderDetails)}
                };
                SendMail(bookshopOrderDetails, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode));
            }
        }

        /// <summary>
        /// Sends the payment confirmation mail.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop product details.</param>
        public void SendPaymentConfirmationMail(BookshopOrderDetails bookshopOrderDetails)
        {
            if(bookshopOrderDetails != null)
            {
                _mailManager.TemplateKey = Core.Common.Constants.Template.AcademicBookshopPaymentConfirmation;
                bookshopOrderDetails.ShowPermalink = true;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.OrderNumber, bookshopOrderDetails.OrderNumber},
                    {Core.Common.Constants.Placeholder.OrderDetails, GenerateHtml(bookshopOrderDetails)}
                };
                SendMail(bookshopOrderDetails, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode));
            }
        }

        /// <summary>
        /// Sends the payment failed email.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        public void SendPaymentFailedEmail(BookshopOrderDetails bookshopOrderDetails)
        {
            if (bookshopOrderDetails != null)
            {
                _mailManager.TemplateKey = Core.Common.Constants.Template.AcademicBookshopOrderRevocation;
                bookshopOrderDetails.ShowPermalink = false;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.OrderNumber, bookshopOrderDetails.OrderNumber},
                    {Core.Common.Constants.Placeholder.OrderDetails, GenerateHtml(bookshopOrderDetails)}
                };
                SendMail(bookshopOrderDetails, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode));
            }
        }

        /// <summary>
        /// Sends the incomplete order mail.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        public void SendIncompleteOrderMail(BookshopOrderDetails bookshopOrderDetails)
        {
            if (bookshopOrderDetails != null && !string.IsNullOrWhiteSpace(bookshopOrderDetails.ToEmailAddress) && !string.IsNullOrWhiteSpace(bookshopOrderDetails.OrderNumber))
            {
                _mailManager.TemplateKey = Core.Common.Constants.Template.AcademicBookshopIncompleteOrderConfirmation;
                bookshopOrderDetails.ShowPermalink = false;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.OrderStatus, bookshopOrderDetails.OrderStatus},
                    {Core.Common.Constants.Placeholder.OrderNumber, bookshopOrderDetails.OrderNumber},
                    {Core.Common.Constants.Placeholder.OrderDetails, GenerateHtml(bookshopOrderDetails)}
                };
                SendMail(bookshopOrderDetails, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode));
            }
        }

        /// <summary>
        /// Sends the book order report.
        /// </summary>
        /// <param name="toEmails">To emails.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="ccEmails">Cc emails.</param>
        /// <param name="templateKey">The template key.</param>
        /// <returns>
        ///   <c>true</c> if success; otherwise, <c>false</c>.
        /// </returns>
        public bool SendBookOrderReport(string toEmails, string cultureCode, byte[] reportData, string fileName, string ccEmails, string templateKey)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = toEmails,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            if (!string.IsNullOrWhiteSpace(ccEmails))
            {
                mailData.Cc = ccEmails;
            }
            _mailManager.UiCultureCode = cultureCode;
            _mailManager.TemplateKey = templateKey;
            _mailManager.TemplatePlaceholders = null;
            using (var stream = new MemoryStream(reportData))
            {
                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                return _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        /// <param name="fromEmail">From email.</param>
        private void SendMail(BookshopOrderDetails bookshopOrderDetails, string fromEmail)
        {
            var mailData = new MailData
            {
                FromEmail = fromEmail,
                IsHtmlBody = true,
                ToEmail = bookshopOrderDetails.ToEmailAddress,
                Bcc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InquiryEmailSendTo, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Generates the HTML.
        /// </summary>
        /// <param name="bookshopOrderDetails">The bookshop order details.</param>
        /// <returns>
        /// Return html
        /// </returns>
        private string GenerateHtml(BookshopOrderDetails bookshopOrderDetails)
        {
            var bookTable = new HtmlTag("table");
            bookTable.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            var tbody = new HtmlTag("tbody");
            var trSpacer = new HtmlTag("tr", tbody);
            var spacerTableRowData = new HtmlTag("td").Attr("height", "10").Style("vertical-align", "top").Style("height", "10px").Style("font-size", "0").Style("line-height", "0");
            trSpacer.Append(spacerTableRowData);

            var tableRow = new HtmlTag("tr");
            var tableRowData1 = new HtmlTag("td").Attr("width", "50%");
            var tableRowData2 = new HtmlTag("td").Attr("width", "5%");
            var tableRowData3 = new HtmlTag("td").Attr("width", "15%").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "right").Text(TextResourceManager.GetResource(TextResourceKeys.BookshopExcludingTaxValueTitle, UiCultureCode));
            var tableRowData4 = new HtmlTag("td").Attr("width", "30%").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "right").Text(TextResourceManager.GetResource(TextResourceKeys.BookshopIncludingTaxValueTitle, UiCultureCode));
            tableRow.Append(tableRowData1).Append(tableRowData2).Append(tableRowData3).Append(tableRowData4);
            tbody.Append(tableRow);

            tbody.Append(trSpacer);
            tbody.Append(trSpacer);
            foreach (var productItem in bookshopOrderDetails.BookshopOrderItems)
            {
                tbody.Append(trSpacer);
                SetBookTableRow(tbody,productItem, bookshopOrderDetails.OrderCurrency, bookshopOrderDetails.ShowPermalink);
                tbody.Append(trSpacer);
                tbody.Append(trSpacer);
            }
            SetTotalTableRow(tbody, bookshopOrderDetails, trSpacer);
            tbody.Append(trSpacer);
            bookTable.Append(tbody);
            return bookTable.ToHtmlString();
        }

        /// <summary>
        /// Gets the book table row.
        /// </summary>
        /// <param name="tbody">The tbody.</param>
        /// <param name="bookshopOrderItem">The bookshop product item.</param>
        /// <param name="orderCurrency">The order currency.</param>
        /// <param name="showPermalink">if set to <c>true</c> show permalink.</param>
        private void SetBookTableRow(HtmlTag tbody, BookshopOrderItem bookshopOrderItem, string orderCurrency, bool showPermalink)
        {
            var regularTotalPrice = CultureHelper.FormatNumber(UiCultureCode, bookshopOrderItem.RegularTotalPrice, 2);
            var regularPrice = CultureHelper.FormatNumber(UiCultureCode, bookshopOrderItem.RegularPrice, 2);
            var actualPrice = CultureHelper.FormatNumber(UiCultureCode, bookshopOrderItem.ActualPrice, 2);
            var actualTotalPrice = CultureHelper.FormatNumber(UiCultureCode, bookshopOrderItem.ActualTotalPrice, 2);
            var tableRow = new HtmlTag("tr");
            var td = new HtmlTag("td").Style("vertical-align", "top").Attr("width", "15%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("text-decoration", "line-through").Style("color", ColorCode33).Style("text-align", "right").Text(string.Format(CultureInfo.InvariantCulture, "{0} {1}", orderCurrency, regularPrice));
            var td1 = new HtmlTag("td").Style("vertical-align", "top").Attr("width", "30%").Style("font-family", FontFamily).Style("font-size", "12px").Style("text-decoration", "line-through").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "right").Style("font-weight", "bold").Text(string.Format(CultureInfo.InvariantCulture, "{0} {1}", orderCurrency, regularTotalPrice));
            var td2 = new HtmlTag("td").Attr("width", "15%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("vertical-align", "top").Style("color", ColorCode33).Style("text-align", "right").Text(string.Format(CultureInfo.InvariantCulture, "{0} {1}", orderCurrency, actualPrice));
            var td3 = new HtmlTag("td").Attr("width", "30%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("vertical-align", "top").Style("text-align", "right").Style("font-weight", "bold").Text(string.Format(CultureInfo.InvariantCulture, "{0} {1}", orderCurrency, actualTotalPrice));
            var productTitleTd = new HtmlTag("td", tableRow).Attr("colspan", "2").Attr("width", "50%");

            if (showPermalink)
            {
                var productTitle = new HtmlTag("a");
                productTitle.Attr("href", string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode), DocumentUtility.GetSourcePermalink(bookshopOrderItem.DocumentId))).Text(bookshopOrderItem.ProductTitle).Style("font-family", FontFamily).Style("font-size", "12px").Style("vertical-align", "top").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").Style("font-weight", "bold").Style("color", "#000000").Style("text-decoration", "none").Style("target", "_blank");
                productTitleTd.Append(productTitle);
            }
            else
            {
                productTitleTd.Text(bookshopOrderItem.ProductTitle).Style("font-family", FontFamily).Style("font-size", "12px").Style("vertical-align", "top").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").Style("font-weight", "bold");
            }
            
            tbody.Append(tableRow);

            var tableRow1 = new HtmlTag("tr");
            var authorTd = new HtmlTag("td", tableRow1);
            var bookTable = new HtmlTag("table");
            bookTable.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            var tbody1 = new HtmlTag("tbody");
            var authorTableRow = new HtmlTag("tr");
            var authorTableRowData1 = new HtmlTag("td").Style("font-family", FontFamily).Style("font-size", "11px").Style("line-height", "16px").Style("color", ColorCode33).Style("vertical-align", "top").Style("width", "1%").Style("text-align", "left").Text(string.Format(CultureInfo.InvariantCulture, "{0}: ", TextResourceManager.GetResource(TextResourceKeys.Author, UiCultureCode)));
            var authorTableRowData2 = new HtmlTag("td").Style("font-family", FontFamily).Style("font-size", "11px").Style("line-height", "16px").Style("color", ColorCode33).Style("vertical-align", "top").Style("width", "49%").Style("text-align", "left").Text(bookshopOrderItem.Authors);
            authorTd.Append(bookTable);
            bookTable.Append(tbody1);
            authorTableRow.Append(authorTableRowData1).Append(authorTableRowData2);
            tbody1.Append(authorTableRow);

            var tableRowData = new HtmlTag("td").Attr("width", "15%");
            tableRow1.Append(tableRowData);
            if (bookshopOrderItem.RegularPrice > 0 && bookshopOrderItem.RegularTotalPrice > 0 && bookshopOrderItem.HasDiscount)
            {
                tableRow.Append(td);
                tableRow.Append(td1);
                tableRow1.Append(td2);
                tableRow1.Append(td3);
            }
            else
            {
                tableRow.Append(td2);
                tableRow.Append(td3);
            }
            tbody.Append(tableRow1);

            var tableRow2 = new HtmlTag("tr");
            var isbnTableRowData = new HtmlTag("td").Attr("width", "10%").Style("font-family", FontFamily).Style("font-size", "11px").Style("line-height", "16px").Style("vertical-align", "top").Style("color", ColorCode33).Style("text-align", "left").Text(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResourceManager.GetResource(TextResourceKeys.BookshopIsbnTitle, UiCultureCode), bookshopOrderItem.Isbn));

            var emptyTableRowData1 = new HtmlTag("td").Attr("width", "15%");
            tableRow2.Append(isbnTableRowData).Append(emptyTableRowData1);
            tbody.Append(tableRow2);

            var tableRow3 = new HtmlTag("tr");
            var publisherTableRowData = new HtmlTag("td").Attr("width", "5%").Style("font-family", FontFamily).Style("font-size", "11px").Style("line-height", "16px").Style("vertical-align", "top").Style("color", ColorCode33).Style("text-align", "left").Text(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResourceManager.GetResource(TextResourceKeys.Publisher, UiCultureCode), bookshopOrderItem.Publisher));

            var emptyTableRowData2 = new HtmlTag("td").Attr("width", "10%");
            tableRow3.Append(publisherTableRowData).Append(emptyTableRowData2);
            tbody.Append(tableRow3);
        }

        /// <summary>
        /// Sets the total table row.
        /// </summary>
        /// <param name="tbody">The tbody.</param>
        /// <param name="bookshopOrderDetails">The bookshop product details.</param>
        /// <param name="trSpacer">The tr spacer.</param>
        private void SetTotalTableRow(HtmlTag tbody, BookshopOrderDetails bookshopOrderDetails, HtmlTag trSpacer)
        {
            var discount = CultureHelper.FormatNumber(UiCultureCode, bookshopOrderDetails.Discount, 2);
            var orderTotal = CultureHelper.FormatNumber(UiCultureCode, bookshopOrderDetails.OrderTotal, 2);
            var emptyTableRowData1 = new HtmlTag("td").Attr("width", "50%");
            var emptyTableRowData2 = new HtmlTag("td").Attr("width", "5%");

            if(bookshopOrderDetails.Discount > 0)
            {
                var tableRow2 = new HtmlTag("tr");
                var discountTitleRowData = new HtmlTag("td").Attr("width", "15%").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "right").Text(TextResourceManager.GetResource(TextResourceKeys.BookshopDiscountTitle, UiCultureCode));
                var discountRowData = new HtmlTag("td").Attr("width", "30%").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "right").Style("font-weight", "bold").Text(string.Format(CultureInfo.InvariantCulture, "{0} {1}", bookshopOrderDetails.OrderCurrency, discount));
                tableRow2.Append(emptyTableRowData1).Append(emptyTableRowData2).Append(discountTitleRowData).Append(discountRowData);
                tbody.Append(tableRow2);
            }

            tbody.Append(trSpacer);
            var tableRow3 = new HtmlTag("tr");
            var orderTotalTitleRowData = new HtmlTag("td").Attr("width", "15%").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "right").Text(TextResourceManager.GetResource(TextResourceKeys.Total, UiCultureCode));
            var orderTotalRowData = new HtmlTag("td").Attr("width", "30%").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "right").Style("font-weight", "bold").Text(string.Format(CultureInfo.InvariantCulture, "{0} {1}", bookshopOrderDetails.OrderCurrency, orderTotal));
            tableRow3.Append(emptyTableRowData1).Append(emptyTableRowData2).Append(orderTotalTitleRowData).Append(orderTotalRowData);
            tbody.Append(tableRow3);
        }

        #endregion

    }
}