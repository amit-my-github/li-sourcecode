using HtmlTags;
using LI.AlertsSender.Common;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Security;
using LI.Model.BusinessModel.SearchV2;
using LI.Resources.Localization;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static System.FormattableString;
using Alert = LI.Model.BusinessModel.Awareness.Alert;
using DossierNote = LI.Model.BusinessModel.Search.DossierNote;
using Placeholder = LI.Core.Common.Constants.Placeholder;
namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Non combined email constructor class
    /// </summary>
    public class NonCombinedEmailGenerator : INonCombinedEmailGenerator
    {
        #region Member variables

        /// <summary>
        /// The _sub site information
        /// </summary>
        private ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The _email header
        /// </summary>
        private IEmailHeader _emailHeader;

        /// <summary>
        /// The _alert information
        /// </summary>
        private Alert _alertInfo;

        /// <summary>
        /// The  uuid info
        /// </summary>
        private Dictionary<long, string> _dsUUid;

        /// <summary>
        /// The alert sender document provider
        /// </summary>
        private IAlertSenderDocumentProvider _alertSenderDocumentProvider;

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The _spacer image path
        /// </summary>
        private string _spacerImagePath = string.Empty;

        /// <summary>
        /// The font family
        /// </summary>
        private const string FontFamily = "Arial, Helvetica, sans-serif";

        /// <summary>
        /// The color code
        /// </summary>
        private const string ColorCode = "#333333";

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site information.
        /// </summary>
        /// <value>
        /// The sub site information.
        /// </value>
        public ISubSiteInformation SubSiteInformation
        {
            get { return _subSiteInformation ?? (_subSiteInformation = ObjectFactory.GetInstance<SubSiteInformation>()); }
            set { _subSiteInformation = value; }
        }

        /// <summary>
        /// Gets or sets the email header.
        /// </summary>
        /// <value>
        /// The email header.
        /// </value>
        public IEmailHeader EmailHeader
        {
            get { return _emailHeader ?? (_emailHeader = ObjectFactory.GetInstance<IEmailHeader>()); }
            set { _emailHeader = value; }
        }

        /// <summary>
        /// Gets or sets the alert sender document provider.
        /// </summary>
        /// <value>
        /// The alert sender document provider.
        /// </value>
        public IAlertSenderDocumentProvider AlertSenderDocumentProvider
        {
            get { return _alertSenderDocumentProvider ?? (_alertSenderDocumentProvider = ObjectFactory.GetInstance<IAlertSenderDocumentProvider>()); }
            set { _alertSenderDocumentProvider = value; }
        }

        /// <summary>
        /// Gets or sets the dossier permalink.
        /// </summary>
        /// <value>
        /// The dossier permalink.
        /// </value>
        public IDossierPermalink DossierPermalink
        {
            get { return _dossierPermalink ?? (_dossierPermalink = ObjectFactory.GetInstance<IDossierPermalink>()); }
            set { _dossierPermalink = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Constructs the HTML from documents.
        /// </summary>
        /// <param name="nonCombinedPara">The non combined para.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// construct html content based of search result documents
        /// </returns>
        public Dictionary<string, string> ConstructHtmlFromDocuments(EmailBuilderParameters nonCombinedPara, string cultureCode)
        {
            var documentHtml = new StringBuilder();
            var breadcrumb = string.Empty;
            if (nonCombinedPara != null)
            {
                _alertInfo = nonCombinedPara.AlertInfo;
                _spacerImagePath = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, _alertInfo.SiteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.BasicImagePath + "/spacer.gif";
                if (!string.IsNullOrWhiteSpace(nonCombinedPara.AlertInfo.SearchInfo.Breadcrumb))
                {
                    SetDossierBreadcrumb(nonCombinedPara);
                    breadcrumb = SetBreadcrumb(nonCombinedPara.AlertInfo.SearchInfo.Breadcrumb);
                }
                if (nonCombinedPara.ResultDocuments.HasItem())
                {
                    _dsUUid = GetDossierNoteUuids(nonCombinedPara.ResultDocuments);
                    var itemCounter = 0;
                    foreach (Document document in nonCombinedPara.ResultDocuments)
                    {
                        itemCounter++;
                        var htmlContent = string.Empty;
#pragma warning disable IDE0045 // Convert to conditional expression
                        if (string.Equals(nonCombinedPara.AlertInfo.SearchType, SearchType.Library, StringComparison.OrdinalIgnoreCase))
                        {
                            htmlContent = ConstructLibraryHtmlContent(document, cultureCode, nonCombinedPara.SharedUser);
                        }
                        else if (string.Equals(nonCombinedPara.AlertInfo.SearchType, SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
                        {
                            htmlContent = ConstructSourceAndCatalogHtmlContent(document, _alertInfo.AlertId, cultureCode);
                        }
                        else
                        {
                            htmlContent = ConstructHtmlFromDocument(document, itemCounter, _alertInfo.AlertId, cultureCode);
                        }
#pragma warning restore IDE0045 // Convert to conditional expression
                        documentHtml.Append(htmlContent);
                    }
                }
            }
            var finalResult = documentHtml.ToString();
            return GenerateHtmlContent(breadcrumb, finalResult, nonCombinedPara, cultureCode);
        }

        /// <summary>
        /// Gets the dossier note uuids.
        /// </summary>
        /// <param name="resultDocuments">The result documents.</param>
        /// <returns>
        /// Returns dossier note uuid from Db
        /// </returns>
        private Dictionary<long, string> GetDossierNoteUuids(ICollection<Document> resultDocuments)
        {
            var dossierNoteIds = new Dictionary<long, string>();
            var dossierResultDocuments = resultDocuments.Where(x => x.DossierSearchInformation != null).ToList();
            if (dossierResultDocuments.Count > 0)
            {
                var noteIds = dossierResultDocuments.Where(x => x.DossierSearchInformation.NoteId.HasValue).Select(x => x.DossierSearchInformation.NoteId.Value).ToList();
                noteIds.AddRange(dossierResultDocuments.Where(x => x.DossierSearchInformation.AttachedNotes.HasItem()).SelectMany(x => x.DossierSearchInformation.AttachedNotes).Select(x => x.Id).ToList());
                AlertSenderDocumentProvider.SubSiteCode = _alertInfo.SiteCode;
                if (noteIds.Count > 0)
                {
                    var dossierNoteUniqueIds = AlertSenderDocumentProvider.GetDossierNoteUuids(noteIds);
                    if (dossierNoteUniqueIds != null && dossierNoteUniqueIds.Count > 0)
                    {
                        dossierNoteIds.AddRange(dossierNoteUniqueIds);
                    }
                }
            }
            return dossierNoteIds;
        }

        /// <summary>
        /// Generates the content of the HTML.
        /// </summary>
        /// <param name="breadcrumb">The breadcrumb.</param>
        /// <param name="resultContent">Content of the result.</param>
        /// <param name="nonCombinedPara">The non combined para.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// return html template
        /// </returns>
        private Dictionary<string, string> GenerateHtmlContent(string breadcrumb, string resultContent, EmailBuilderParameters nonCombinedPara, string uiCultureCode)
        {
            var templatePlaceholder = new Dictionary<string, string>();
            var totalEmailResults = nonCombinedPara.ResultDocuments.Count;
            if (totalEmailResults < nonCombinedPara.TotalResult)
            {
                templatePlaceholder.Add(Placeholder.TotalResult, string.Format(CultureInfo.InvariantCulture, "{0} {1} ({2} {3})", nonCombinedPara.TotalResult, TextResourceManager.GetResource(TextResourceKeys.AlertSenderResultsFound, uiCultureCode), totalEmailResults, TextResourceManager.GetResource(TextResourceKeys.AlertSenderResultsShown, uiCultureCode)));
            }
            else if (totalEmailResults == 1)
            {
                templatePlaceholder.Add(Placeholder.TotalResult, string.Format(CultureInfo.InvariantCulture, "{0} {1}", totalEmailResults, TextResourceManager.GetResource(TextResourceKeys.AlertSenderResultFound, uiCultureCode)));
            }
            else
            {
                templatePlaceholder.Add(Placeholder.TotalResult, string.Format(CultureInfo.InvariantCulture, "{0} {1}", totalEmailResults, TextResourceManager.GetResource(TextResourceKeys.AlertSenderResultsFound, uiCultureCode)));
            }
            var dic = new Dictionary<string, string> { { "subscribedAlertId", Convert.ToString(nonCombinedPara.AlertInfo.AlertId, CultureInfo.InvariantCulture) } };
            templatePlaceholder.Add(Placeholder.Header, EmailHeader.ConstructHeader(nonCombinedPara.AlertInfo, nonCombinedPara.LastCheckDate, !string.IsNullOrWhiteSpace(nonCombinedPara.HeaderCriteria) ? nonCombinedPara.HeaderCriteria : string.Empty, nonCombinedPara.IsCollection, uiCultureCode));
            templatePlaceholder.Add(Placeholder.AlertFrequency, GetAlertFrequencyType(nonCombinedPara.AlertInfo.Frequency, uiCultureCode));
            templatePlaceholder.Add(Placeholder.Breadcrumb, breadcrumb);
            templatePlaceholder.Add(Placeholder.Results, resultContent);
            templatePlaceholder.Add(Placeholder.ReplayAlert, GetReplayAlertUrl(nonCombinedPara.ViewId, nonCombinedPara.AlertInfo.SiteCode));
            templatePlaceholder.Add(Placeholder.UnsubscribeLink, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, nonCombinedPara.AlertInfo.SiteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.AlertUnsubscribeUrl + "?" + QueryStringValidator.GetQueryStringWithChecksum(dic));
            templatePlaceholder.Add(Placeholder.ShowOrHideReplayAlert, nonCombinedPara.SharedUser && string.Equals(nonCombinedPara.AlertInfo.SearchType, SearchType.Library, StringComparison.OrdinalIgnoreCase) ? "none" : "block");
            return templatePlaceholder;
        }

        /// <summary>
        /// Gets the replay alert URL.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="siteCode">The site code.</param>
        /// <returns>
        /// Returns replay url 
        /// </returns>
        private string GetReplayAlertUrl(string viewId, string siteCode)
        {

            var replayAlert = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, siteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.ReplayAlertUrl;
            string urlCode = SubSiteInformation.IsDefaultSite(siteCode) ? string.Empty : Invariant($"{siteCode}/");
            var queryStrings = new Dictionary<string, string> { { "viewId", viewId } };
            return string.Format(CultureInfo.InvariantCulture, replayAlert, urlCode, "/" + viewId + "?" + QueryStringValidator.ChecksumQueryString + "=" + QueryStringValidator.GetChecksum(queryStrings).ToUrlEncode());
        }

        /// <summary>
        /// Sets the breadcrumb.
        /// </summary>
        /// <param name="bcText">The bread-crumb text.</param>
        /// <returns>
        /// Returns breadcrumb  
        /// </returns>
        private static string SetBreadcrumb(string bcText)
        {
            var breadcrumb = string.Empty;
            if (!string.IsNullOrWhiteSpace(bcText))
            {
                breadcrumb = Regex.Replace(bcText.Trim(), "<img src=\"@@IMAGEPATH@@minus\\.gif\" alt=\"\" />", "-", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                CheckMaxLengthFormattedText(ref breadcrumb, AlertsSenderConfiguration.BreadcrumbCharLength);
            }
            return breadcrumb;
        }

        /// <summary>
        /// Sets the dossier breadcrumb.
        /// </summary>
        /// <param name="nonCombinedPara">The non combined para.</param>
        private void SetDossierBreadcrumb(EmailBuilderParameters nonCombinedPara)
        {
            if (nonCombinedPara.AlertInfo.SearchType == SearchType.Dossier && nonCombinedPara.AlertInfo.SearchInfo.SubDossierId.HasValue)
            {
                AlertSenderDocumentProvider.SubSiteCode = _alertInfo.SiteCode;
                var subDossierName = AlertSenderDocumentProvider.GetSubDossierName(nonCombinedPara.AlertInfo.SearchInfo.SubDossierId.Value);
                if (!string.IsNullOrWhiteSpace(subDossierName))
                {
                    nonCombinedPara.AlertInfo.SearchInfo.Breadcrumb = nonCombinedPara.AlertInfo.SearchInfo.Breadcrumb + " > " + subDossierName;
                }
            }
        }

        /// <summary>
        /// Constructs the HTML from documents.
        /// </summary>
        /// <param name="documentData">The document data.</param>
        /// <param name="itemCounter">The item counter.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns consolidated html from result documents
        /// </returns>
        private string ConstructHtmlFromDocument(Document documentData, int itemCounter, int alertId, string cultureCode)
        {
            var line1MaxLen = AlertsSenderConfiguration.FirstLineCharLength;
            var line2MaxLen = AlertsSenderConfiguration.SecondLineCharLength;
            var documentUrl = GetDocumentUrl(documentData, alertId);
            var title = documentData.DisplayTitle;
            var subTitle = documentData.DisplaySubtitle;
            CheckMaxLengthFormattedText(ref title, line1MaxLen);
            CheckMaxLengthFormattedText(ref subTitle, line2MaxLen);
            if (string.Equals(documentData.ResultDocumentType, ResultDocumentType.Source, StringComparison.OrdinalIgnoreCase))
            {
                title = GetSourceTitleWithPrefix(title, cultureCode);
            }

            //Row -1
            var contentTableRow = new HtmlTag("tr");
            new HtmlTag("td", contentTableRow).Attr("valign", "top").Attr("width", "5%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "19px").Style("color", ColorCode).Style("text-align", "left").Style("font-weight", "bold").Text(itemCounter.ToString(CultureInfo.InvariantCulture));
            var contentTableCell = new HtmlTag("td", contentTableRow).Attr("valign", "top").Attr("width", "95%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "19px").Style("color", ColorCode).Style("text-align", "left");
            new HtmlTag("a", contentTableCell).AppendHtml(GetHtmlEncodedValue(title)).Attr("href", documentUrl).Style("font-size", "12px").Style("color", ColorCode).Style("text-decoration", "none").Style("font-weight", "bold");
            contentTableCell.AppendHtml("<br>");
            if (!string.IsNullOrWhiteSpace(subTitle))
            {
                contentTableCell.AppendHtml(GetHtmlEncodedValue(subTitle) + "<br>");
            }
            if (documentData.DossierSearchInformation != null && documentData.DossierSearchInformation.AttachedNotes.HasItem())
            {
                var attachedNoteContent = AttachedNote(documentData.DossierSearchInformation.AttachedNotes);
                if (attachedNoteContent != null && attachedNoteContent.Children.Count > 0)
                {
                    contentTableCell.Append(attachedNoteContent);
                }
            }
            //Row -2
            var tableRow = new HtmlTag("tr");
            var tableCell = new HtmlTag("td", tableRow).Attr("valign", "top").Attr("height", "20").Style("height", "20px").Style("font-size", "0").Style("line-height", "0");
            new HtmlTag("img", tableCell).Attr("src", _spacerImagePath).Attr("align", "top").Attr("width", "1").Attr("height", "20").Attr("alt", string.Empty).Attr("border", "0").Style("display", "block");

            var content = new StringBuilder();
            content.Append(contentTableRow.ToHtmlString());
            content.Append(tableRow.ToHtmlString());
            return content.ToString();
        }


        /// <summary>
        /// Constructs the library HTML content.
        /// </summary>
        /// <param name="documentData">The document data.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="isSharedUser">true indicate a share user,other wise false.</param>
        /// <returns>
        /// Returns html structure of library from result documents
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "HtmlTags.HtmlTag.Text(System.String)")]
        private string ConstructLibraryHtmlContent(Document documentData, string cultureCode, bool isSharedUser)
        {
            var downloadImageUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, _alertInfo.SiteCode).Trim().TrimEnd("/".ToCharArray()) + "/thumbnail?id=" + documentData.CoverImageDocumentId;
            var spanContent = new StringBuilder();
            if (documentData.Authors.HasItem())
            {
                spanContent.Append(new HtmlTag("span").Text(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebAuthor, cultureCode) + ": " + string.Join(", ", documentData.Authors) + ""));
            }
            if (!string.IsNullOrWhiteSpace(documentData.Isbn))
            {
                spanContent.Append("<br/>");
                spanContent.Append(new HtmlTag("span").Text(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebIsbn, cultureCode) + ": " + documentData.Isbn));
            }
            if (!string.IsNullOrWhiteSpace(documentData.Publisher))
            {
                spanContent.Append("<br/>");
                spanContent.Append(new HtmlTag("span").Text(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPublisher, cultureCode) + ": " + documentData.Publisher));
            }
            if (documentData.BookPrice.HasValue)
            {
                spanContent.Append("<br/>");
                spanContent.Append(new HtmlTag("span").Text(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPrice, cultureCode) + ": " + CultureHelper.FormatNumber(cultureCode, documentData.BookPrice.Value)));
            }
            if (!string.IsNullOrWhiteSpace(documentData.Summary))
            {
                var title = documentData.Summary;
                CheckMaxLengthFormattedText(ref title, AlertsSenderConfiguration.FirstLineCharLength);
                spanContent.Append("<br/>");
                spanContent.Append(new HtmlTag("span").Text(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebSummary, cultureCode) + ": " + title));
            }
            var tableHtml = new TableTag().AddBodyRow(b =>
            {
                b.Cell().Attr("align", "left").Attr("valign", "top").Add("img").Attr("src", downloadImageUrl).Attr("style", "float:left;overflow: hidden;max-width:150px;").Attr("width", "106").Attr("height", "160");
                b.Cell().Attr("align", "left").Attr("valign", "top").Append("span").Attr("width", "1");
                b.Cell().Attr("align", "left").Attr("valign", "top").Append("h3", h3 => h3.Attr("style", "font-weight: 700;font-size: 100%;margin:0px").Text(documentData.Sources.First()))
                .Append("p", p =>
                   p.Attr("style", "font-size: 12px;font-family: 'OpenSansRegular',Arial,sans-serif;color: #333;line-height: 20px;margin:0px").AppendHtml(spanContent.ToString())
                );
            });
            var content = new StringBuilder();
            content.Append(InsertBlankRow());
            content.Append(tableHtml.WrapWith("td").WrapWith("tr"));
            content.Append(InsertBlankRow());
            if (!isSharedUser)
            {
                content.Append(GenerateLibraryShopRedirectLink(documentData.Isbn, cultureCode));
            }
            return content.ToString();
        }

        /// <summary>
        /// Constructs the content of the source and catalog HTML.
        /// </summary>
        /// <param name="documentData">The document data.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns HTML content of source and catalog document from result documents
        /// </returns>
        private string ConstructSourceAndCatalogHtmlContent(Document documentData, int alertId, string cultureCode)
        {
            var isSource = string.Equals(documentData.ResultDocumentType, ResultDocumentType.Source, StringComparison.OrdinalIgnoreCase);
            var websiteBaseUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, _alertInfo.SiteCode).Trim().TrimEnd("/".ToCharArray());
            string documentQueryString = GetDocumentQueryString(documentData);
            var downloadImageBaseUrl = string.Concat(websiteBaseUrl, "/thumbnail?{0}&docType={1}");
            var documentCoverImageUrl = string.Format(CultureInfo.InvariantCulture, downloadImageBaseUrl, documentQueryString, isSource ? ResultDocumentType.Source : ResultDocumentType.Catalog);
            var documentUrl = GetDocumentUrl(documentData, alertId);
            var documentTitle = documentData.DisplayTitle;
            CheckMaxLengthFormattedText(ref documentTitle, AlertsSenderConfiguration.FirstLineCharLength);
            if (isSource)
            {
                documentTitle = GetSourceTitleWithPrefix(documentTitle, cultureCode);
            }

            var spanContent = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(documentData.DisplaySubtitle))
            {
                var subTitle = documentData.DisplaySubtitle;
                CheckMaxLengthFormattedText(ref subTitle, AlertsSenderConfiguration.SecondLineCharLength);
                spanContent.Append(new HtmlTag("span").Text(GetHtmlEncodedValue(subTitle)));
            }

            var tableHtml = new TableTag().AddBodyRow(b =>
            {
                b.Cell().Attr("align", "left").Attr("valign", "top").Add("img").Attr("src", documentCoverImageUrl).Attr("style", "float:left;overflow: hidden;max-width:70px;").Attr("width", "65").Attr("height", "85");
                b.Cell().Attr("align", "left").Attr("valign", "top").Append("span").Attr("width", "1px");
                b.Cell().Attr("align", "left").Attr("valign", "top")
                .Append("h3", h3 => h3.Attr("style", "margin:0px").AppendHtml(new HtmlTag("a").AppendHtml(GetHtmlEncodedValue(documentTitle)).Attr("href", documentUrl).Style("font-size", "12px").Style("font-family", FontFamily).Style("color", ColorCode).Style("text-decoration", "none").Style("font-weight", "bold").ToString()))
                .Append(new HtmlTag("p").AppendHtml(spanContent.ToString()).Style("font-size", "12px").Style("font-family", FontFamily).Style("color", ColorCode).Style("line-height", "20px").Style("margin", "0px"));
            });
            var content = new StringBuilder();
            content.Append(tableHtml.WrapWith("td").WrapWith("tr"));
            content.Append(InsertBlankRow());
            return content.ToString();
        }

        /// <summary>
        /// Gets the source title with prefix.
        /// </summary>
        /// <param name="sourceTitle">The source title.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns source title with prefix.
        /// </returns>
        private static string GetSourceTitleWithPrefix(string sourceTitle, string uiCultureCode)
        {
            return Invariant($"{TextResourceManager.GetResource(TextResourceKeys.DossierAlertEmailSourcePrefix, uiCultureCode)}: {sourceTitle}");
        }

        /// <summary>
        /// Checks the maximum length formatted text.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="maxCharLength">Maximum length of the character.</param>
        private static void CheckMaxLengthFormattedText(ref string value, int maxCharLength)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var calculatedLength = value.Trim().Length - maxCharLength;
                if (calculatedLength > ConfigurationParameter.IncreaseCharMaxLengthBy)
                {
                    value = value.Trim().Substring(0, maxCharLength) + "[...]";
                }
            }
        }

        /// <summary>
        /// Gets the type of the alert frequency.
        /// </summary>
        /// <param name="frequency">The frequency.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns alert frequency
        /// </returns>
        private static string GetAlertFrequencyType(string frequency, string uiCultureCode)
        {
            var alertFrequency = string.Empty;
            switch (frequency)
            {
                case AlertFrequency.Weekly:
                    {
                        alertFrequency = TextResourceManager.GetResource(TextResourceKeys.AlertSenderWeeklyAlert, uiCultureCode);
                        break;
                    }
                case AlertFrequency.Intraday:
                    {
                        alertFrequency = TextResourceManager.GetResource(TextResourceKeys.AlertSenderIntradayAlert, uiCultureCode);
                        break;
                    }
                case AlertFrequency.Daily:
                    {
                        alertFrequency = TextResourceManager.GetResource(TextResourceKeys.AlertSenderDailyAlert, uiCultureCode);
                        break;
                    }

                default:
                    break;
            }
            return alertFrequency;
        }

        /// <summary>
        /// Attached the note.
        /// </summary>
        /// <param name="attachedNotes">The attached notes.</param>
        /// <returns>
        /// Returns HTML of dossier attached note
        /// </returns>
        private HtmlTag AttachedNote(IEnumerable<DossierNote> attachedNotes)
        {
            var noteTable = new TableTag();
            noteTable.Attr("width", "100%").Attr("border", "0").Attr("cellspacing", "0").Attr("cellpadding", "0");
            var noteLink = string.Empty;
            foreach (DossierNote attachedNote in attachedNotes)
            {
                if (_dsUUid != null)
                {
                    string uuid = _dsUUid[attachedNote.Id];
                    DossierPermalink.SubSiteCode = _alertInfo.SiteCode;
                    noteLink = DossierPermalink.GetDossierNotePermalink(uuid);
                }
                var noteRow = new HtmlTag("tr", noteTable.TBody);
                new HtmlTag("td", noteRow).Attr("valign", "top").Attr("width", "5%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "19px").Style("text-align", "left").Style("color", ColorCode);
                var noteCell = new HtmlTag("td", noteRow).Attr("valign", "top").Attr("width", "95%").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "19px").Style("text-align", "left").Style("color", ColorCode).Style("padding-bottom", "10px");
                new HtmlTag("a", noteCell).AppendHtml(GetHtmlEncodedValue(attachedNote.Title)).Attr("href", noteLink).Style("font-size", "12px").Style("color", ColorCode).Style("text-decoration", "none").Style("font-weight", "bold").Style("target", "_blank");
                if (!string.IsNullOrWhiteSpace(attachedNote.Subtitle))
                {
                    noteCell.AppendHtml("<br>" + GetHtmlEncodedValue(attachedNote.Subtitle));
                }
            }
            return noteTable;
        }

        /// <summary>
        /// Gets the HTML encoded value.
        /// </summary>
        /// <param name="objValue">The object value.</param>
        /// <returns>HTML encoded value</returns>
        private static string GetHtmlEncodedValue(object objValue)
        {
            return objValue != null && objValue != DBNull.Value ? System.Web.HttpUtility.HtmlEncode(objValue) : string.Empty;
        }

        /// <summary>
        /// Gets the HTML spacer.
        /// </summary>
        /// <returns>
        /// Return html for inserting blank row  
        /// </returns>
        private string InsertBlankRow()
        {
            var trTag = new HtmlTag("tr");
            var tdTag = new HtmlTag("td", trTag).Attr("style", "height:20px;font-size:0px;line-height:0px;valign:top");
            new HtmlTag("img", tdTag).Attr("src", _spacerImagePath).Attr("align", "top").Attr("width", "1").Attr("height", "20").Attr("alt", string.Empty).Attr("border", "0").Style("display", "block");
            return trTag.ToString();
        }

        /// <summary>
        /// Generates the library shop redirect row.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Return html for redirecting to library shopping page
        /// </returns>
        private string GenerateLibraryShopRedirectLink(string isbn, string cultureCode)
        {
            var redirectUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                var style = "font-family: 'OpenSansSemibold',Arial,sans-serif; font-size: 14px; color: #fff; text-decoration: none; line-height: 30px; border-radius:2px;border: solid #cc0000;border-width: 6px 10px;background-color:#cc0000;color:#ffffff !important";
                var libraryShopRedirectUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, _alertInfo.SiteCode).Trim().TrimEnd("/".ToCharArray()) + string.Format(CultureInfo.InvariantCulture, "{0}{1}", "/administrator/library/order?isbn=", isbn);
                var trTag = new HtmlTag("tr");
                var tdTag = new HtmlTag("td", trTag).Attr("style", "float:right;").Attr("align", "right");
                new HtmlTag("a", tdTag).Attr("href", libraryShopRedirectUrl).Attr("style", style).Text(TextResourceManager.GetResource(TextResourceKeys.AdminDigibiebPurchase, cultureCode));
                redirectUrl = trTag.ToString();
            }
            return redirectUrl;
        }

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="documentData">The document data.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns document URL
        /// </returns>
        private string GetDocumentUrl(Document documentData, int alertId)
        {
            var documentUrl = string.Empty;
            var documentOpenUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, _alertInfo.SiteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.DocumentOpenUrl;
            if (documentOpenUrl.Contains("documents"))
            {
                documentOpenUrl = documentOpenUrl.TrimEnd("documents".ToCharArray());
            }
            if (documentData.DossierSearchInformation?.NoteId != null)
            {
                if (_dsUUid != null)
                {
                    string uuid = _dsUUid[documentData.DossierSearchInformation.NoteId.Value];
                    DossierPermalink.SubSiteCode = _alertInfo.SiteCode;
                    documentUrl = DossierPermalink.GetDossierNotePermalink(uuid);
                }
            }
            else
            {
                documentUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", documentOpenUrl, documentData.Url, "&alertId=", alertId);
            }

            return documentUrl;
        }

        /// <summary>
        /// Gets the document query string.
        /// </summary>
        /// <param name="documentData">The document data.</param>
        /// <returns>
        /// Returns document query string
        /// </returns>
        private static string GetDocumentQueryString(Document documentData)
        {
            return !string.Equals(documentData.ResultDocumentType, ResultDocumentType.Catalog, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(documentData.Isbn) ? "isbn=" + documentData.Isbn : "id=" + documentData.Id;
        }

        #endregion
    }
}