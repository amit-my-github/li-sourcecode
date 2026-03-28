using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Search;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.Web.Core.General;
using StructureMap;
using System;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Document by URL controller class
    /// </summary>
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class GetDocumentByUrlController : Controller
    {

        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        private IResultServiceProxy _resultService;

        /// <summary>
        /// The document information service
        /// </summary>
        private IDocumentInformationServiceProxy _documentInformationService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the result service.
        /// </summary>
        /// <value>
        /// The result service.
        /// </value>
        public IResultServiceProxy ResultService
        {
            get
            {
                return _resultService ?? (_resultService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IResultServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()}));
            }
            set { _resultService = value; }
        }

        /// <summary>
        /// Gets or sets the document information service.
        /// </summary>
        /// <value>
        /// The document information service.
        /// </value>
        public IDocumentInformationServiceProxy DocumentInformationService
        {
            get
            {
                return _documentInformationService ?? (_documentInformationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IDocumentInformationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode()}));
            }
            set { _documentInformationService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception and return status=TECH_ERROR")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public ActionResult Index(string url, string token)
        {
            string responseResult;
            try
            {
                if (!string.IsNullOrWhiteSpace(token) && !SessionManager.UserId.HasValue)
                {
                    var documentId = ResultService.GetDocumentIdByUrl(url);
                    if (!string.IsNullOrWhiteSpace(documentId))
                    {
                        responseResult = "{\"status\":\"SUCCESS\",\"document\":{\"documentID\":\"" + documentId + "\"}}";
                    }
                    else
                    {
                        responseResult = "{\"status\":\"INVALID_DATA\"}";
                    }
                }
                else if (!SessionManager.UserId.HasValue)
                {
                    responseResult = "{\"status\":\"USER_NOT_LOGGEDIN\"}";
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(url))
                    {
                        responseResult = "{\"status\":\"MISSING_PARAMETER\"}";
                    }
                    else
                    {
                        if (!CommonFunction.CheckInputValidation(url))
                        {
                            responseResult = "{\"status\":\"INVALID_DATA\"}";
                        }
                        else
                        {
                            var userId = SessionManager.UserId ?? 0;
                            var companyId = SessionManager.CompanyId ?? 0;
                            var requestData = new DocumentByUrlWithAccessCheckRequest { DocumentUrl = url, UserId = userId, CompanyId = companyId };
                            var responseData = ResultService.GetDocumentByUrlWithAccessCheck(requestData);
                            var successMsg = ResponseStatus.NoAccess;
                            var documentId = string.Empty;
                            if (responseData != null)
                            {
                                successMsg = responseData.AccessStatus;
                                documentId = responseData.DocumentId;
                            }
                            responseResult = !string.IsNullOrWhiteSpace(documentId) ? "{\"status\":\"" + successMsg + "\",\"document\":{\"documentID\":\"" + documentId + "\"}}" : "{\"status\":\"" + successMsg + "\"}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var errMessageVal = "Error in GetDocumentByURL.... URL: " + (!string.IsNullOrWhiteSpace(url) ? url : string.Empty) + Environment.NewLine + ex.Message + Environment.NewLine + " [Stack]:" + ex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext);
                responseResult = "{\"status\":\"TECH_ERROR\"}";
            }
            return Content(responseResult, ContentType.ApplicationJson);
        }

        /// <summary>
        /// Gets the document identifier by search number.
        /// </summary>
        /// <param name="searchNumber">The search number.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception and return status=TECH_ERROR")]
        public ActionResult GetDocumentIdBySearchNumber(string searchNumber)
        {
            string responseResult;
            try
            {
                if (!SessionManager.UserId.HasValue)
                {
                    responseResult = "{\"status\":\"USER_NOT_LOGGEDIN\"}";
                }
                else if (string.IsNullOrWhiteSpace(searchNumber))
                {
                    responseResult = "{\"status\":\"MISSING_PARAMETER\"}";
                }
                else 
                {
                    var documentId = DocumentInformationService.GetDocumentIdBySearchNumber(searchNumber);
                    if (!string.IsNullOrWhiteSpace(documentId))
                    {
                        responseResult = "{\"status\":\"SUCCESS\",\"document\":{\"documentID\":\"" + documentId + "\"}}";
                    }
                    else
                    {
                        responseResult = "{\"status\":\"INVALID_DATA\"}";
                    }
                }
            }
            catch (Exception ex)
            {
                var errMessageVal = "Error in GetDocumentIdBySearchNumber.... Search number: " + (!string.IsNullOrWhiteSpace(searchNumber) ? searchNumber : string.Empty) + Environment.NewLine + ex.Message + Environment.NewLine + " [Stack]:" + ex.StackTrace;
                LogManager.LogErrorMessage(errMessageVal, HttpContext);
                responseResult = "{\"status\":\"TECH_ERROR\"}";
            }
            return Content(responseResult, ContentType.ApplicationJson);
        }

        #endregion

    }
}