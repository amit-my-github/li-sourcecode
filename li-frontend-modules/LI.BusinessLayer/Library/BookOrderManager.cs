using HtmlTags;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Book order manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookOrderManager" />
    public class BookOrderManager : BusinessBase, IBookOrderManager
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The access rights detail repository
        /// </summary>
        private readonly IAccessRightsDetailRepository _accessRightsDetailRepository;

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
        /// Initializes a new instance of the <see cref="BookOrderManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="accessRightsDetailRepository">The access rights detail repository.</param>
        public BookOrderManager(string subSiteCode, ISolrSearcher solrSearcher, IMailManager mailManager, IAccessRightsDetailRepository accessRightsDetailRepository)
        {
            _solrSearcher = solrSearcher;
            _mailManager = mailManager;
            _accessRightsDetailRepository = accessRightsDetailRepository;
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
        /// Sends the book order.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendBookOrder(BookOrderRequest request)
        {
            if (request != null && !string.IsNullOrWhiteSpace(request.DocumentId))
            {
                var bookMetadata = GetBookMetadata(request.DocumentId);
                SendMail(request, bookMetadata);
            }
        }

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Book metadata
        /// </returns>
        private Metadata.BookMetadata GetBookMetadata(string documentId)
        {
            var bookMetadata = new Metadata.BookMetadata();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Id, documentId))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Authors, SearchIndex.DatePublication, SearchIndex.IssueYear }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.Documents.HasItem())
            {
                bookMetadata.IssueYear = result.Documents.FirstOrDefault().GetValue<string>(SearchIndex.IssueYear);
                var datePublication = result.Documents.FirstOrDefault().GetValue<DateTime?>(SearchIndex.DatePublication);
                if (datePublication.HasValue)
                {
                    bookMetadata.PublicationDate = CultureHelper.GetShortDate(UiCultureCode, datePublication.Value.ToUniversalTime());
                }
                var authors = result.Documents.FirstOrDefault().GetValue<string[]>(SearchIndex.Authors);
                if (authors != null && authors.Length > 0)
                {
                    bookMetadata.Authors = string.Join(", ", authors);
                }
            }
            return bookMetadata;
        }

        /// <summary>
        /// Generates the HTML.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="bookMetadata">The book metadata.</param>
        /// <returns>
        /// Returns the HTML
        /// </returns>
        private string GenerateHtml(BookOrderRequest request, Metadata.BookMetadata bookMetadata)
        {
            var table = new HtmlTag("table").Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            var tableBody = new HtmlTag("tbody");
            table.Append(tableBody);
            tableBody.Append(SpaceRow());
            if (!string.IsNullOrWhiteSpace(request.Title))
            {
                tableBody.Append(GetDataRow(TextResourceManager.GetResource(TextResourceKeys.Title, UiCultureCode), request.Title));
                tableBody.Append(SpaceRow());
            }
            if (!string.IsNullOrWhiteSpace(bookMetadata.Authors))
            {
                tableBody.Append(GetDataRow(TextResourceManager.GetResource(TextResourceKeys.Authors, UiCultureCode), bookMetadata.Authors));
                tableBody.Append(SpaceRow());
            }
            if (!string.IsNullOrWhiteSpace(bookMetadata.PublicationDate))
            {
                tableBody.Append(GetDataRow(TextResourceManager.GetResource(TextResourceKeys.PublicationDate, UiCultureCode), bookMetadata.PublicationDate));
                tableBody.Append(SpaceRow());
            }
            if (!string.IsNullOrWhiteSpace(bookMetadata.IssueYear))
            {
                tableBody.Append(GetDataRow(TextResourceManager.GetResource(TextResourceKeys.BookOrderIssueYear, UiCultureCode), bookMetadata.IssueYear));
                tableBody.Append(SpaceRow());
            }
            if (!string.IsNullOrWhiteSpace(request.BibisCode))
            {
                tableBody.Append(GetDataRow(TextResourceManager.GetResource(TextResourceKeys.BookOrderBibisCode, UiCultureCode), request.BibisCode));
                tableBody.Append(SpaceRow());
            }
            if (!string.IsNullOrWhiteSpace(request.Message))
            {
                tableBody.Append(GetDataRow(TextResourceManager.GetResource(TextResourceKeys.BookOrderLabelMessage, UiCultureCode), request.Message));
                tableBody.Append(SpaceRow());
            }
            return table.ToHtmlString();
        }

        /// <summary>
        /// Space row.
        /// </summary>
        /// <returns>
        /// Returns space row
        /// </returns>
        private HtmlTag SpaceRow()
        {
            var spaceRow = new HtmlTag("tr");
            new HtmlTag("td", spaceRow).Attr("valign", "top").Attr("height", "20").Style("height", "20px").Style("font-size", "0").Style("line-height", "0").Append(GetSpacerImage());
            return spaceRow;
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
            spacerImage.Attr("src", SpacerImagePath()).Attr("align", "top").Attr("alt", string.Empty).Attr("border", "0").Attr("width", "1").Attr("height", "20").Style("display", "block");
            return spacerImage;
        }

        /// <summary>
        /// Spacer image path.
        /// </summary>
        /// <returns>
        /// Returns spacer image path
        /// </returns>
        private string SpacerImagePath()
        {
            return ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/Content/Images/spacer.gif";
        }

        /// <summary>
        /// Gets the data row.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns data row
        /// </returns>
        private HtmlTag GetDataRow(string key, string value)
        {
            var strongTag = new HtmlTag("strong").AppendHtml(key);
            var tableRow3 = new HtmlTag("tr");
            new HtmlTag("td", tableRow3).Attr("valign", "top").Attr("width", "20%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").Append(strongTag);
            new HtmlTag("td", tableRow3).Attr("valign", "top").Attr("width", "5%").Append(GetSpacerImage().Attr("width", "20").Attr("height", "1"));
            new HtmlTag("td", tableRow3).Attr("valign", "top").Attr("width", "75%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode33).Style("text-align", "left").AppendHtml(value);
            return tableRow3;
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="bookMetadata">The book metadata.</param>
        private void SendMail(BookOrderRequest request, Metadata.BookMetadata bookMetadata)
        {
            var toEmail = _accessRightsDetailRepository.GetContactEmailAddress(request.CompanyId);
            if (!string.IsNullOrWhiteSpace(toEmail))
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                    Cc = request.UserEmail
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.PraktizijnsbibliotheekBookOrder;
                _mailManager.TemplatePlaceholders = SetTemplatePlaceholders(request, bookMetadata);
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sets the template placeholders.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="bookMetadata">The book metadata.</param>
        /// <returns>
        /// Returns template placeholders
        /// </returns>
        private Dictionary<string, string> SetTemplatePlaceholders(BookOrderRequest request, Metadata.BookMetadata bookMetadata)
        {
            return new Dictionary<string, string>
            {
                { Core.Common.Constants.Placeholder.UserName, request.UserName },
                { Core.Common.Constants.Placeholder.MessageText, GenerateHtml(request, bookMetadata) },
                { Core.Common.Constants.Placeholder.UserDetails, SetUserDetails(request) },
                { Core.Common.Constants.Placeholder.CompanyName, request.CompanyName }
            };
        }

        /// <summary>
        /// Sets the user details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        private string SetUserDetails(BookOrderRequest request)
        {
            var ulTag = new HtmlTag("ul");
            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                new HtmlTag("li", ulTag).AppendHtml(FormatUserDetails(TextResourceManager.GetResource(TextResourceKeys.Name, UiCultureCode), request.UserName));
            }
            if (!string.IsNullOrWhiteSpace(request.UserEmail))
            {
                new HtmlTag("li", ulTag).AppendHtml(FormatUserDetails(TextResourceManager.GetResource(TextResourceKeys.EmailAddress, UiCultureCode), request.UserEmail));
            }
            if (!string.IsNullOrWhiteSpace(request.Department))
            {
                new HtmlTag("li", ulTag).AppendHtml(FormatUserDetails(TextResourceManager.GetResource(TextResourceKeys.Department, UiCultureCode), request.Department));
            }
            if (!string.IsNullOrWhiteSpace(request.CompanyName))
            {
                new HtmlTag("li", ulTag).AppendHtml(FormatUserDetails(TextResourceManager.GetResource(TextResourceKeys.Company, UiCultureCode), request.CompanyName));
            }
            return ulTag.ToHtmlString();
        }

        /// <summary>
        /// Formats the user details.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns formatted user details
        /// </returns>
        private static string FormatUserDetails(string key, string value)
        {
            return $"{key}: {value}";
        }

        #endregion
    }
}
