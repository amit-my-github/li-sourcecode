using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Highlighting.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Core.Text;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Documents;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using static System.FormattableString;

namespace LI.BusinessLayer.Highlighting
{
    /// <summary>
    /// Document highlighter class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentHighlighter" />
    public class DocumentHighlighter : BusinessBase, IDocumentHighlighter
    {
        #region Member variables
        
        /// <summary>
        /// The highlighting term provider
        /// </summary>
        private readonly IHighlightingTermProvider _highlightingTermProvider;

        /// <summary>
        /// The external content provider
        /// </summary>
        private readonly IExternalContentProvider _externalContentProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentHighlighter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="highlightingTermProvider">The highlighting term provider.</param>
        /// <param name="externalContentProvider">The external content provider.</param>
        public DocumentHighlighter(string subSiteCode, IHighlightingTermProvider highlightingTermProvider, IExternalContentProvider externalContentProvider)
        {
            _highlightingTermProvider = highlightingTermProvider;
            _externalContentProvider = externalContentProvider;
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
            _highlightingTermProvider.SubSiteCode = subSiteCode;
            _externalContentProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _highlightingTermProvider.UiCultureCode = uiCultureCode;
            _externalContentProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Highlights the specified request.
        /// </summary>
        /// <param name="highlightRequest">The highlight request.</param>
        /// <param name="documentContentResponse">The document content response.</param>
        /// <returns>
        /// Return response
        /// </returns>
        public DocumentHighlightResponse Highlight(DocumentHighlightRequest highlightRequest, DocumentContentResponse documentContentResponse)
        {
            var response = new DocumentHighlightResponse
            {
                Response = documentContentResponse ?? new DocumentContentResponse {Status = ContentResponseStatus.DocumentNotFound},
                DocumentUrl = highlightRequest?.DocumentUrl ?? string.Empty
            };
            if (highlightRequest != null)
            {
                var request = highlightRequest.Request ?? new DocumentContentRequest();
                var documentData = highlightRequest.DocumentData ?? new DocumentData();
                var documentType = highlightRequest.DocumentType;
                var useFallback = highlightRequest.UseFallback;
                if (string.Equals(documentType, ContentType.Html, StringComparison.OrdinalIgnoreCase) || string.Equals(documentType, ContentType.Xod, StringComparison.OrdinalIgnoreCase))
                {
                    if (!IsValidDocumentSize(documentData, response, useFallback, documentType, highlightRequest.DocumentSize, highlightRequest.FallbackData))
                    {
                        return response;
                    }
                    if (string.Equals(documentType, ContentType.Html, StringComparison.OrdinalIgnoreCase))
                    {
                        var isWoltersKluwer = DocumentUtility.IsKluwer(documentData.Publisher);
                        var isWoltersKluwerSpecialHighlighting = !useFallback && isWoltersKluwer;
                        var isRechtspraakHighlighting = !useFallback && documentData.Sources.HasItem() && documentData.Sources.Contains(SourceName.RechtspraakSource);
                        long contentLength = 0;
                        var contentEncoding = string.Empty;
                        var dataSourceHtml = string.Empty;
                        var dataSourceText = string.Empty;
                        var absoluteUri = string.Empty;
                        if (!isWoltersKluwerSpecialHighlighting && !isRechtspraakHighlighting)
                        {
                            if (useFallback)
                            {
                                if (highlightRequest.FallbackData != null)
                                {
                                    contentLength = highlightRequest.DocumentSize ?? 0;
                                    contentEncoding = highlightRequest.FallbackDocumentCharSet;
                                    var encoding = EncodingHelper.GetEncoding(contentEncoding, Encoding.UTF8);
                                    dataSourceHtml = encoding.GetString(highlightRequest.FallbackData);
                                }
                            }
                            else
                            {
                                dataSourceHtml = _externalContentProvider.GetContent(response.DocumentUrl);
                                contentEncoding = _externalContentProvider.ContentEncoding;
                                contentLength = _externalContentProvider.ContentLength;
                                absoluteUri = _externalContentProvider.AbsoluteUrl;
                                if (!string.IsNullOrWhiteSpace(_externalContentProvider.CustomException))
                                {
                                    response.Response.Status = ContentResponseStatus.CustomError;
                                    response.Response.CustomErrorMessage = _externalContentProvider.CustomException;
                                    response.Response.RedirectUrl = response.DocumentUrl;
                                    response.Response.IsHighlighted = false;
                                    response.Response.IsFallbackDocument = false;
                                    response.Response.DocumentId = documentData.Id;
                                    return response;
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(dataSourceHtml))
                            {
                                // Convert the html to a clean text content
                                dataSourceText = WebUtility.HtmlDecode(HtmlProcessor.RemoveHtml(dataSourceHtml));
                                dataSourceText = HtmlProcessor.ReplaceNewLinesWithSpace(dataSourceText);
                            }
                            else
                            {
                                response.Response.Status = ContentResponseStatus.CustomError;
                                response.Response.CustomErrorMessage = "HTML source is null or empty";
                                response.Response.IsFallbackDocument = useFallback;
                                if (!useFallback)
                                {
                                    response.Response.RedirectUrl = response.DocumentUrl;
                                }
                                response.Response.IsHighlighted = false;
                                response.Response.DocumentId = documentData.Id;
                                return response;
                            }
                        }

                        Process(highlightRequest, dataSourceHtml, dataSourceText, isWoltersKluwerSpecialHighlighting, isRechtspraakHighlighting, response, isWoltersKluwer, useFallback, request, documentData, contentLength, contentEncoding, absoluteUri, documentType);
                    }
                    else if (string.Equals(documentType, ContentType.Xod, StringComparison.OrdinalIgnoreCase))
                    {
                        HighlightXodDocument(request, documentData, response, highlightRequest.FallbackDocumentContentType);
                    }
                }
                else
                {
                    HighlightNonHtmlDocument(documentData, response, useFallback, documentType, highlightRequest.FallbackData, highlightRequest.FallbackDocumentCharSet);
                }
            }
            return response;
        }

        /// <summary>
        /// Processes the specified highlight request.
        /// </summary>
        /// <param name="highlightRequest">The highlight request.</param>
        /// <param name="dataSourceHtml">The data source HTML.</param>
        /// <param name="dataSourceText">The data source text.</param>
        /// <param name="isWoltersKluwerSpecialHighlighting">if set to <c>true</c> when wolters kluwer special highlighting.</param>
        /// <param name="isRechtspraakHighlighting">if set to <c>true</c> when rechtspraak highlighting.</param>
        /// <param name="response">The response.</param>
        /// <param name="isWoltersKluwer">if set to <c>true</c> when wolters kluwer.</param>
        /// <param name="useFallback">if set to <c>true</c> when use fallback.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="contentLength">Length of the content.</param>
        /// <param name="contentEncoding">The content encoding.</param>
        /// <param name="absoluteUri">The absolute URI.</param>
        /// <param name="documentType">Type of the document.</param>
        [ExcludeFromCodeCoverage]
        private void Process(DocumentHighlightRequest highlightRequest, string dataSourceHtml, string dataSourceText, bool isWoltersKluwerSpecialHighlighting, bool isRechtspraakHighlighting, DocumentHighlightResponse response, bool isWoltersKluwer, bool useFallback, DocumentContentRequest request, DocumentData documentData, long contentLength, string contentEncoding, string absoluteUri, string documentType)
        {
            if ((!string.IsNullOrWhiteSpace(dataSourceHtml) && !string.IsNullOrWhiteSpace(dataSourceText)) || isWoltersKluwerSpecialHighlighting || isRechtspraakHighlighting)
            {
                var highlightingData = new HighlightingData
                {
                    SourceDocumentUrl = response.DocumentUrl,
                    IsWoltersKluwerDocument = isWoltersKluwer,
                    IsPublisherSso = highlightRequest.IsPublisherSsoRecognized,
                    SsoType = highlightRequest.SsoProtocol,
                    UseFallback = useFallback
                };
                PerformHighlighting(response, request, documentData, useFallback, dataSourceHtml, dataSourceText, contentLength, contentEncoding, absoluteUri, isWoltersKluwerSpecialHighlighting, isRechtspraakHighlighting, highlightRequest.FallbackData, documentType, highlightingData);
            }
            else if (!string.IsNullOrWhiteSpace(dataSourceHtml))
            {
                response.Response.Status = ContentResponseStatus.Success;
                response.Response.DocumentType = ContentType.Html;
                response.Response.IsFallbackDocument = useFallback;
                if (!useFallback)
                {
                    response.Response.RedirectUrl = !string.IsNullOrWhiteSpace(absoluteUri) ? absoluteUri : response.DocumentUrl;
                }

                response.Response.IsHighlighted = true;
                response.Response.DocumentId = documentData.Id;
                response.Response.DocumentData = highlightRequest.FallbackData;
                response.Response.DocumentEncoding = EncodingHelper.GetEncodingCharSetWebName(contentEncoding);
            }
            else
            {
                //For fail safe
                var message = string.Empty;
                if (!string.IsNullOrWhiteSpace(dataSourceHtml) && !string.IsNullOrWhiteSpace(dataSourceText))
                {
                    message = Invariant($"DataSourceHTML: {dataSourceHtml.Length} DataSourceTXT: {dataSourceText.Length}");
                }

                response.Response.Status = ContentResponseStatus.CustomError;
                response.Response.CustomErrorMessage = "Highlighting is failed for Document ID: " + documentData.Id + " URL: " + response.DocumentUrl + " Additional Info: " + message;
                response.Response.IsFallbackDocument = useFallback;
                if (!useFallback)
                {
                    response.Response.RedirectUrl = response.DocumentUrl;
                }

                response.Response.IsHighlighted = false;
                response.Response.DocumentId = documentData.Id;
            }
        }

        /// <summary>
        /// Determines whether the specified document has valid document size.
        /// </summary>
        /// <param name="documentData">The document data.</param>
        /// <param name="response">The response.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        /// <param name="documentType">Type of the document.</param>
        /// <param name="documentSize">Size of the document.</param>
        /// <param name="fallbackData">The fallback data.</param>
        /// <returns>
        ///   <c>true</c> if the specified document has valid document size; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidDocumentSize(DocumentData documentData, DocumentHighlightResponse response, bool useFallback, string documentType, long? documentSize, byte[] fallbackData)
        {
            if (documentSize.HasValue && documentSize.Value > 0)
            {
                var customException = DocumentContentProvider.CheckMaxLength(documentSize.Value);
                if (!string.IsNullOrWhiteSpace(customException))
                {
                    response.Response.Status = ContentResponseStatus.CustomError;
                    response.Response.CustomErrorMessage = customException;
                    if (useFallback)
                    {
                        response.Response.DocumentData = fallbackData;
                        response.Response.DocumentType = documentType;
                    }
                    else
                    {
                        response.Response.RedirectUrl = response.DocumentUrl;
                    }

                    response.Response.IsHighlighted = false;
                    response.Response.IsFallbackDocument = useFallback;
                    response.Response.DocumentId = documentData.Id;
                    return false;
                }
            }

            return true;
        }
        
        /// <summary>
        /// Performs the highlighting.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback].</param>
        /// <param name="dataSourceHtml">The data source HTML.</param>
        /// <param name="dataSourceText">The data source text.</param>
        /// <param name="contentLength">Length of the content.</param>
        /// <param name="contentEncoding">The content encoding.</param>
        /// <param name="absoluteUri">The absolute URI.</param>
        /// <param name="isWoltersKluwerSpecialHighlighting">if set to <c>true</c> if wolters kluwer special highlighting.</param>
        /// <param name="isRechtspraakHighlighting">if set to <c>true</c> if rechtspraak highlighting.</param>
        /// <param name="fallbackData">The fallback data.</param>
        /// <param name="documentType">Type of the document.</param>
        /// <param name="highlightingData">The highlighting data.</param>
        /// <returns>
        /// Returns true if stop processing; otherwise false.
        /// </returns>
        private void PerformHighlighting(DocumentHighlightResponse response, DocumentContentRequest request, DocumentData documentData, bool useFallback, string dataSourceHtml, string dataSourceText, long contentLength, string contentEncoding, string absoluteUri, bool isWoltersKluwerSpecialHighlighting, bool isRechtspraakHighlighting, byte[] fallbackData, string documentType, HighlightingData highlightingData)
        {
            var highlightTerms = _highlightingTermProvider.GetFreeTextHighlightTerms(GetTextHighlightingTermsDetailRequest(request, documentData));
            var termResult = _highlightingTermProvider.GetFreeTextHighlightedTerms(highlightTerms);
            //Get related terms for highlighting italics, bold combinations as well
            if (termResult != null && !isWoltersKluwerSpecialHighlighting && !isRechtspraakHighlighting)
            {
                HtmlHighlighter.GetRelatedTermsFromHtml(termResult, dataSourceHtml);
            }
            // Remove duplicate terms (This is being done otherwise, bigger term list doesn't highlight duplicate terms!)
            if (termResult != null)
            {
                termResult = _highlightingTermProvider.GetRefineTerms(termResult);
            }

            if (isWoltersKluwerSpecialHighlighting)
            {
                PerformWoltersKluwerHighlighting(response, request, documentData, termResult);
            }
            else if (isRechtspraakHighlighting)
            {
                PerformRechtspraakHighlighting(response, request, documentData, termResult);
            }
            else
            {
                string customException;
                if (termResult != null && termResult.Terms.Count > DocumentOpenConfiguration.CancelHighlightingMaxTerms && contentLength > DocumentOpenConfiguration.CancelHighlightingMaxDocumentSize)
                {
                    // Cancel out highlighting (For performance reasons, otherwise it may take too longer!) - Discussed on MSN-31Aug2010 (Mantis : 11763 - RN 2010, 32 document)
                    customException = Invariant($"Highlighting prevented (Check-2). DocSize: {contentLength} > {DocumentOpenConfiguration.CancelHighlightingMaxDocumentSize} Terms: {termResult.Terms.Count} > {DocumentOpenConfiguration.CancelHighlightingMaxTerms}");
                }
                else
                {
                    // To avoid performance issues, check level3 cancellation parameters (Issue: 8458)
                    customException = PerformHighlightPreCheck(termResult?.Terms, dataSourceHtml, dataSourceText);
                }
                if (!string.IsNullOrWhiteSpace(customException))
                {
                    response.Response.Status = ContentResponseStatus.CustomError;
                    response.Response.CustomErrorMessage = customException;
                    response.Response.IsHighlighted = false;
                    response.Response.IsFallbackDocument = useFallback;
                    if (useFallback)
                    {
                        response.Response.DocumentData = fallbackData;
                        response.Response.DocumentEncoding = EncodingHelper.GetEncodingCharSetWebName(contentEncoding);
                        response.Response.DocumentType = ContentType.Html;
                    }
                    else
                    {
                        response.Response.RedirectUrl = response.DocumentUrl;
                    }
                    response.Response.DocumentId = documentData.Id;
                    return;
                }

                var htmlHighlightRequest = new HtmlHighlightRequest
                {
                    Html = dataSourceHtml,
                    WordSeparators = ConfigurationParameter.WordSeparators
                };
                htmlHighlightRequest.Terms.AddRange(termResult?.Terms);
                var htmlHighlightResponse = HtmlHighlighter.Highlight(htmlHighlightRequest);
                if (htmlHighlightResponse != null && !string.IsNullOrWhiteSpace(htmlHighlightResponse.CustomException))
                {
                    response.Response.Status = ContentResponseStatus.CustomError;
                    response.Response.CustomErrorMessage = htmlHighlightResponse.CustomException;
                    if (useFallback)
                    {
                        response.Response.DocumentData = fallbackData;
                        response.Response.DocumentEncoding = EncodingHelper.GetEncodingCharSetWebName(contentEncoding);
                        response.Response.DocumentType = documentType;
                    }
                    else
                    {
                        response.Response.RedirectUrl = response.DocumentUrl;
                    }
                    response.Response.IsHighlighted = false;
                    response.Response.IsFallbackDocument = useFallback;
                    response.Response.DocumentId = documentData.Id;
                    return;
                }
                dataSourceHtml = htmlHighlightResponse != null ? htmlHighlightResponse.HighlightedText : string.Empty;
                if (!useFallback)
                {
                    var urlProviderResponse = UrlProvider.RemoveUrlBookmark(absoluteUri);
                    absoluteUri = urlProviderResponse.Url;
                    dataSourceHtml = HtmlProcessor.ReplaceRelativeToAbsoluteUrl(dataSourceHtml, absoluteUri, highlightingData, ApplicationConfigurationManager.GetKey(ConfigKeys.WebsiteBaseUrl, SubSiteCode, string.Empty) + "/documents");
                    if (!string.IsNullOrWhiteSpace(urlProviderResponse.Bookmark) && !string.IsNullOrWhiteSpace(dataSourceHtml))
                    {
                        var script = "<script language=\"javascript\">window.location.href='" + urlProviderResponse.Bookmark + "';</script>";
                        dataSourceHtml += script;
                    }
                }
                response.Response.Status = ContentResponseStatus.Success;
                response.Response.DocumentType = ContentType.Html;
                response.Response.IsFallbackDocument = useFallback;
                if (!response.Response.IsFallbackDocument)
                {
                    response.Response.RedirectUrl = !string.IsNullOrWhiteSpace(absoluteUri) ? absoluteUri : response.DocumentUrl;
                }
                response.Response.IsHighlighted = true;
                response.Response.DocumentId = documentData.Id;
                response.Response.DocumentData = Encoding.GetEncoding(EncodingHelper.GetEncodingCharSetWebName(contentEncoding)).GetBytes(dataSourceHtml ?? string.Empty);
                response.Response.DocumentEncoding = EncodingHelper.GetEncodingCharSetWebName(contentEncoding);
            }
        }
        
        /// <summary>
        /// Highlights the xod document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="response">The response.</param>
        /// <param name="fallbackDocumentContentType">Type of the fallback document content.</param>
        private void HighlightXodDocument(DocumentContentRequest request, DocumentData documentData, DocumentHighlightResponse response, string fallbackDocumentContentType)
        {
            var highlightTerms = _highlightingTermProvider.GetFreeTextHighlightTerms(GetTextHighlightingTermsDetailRequest(request, documentData));
            var termResult = _highlightingTermProvider.GetFreeTextHighlightedTerms(highlightTerms);
            // Remove duplicate terms (This is being done otherwise, bigger term list doesn't highlight duplicate terms!)
            if (termResult != null)
            {
                termResult = _highlightingTermProvider.GetRefineTerms(termResult);
                response.Response.HighlightTerms.Clear();
                foreach (var highlightTerm in termResult.Terms)
                {
                    response.Response.HighlightTerms.Add(highlightTerm.Text);
                }
            }

            response.Response.Status = ContentResponseStatus.Success;
            response.Response.DocumentType = fallbackDocumentContentType;
            response.Response.IsHighlighted = false;
            response.Response.IsFallbackDocument = true;
        }
        
        /// <summary>
        /// Highlights the non HTML document.
        /// </summary>
        /// <param name="documentData">The document data.</param>
        /// <param name="response">The response.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        /// <param name="documentType">Type of the document.</param>
        /// <param name="fallbackData">The fallback data.</param>
        /// <param name="fallbackDocumentCharSet">The fallback document character set.</param>
        /// <returns>
        /// Returns true if process is aborted; otherwise false. 
        /// </returns>
        [ExcludeFromCodeCoverage]
        private static void HighlightNonHtmlDocument(DocumentData documentData, DocumentHighlightResponse response, bool useFallback, string documentType, byte[] fallbackData, string fallbackDocumentCharSet)
        {
            if (useFallback)
            {
                if (fallbackData != null)
                {
                    response.Response.DocumentType = documentType;
                    if (string.Equals(documentType, ContentType.Html, StringComparison.OrdinalIgnoreCase) || string.Equals(documentType, ContentType.Text, StringComparison.OrdinalIgnoreCase) || string.Equals(documentType, ContentType.Xml, StringComparison.OrdinalIgnoreCase))
                    {
                        response.Response.DocumentEncoding = EncodingHelper.GetEncodingCharSetWebName(fallbackDocumentCharSet);
                    }

                    response.Response.DocumentData = fallbackData;
                    response.Response.Status = ContentResponseStatus.Success;
                    response.Response.IsHighlighted = false;
                    response.Response.IsFallbackDocument = true;
                    response.Response.DocumentId = documentData.Id;
                }
                else
                {
                    //For fail safe
                    response.Response.Status = ContentResponseStatus.DocumentNotFound;
                    response.Response.CustomErrorMessage = "No data";
                    response.Response.DocumentId = documentData.Id;
                    response.Response.RedirectUrl = response.DocumentUrl;                    
                }
            }
            else
            {
                // Set redirect url
                response.Response.Status = ContentResponseStatus.Success;
                response.Response.RedirectUrl = response.DocumentUrl;
                response.Response.IsHighlighted = false;
                response.Response.IsFallbackDocument = false;
                response.Response.DocumentId = documentData.Id;
            }
        }
        
        /// <summary>
        /// Gets the text highlighting terms detail request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <returns>
        /// Returns Text highlighting terms detail
        /// </returns>
        private static TextHighlightingTermsDetail GetTextHighlightingTermsDetailRequest(DocumentContentRequest request, DocumentData documentData)
        {
            return new TextHighlightingTermsDetail
            {
                DocumentId = documentData.Id,
                SearchText = request.SearchText,
                UserId = request.UserId,
                CompanyId = request.CompanyId,
                IsBooleanWildcardSearch = request.IsBooleanWildcardSearch
            };
        }
        
        /// <summary>
        /// Performs the highlight pre check.
        /// </summary>
        /// <param name="terms">The terms.</param>
        /// <param name="dataSourceHtml">The data source HTML.</param>
        /// <param name="dataSourceText">The data source text.</param>
        /// <returns>
        /// Returns check result
        /// </returns>
        private static string PerformHighlightPreCheck(ICollection<Term> terms, string dataSourceHtml, string dataSourceText)
        {
            var customException = string.Empty;
            if (terms != null && terms.Count > 0)
            {
                var maxCharactersInDocument = DocumentOpenConfiguration.MaxCharactersInDocument;
                var maxTermsToBeHighlighted = DocumentOpenConfiguration.MaxTermsToBeHighlighted;
                var maxRegexHits = DocumentOpenConfiguration.MaxRegexHits;
                var hitsFound = 0L;
                foreach (var term in terms)
                {
                    if (hitsFound > maxRegexHits)
                    {
                        break;
                    }
                    var regex = new Regex(Regex.Escape(term.Text), RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(300));
                    var textMatches = regex.Matches(dataSourceText); // dataSourceText is used so that regex doesn't find attributes/tag hits and ultimately can give clear picture of total hits
                    hitsFound += textMatches.Count;
                }
                if (terms.Count > maxTermsToBeHighlighted && dataSourceHtml.Length > maxCharactersInDocument && hitsFound > maxRegexHits)
                {
                    customException = Invariant($"Highlighting prevented (Check-3). CharactersInDocument: {dataSourceHtml.Length} > {maxCharactersInDocument} Terms: {terms.Count} > {maxTermsToBeHighlighted} Word Hits: {hitsFound} > {maxRegexHits}");
                }
            }
            return customException;
        }
        
        /// <summary>
        /// Performs the rechtspraak highlighting.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="termResult">The term result.</param>
        private void PerformRechtspraakHighlighting(DocumentHighlightResponse response, DocumentContentRequest request, DocumentData documentData, TermResult termResult)
        {
            if (termResult?.Terms != null && termResult.Terms.Count > 0)
            {
                response.DocumentUrl = ProcessRechtspraakHighlighting(response.DocumentUrl, termResult.Terms, request.UserId, documentData.Id);
                response.Response.IsHighlighted = true;
            }
            else
            {
                WriteRechtspraakLog(response.DocumentUrl, string.Empty);
                response.Response.IsHighlighted = false;
            }

            response.Response.Status = ContentResponseStatus.Success;
            response.Response.RedirectUrl = response.DocumentUrl;
            response.Response.IsFallbackDocument = false;
            response.Response.DocumentId = documentData.Id;
        }

        /// <summary>
        /// Performs the wolters kluwer highlighting.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="termResult">The term result.</param>
        private void PerformWoltersKluwerHighlighting(DocumentHighlightResponse response, DocumentContentRequest request, DocumentData documentData, TermResult termResult)
        {
            if (termResult?.Terms != null && termResult.Terms.Count > 0)
            {
                response.DocumentUrl = ProcessKluwerHighlighting(response.DocumentUrl, termResult.Terms, request.UserId, documentData.Id);
                response.Response.IsHighlighted = true;
            }
            else
            {
                WriteWoltersKluwerLog(response.DocumentUrl, string.Empty);
                response.Response.IsHighlighted = false;
            }

            response.Response.Status = ContentResponseStatus.Success;
            response.Response.RedirectUrl = response.DocumentUrl;
            response.Response.IsFallbackDocument = false;
            response.Response.DocumentId = documentData.Id;
        }
        
        /// <summary>
        /// Processes the kluwer highlighting.
        /// </summary>
        /// <param name="documentUrl">The document URL.</param>
        /// <param name="terms">The terms.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        private string ProcessKluwerHighlighting(string documentUrl, ICollection<Term> terms, int userId, string documentId)
        {
            var originalUrl = documentUrl;
            var firstWordsPhrase = string.Empty;
            var firstWordsNormal = string.Empty;
            var highlightingParameterValue = string.Empty;
            const string separator = ",";

            // h1=(Hoge),(Raad)
            foreach (var term in terms)
            {
                var tempTerm = term.Text;
                tempTerm = tempTerm.ToUrlEncode(Encoding.GetEncoding("ISO-8859-1"));
                bool isValidLength;
                if (term.IsMultipleWords)
                {
                    isValidLength = IsValidHighlightingParameterLength(ref highlightingParameterValue, "((" + tempTerm + "))", separator);
                    firstWordsPhrase = GenerateHighlightingParameter(isValidLength, firstWordsPhrase, "((" + tempTerm + "))", separator);
                }
                else
                {
                    isValidLength = IsValidHighlightingParameterLength(ref highlightingParameterValue, "(" + tempTerm + ")", separator);
                    firstWordsNormal = GenerateHighlightingParameter(isValidLength, firstWordsNormal, "(" + tempTerm + ")", separator);
                }
                if (!isValidLength)
                {
                    ApplicationLogManager.Logger.Info(Invariant($"Wolters Kluwer Highlighting - Highlighting parameters are truncated. [Document ID]: {documentId ?? string.Empty} [User ID]: {userId}"));
                    break;
                }
            }
            firstWordsPhrase = firstWordsPhrase.TrimEnd(',');
            firstWordsNormal = firstWordsNormal.TrimEnd(',');

            // Put phrases first, and then simple words
            var firstParameters = string.Empty;
            if (!string.IsNullOrWhiteSpace(firstWordsPhrase))
            {
                firstParameters = !string.IsNullOrWhiteSpace(firstParameters) ? firstParameters + "," + firstWordsPhrase : firstWordsPhrase;
            }
            if (!string.IsNullOrWhiteSpace(firstWordsNormal))
            {
                firstParameters = !string.IsNullOrWhiteSpace(firstParameters) ? firstParameters + "," + firstWordsNormal : firstWordsNormal;
            }
            // Append highlight related query-strings into original URL. First parameter is MUST
            documentUrl = AppendQuerystring(documentUrl, DocumentOpenConfiguration.WoltersKluwerHighlightFirstParameter, firstParameters);
            WriteWoltersKluwerLog(originalUrl, firstParameters);
            return documentUrl;
        }

        /// <summary>
        /// Processes the rechtspraak highlighting.
        /// </summary>
        /// <param name="documentUrl">The document URL.</param>
        /// <param name="terms">The terms.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        private string ProcessRechtspraakHighlighting(string documentUrl, ICollection<Term> terms, int userId, string documentId)
        {
            var originalUrl = documentUrl;
            var highlightWords = string.Empty;
            var highlightingParameterValue = string.Empty;
            const string separator = " ";
            foreach (var term in terms)
            {
                var termTemp = "\"" + term.Text + "\"";
                var isValidLength = IsValidHighlightingParameterLength(ref highlightingParameterValue, termTemp, separator);
                highlightWords = GenerateHighlightingParameter(isValidLength, highlightWords, termTemp, separator);
                if (!isValidLength)
                {
                    ApplicationLogManager.Logger.Info(Invariant($"Rechtspraak.nl Highlighting - Highlighting parameters are truncated. [Document ID]: {documentId ?? string.Empty} [User ID]: {userId}"));
                    break;
                }
            }

            documentUrl = AppendQuerystring(documentUrl, DocumentOpenConfiguration.RechtspraakHighlightParameter, !string.IsNullOrWhiteSpace(highlightWords) ? highlightWords.Trim().ToUrlEncode(Encoding.GetEncoding(Encoding.UTF8.WebName)) : string.Empty);
            WriteRechtspraakLog(originalUrl, string.Empty);
            return documentUrl;
        }

        /// <summary>
        /// Appends the querystring.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="parameter">The parameter.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        private static string AppendQuerystring(string url, string parameter, string value)
        {
            if (!string.IsNullOrWhiteSpace(url) && !string.IsNullOrWhiteSpace(parameter))
            {
                url = url + (url.Contains("?") ? "&" : "?") + parameter + "=" + value;
            }
            return url;
        }

        /// <summary>
        /// Generates the highlighting parameter.
        /// </summary>
        /// <param name="isValidLength">if set to <c>true</c> if valid length.</param>
        /// <param name="parameter">The parameter.</param>
        /// <param name="newParameter">The new parameter.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns parameter
        /// </returns>
        private static string GenerateHighlightingParameter(bool isValidLength, string parameter, string newParameter, string separator)
        {
            return isValidLength ? parameter + newParameter + separator : parameter;
        }

        /// <summary>
        /// Determines whether the specified length of parameter is valid highlighting parameter length.
        /// </summary>
        /// <param name="maxLengthValidationParameter">The maximum length validation parameter.</param>
        /// <param name="newHighlightingParameter">The new highlighting parameter.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        ///   <c>true</c> if specified length of parameter is valid highlighting parameter length; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidHighlightingParameterLength(ref string maxLengthValidationParameter, string newHighlightingParameter, string separator)
        {
            maxLengthValidationParameter += newHighlightingParameter + separator;
            return maxLengthValidationParameter.Length <= DocumentOpenConfiguration.DocumentUrlHighlightingParameterMaxLength;
        }

        /// <summary>
        /// Writes the wolters kluwer log.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="firstParameters">The first parameters.</param>
        private void WriteWoltersKluwerLog(string url, string firstParameters)
        {
            if (ApplicationConfigurationManager.GetKey(ConfigKeys.DocumentOpenEnableKluwerHighlightingDataLogging, SubSiteCode, false))
            {
                ApplicationLogManager.Logger.Info($"Wolters Kluwer Highlighting - [URL]: {url} [FIRST_HIGHLIGHT_PARAMS]: {firstParameters ?? string.Empty}");
            }
        }

        /// <summary>
        /// Writes the rechtspraak log.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="parameters">The parameters.</param>
        private void WriteRechtspraakLog(string url, string parameters)
        {
            if (ApplicationConfigurationManager.GetKey(ConfigKeys.DocumentOpenEnableRechtspraakHighlightingDataLogging, SubSiteCode, false))
            {
                ApplicationLogManager.Logger.Info($"Rechtspraak.nl Highlighting - [URL]: {url} [HIGHLIGHT_PARAMS]: {parameters ?? string.Empty}");
            }
        }

        #endregion

    }
}
