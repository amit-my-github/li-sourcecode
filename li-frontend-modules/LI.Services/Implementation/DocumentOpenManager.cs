using AutoMapper;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Services.DataContracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.ServiceModel;

namespace LI.Services.Implementation
{
    /// <summary>
    /// Document open manager class
    /// </summary>
    /// <seealso cref="IDocumentOpenManager" />
    public class DocumentOpenManager : IDocumentOpenManager
    {
        #region Member variables

        /// <summary>
        /// The document content provider
        /// </summary>
        private readonly IDocumentContentProvider _documentContentProvider;

        /// <summary>
        /// The document checker
        /// </summary>
        private readonly IDocumentChecker _documentChecker;

        /// <summary>
        /// The library book cache manager
        /// </summary>
        private readonly ILibraryBookCacheManager _libraryBookCacheManager;

        /// <summary>
        /// The PDF generator
        /// </summary>
        private readonly IPdfGenerator _pdfGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOpenManager" /> class.
        /// </summary>
        /// <param name="documentContentProvider">The document content provider.</param>
        /// <param name="documentChecker">The document checker.</param>
        /// <param name="libraryBookCacheManager">The library book cache manager.</param>
        /// <param name="pdfGenerator">The PDF generator.</param>
        public DocumentOpenManager(IDocumentContentProvider documentContentProvider, IDocumentChecker documentChecker, ILibraryBookCacheManager libraryBookCacheManager, IPdfGenerator pdfGenerator)
        {
            _documentContentProvider = documentContentProvider;
            _documentChecker = documentChecker;
            _libraryBookCacheManager = libraryBookCacheManager;
            _pdfGenerator = pdfGenerator;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document open response
        /// </returns>
        public DocumentOpenResponse GetDocument(DocumentOpenRequest request)
        {
            try
            {
                var response = new DocumentOpenResponse { Status = ContentResponseStatus.DocumentNotFound };
                if (request != null)
                {
                    _documentContentProvider.SubSiteCode = request.SubSiteCode;
                    _documentContentProvider.UiCultureCode = request.UiCultureCode;
                    var documentContentRequest = Mapper.Map<DocumentOpenRequest, DocumentContentRequest>(request);
                    var documentContentResponse = _documentContentProvider.GetDocument(documentContentRequest);
                    response = Mapper.Map<DocumentContentResponse, DocumentOpenResponse>(documentContentResponse);
                }
                return response;
            }
            catch (Exception e)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(e);
                var fault = GetDocumentOpenFault(e, _documentContentProvider?.DocumentUrl);
                throw new FaultException<DocumentOpenFault>(fault, "Request failed : " + e.Message);
            }
        }

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Fallback status response
        /// </returns>
        public FallbackStatusResponse GetFallbackStatus(DocumentOpenRequest request)
        {
            try
            {
                var response = new FallbackStatusResponse { Status = ContentResponseStatus.DocumentNotFound };
                if (request != null)
                {
                    _documentChecker.SubSiteCode = request.SubSiteCode;
                    _documentChecker.UiCultureCode = request.UiCultureCode;
                    var documentCheckRequest = Mapper.Map<DocumentOpenRequest, DocumentCheckRequest>(request);
                    var documentCheckResponse = _documentChecker.CheckStatus(documentCheckRequest);
                    response = Mapper.Map<DocumentCheckResponse, FallbackStatusResponse>(documentCheckResponse);
                }
                return response;
            }
            catch (Exception e)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(e);
                var fault = GetDocumentOpenFault(e, _documentChecker?.DocumentUrl);
                throw new FaultException<DocumentOpenFault>(fault, "Request failed : " + e.Message);
            }
        }

        /// <summary>
        /// Clears the library book cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        public void ClearLibraryBookCache(string documentId, string subSiteCode)
        {
            _libraryBookCacheManager.SubSiteCode = subSiteCode;
            _libraryBookCacheManager.ClearLibraryBookCache(documentId);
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
            var responseData = new PdfResponse { Status = ResponseStatus.DocumentNotFoundOrNoAccess };
            if (request == null) return responseData;
            _pdfGenerator.SubSiteCode = request.SiteCode;
            _pdfGenerator.UiCultureCode = request.UiCultureCode;
            var requestData = SetRequestData(request);
            responseData = SetResponseData(_pdfGenerator.GetPdf(requestData));
            return responseData;
        }

        /// <summary>
        /// Sets the request data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the pdf request data</returns>
        private static Model.BusinessModel.Documents.PdfRequest SetRequestData(PdfRequest request)
        {
            var requestData = new Model.BusinessModel.Documents.PdfRequest
            {
                UserId = request.UserId,
                CompanyId = request.CompanyId,
                Url = request.Url,
                Publisher = request.Publisher,
                Source = request.Source,
                IsRequestedFromTree = request.IsRequestedFromTree,
                IsAnonymousUser = request.IsAnonymousUser,
                DocumentHeader = request.DocumentHeader,
                LawDate = request.LawDate,
            };
            requestData.Documents.AddRange(request.Documents);
            return requestData;
        }

        /// <summary>
        /// Sets the response data.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>Returns the pdf response data</returns>
        private static PdfResponse SetResponseData(Model.BusinessModel.Documents.PdfResponse response)
        {
            var responseData = new PdfResponse
            {
                Data = response.Data,
                Status = response.Status
            };
            responseData.FailedIds.AddRange(response.FailedIds);
            return responseData;
        }

        /// <summary>
        /// Gets the document open fault.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <param name="documentUrl">The document URL.</param>
        /// <returns>
        /// Returns Document open fault
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [ExcludeFromCodeCoverage]
        private static DocumentOpenFault GetDocumentOpenFault(Exception ex, string documentUrl)
        {
            var fault = new DocumentOpenFault(ex.ToString()) {MachineName = Environment.MachineName};
            try
            {
                if (!string.IsNullOrWhiteSpace(documentUrl) && !DocumentUtility.IsProtectedContentUrl(documentUrl))
                {
                    fault.RedirectUrl = documentUrl;
                }
            }
            catch
            {
                // ignored
            }
            return fault;
        }

        #endregion
    }
}
