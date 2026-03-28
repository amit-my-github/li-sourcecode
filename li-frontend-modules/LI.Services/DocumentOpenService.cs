using LI.Core.Common.Constants;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.ServiceContracts;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.ServiceModel;

namespace LI.Services
{
    /// <summary>
    /// Document open service class
    /// </summary>
    /// <seealso cref="IDocumentOpenService" />
    public class DocumentOpenService : IDocumentOpenService
    {
        #region Member variables

        private readonly IDocumentOpenManager _documentOpenManager;

        /// <summary>
        /// The health check manager
        /// </summary>
        private readonly IHealthCheckManager _healthCheckManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOpenService"/> class.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public DocumentOpenService()
            : this(ObjectFactory.Container.GetInstance<IDocumentOpenManager>(), ObjectFactory.Container.GetInstance<IHealthCheckManager>())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOpenService" /> class.
        /// </summary>
        /// <param name="documentOpenManager">The document open manager.</param>
        /// <param name="healthCheckManager">The health check manager.</param>
        public DocumentOpenService(IDocumentOpenManager documentOpenManager, IHealthCheckManager healthCheckManager)
        {
            _documentOpenManager = documentOpenManager;
            _healthCheckManager = healthCheckManager;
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
                return _documentOpenManager.GetDocument(request);
            }
            catch (FaultException<DocumentOpenFault>)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                var fault = GetDocumentOpenFault(ex);
                throw new FaultException<DocumentOpenFault>(fault, "Request failed : " + ex.Message);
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
                return _documentOpenManager.GetFallbackStatus(request);
            }
            catch (FaultException<DocumentOpenFault>)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                var fault = GetDocumentOpenFault(ex);
                throw new FaultException<DocumentOpenFault>(fault, "Request failed : " + ex.Message);
            }
        }

        /// <summary>
        /// Clears the library book cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="siteCode">The site code.</param>
        public void ClearLibraryBookCache(string documentId, string siteCode)
        {
            try
            {
                _documentOpenManager.ClearLibraryBookCache(documentId, siteCode);
            }
            catch (FaultException<DocumentOpenFault>)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                var fault = GetDocumentOpenFault(ex);
                throw new FaultException<DocumentOpenFault>(fault, "Request failed : " + ex.Message);
            }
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
            try
            {
               return _documentOpenManager.GetPdf(request);
            }
            catch (FaultException<DocumentOpenFault>)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                var fault = GetDocumentOpenFault(ex);
                throw new FaultException<DocumentOpenFault>(fault, "Request failed : " + ex.Message);
            }
        }

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>
        /// Returns Health status
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public HealthStatus CheckHealth()
        {
            var healthStatus = new HealthStatus();
            try
            {
                healthStatus = _healthCheckManager.GetStatus();
            }
            catch (Exception ex)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
                healthStatus.Status = HealthCheckStatus.Dead;
            }
            return healthStatus;
        }

        /// <summary>
        /// Gets the document open fault.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <returns>
        /// Returns Document open fault
        /// </returns>
        private static DocumentOpenFault GetDocumentOpenFault(Exception ex)
        {
            var fault = new DocumentOpenFault(ex.ToString()) {MachineName = Environment.MachineName};
            return fault;
        }

        #endregion
    }
}
