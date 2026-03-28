using LI.Core.Common.Constants;
using LI.Logging.Log4NetLogger;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.Services.DocumentOpen;
using System;
using System.ServiceModel;

namespace LI.Web.Core.Services
{
    /// <summary>
    /// Document open service manager class
    /// </summary>
    public class DocumentOpenServiceManager : IDocumentOpenServiceManager
    {
        #region Methods

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchFrom">The search from.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Fallback status response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception while service call. Document page never redirect to error page, but show message about error.")]
        public FallbackStatusResponse GetFallbackStatus(DocumentOpenRequest request, string searchFrom, string searchText)
        {
            FallbackStatusResponse checkFallbackResponse = null;
            WriteDocumentOpenLogRequest writeDocumentOpenLogRequest;
            var errorId = Guid.NewGuid().ToString();
            var docOpenClient = new DocumentOpenServiceClient();
            try
            {
                checkFallbackResponse = docOpenClient.GetFallbackStatus(request);
                docOpenClient.Close();
            }
            catch (FaultException<DocumentOpenFault> ex)
            {

                docOpenClient.Abort();
                writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = ex.Detail.Message,
                    MainUrl = !string.IsNullOrWhiteSpace(ex.Detail.RedirectUrl) ? ex.Detail.RedirectUrl : request.Url,
                    DocId = request.DocumentId,
                    MachineName = ex.Detail.MachineName,
                    SearchText = searchText,
                    SourceFrom = searchFrom,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
            }
            catch (Exception ex)
            {
                docOpenClient.Abort();
                writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = "[Type]: " + ex.GetType().Name + Environment.NewLine + "[Message]: " + ex.Message + Environment.NewLine + "[To String]: " + ex,
                    MainUrl = request.Url,
                    DocId = request.DocumentId,
                    MachineName = string.Empty,
                    SearchText = searchText,
                    SourceFrom = searchFrom,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
            }
            return checkFallbackResponse;
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchFrom">The search from.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Document open response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception while service call. Document page never redirect to error page, but show message about error.")]
        public DocumentOpenServiceResponse GetDocument(DocumentOpenRequest request, string searchFrom, string searchText)
        {
            var response = new DocumentOpenServiceResponse { ErrorId = string.Empty };
            var docOpenClient = new DocumentOpenServiceClient();
            WriteDocumentOpenLogRequest writeDocumentOpenLogRequest;
            var errorId = Guid.NewGuid().ToString();
            try
            {
                response.Response = docOpenClient.GetDocument(request);
                docOpenClient.Close();
            }
            catch (FaultException<DocumentOpenFault> ex)
            {
                docOpenClient.Abort();
                writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = ex.Detail.Message,
                    MainUrl = !string.IsNullOrWhiteSpace(ex.Detail.RedirectUrl) ? ex.Detail.RedirectUrl : request.Url,
                    DocId = request.DocumentId,
                    MachineName = ex.Detail.MachineName,
                    SearchText = searchText,
                    SourceFrom = searchFrom,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                response.RedirectUrlOnError = !string.IsNullOrWhiteSpace(ex.Detail.RedirectUrl) ? ex.Detail.RedirectUrl : request.Url;
                response.ErrorId = errorId;
            }
            catch (Exception ex)
            {
                docOpenClient.Abort();
                writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = "[Type]: " + ex.GetType().Name + Environment.NewLine + "[Message]: " + ex.Message + Environment.NewLine + "[To String]: " + ex,
                    MainUrl = request.Url,
                    DocId = request.DocumentId,
                    MachineName = string.Empty,
                    SearchText = searchText,
                    SourceFrom = searchFrom,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                response.ErrorId = errorId;
            }
            return response;
        }

        /// <summary>
        /// Gets the PDF.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns </returns>
        /// <exception cref="FaultException"></exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ExportPdfServiceResponse GetPdf(PdfRequest request)
        {
            var response = new ExportPdfServiceResponse{ ErrorId = string.Empty };
            var docOpenClient = new DocumentOpenServiceClient();
            WriteDocumentOpenLogRequest writeDocumentOpenLogRequest;
            try
            {
                response.Response = docOpenClient.GetPdf(request);
                docOpenClient.Close();
            }
            catch (FaultException<DocumentOpenFault> ex)
            {
                docOpenClient.Abort();
                var errorId = LoggingManager.AddErrorId(ex);
                writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = ex.Detail.Message + " " + TextResources.ErrorId + ": " + errorId + TextResources.Timestamp + ": " + CultureManager.GetLongDateTime(DateTime.Now),
                    MainUrl = !string.IsNullOrWhiteSpace(ex.Detail.RedirectUrl) ? ex.Detail.RedirectUrl : request.Url,
                    DocId = string.Join(",", request.Documents),
                    MachineName = ex.Detail.MachineName,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                response.ErrorId = errorId;
            }
            catch (Exception ex)
            {
                docOpenClient.Abort();
                var errorId = LoggingManager.AddErrorId(ex);
                writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = "[Type]: " + ex.GetType().Name + Environment.NewLine + "[Message]: " + ex.Message + Environment.NewLine + "[To String]: " + ex + " " + TextResources.ErrorId + ": " + errorId + TextResources.Timestamp + ": " + CultureManager.GetLongDateTime(DateTime.Now),
                    MainUrl = request.Url,
                    DocId = string.Join(",", request.Documents),
                    MachineName = string.Empty,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
                response.ErrorId = errorId;
            }
            return response;
        }

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>
        /// Return wcf service dependencies health status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception while service call.")]
        public HealthStatus CheckHealth()
        {
            var response = new HealthStatus();
            var docOpenClient = new DocumentOpenServiceClient();
            try
            {
                response = docOpenClient.CheckHealth();
                docOpenClient.Close();
            }
            catch (Exception ex)
            {
                docOpenClient.Abort();
                response.Status = HealthCheckStatus.Dead;
                var errorId = LoggingManager.AddErrorId(ex);
                var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = "[Type]: " + ex.GetType().Name + Environment.NewLine + "[Message]: " + ex.Message + Environment.NewLine,
                    MainUrl = string.Empty,
                    DocId = string.Empty,
                    MachineName = string.Empty,
                    SearchText = string.Empty,
                    SourceFrom = string.Empty,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
            }
            return response;
        }

        /// <summary>
        /// Clears the digibieb cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="siteCode">The site code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.WriteDocumentOpenLogRequest.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception while service call. Document page never redirect to error page, but show message about error.")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public void ClearDigibiebCache(string documentId, string siteCode)
        {
            var docOpenClient = new DocumentOpenServiceClient();
            try
            {
                docOpenClient.ClearLibraryBookCache(documentId, siteCode);
                docOpenClient.Close();
            }
            catch (Exception ex)
            {
                docOpenClient.Abort();
                var errorId = LoggingManager.AddErrorId(ex);
                var writeDocumentOpenLogRequest = new WriteDocumentOpenLogRequest
                {
                    Message = "[Type]: " + ex.GetType().Name + Environment.NewLine + "[Message]: " + ex.Message + Environment.NewLine,
                    MainUrl = string.Empty,
                    DocId = string.Empty,
                    MachineName = string.Empty,
                    SearchText = string.Empty,
                    SourceFrom = string.Empty,
                    LogType = LogType.Error,
                    ErrorId = errorId
                };
                LoggingManager.WriteDocumentOpenLog(writeDocumentOpenLogRequest);
            }
        }

        #endregion
    }
}