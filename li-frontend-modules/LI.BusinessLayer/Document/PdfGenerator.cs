using LI.BusinessLayer.Integrations.Itext;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.IO;
using LI.Core.Text;
using LI.Model.BusinessModel.Documents;
using LI.Resources.Localization;
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Pdf generator class
    /// </summary>
    public class PdfGenerator : BusinessBase, IPdfGenerator
    {
        #region Member variables

        /// <summary>
        /// The access checker
        /// </summary>
        private readonly IAccessChecker _accessChecker;

        /// <summary>
        /// The local content provider
        /// </summary>
        private readonly ILocalContentProvider _localContentProvider;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The PDF document version 2
        /// </summary>
        private const string PdfDocumentVersion2 = "Content\\PdfDocument_v2.html";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessChecker">The access checker.</param>
        /// <param name="localContentProvider">The local content provider.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public PdfGenerator(string subSiteCode, IAccessChecker accessChecker, ILocalContentProvider localContentProvider, IFileWrapper fileWrapper)
        {
            _accessChecker = accessChecker;
            _localContentProvider = localContentProvider;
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
            _accessChecker.SubSiteCode = subSiteCode;
            _localContentProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessChecker.UiCultureCode = uiCultureCode;
            _localContentProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the PDF.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the pdf response
        /// </returns>
        public PdfResponse GetPdf(PdfRequest request)
        {
            var pdfResponse = new PdfResponse { Status = ResponseStatus.DocumentNotFoundOrNoAccess };
            var fileData = new StringBuilder();
            if (request == null) return pdfResponse;
            foreach (var documentId in request.Documents)
            {
                var documentAccessCheckRequest = new DocumentAccessCheckRequest
                {
                    UserId = request.UserId,
                    CompanyId = request.CompanyId,
                    DocumentId = documentId,
                    Url = request.Url,
                    Publisher = request.Publisher,
                    Source = request.Source,
                    CheckAccessOfUrl = request.IsRequestedFromTree,
                    IsAnonymousUser = request.IsAnonymousUser
                };
                var accessStatus = _accessChecker.GetDocumentWithAccessCheck(documentAccessCheckRequest);
                if (string.Equals(accessStatus.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    var contentRequest = new Model.BusinessModel.Content.ContentRequest
                    {
                        DocumentId = documentId,
                        IsFragment = true
                    };
                    var response = _localContentProvider.GetContent(contentRequest);
                    if (response != null && response.Content.HasItem())
                    {
                        var encoding = EncodingHelper.GetEncoding(response.CharSet, Encoding.UTF8);
                        fileData.Append(encoding.GetString(response.Content));
                    }
                    else
                    {
                        pdfResponse.FailedIds.Add(documentId);
                    }
                }
                else
                {
                    pdfResponse.FailedIds.Add(documentId);
                }
            }
            if (fileData.Length > 0)
            {
                pdfResponse = GetPdfData(request, fileData);
            }
            return pdfResponse;
        }

        /// <summary>
        /// Gets the PDF data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="fileData">The file data.</param>
        /// <returns>
        /// Returns pdf data.
        /// </returns>
        private PdfResponse GetPdfData(PdfRequest request, StringBuilder fileData)
        {
            var pdfResponse = new PdfResponse();
            var htmlTemplate = GetHtmlTemplateContent();
            if (string.IsNullOrWhiteSpace(request.DocumentHeader))
            {
                htmlTemplate = htmlTemplate.Replace("<div class=\"document-title\">{DOCUMENT_TITLE}</div>", string.Empty);
                request.DocumentHeader = PdfPageSetup.PdfDefaultHeader;
            }
            else
            {
                htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOCUMENT_TITLE\}", request.DocumentHeader, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOCUMENT_HEADER\}", request.DocumentHeader.Length > PdfPageSetup.MaximumHeaderLength ? request.DocumentHeader.Substring(0, request.DocumentHeader.Length - 5) + "..." : request.DocumentHeader, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            htmlTemplate = string.IsNullOrWhiteSpace(request.LawDate) ? htmlTemplate.Replace("<div class=\"law-date\">({LAW_DATE})</div>", string.Empty) : Regex.Replace(htmlTemplate, @"\{LAW_DATE\}", request.LawDate, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            htmlTemplate = Regex.Replace(htmlTemplate, @"\{DOCUMENT_DATE\}", CultureHelper.GetShortDate(UiCultureCode, DateTime.Now), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            htmlTemplate = Regex.Replace(htmlTemplate, @"\{BODY_CONTENT\}", fileData.ToString(), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            ItextConfigurationManager.Initialize();
            htmlTemplate = Regex.Replace(htmlTemplate, @"\{PDF_PAGE\}", TextResourceManager.GetResource(TextResourceKeys.PdfPageNumber, UiCultureCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            htmlTemplate = Regex.Replace(htmlTemplate, @"\{OF\}", TextResourceManager.GetResource(TextResourceKeys.PdfFooterOfText, UiCultureCode), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            pdfResponse.Data = Integrations.Itext.PdfGenerator.Generate(htmlTemplate);
            pdfResponse.Status = ResponseStatus.Success;
            return pdfResponse;
        }

        /// <summary>
        /// Gets the content of the HTML template.
        /// </summary>
        /// <returns>Returns the HTML template content</returns>
        private string GetHtmlTemplateContent()
        {
            var htmlFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PdfDocumentVersion2);
            return _fileWrapper.Exists(htmlFilePath)
                ? _fileWrapper.ReadAllText(htmlFilePath)
                : string.Empty;
        }

        #endregion
    }
}