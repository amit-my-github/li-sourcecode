using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Text;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Core.Security;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Model.Document;
using LI.Web.ViewModel.Document;
using StructureMap;
using System;
using System.Globalization;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.Document
{
    /// <summary>
    /// Document annotation highlighted text controller class
    /// </summary>
    [SessionState(SessionStateBehavior.ReadOnly)]
    public class DocumentAnnotationHighlightedTextController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The document annotation highlighted text service proxy
        /// </summary>
        private IDocumentAnnotationHighlightedTextServiceProxy _documentAnnotationHighlightedTextServiceProxy;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document annotation highlighted text service.
        /// </summary>
        /// <value>
        /// The document annotation highlighted text service.
        /// </value>
        public IDocumentAnnotationHighlightedTextServiceProxy DocumentAnnotationHighlightedTextService
        {
            get { return _documentAnnotationHighlightedTextServiceProxy ?? (_documentAnnotationHighlightedTextServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IDocumentAnnotationHighlightedTextServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _documentAnnotationHighlightedTextServiceProxy = value; }
        }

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

        #endregion

        #region Actions

        /// <summary>
        /// Indexes the specified model.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns document highlighted annotation view</returns>
        public ActionResult Index(HighlightedAnnotationRequest request)
        {
            if (request == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var model = Mapper.Map<HighlightedAnnotationRequest, DocumentHighlightViewModel>(request);
            if (CommonFunction.IsShowDocumentHighlightedAnnotationFeatureEnabled())
            {
                if (!string.IsNullOrWhiteSpace(model.ReturnUrl))
                {
                    model.ReturnUrl = OpenRedirectValidator.ParseUrl(Request, model.ReturnUrl);
                }
                if (!string.IsNullOrWhiteSpace(model.Source))
                {
                    model.SourceId = DocumentAnnotationHighlightedTextService.GetSourceIdBySource(model.Source);
                }
            }
            else
            {
                model.ValidationMessage = TextResources.NoAccessErrorSub;
            }
            return View(model);
        }

        /// <summary>
        /// Searches the specified highlighted annotation request.
        /// </summary>
        /// <param name="highlightedAnnotationRequest">The highlighted annotation request.</param>
        /// <returns>
        /// Returns highlighted annotation search result list
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult Search(DocumentHighlightViewModel highlightedAnnotationRequest)
        {
            JsonResult jsonResultResponse = null;
            if (CommonFunction.IsShowDocumentHighlightedAnnotationFeatureEnabled() && highlightedAnnotationRequest != null)
            {
                var request = Mapper.Map<DocumentHighlightViewModel, LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText.DocumentAnnotationHighlightedTextRequest>(highlightedAnnotationRequest);
                request.UserId = GetUserId();
                try
                {
                    var response = DocumentAnnotationHighlightedTextService.GetDocumentAnnotationHighlightedTexts(request);
                    jsonResultResponse = response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                        ? Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8)
                        : Json(new { success = false }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    jsonResultResponse = Json(new { success = false, valmessage = "", errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return jsonResultResponse;
        }

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="previewRequest">The preview request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetPreview(DocumentHighlightViewModel previewRequest)
        {
            JsonResult sourcePreviewActionResult = null;
            if (CommonFunction.IsShowDocumentHighlightedAnnotationFeatureEnabled() && previewRequest != null)
            {
                var request = Mapper.Map<DocumentHighlightViewModel, LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText.DocumentAnnotationHighlightedTextPreviewRequest>(previewRequest);
                request.UserId = SessionManager.UserId ?? 0;
                var previewResponse = DocumentAnnotationHighlightedTextService.GetPreview(request);
                if (previewResponse != null)
                {
                    if (!string.IsNullOrWhiteSpace(previewResponse.Title))
                    {
                        var titleFormattedDetails = StringHelper.CheckMaxLengthAndApplyFormatText(previewResponse.Title, ConfigurationParameter.SourcePreviewTitleMaxLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
                        previewResponse.Title = titleFormattedDetails.Item1;
                    }
                    sourcePreviewActionResult = Json(new { success = true, response = previewResponse }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                else
                {
                    sourcePreviewActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return sourcePreviewActionResult;
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult Save(DocumentHighlightedAnnotationRequest request)
        {
            if (CommonFunction.IsShowDocumentHighlightedAnnotationFeatureEnabled() && request != null && request.SourceId > 0 && IsUserLoggedIn())
            {
                var documentAnnotationRequest = Mapper.Map<DocumentHighlightedAnnotationRequest, LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText.DocumentAnnotationHighlightedTextRequest>(request);
                documentAnnotationRequest.UserId = GetUserId();
                return Json(DocumentAnnotationHighlightedTextService.Save(documentAnnotationRequest), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Deletes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult Delete(DocumentHighlightedAnnotationRequest request)
        {
            if (CommonFunction.IsShowDocumentHighlightedAnnotationFeatureEnabled() && request != null && request.SourceId > 0 && IsUserLoggedIn())
            {
                DocumentAnnotationHighlightedTextService.Delete(GetUserId(), request.SourceId, request.AnnotationId);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether user is already  logged in
        /// </summary>
        /// <returns>
        /// Return true if  user logged in; otherwise false
        /// </returns>
        private bool IsUserLoggedIn()
        {
            return SessionManager.UserId.HasValue && SessionFixationValidator.IsValidToken(HttpContext);
        }

        /// <summary>
        /// Gets the user id.
        /// </summary>
        /// <returns>
        /// Returns user id
        /// </returns>
        private static int GetUserId()
        {
            return SessionManager.UserId ?? 0;
        }

        /// <summary>
        /// Gets the error message.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <returns>Returns error message</returns>
        private string GetErrorMessage(HttpException ex)
        {
            var errorId = LoggingManager.AddErrorId(ex);
            LogManager.LogException(ex, ControllerContext.HttpContext);
            return string.Format(CultureInfo.InvariantCulture, @"{0}[{1}]: {2} [{3}]: {4}", TextResources.ClientSideApplicationErrorMessage, TextResources.ErrorId, errorId, TextResources.Timestamp, CultureManager.GetLongDateTime(DateTime.Now));
        }

        #endregion
    }
}
