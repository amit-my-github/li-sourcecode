using LI.BusinessLayer.Document.Content;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Highlighting;
using LI.BusinessLayer.Highlighting.Data;
using LI.BusinessLayer.Publisher;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Core.Solr.Data;
using LI.Core.Text;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Documents.Content;
using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using static System.FormattableString;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document content provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentContentProvider" />
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DocumentContentProvider : BusinessBase, IDocumentContentProvider
    {
        #region Member variables
        
        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;

        /// <summary>
        /// The access checker
        /// </summary>
        private readonly IAccessChecker _accessChecker;

        /// <summary>
        /// The document open logger
        /// </summary>
        private readonly IDocumentOpenLogger _documentOpenLogger;

        /// <summary>
        /// The document checker
        /// </summary>
        private readonly IDocumentChecker _documentChecker;

        /// <summary>
        /// The publisher sso processor
        /// </summary>
        private readonly IPublisherSsoProcessor _publisherSsoProcessor;

        /// <summary>
        /// The highlighting data provider
        /// </summary>
        private readonly IHighlightingDataProvider _highlightingDataProvider;

        /// <summary>
        /// The document information provider
        /// </summary>
        private readonly IDocumentInformationProvider _documentInformationProvider;

        /// <summary>
        /// The library book cache manager
        /// </summary>
        private readonly ILibraryBookCacheManager _libraryBookCacheManager;

        /// <summary>
        /// The local content provider
        /// </summary>
        private readonly ILocalContentProvider _localContentProvider;

        /// <summary>
        /// The content type detector
        /// </summary>
        private readonly IContentTypeDetector _contentTypeDetector;

        /// <summary>
        /// The document highlighter
        /// </summary>
        private readonly IDocumentHighlighter _documentHighlighter;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentContentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        /// <param name="accessChecker">The access checker.</param>
        /// <param name="documentOpenLogger">The document open logger.</param>
        /// <param name="documentChecker">The document checker.</param>
        /// <param name="publisherSsoProcessor">The publisher sso processor.</param>
        /// <param name="highlightingDataProvider">The highlighting data provider.</param>
        /// <param name="documentInformationProvider">The document information provider.</param>
        /// <param name="libraryBookCacheManager">The library book cache manager.</param>
        /// <param name="localContentProvider">The local content provider.</param>
        /// <param name="contentTypeDetector">The content type detector.</param>
        /// <param name="documentHighlighter">The document highlighter.</param>
        public DocumentContentProvider(string subSiteCode, IFallbackStatusProvider fallbackStatusProvider, IAccessChecker accessChecker, IDocumentOpenLogger documentOpenLogger, IDocumentChecker documentChecker, IPublisherSsoProcessor publisherSsoProcessor, IHighlightingDataProvider highlightingDataProvider, IDocumentInformationProvider documentInformationProvider, ILibraryBookCacheManager libraryBookCacheManager, ILocalContentProvider localContentProvider, IContentTypeDetector contentTypeDetector, IDocumentHighlighter documentHighlighter)
        {
            _fallbackStatusProvider = fallbackStatusProvider;
            _accessChecker = accessChecker;
            _documentOpenLogger = documentOpenLogger;
            _documentChecker = documentChecker;
            _publisherSsoProcessor = publisherSsoProcessor;
            _highlightingDataProvider = highlightingDataProvider;
            _documentInformationProvider = documentInformationProvider;
            _libraryBookCacheManager = libraryBookCacheManager;
            _localContentProvider = localContentProvider;
            _contentTypeDetector = contentTypeDetector;
            _documentHighlighter = documentHighlighter;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        public string DocumentUrl { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _fallbackStatusProvider.SubSiteCode = subSiteCode;
            _accessChecker.SubSiteCode = subSiteCode;
            _documentOpenLogger.SubSiteCode = subSiteCode;
            _documentChecker.SubSiteCode = subSiteCode;
            _publisherSsoProcessor.SubSiteCode = subSiteCode;
            _highlightingDataProvider.SubSiteCode = subSiteCode;
            _documentInformationProvider.SubSiteCode = subSiteCode;
            _libraryBookCacheManager.SubSiteCode = subSiteCode;
            _localContentProvider.SubSiteCode = subSiteCode;
            _contentTypeDetector.SubSiteCode = subSiteCode;
            _documentHighlighter.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
            _accessChecker.UiCultureCode = uiCultureCode;
            _documentOpenLogger.UiCultureCode = uiCultureCode;
            _documentChecker.UiCultureCode = uiCultureCode;
            _publisherSsoProcessor.UiCultureCode = uiCultureCode;
            _highlightingDataProvider.UiCultureCode = uiCultureCode;
            _documentInformationProvider.UiCultureCode = uiCultureCode;
            _libraryBookCacheManager.UiCultureCode = uiCultureCode;
            _localContentProvider.UiCultureCode = uiCultureCode;
            _contentTypeDetector.UiCultureCode = uiCultureCode;
            _documentHighlighter.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document content response
        /// </returns>
        public DocumentContentResponse GetDocument(DocumentContentRequest request)
        {
            DocumentUrl = string.Empty;
            var response = new DocumentContentResponse {Status = ContentResponseStatus.DocumentNotFound};
            if (request != null && (!string.IsNullOrWhiteSpace(request.DocumentId) || !string.IsNullOrWhiteSpace(request.Url)))
            {
                if (string.IsNullOrWhiteSpace(request.DocumentId) && IsLocalFile(request.Url))
                {
                    response.Status = ContentResponseStatus.Success;
                    response.RedirectUrl = request.Url;
                    response.IsHighlighted = false;
                    response.IsFallbackDocument = false;
                    return response;
                }

                var documentAccessCheckResponse = GetDocumentWithAccessCheck(request);
                if (documentAccessCheckResponse == null || string.Equals(documentAccessCheckResponse.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) || string.Equals(documentAccessCheckResponse.Status, ResponseStatus.DocumentNotFound, StringComparison.OrdinalIgnoreCase))
                {
                    response.Status = documentAccessCheckResponse == null ? ContentResponseStatus.NoAccess : MapResponseStatus(documentAccessCheckResponse.Status);
                    response.DocumentId = documentAccessCheckResponse?.DocumentData != null ? documentAccessCheckResponse.DocumentData.Id : string.Empty;
                    if (string.Equals(documentAccessCheckResponse?.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        response.RedirectUrl = documentAccessCheckResponse?.DocumentData != null ? documentAccessCheckResponse.DocumentData.Url : string.Empty;
                    }
                    return response;
                }
                var documentData = documentAccessCheckResponse.DocumentData ?? new DocumentData();
                ValidateSource(request, documentData);

                Log(request, documentData);

                DocumentUrl = _documentChecker.GetUrl(documentData.Id, documentData.Url);
                if (IsLocalFile(DocumentUrl))
                {
                    response.Status = ContentResponseStatus.Success;
                    response.RedirectUrl = DocumentUrl;
                    response.IsHighlighted = false;
                    response.IsFallbackDocument = false;
                    return response;
                }

                var useFallback = GetFallbackStatus(request, documentData);
                if (!useFallback && string.IsNullOrWhiteSpace(DocumentUrl))
                {
                    response.Status = ContentResponseStatus.DocumentNotFound;
                    response.DocumentId = documentData.Id;
                    return response;
                }

                var isWoltersKluwer = DocumentUtility.IsKluwer(documentData.Publisher);
                if (ApplySso(request, useFallback, documentData, response, out var isPublisherSsoRecognized, out var ssoProtocol))
                {
                    return response;
                }
                AddTracker(request, isWoltersKluwer, useFallback);
                ProcessDocument(request, documentData, useFallback, isWoltersKluwer, isPublisherSsoRecognized, ssoProtocol, response);
            }
            return response;
        }

        /// <summary>
        /// Maps the response status.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string MapResponseStatus(string status)
        {
            return string.Equals(status, ResponseStatus.DocumentNotFound, StringComparison.OrdinalIgnoreCase) ? ContentResponseStatus.DocumentNotFound : ContentResponseStatus.NoAccess;
        }

        /// <summary>
        /// Processes the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        /// <param name="isWoltersKluwer">if set to <c>true</c> for wolters kluwer.</param>
        /// <param name="isPublisherSsoRecognized">if set to <c>true</c> if publisher sso recognized.</param>
        /// <param name="ssoProtocol">The sso protocol.</param>
        /// <param name="response">The response.</param>
        private void ProcessDocument(DocumentContentRequest request, DocumentData documentData, bool useFallback, bool isWoltersKluwer, bool isPublisherSsoRecognized, string ssoProtocol, DocumentContentResponse response)
        {
            var enableHighlighting = GetHighlightingStatus(request, documentData, useFallback, isWoltersKluwer, isPublisherSsoRecognized, ssoProtocol);
            if (GetFallbackContent(request, useFallback, documentData, response, out var fallbackData, out var fallbackDocumentContentType, out var fallbackDocumentCharSet, out var documentSize))
            {
                return;
            }
            if (enableHighlighting && !string.Equals(fallbackDocumentContentType, ContentType.Pdf, StringComparison.OrdinalIgnoreCase))
            {
                var documentType = GetDocumentType(useFallback, fallbackDocumentContentType, isPublisherSsoRecognized, ref documentSize);
                var documentHighlightRequest = new DocumentHighlightRequest
                {
                    Request = request,
                    DocumentData = documentData,
                    UseFallback = useFallback,
                    DocumentType = documentType,
                    IsPublisherSsoRecognized = isPublisherSsoRecognized,
                    DocumentSize = documentSize,
                    FallbackData = fallbackData,
                    FallbackDocumentCharSet = fallbackDocumentCharSet,
                    FallbackDocumentContentType = fallbackDocumentContentType,
                    SsoProtocol = ssoProtocol,
                    DocumentUrl = DocumentUrl
                };
                HighlightDocument(documentHighlightRequest, ref response);
            }
            else
            {
                GetDocumentWithoutHighlighting(request, useFallback, fallbackData, response, fallbackDocumentContentType, fallbackDocumentCharSet, documentData);
            }
        }

        /// <summary>
        /// Gets the document without highlighting.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        /// <param name="fallbackData">The fallback data.</param>
        /// <param name="response">The response.</param>
        /// <param name="fallbackDocumentContentType">Type of the fallback document content.</param>
        /// <param name="fallbackDocumentCharSet">The fallback document character set.</param>
        /// <param name="documentData">The document data.</param>
        [ExcludeFromCodeCoverage]
        private void GetDocumentWithoutHighlighting(DocumentContentRequest request, bool useFallback, byte[] fallbackData, DocumentContentResponse response, string fallbackDocumentContentType, string fallbackDocumentCharSet, DocumentData documentData)
        {
            if (useFallback)
            {
                if (fallbackData != null)
                {
                    response.DocumentType = fallbackDocumentContentType;
                    if (string.Equals(fallbackDocumentContentType, ContentType.Html, StringComparison.OrdinalIgnoreCase) || string.Equals(fallbackDocumentContentType, ContentType.Text, StringComparison.OrdinalIgnoreCase) || string.Equals(fallbackDocumentContentType, ContentType.Xml, StringComparison.OrdinalIgnoreCase))
                    {
                        response.DocumentEncoding = EncodingHelper.GetEncodingCharSetWebName(fallbackDocumentCharSet);
                    }
                    response.DocumentData = fallbackData;
                    response.Status = ContentResponseStatus.Success;
                    response.IsHighlighted = false;
                    response.IsFallbackDocument = true;
                    response.DocumentId = documentData.Id;
                }
                else if (string.Equals(fallbackDocumentContentType, ContentType.Xod, StringComparison.OrdinalIgnoreCase) && !request.IsRequestedFromPdfTron)
                {
                    response.Status = ContentResponseStatus.Success;
                    response.DocumentType = fallbackDocumentContentType;
                    response.IsHighlighted = false;
                    response.IsFallbackDocument = true;
                }
                else
                {
                    //For fail safe
                    response.Status = ContentResponseStatus.DocumentNotFound;
                    response.CustomErrorMessage = "No data";
                    response.DocumentId = documentData.Id;
                    response.RedirectUrl = DocumentUrl;
                }
            }
            else
            {
                // Set redirect url
                response.Status = ContentResponseStatus.Success;
                response.RedirectUrl = DocumentUrl;
                response.IsHighlighted = false;
                response.IsFallbackDocument = false;
                response.DocumentId = documentData.Id;
            }
        }

        /// <summary>
        /// Checks the maximum length.
        /// </summary>
        /// <param name="documentSize">Size of the document.</param>
        /// <returns>
        /// Returns message
        /// </returns>
        public static string CheckMaxLength(long documentSize)
        {
            var maxDownloadDocumentSize = DocumentOpenConfiguration.MaxDownloadDocumentSize;
            return documentSize > maxDownloadDocumentSize
                ? Invariant($"Highlighting prevented (Check-1). Document size: {documentSize} > {maxDownloadDocumentSize}")
                : string.Empty;
        }

        /// <summary>
        /// Highlights the document.
        /// </summary>
        /// <param name="documentHighlightRequest">The document highlight request.</param>
        /// <param name="response">The response.</param>
        [ExcludeFromCodeCoverage]
        private void HighlightDocument(DocumentHighlightRequest documentHighlightRequest, ref DocumentContentResponse response)
        {            
            var documentHighlightResponse = _documentHighlighter.Highlight(documentHighlightRequest, response);
            response = documentHighlightResponse?.Response ?? new DocumentContentResponse { Status = ContentResponseStatus.DocumentNotFound };
            DocumentUrl = documentHighlightResponse?.DocumentUrl ?? string.Empty;
        }

        /// <summary>
        /// Gets the type of the document.
        /// </summary>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        /// <param name="fallbackDocumentContentType">Type of the fallback document content.</param>
        /// <param name="isPublisherSsoRecognized">if set to <c>true</c> if publisher sso recognized.</param>
        /// <param name="documentSize">Size of the document.</param>
        /// <returns>Returns type of the document.</returns>
        private string GetDocumentType(bool useFallback, string fallbackDocumentContentType, bool isPublisherSsoRecognized, ref long? documentSize)
        {
            var extension = !useFallback ? DocumentUtility.GetExtension(DocumentUrl) : string.Empty;
            string documentType;
            if (string.Equals(extension, "pdf", StringComparison.OrdinalIgnoreCase))
            {
                documentType = ContentType.Pdf;
            }
            else if (string.Equals(extension, "html", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, "htm", StringComparison.OrdinalIgnoreCase))
            {
                documentType = ContentType.Html;
            }
            else
            {
                string contentType;
                if (useFallback)
                {
                    contentType = fallbackDocumentContentType;
                }
                else
                {
                    var contentTypeRequest = new DocumentContentTypeRequest
                    {
                        Url = DocumentUrl,
                        GetContentTypeFromHttpRequest = !isPublisherSsoRecognized,
                        UserAgent = DocumentOpenConfiguration.HttpRequestUserAgent
                    };
                    var contentResponse = _contentTypeDetector.GetContentType(contentTypeRequest);
                    contentType = DocumentUtility.GetContentType(contentResponse.ContentType);
                    if (contentResponse.DocumentSize.HasValue && contentResponse.DocumentSize > 0)
                    {
                        documentSize = contentResponse.DocumentSize;
                    }
                }

                documentType = !useFallback && isPublisherSsoRecognized && string.IsNullOrWhiteSpace(contentType) ? ContentType.Html : contentType;
            }
            return documentType;
        }

        /// <summary>
        /// Gets the content of the fallback.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="useFallback">if set to <c>true</c> [use fallback].</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="response">The response.</param>
        /// <param name="fallbackData">The fallback data.</param>
        /// <param name="fallbackDocumentContentType">Type of the fallback document content.</param>
        /// <param name="fallbackDocumentCharSet">The fallback document character set.</param>
        /// <param name="documentSize">Size of the document.</param>
        /// <returns>Returns content.</returns>
        [ExcludeFromCodeCoverage]
        private bool GetFallbackContent(DocumentContentRequest request, bool useFallback, DocumentData documentData, DocumentContentResponse response, out byte[] fallbackData, out string fallbackDocumentContentType, out string fallbackDocumentCharSet, out long? documentSize)
        {
            fallbackData = null;
            fallbackDocumentContentType = string.Empty;
            fallbackDocumentCharSet = string.Empty;
            documentSize = null;
            if (useFallback)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(DocumentUrl) && DocumentUtility.IsDigibiebContentUrl(DocumentUrl) && IsDocumentVisibilityDefaultOrSource(documentData.DocumentVisibility))
                    {
                        var pageNumber = 1;
                        var documentId = documentData.Id;
                        if (string.Equals(documentData.DocumentVisibility, DocumentVisibility.Default, StringComparison.OrdinalIgnoreCase) && IsKeyExist(DocumentUrl.Trim(), DocumentOpenConfiguration.LibraryBookPageQueryString))
                        {
                            var documentUrl = UrlProvider.RemoveQueryStringByKey(DocumentUrl.Trim(), DocumentOpenConfiguration.LibraryBookPageQueryString);
                            pageNumber = GetPageQueryStringValue(DocumentUrl.Trim());
                            var data = _documentInformationProvider.GetDocumentData(documentUrl, request.UserId);
                            if (data != null)
                            {
                                documentId = data.DocumentId;
                                documentData.TitleText = data.TitleText;
                                response.Source = data.Source;
                                response.SourceType = data.SourceType;
                            }
                            else
                            {
                                response.Status = ContentResponseStatus.DocumentNotFound;
                                response.DocumentId = documentId;
                                return true;
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(documentId))
                        {
                            var libraryBookCacheRequest = new LibraryBookCacheRequest {DocumentId = documentId, DocumentUrl = DocumentUrl, Fragment = request.Fragment, IsRequestedFromPdfTron = request.IsRequestedFromPdfTron, StartByteRange = request.StartByteRange, EndByteRange = request.EndByteRange};
                            var libraryBookCacheResponse = _libraryBookCacheManager.GetContent(libraryBookCacheRequest);
                            if (libraryBookCacheResponse != null)
                            {
                                if (request.IsRequestedFromPdfTron)
                                {
                                    if (libraryBookCacheResponse.FileLength.HasValue)
                                    {
                                        response.FileLength = libraryBookCacheResponse.FileLength.Value;
                                    }
                                    fallbackData = libraryBookCacheResponse.Data;
                                }
                                fallbackDocumentContentType = ContentType.Xod;
                                response.PageNumber = pageNumber;
                                response.TitleText = documentData.TitleText;
                                response.DocumentId = documentId;
                            }
                        }
                    }
                    else
                    {
                        var contentRequest = new ContentRequest {DocumentId = documentData.Id, DocumentUrl = DocumentUrl, IsFragment = request.Fragment, ParallelPrecedentHighlighting = request.ParallelPrecedentHighlighting};
                        var fileData = _localContentProvider.GetContent(contentRequest);
                        if (fileData != null)
                        {
                            fallbackData = fileData.Content;
                            fallbackDocumentCharSet = fileData.CharSet;
                            fallbackDocumentContentType = DocumentUtility.GetContentType(fileData.ContentType);
                        }
                    }

                    if (fallbackData != null)
                    {
                        documentSize = fallbackData.Length;
                    }
                    else if (!((string.Equals(fallbackDocumentContentType, ContentType.Xod, StringComparison.OrdinalIgnoreCase) || request.IsRequestedFromPdfTron) && !string.IsNullOrWhiteSpace(request.SearchText)))
                    {
                        response.Status = ContentResponseStatus.Success;
                        response.DocumentType = fallbackDocumentContentType;
                        response.IsHighlighted = false;
                        response.IsFallbackDocument = true;
                        return true;
                    }
                }
                catch (WebException e)
                {
                    if (Is404Exception(e))
                    {
                        response.Status = ContentResponseStatus.DocumentNotFound;
                        response.CustomErrorMessage = e.ToString();
                        response.DocumentId = documentData.Id;
                        response.RedirectUrl = DocumentUrl;
                        return true;
                    }
                    response.Status = ContentResponseStatus.BackEndError;
                    response.CustomErrorMessage = e + GetAdditionalDataFromException(e.Data);
                    response.DocumentId = documentData.Id;
                    response.RedirectUrl = DocumentUrl;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Is404s the exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <returns>
        /// Returns true if 404; otherwise false.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [ExcludeFromCodeCoverage]
        private static bool Is404Exception(WebException exception)
        {
            try
            {
                var lookupException = GetActualException(exception);
                if (lookupException?.Response != null)
                {
                    var webResponse = (HttpWebResponse)lookupException.Response;
                    return webResponse.StatusCode == HttpStatusCode.NotFound;
                }
            }
            catch
            {
                // ignored
            }
            return false;
        }

        /// <summary>
        /// Gets the additional data from exception.
        /// </summary>
        /// <param name="exceptionData">The exception data.</param>
        /// <returns>
        /// Returns additional data from exception
        /// </returns>
        private static string GetAdditionalDataFromException(IDictionary exceptionData)
        {
            var additionalErrorInformation = string.Empty;
            if (exceptionData != null && exceptionData.Count > 0)
            {
                additionalErrorInformation = Environment.NewLine + exceptionData.Cast<DictionaryEntry>().Aggregate(additionalErrorInformation, (current, data) => data.Key.ToString() + " : " + data.Value.ToString() + Environment.NewLine);
            }
            return additionalErrorInformation;
        }

        /// <summary>
        /// Gets the document with access check.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document access check response
        /// </returns>
        private DocumentAccessCheckResponse GetDocumentWithAccessCheck(DocumentContentRequest request)
        {
            var documentAccessCheckResponse = new DocumentAccessCheckResponse();
            if (request.DocumentData != null)
            {
                documentAccessCheckResponse.Status = ResponseStatus.Success;
                documentAccessCheckResponse.DocumentData = request.DocumentData;
            }
            else
            {
                documentAccessCheckResponse = _accessChecker.GetDocumentWithAccessCheck(new DocumentAccessCheckRequest
                {
                    UserId = request.UserId,
                    CompanyId = request.CompanyId,
                    DocumentId = request.DocumentId,
                    Url = request.Url,
                    Publisher = request.Publisher,
                    Source = request.Source,
                    CheckAccessOfUrl = request.IsRequestedFromTree,
                    IsAnonymousUser = request.IsAnonymousUser
                });
            }
            return documentAccessCheckResponse;
        }

        /// <summary>
        /// Validates the source.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        private static void ValidateSource(DocumentContentRequest request, DocumentData documentData)
        {
            if (!string.IsNullOrWhiteSpace(request.Source) && !documentData.Sources.HasItem())
            {
                //clear source if it is not available after access check (LEGI-1896)
                request.Source = null;
            }
        }

        /// <summary>
        /// Logs the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        private void Log(DocumentContentRequest request, DocumentData documentData)
        {
            if (!request.IsAnonymousUser && !string.Equals(documentData.DocumentVisibility, DocumentVisibility.Image, StringComparison.OrdinalIgnoreCase))
            {
                _documentOpenLogger.LogRequest(new LogRequest
                {
                    UserId = request.UserId,
                    CompanyId = request.CompanyId,
                    OpenFrom = request.OpenFrom,
                    Publisher = request.Publisher,
                    Source = request.Source,
                    RequestUrl = request.Url,
                    DocumentIndex = request.DocumentIndex,
                    SearchText = request.SearchText,
                    IsFromAwareness = request.IsFromAwareness,
                    AlertId = request.AlertId,
                    ApplicationName = request.ApplicationName,
                    RequestId = request.RequestId,
                    IsRequestedFromPdfTron = request.IsRequestedFromPdfTron,
                    PresentationType = !string.IsNullOrWhiteSpace(request.PresentationType) ? request.PresentationType : PresentationType.Original
                }, documentData);
            }
        }

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <returns>
        /// Returns fallback status
        /// </returns>
        private bool GetFallbackStatus(DocumentContentRequest request, DocumentData documentData)
        {
            var isFallbackOn = false;
            if (request.ForceFallback || request.IsAnonymousUser)
            {
                isFallbackOn = true;
            }
            else if (!IsDocumentOpenExternally(request.PresentationType) && !request.ForceWithoutFallback && !string.IsNullOrWhiteSpace(documentData.Id) && (!string.IsNullOrWhiteSpace(documentData.Publisher) || documentData.Sources.HasItem()))
            {
                SetFallbackRequestData(request, documentData);
                isFallbackOn = _fallbackStatusProvider.GetStatus();
            }
            return isFallbackOn || DocumentUtility.IsProtectedContentUrl(DocumentUrl);
        }

        /// <summary>
        /// Sets the fallback request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        private void SetFallbackRequestData(DocumentContentRequest request, DocumentData documentData)
        {
            _fallbackStatusProvider.CompanyId = request.CompanyId;
            _fallbackStatusProvider.Publisher = documentData.Publisher;
            _fallbackStatusProvider.Sources.Clear();
            _fallbackStatusProvider.Sources.AddRange(documentData.Sources);
            _fallbackStatusProvider.DocumentUrl = DocumentUrl;
            _fallbackStatusProvider.IsKluwerEipEnabledForCompany = request.UseKluwerNavigator;
            _fallbackStatusProvider.PublicationDate = documentData.PublicationDate;
        }

        /// <summary>
        /// Applies the sso.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="response">The response.</param>
        /// <param name="isPublisherSsoRecognized">if set to <c>true</c> if publisher sso recognized.</param>
        /// <param name="ssoProtocol">The sso protocol.</param>
        /// <returns>
        /// Returns true if sso error; otherwise false. 
        /// </returns>
        private bool ApplySso(DocumentContentRequest request, bool useFallback, DocumentData documentData, DocumentContentResponse response, out bool isPublisherSsoRecognized, out string ssoProtocol)
        {
            ssoProtocol = string.Empty;
            isPublisherSsoRecognized = false;
            if (!useFallback && !string.IsNullOrWhiteSpace(DocumentUrl))
            {
                try
                {
                    var ssoResponse = _publisherSsoProcessor.ApplySso(new PublisherSsoProcessRequest
                    {
                        UserId = request.UserId,
                        CompanyId = request.CompanyId,
                        IpAddress = request.IpAddressOfUser,
                        Isbn = documentData.IsbnIssn,
                        DocumentUrl = DocumentUrl
                    });
                    isPublisherSsoRecognized = ssoResponse != null && ssoResponse.IsSsoORecognized;
                    if (isPublisherSsoRecognized)
                    {
                        DocumentUrl = ssoResponse.DocumentUrl;
                        ssoProtocol = ssoResponse.SsoProtocol;
                    }
                }
                catch (Exception e)
                {
                    if (e.Data.Contains("SSOInvokeData"))
                    {
                        response.Status = ContentResponseStatus.PublisherSsoError;
                        response.CustomErrorMessage = e + Environment.NewLine + "[SSOInvokeData]: " + e.Data["SSOInvokeData"];
                        response.DocumentId = documentData.Id;
                        response.RedirectUrl = DocumentUrl;
                        return true;
                    }
                    throw;
                }
            }
            return false;
        }

        /// <summary>
        /// Adds the tracker.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="isWoltersKluwer">if set to <c>true</c> if wolters kluwer.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        private void AddTracker(DocumentContentRequest request, bool isWoltersKluwer, bool useFallback)
        {
            if (isWoltersKluwer && !useFallback && !string.IsNullOrWhiteSpace(DocumentUrl) && !string.IsNullOrWhiteSpace(request.WoltersKluwerTracker))
            {
                DocumentUrl = DocumentUrl + (DocumentUrl.IndexOf("?", StringComparison.Ordinal) > -1 ? "&" : "?") + request.WoltersKluwerTracker;
            }
        }

        /// <summary>
        /// Gets the highlighting status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentData">The document data.</param>
        /// <param name="useFallback">if set to <c>true</c> use fallback.</param>
        /// <param name="isWoltersKluwer">if set to <c>true</c> if wolters kluwer.</param>
        /// <param name="isPublisherSsoRecognized">if set to <c>true</c> if publisher sso recognized.</param>
        /// <param name="ssoProtocol">The sso protocol.</param>
        /// <returns>
        /// Returns true if highlighting is ON; otherwise false.
        /// </returns>
        private bool GetHighlightingStatus(DocumentContentRequest request, DocumentData documentData, bool useFallback, bool isWoltersKluwer, bool isPublisherSsoRecognized, string ssoProtocol)
        {
            var enableHighlighting = request.EnableHighlighting && !string.Equals(documentData.SourceType, SourceType.Internal, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(request.SearchText);
            if (enableHighlighting)
            {
                if (!string.IsNullOrWhiteSpace(documentData.Id))
                {
                    if (!useFallback)
                    {
                        enableHighlighting = _highlightingDataProvider.CheckEligibilityForHighlightingDocument(new Uri(DocumentUrl));
                        if (enableHighlighting && !isWoltersKluwer && isPublisherSsoRecognized && string.Equals(ssoProtocol, PublisherSsoRequestProtocol.Saml, StringComparison.OrdinalIgnoreCase))
                        {
                            //Don't highlight for SAML type sso and non wolters kluwer document
                            enableHighlighting = false;
                        }
                    }
                }
                else
                {
                    enableHighlighting = false;
                }
            }
            return enableHighlighting;
        }

        /// <summary>
        /// Determines whether the specified document visibility is document visibility default or source.
        /// </summary>
        /// <param name="documentVisibility">The document visibility.</param>
        /// <returns>
        /// Returns <c>true</c> if the specified document visibility is document visibility default or source; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsDocumentVisibilityDefaultOrSource(string documentVisibility)
        {
            return string.Equals(documentVisibility, DocumentVisibility.Default, StringComparison.OrdinalIgnoreCase) || string.Equals(documentVisibility, DocumentVisibility.Source, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether key exist in the specified URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns <c>true</c> if key exist in the specified URL; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsKeyExist(string url, string key)
        {
            var queryItems = url.ParseQueryString();
            return queryItems.HasKeys() && queryItems.AllKeys.Contains(key);
        }

        /// <summary>
        /// Gets the page query string value.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns page query string value
        /// </returns>
        private static int GetPageQueryStringValue(string url)
        {
            var queryItems = url.ParseQueryString();
            return Convert.ToInt32(queryItems.Get(DocumentOpenConfiguration.LibraryBookPageQueryString), CultureInfo.InvariantCulture);
        }
        
        /// <summary>
        /// Determines whether the specified URL is local file.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        ///   <c>true</c> if the specified URL is local file; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsLocalFile(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && DocumentUtility.IsLocalFile(url);
        }

        /// <summary>
        /// Gets the actual exception.
        /// </summary>
        /// <param name="exception">The exception.</param>
        /// <returns>
        /// Returns Web exception
        /// </returns>
        [ExcludeFromCodeCoverage]
        private static WebException GetActualException(WebException exception)
        {
            WebException webException = null;
            if(exception.Response != null)
            {
                webException = exception;
            }
            else if (exception.InnerException is WebException innerException)
            {
                webException = innerException;
            }
            return webException;
        }


        /// <summary>
        /// Determines whether is document open externally the specified presentation type.
        /// </summary>
        /// <param name="presentationType">Type of the presentation.</param>
        /// <returns>
        ///   <c>true</c> if is document open externally the specified presentation type; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsDocumentOpenExternally(string presentationType)
        {
            return new[] { PresentationType.InView, PresentationType.Original }.ContainsWithoutCase(presentationType);
        }

        #endregion
    }
}
