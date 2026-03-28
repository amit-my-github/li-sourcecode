using HtmlTags;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.Text;
using LI.Data.Repository.Dossier;
using LI.Resources.Localization;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using DossierNote = LI.Model.BusinessModel.Search.DossierNote;

namespace LI.BusinessLayer.Dossier.FileGenerator
{
    /// <summary>
    /// PDF body class
    /// </summary>
    public class PdfBody : BusinessBase, IPdfBody
    {
        #region Member variables

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The dossier note repository
        /// </summary>
        private readonly IDossierNoteRepository _dossierNoteRepository;

        /// <summary>
        /// The company detail
        /// </summary>
        private readonly ICompanyDetail _companyDetail;

        /// <summary>
        /// The note image path
        /// </summary>
        private const string NoteImagePath = "\\Images\\note.png";

        /// <summary>
        /// The book image path
        /// </summary>
        private const string BookImagePath = "\\Images\\book.png";

        /// <summary>
        /// The image extension
        /// </summary>
        private const string ImageExtension = "image/png";

        /// <summary>
        /// The font family
        /// </summary>
        private const string FontFamily = "Arial, Helvetica, sans-serif";

        /// <summary>
        /// The color code00
        /// </summary>
        private const string ColorCode00 = "#000000";

        /// <summary>
        /// The color code ff
        /// </summary>
        private const string ColorCodeFf = "#FFFFFF";

        /// <summary>
        /// The color code gray
        /// </summary>
        private const string ColorCodeGray = "#dddddd";

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfBody" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        /// <param name="dossierNoteRepository">The dossier note repository.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public PdfBody(string subSiteCode, IDossierPermalink dossierPermalink, IDossierNoteRepository dossierNoteRepository, ICompanyDetail companyDetail, IFileWrapper fileWrapper)
        {
            _dossierPermalink = dossierPermalink;
            _dossierNoteRepository = dossierNoteRepository;
            _companyDetail = companyDetail;
            _fileWrapper = fileWrapper;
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
            _dossierPermalink.SubSiteCode = subSiteCode;
            _companyDetail.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierPermalink.UiCultureCode = uiCultureCode;
            _companyDetail.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the PDF body.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>
        /// Returns pdf body part
        /// </returns>
        public string GetPdfBody(DossierData dossier)
        {
            var pdfBodyTable = GetTable();
            var emptyRow = new HtmlTag("tr");
            var emptyRowData = new HtmlTag("td").Style("vertical-align", "top").Style("background-color", ColorCodeFf).Style("line-height", "2pt");
            emptyRow.Append(emptyRowData);
            pdfBodyTable.Append(emptyRow);
            if (dossier != null)
            {
                pdfBodyTable.Append(GetDossierNameAndTotalCount(dossier));
                var hexColor = GetThemeColor(dossier.CompanyId);
                var itemCounter = 1;
                var items = dossier.Documents;
                for (var i = 0; i < dossier.Documents.Count; i++)
                {
                    if (items.ElementAt(i).DossierSearchInformation != null)
                    {
                        if (items.ElementAt(i).DossierSearchInformation.SubDossierId.HasValue)
                        {
                            switch (items.ElementAt(i).DossierSearchInformation.SubDossierLevelId)
                            {
                                case 1:
                                    var tableRow1 = new HtmlTag("tr");
                                    var tableRow1Data = new HtmlTag("td").Style("vertical-align", "top").AppendHtml(GetLevel1SubDossier(items.ElementAt(i).Title, hexColor).ToString());
                                    tableRow1.Append(tableRow1Data);
                                    pdfBodyTable.Append(tableRow1);
                                    break;
                                case 2:
                                    var tableRow2 = new HtmlTag("tr");
                                    var tableRow2Data = new HtmlTag("td").Style("vertical-align", "top").AppendHtml(GetLevel2SubDossier(items.ElementAt(i).Title, hexColor, TextSymbol.SubDossierLevel2Sign).ToString());
                                    tableRow2.Append(tableRow2Data);
                                    pdfBodyTable.Append(tableRow2);
                                    break;
                                case 3:
                                    var tableRow3 = new HtmlTag("tr");
                                    var tableRow3Data = new HtmlTag("td").Style("vertical-align", "top").AppendHtml(GetLevel3SubDossier(items.ElementAt(i).Title, hexColor, TextSymbol.SubDossierLevel3Sign).ToString());
                                    tableRow3.Append(tableRow3Data);
                                    pdfBodyTable.Append(tableRow3);
                                    break;
                                case 4:
                                    var tableRow4 = new HtmlTag("tr");
                                    var tableRow4Data = new HtmlTag("td").Style("vertical-align", "top").AppendHtml(GetLevel4SubDossier(items.ElementAt(i).Title, hexColor, TextSymbol.SubDossierLevel4Sign).ToString());
                                    tableRow4.Append(tableRow4Data);
                                    pdfBodyTable.Append(tableRow4);
                                    break;
                            }
                        }
                        else
                        {
                            var tableRow5 = new HtmlTag("tr").Style("page-break-inside", "avoid").Style("page-break-after", "auto");
                            var tableRow5Data = new HtmlTag("td").Style("vertical-align", "top").Style("padding-top", "15pt").AppendHtml(GetDocument(items.ElementAt(i), itemCounter, string.Equals(DossierType.Citation, dossier.DossierInformation?.DossierType, StringComparison.OrdinalIgnoreCase)).ToString());
                            tableRow5.Append(tableRow5Data);
                            pdfBodyTable.Append(tableRow5);
                            itemCounter += 1;
                        }
                    }
                }
            }
            return pdfBodyTable.ToString();
        }

        /// <summary>
        /// Gets the dossier name and total count.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <returns>Returns HTML for dossier name and total count</returns>
        private HtmlTag GetDossierNameAndTotalCount(DossierData dossier)
        {
            var dossierPermalink = _dossierPermalink.GetDossierPermalink(dossier.DossierId);
            var dossierName = GetDossierName(dossierPermalink, dossier.DossierInformation.Name);
            var dossierNameAndTotalCountTable = new HtmlTag("table");
            dossierNameAndTotalCountTable.Style("width", "100%").Style("border", "0").Style("border-spacing", "0").Style("padding", "0").Style("float", "left");
            var tableRow1 = new HtmlTag("tr");
            var tableRow1Data = new HtmlTag("td").Style("vertical-align", "top").Style("letter-spacing", "0.80pt").Style("font-family", FontFamily).Style("font-size", "12px").Style("line-height", "16px").Style("color", ColorCode00).Style("text-align", "left").Style("padding-top", "20pt").Style("font-weight", "bold").AppendHtml(dossierName.ToString());
            tableRow1.Append(tableRow1Data);
            dossierNameAndTotalCountTable.Append(tableRow1);
            if (!string.IsNullOrWhiteSpace(dossier.DossierInformation.Note))
            {
                var tableRow2 = new HtmlTag("tr");
                var tableRow2Data = new HtmlTag("td").Style("vertical-align", "top").Style("word-break", "break-word").Style("font-family", FontFamily).Style("font-size", "14px").Style("line-height", "21px").Style("color", ColorCode00).Style("text-align", "left").Style("padding-top", "18pt").Style("padding-bottom", "18pt").AppendHtml(dossier.DossierInformation.Note);
                tableRow2.Append(tableRow2Data);
                dossierNameAndTotalCountTable.Append(tableRow2);
            }
            else
            {
                var tableRow2 = new HtmlTag("tr");
                var tableRow2Data = new HtmlTag("td").Style("padding-bottom", "18pt");
                tableRow2.Append(tableRow2Data);
                dossierNameAndTotalCountTable.Append(tableRow2);
            }
            var tableRow3 = new HtmlTag("tr");
            var tableRow3Data = new HtmlTag("td").Style("vertical-align", "top").Style("letter-spacing", "1pt").Style("font-family", FontFamily).Style("font-size", "10px").Style("line-height", "16px").Style("color", ColorCode00).Style("text-align", "left").Style("border-bottom", "1px solid #000000").Style("border-top", "1px solid #000000").Style("padding-top", "8pt").Style("padding-bottom", "8pt").AppendHtml(GetTotalResultCount(dossier, UiCultureCode));
            tableRow3.Append(tableRow3Data);
            dossierNameAndTotalCountTable.Append(tableRow3);
            var dossierNameAndTotalCountRowData = new HtmlTag("td").Append(dossierNameAndTotalCountTable);
            var dossierNameAndTotalCountRow = new HtmlTag("tr").Append(dossierNameAndTotalCountRowData);
            return dossierNameAndTotalCountRow;
        }

        /// <summary>
        /// Gets the name of the dossier.
        /// </summary>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <returns>Returns HTML for dossier name</returns>
        private static HtmlTag GetDossierName(string dossierPermalink, string dossierName)
        {
            var dossierLink = new HtmlTag("a");
            dossierLink.Attr("href", dossierPermalink).Text(dossierName).Style("color", ColorCode00).Style("text-decoration", "none").Style("font-size", "15px").Style("target", "_blank");
            return dossierLink;
        }

        /// <summary>
        /// Gets the total result count.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>Returns total count of dossier</returns>
        private static string GetTotalResultCount(DossierData dossier, string uiCultureCode)
        {
            var totalResultText = string.Equals(dossier.DossierInformation.DossierType, DossierType.Collection, StringComparison.OrdinalIgnoreCase)
                ? dossier.ResultCount.ToString(CultureInfo.InvariantCulture) + (dossier.ResultCount == 1 ? TextResourceManager.GetResource(TextResourceKeys.PdfHeaderFooterSourceText, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.PdfHeaderFooterSourcesText, uiCultureCode))
                : dossier.ResultCount.ToString(CultureInfo.InvariantCulture) + (dossier.ResultCount == 1 ? TextResourceManager.GetResource(TextResourceKeys.PdfHeaderFooterDocumentText, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.PdfHeaderFooterDocumentsText, uiCultureCode));
            totalResultText += GetDossierType(dossier.DossierInformation.DossierType, uiCultureCode).ToUpper(CultureInfo.InvariantCulture);
            return totalResultText;
        }

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>Returns dossier type</returns>
        private static string GetDossierType(string dossierType, string uiCultureCode)
        {
            string type;
            switch (dossierType)
            {
                case DossierType.Collection:
                    type = TextResourceManager.GetResource(TextResourceKeys.PdfHeaderFooterCollectionText, uiCultureCode);
                    break;
                default:
                    type = TextResourceManager.GetResource(TextResourceKeys.PdfHeaderFooterDossierText, uiCultureCode);
                    break;
            }
            return type;
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="itemCounter">The item counter.</param>
        /// <param name="isCitationDossier">if set to <c>true</c> [is citation dossier].</param>
        /// <returns>
        /// Returns pdf table of document.
        /// </returns>
        private HtmlTag GetDocument(Model.BusinessModel.SearchV2.Document document, int itemCounter, bool isCitationDossier)
        {
            var documentTable = GetTable();
            var documentRow = new HtmlTag("tr");
            var documentNumRowData = new HtmlTag("td").Style("width","5%").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "14px").Style("color", ColorCode00).Style("text-align", "left").Style("font-weight", "bold").Style("padding-top", "3px").AppendHtml(itemCounter.ToString(CultureInfo.InvariantCulture) + ".");
            documentRow.Append(documentNumRowData);
            var title = new HtmlTag("td").Style("vertical-align", "top");
            var highlightUnsubscribedDocument = isCitationDossier && string.Equals(document.ResultDocumentType, ResultDocumentType.Default, StringComparison.OrdinalIgnoreCase) && !document.HasAccess;
            HighlightHtmlTag(title, highlightUnsubscribedDocument);
            documentRow.Append(GetDocumentTitleRow(document, title));
            documentTable.Append(documentRow);
            if (!string.IsNullOrWhiteSpace(document.DisplaySubtitle) && !string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase))
            {
                var secondaryTitleRow = new HtmlTag("tr");
                HighlightHtmlTag(secondaryTitleRow, highlightUnsubscribedDocument);
                if (string.Equals(document.ResultDocumentType, ResultDocumentType.Source, StringComparison.OrdinalIgnoreCase))
                {
                    var imageData = SetImage(BookImagePath);
                    secondaryTitleRow.Append(imageData);
                }
                else
                {
                    var emptyRowData = new HtmlTag("td").Style("vertical-align", "top").Style("background-color", ColorCodeFf).Style("line-height", "2pt");
                    secondaryTitleRow.Append(emptyRowData);
                }
                var secondaryTitleText = document.DisplaySubtitle.RemoveHtml();
                secondaryTitleText = StringHelper.CheckMaxLengthAndApplyFormatText(secondaryTitleText, ConfigurationParameter.DocumentSubtitleMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy).Item1;
                var secondaryTitleData = new HtmlTag("td").Style("vertical-align", "top").Style("word-break", "break-word").Style("font-family", FontFamily).Style("font-size", "14px").Style("color", ColorCode00).Style("line-height", "21px").Style("padding-top", "5pt").AppendHtml(secondaryTitleText);
                secondaryTitleRow.Append(secondaryTitleData);
                documentTable.Append(secondaryTitleRow);
            }
            if (!string.IsNullOrWhiteSpace(document.DisplaySummary) && string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase))
            {
                var noteSummaryRow = new HtmlTag("tr");
                var imageData = SetImage(NoteImagePath);
                noteSummaryRow.Append(imageData);
                var summaryData = new HtmlTag("td").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "14px").Style("color", ColorCode00).Style("text-align", "left").Style("padding-top", "5pt").Style("line-height", "21px").Style("word-break", "break-word").AppendHtml(document.DisplaySummary);
                noteSummaryRow.Append(summaryData);
                documentTable.Append(noteSummaryRow);
            }
            if (!string.IsNullOrWhiteSpace(document.Summary) && !string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase) && DocumentUtility.IsShowSecondaryTitle(document.DisplaySubtitle, document.Summary))
            {
                var summary = new HtmlTag("tr");
                HighlightHtmlTag(summary, highlightUnsubscribedDocument);
                var emptyRowData = new HtmlTag("td").Style("vertical-align", "top").Style("background-color", ColorCodeFf).Style("line-height", "2pt");
                summary.Append(emptyRowData);
                var summaryText = document.Summary.RemoveHtml();
                summaryText = StringHelper.CheckMaxLengthAndApplyFormatText(summaryText, ConfigurationParameter.DocumentSummaryTextMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy).Item1;
                var summaryData = new HtmlTag("td").Style("vertical-align", "top").Style("word-break", "break-word").Style("font-family", FontFamily).Style("font-size", "14px").Style("color", ColorCode00).Style("line-height", "21px").Style("padding-top", "5pt").AppendHtml(summaryText);
                summary.Append(summaryData); 
                documentTable.Append(summary);
            }
            if (!string.IsNullOrWhiteSpace(document.DossierSearchInformation.DossierNoteUrl))
            {
                var dossierNoteUrl = new HtmlTag("tr");
                var emptyRowData = new HtmlTag("td").Style("vertical-align", "top");
                dossierNoteUrl.Append(emptyRowData);
                var noteUrl = new HtmlTag("td", dossierNoteUrl).Style("vertical-align", "top").Style("padding-top", "5pt").Style("padding-bottom","14pt");
                var dossierNoteLink = new HtmlTag("a");
                dossierNoteLink.Attr("href", document.DossierSearchInformation.DossierNoteUrl).Text(TextResourceManager.GetResource(TextResourceKeys.DossierResultNotePreviewNoteLink, UiCultureCode)).Style("color", ColorCode00).Style("font-size", "15px").Style("target", "_blank");
                noteUrl.Append(dossierNoteLink);
                documentTable.Append(dossierNoteUrl);
            }
            GetAttachedNoteData(document, documentTable);
            return documentTable;
        }

        /// <summary>
        /// Gets the document title row.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="titleRow">The title row.</param>
        /// <returns>Returns HTML for document title row</returns>
        private HtmlTag GetDocumentTitleRow(Model.BusinessModel.SearchV2.Document document, HtmlTag titleRow)
        {
            if (string.IsNullOrWhiteSpace(document.Url))
            {
                if (string.Equals(document.ResultDocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase))
                {
                    var uuId = document.DossierSearchInformation?.NoteUuid;
                    if (!string.IsNullOrWhiteSpace(uuId))
                    {
                        var notePermalink = new HtmlTag("a");
                        notePermalink.Attr("href", _dossierPermalink.GetDossierNotePermalink(uuId)).Text(document.DisplayTitle).Style("font-weight", "bold").Style("font-family", FontFamily).Style("color", ColorCode00).Style("text-decoration", "none").Style("font-size", "14px").Style("target", "_blank");
                        titleRow.Append(notePermalink);
                    }
                }
                else
                {
                    titleRow.Text(document.DisplayTitle).Style("color", ColorCode00).Style("font-size", "14px").Style("font-weight", "bold").Style("font-family", FontFamily);
                }
            }
            else
            {
                var documentPermalink = new HtmlTag("a");
                documentPermalink.Attr("href", _dossierPermalink.GetDocumentPermalink(document.Url)).Text(document.DisplayTitle).Style("color", ColorCode00).Style("text-decoration", "none").Style("font-size", "14px").Style("target", "_blank").Style("font-weight", "bold").Style("font-family", FontFamily);
                titleRow.Append(documentPermalink);
            }
            return titleRow;
        }

        /// <summary>
        /// Gets the attached note data.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="tableDocData">The table document data.</param>
        private void GetAttachedNoteData(Model.BusinessModel.SearchV2.Document document, HtmlTag tableDocData)
        {
            if (document.DossierSearchInformation.AttachedNotes.HasItem() && document.DossierSearchInformation.AttachedNotes.Count > 0)
            {
                foreach (var attachedNote in document.DossierSearchInformation.AttachedNotes)
                {
                    if (!string.IsNullOrWhiteSpace(attachedNote.Title))
                    {
                        var attachedNoteRow = GetNoteRow(attachedNote);
                        var noteRow = new HtmlTag("tr");
                        var emptyRowData = new HtmlTag("td").Style("vertical-align", "top");
                        noteRow.Append(emptyRowData);
                        var attachedNoteRowData = new HtmlTag("td").Style("vertical-align", "top").Style("width", "99%").Style("line-height", "21px").Append(GetAttachNoteTable(attachedNote));
                        noteRow.Append(attachedNoteRowData);
                        tableDocData.Append(attachedNoteRow);
                        tableDocData.Append(noteRow);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the note row.
        /// </summary>
        /// <returns>Returns HTML for note row</returns>
        [ExcludeFromCodeCoverage]
        private HtmlTag GetNoteRow(DossierNote attachedNote)
        {
            var noteRow = new HtmlTag("tr");
            var noteImageData = new HtmlTag("td").Style("vertical-align", "top").Style("padding-left", "20pt");
            var imagePath = AppDomain.CurrentDomain.BaseDirectory + NoteImagePath;
            if (_fileWrapper.Exists(imagePath))
            {
                var imageFile = "data:" + ImageExtension + ";base64," + Convert.ToBase64String(_fileWrapper.ReadAllBytes(imagePath));
                var noteImage = new HtmlTag("img").Attr("src", imageFile).Attr("alt", string.Empty).Style("border", "0").Style("width", "15px").Style("padding-top", "6pt");
                noteImageData.Append(noteImage);
                noteRow.Append(noteImageData);
            }
            var uuId = _dossierNoteRepository.GetUuid(attachedNote.Id);
            var note = new HtmlTag("td").Style("vertical-align", "top").Style("color", ColorCode00).Style("text-align", "left").Style("padding-top", "5pt").Style("padding-left", "10pt");
            var noteTitle = new HtmlTag("a");
            noteTitle.Attr("href", _dossierPermalink.GetDossierNotePermalink(uuId)).Text(attachedNote.Title).Style("font-family", FontFamily).Style("font-size", "14px").Style("color", ColorCode00).Style("text-decoration", "none").Style("font-weight", "bold").Style("target", "_blank");
            note.Append(noteTitle);
            noteRow.Append(note);
            return noteRow;
        }

        /// <summary>
        /// Gets the attach note table.
        /// </summary>
        /// <param name="attachedNote">The attached note.</param>
        /// <returns>Returns HTML for attach note table</returns>
        private HtmlTag GetAttachNoteTable(DossierNote attachedNote)
        {
            var tableNoteData = GetTable().Style("padding-left", "3pt");
            var noteRemarks = new HtmlTag("tr");
            var noteRemarksData = new HtmlTag("td").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "14px").Style("color", ColorCode00).Style("text-align", "left").Style("padding-left", "7pt").Style("padding-top", "7pt").Style("padding-bottom", "8pt").Style("word-break", "break-word").AppendHtml(attachedNote.DisplaySummary);
            noteRemarks.Append(noteRemarksData);
            tableNoteData.Append(noteRemarks);

            if (!string.IsNullOrWhiteSpace(attachedNote.DossierNoteUrl))
            {
                var dossierNoteUrl = new HtmlTag("tr");
                var noteUrl = new HtmlTag("td", dossierNoteUrl).Style("vertical-align", "top").Style("padding-left", "7pt").Style("padding-bottom", "2pt");
                var dossierNoteLink = new HtmlTag("a");
                dossierNoteLink.Attr("href", attachedNote.DossierNoteUrl).Text(TextResourceManager.GetResource(TextResourceKeys.DossierResultNotePreviewNoteLink, UiCultureCode)).Style("color", ColorCode00).Style("font-size", "15px").Style("target", "_blank");
                noteUrl.Append(dossierNoteLink);
                tableNoteData.Append(dossierNoteUrl);
            }
            return tableNoteData;
        }

        /// <summary>
        /// Gets the level1 sub dossier.
        /// </summary>
        /// <param name="subDossierName">Name of the sub dossier.</param>
        /// <param name="hexColor">Color of the hexadecimal.</param>
        /// <returns>Returns HTML for level 1 sub dossier table</returns>
        private static HtmlTag GetLevel1SubDossier(string subDossierName, string hexColor)
        {
            var level1Table = GetTable();
            var tableRow1 = new HtmlTag("tr");
            var tableRow1Data = new HtmlTag("td").Style("vertical-align", "top").Style("font-family", FontFamily).Style("font-size", "16px").Style("color", hexColor).Style("text-align", "left").Style("font-weight", "bold").Style("padding-top", "16pt").AppendHtml(subDossierName);
            tableRow1.Append(tableRow1Data);
            level1Table.Append(tableRow1);
            return level1Table;
        }

        /// <summary>
        /// Gets the level2 sub dossier.
        /// </summary>
        /// <param name="subDossierName">Name of the sub dossier.</param>
        /// <param name="hexColor">Color of the hexadecimal.</param>
        /// <param name="levelSign">The level sign.</param>
        /// <returns>Returns HTML for level 2 sub dossier table</returns>
        private static HtmlTag GetLevel2SubDossier(string subDossierName, string hexColor, string levelSign)
        {
            var level2Table = GetTable();
            var tableRow1 = new HtmlTag("tr");
            var levelSignRowData = new HtmlTag("td").Style("vertical-align", "top").Style("width", "1%").Style("font-family", FontFamily).Style("font-size", "15px").Style("color", hexColor).Style("text-align", "left").Style("font-weight", "bold").Style("padding-top", "16pt").Style("padding-right","6px").AppendHtml(levelSign);
            tableRow1.Append(levelSignRowData);
            var subDossierNameRowData = new HtmlTag("td").Style("vertical-align", "top").Style("width", "94%").Style("font-family", FontFamily).Style("font-size", "15px").Style("color", hexColor).Style("text-align", "left").Style("padding-left", "2pt").Style("font-weight", "bold").Style("padding-top", "18pt").AppendHtml(subDossierName);
            tableRow1.Append(subDossierNameRowData);
            level2Table.Append(tableRow1);
            return level2Table;
        }

        /// <summary>
        /// Gets the level3 sub dossier.
        /// </summary>
        /// <param name="subDossierName">Name of the sub dossier.</param>
        /// <param name="hexColor">Color of the hexadecimal.</param>
        /// <param name="levelSign">The level sign.</param>
        /// <returns>Returns HTML for level 3 sub dossier table</returns>
        private static HtmlTag GetLevel3SubDossier(string subDossierName, string hexColor, string levelSign)
        {
            var level3Table = GetTable();
            var tableRow1 = new HtmlTag("tr");
            var levelSignRowData = new HtmlTag("td").Style("vertical-align", "top").Style("width", "1%").Style("font-family", FontFamily).Style("font-size", "15px").Style("color", hexColor).Style("text-align", "left").Style("font-weight", "bold").Style("padding-top", "16pt").Style("padding-right","6px").AppendHtml(levelSign);
            tableRow1.Append(levelSignRowData);
            var subDossierNameRowData = new HtmlTag("td").Style("vertical-align", "top").Style("width", "89%").Style("font-family", FontFamily).Style("font-size", "13px").Style("color", hexColor).Style("text-align", "left").Style("font-weight", "bold").Style("padding-top", "18pt").Style("padding-left", "3pt").AppendHtml(subDossierName);
            tableRow1.Append(subDossierNameRowData);
            level3Table.Append(tableRow1);
            return level3Table;
        }

        /// <summary>
        /// Gets the level4 sub dossier.
        /// </summary>
        /// <param name="subDossierName">Name of the sub dossier.</param>
        /// <param name="hexColor">Color of the hexadecimal.</param>
        /// <param name="levelSign">The level sign.</param>
        /// <returns>Returns HTML for level 4 sub dossier table</returns>
        private static HtmlTag GetLevel4SubDossier(string subDossierName, string hexColor, string levelSign)
        {
            var level4Table = GetTable();
            var tableRow1 = new HtmlTag("tr");
            var levelSignRowData = new HtmlTag("td").Style("vertical-align", "top").Style("width", "1%").Style("font-family", FontFamily).Style("font-size", "15px").Style("color", hexColor).Style("text-align", "left").Style("font-weight", "bold").Style("padding-top", "16pt").Style("padding-right","6px").AppendHtml(levelSign);
            tableRow1.Append(levelSignRowData);
            var subDossierNameRowData = new HtmlTag("td").Style("vertical-align", "top").Style("width", "83%").Style("font-family", FontFamily).Style("font-size", "11px").Style("color", hexColor).Style("text-align", "left").Style("font-weight", "bold").Style("padding-top", "18pt").AppendHtml(subDossierName);
            tableRow1.Append(subDossierNameRowData);
            level4Table.Append(tableRow1);
            return level4Table;
        }

        /// <summary>
        /// Gets the color of the theme.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// hex color for theme
        /// </returns>
        private string GetThemeColor(int companyId)
        {
            var hexColor = _companyDetail.GetCompanyThemeColor(companyId);
            return !string.IsNullOrWhiteSpace(hexColor) ? hexColor : SubSiteInformation.GetThemeColor("");
        }

        /// <summary>
        /// Gets the table.
        /// </summary>
        /// <returns>Returns the HTML for the table</returns>
        private static HtmlTag GetTable()
        {
            return new HtmlTag("table").Style("width", "100%").Style("border", "0").Style("border-spacing", "0").Style("padding", "0");
        }

        /// <summary>
        /// Sets the image.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        [ExcludeFromCodeCoverage]
        private HtmlTag SetImage(string path)
        {
            var imageData = new HtmlTag("td");
            var imagePath = AppDomain.CurrentDomain.BaseDirectory + path;
            if (_fileWrapper.Exists(imagePath))
            {
                imageData.Style("vertical-align", "top").Style("padding-top", "5pt");
                var image = new HtmlTag("img");
                var imageFile = "data:" + ImageExtension + ";base64," + Convert.ToBase64String(_fileWrapper.ReadAllBytes(imagePath));
                image.Attr("src", imageFile).Attr("alt", string.Empty).Style("border", "0").Style("width", "20px").Style("padding-top", "3pt");
                imageData.Append(image);
            }
            return imageData;
        }

        /// <summary>
        /// Highlights the HTML tag.
        /// </summary>
        /// <param name="htmlTag">The HTML tag.</param>
        /// <param name="highlight">if set to <c>true</c> then highlight.</param>
        private static void HighlightHtmlTag(HtmlTag htmlTag, bool highlight)
        {
            if (highlight)
            {
                htmlTag.Style("background-color", ColorCodeGray);
            }
        }

        #endregion
    }
}