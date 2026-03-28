using AutoMapper;
using Ganss.Xss;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Text;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Search;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.Web.Controllers.Search
{
    /// <summary>
    /// Dossier results controller class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class DossierResultsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The dossier management service
        /// </summary>
        private IDossierManagementServiceProxy _dossierManagementService;

        /// <summary>
        /// The _sub dossier service
        /// </summary>
        private ISubDossierServiceProxy _subDossierService;

        /// <summary>
        ///The note service.
        /// </summary>
        private INoteServiceProxy _noteService;

        /// <summary>
        ///The alert service.
        /// </summary>
        private IAlertServiceProxy _alertService;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The dossier search service proxy
        /// </summary>
        private IDossierSearchServiceProxy _dossierSearchServiceProxy;

        /// <summary>
        /// The dossier note status updater service proxy
        /// </summary>
        private IDossierNoteStatusUpdaterServiceProxy _dossierNoteStatusUpdaterServiceProxy;

        /// <summary>
        /// The text search service
        /// </summary>
        private ITextSearchServiceProxy _textSearchService;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the text search service.
        /// </summary>
        /// <value>
        /// The text search service.
        /// </value>
        public ITextSearchServiceProxy TextSearchService
        {
            get { return _textSearchService ?? (_textSearchService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITextSearchServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _textSearchService = value; }
        }

        /// <summary>
        /// Gets or sets the dossier management service.
        /// </summary>
        /// <value>
        /// The dossier management service.
        /// </value>
        public IDossierManagementServiceProxy DossierManagementService
        {
            get
            {
                return _dossierManagementService ?? (_dossierManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _dossierManagementService = value; }
        }


        /// <summary>
        /// Gets or sets the sub dossier service.
        /// </summary>
        /// <value>
        /// The sub dossier service.
        /// </value>
        public ISubDossierServiceProxy SubDossierService
        {
            get
            {
                return _subDossierService ?? (_subDossierService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISubDossierServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _subDossierService = value; }
        }

        /// <summary>
        /// Note service.
        /// </summary>
        /// <value>
        /// The Note service
        /// </value>
        public INoteServiceProxy NoteService
        {
            get
            {
                return _noteService ?? (_noteService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INoteServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _noteService = value; }
        }

        /// <summary>
        /// Alert service.
        /// </summary>
        /// <value>
        /// The Alert service
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get
            {
                return _alertService ?? (_alertService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _alertService = value; }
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


        /// <summary>
        /// Gets or sets the dossier search service proxy.
        /// </summary>
        /// <value>
        /// The dossier search service proxy.
        /// </value>
        public IDossierSearchServiceProxy DossierSearchServiceProxy
        {
            get
            {
                return _dossierSearchServiceProxy ?? (_dossierSearchServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierSearchServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _dossierSearchServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the dossier note status updater service proxy.
        /// </summary>
        /// <value>
        /// The dossier note status updater service proxy.
        /// </value>
        public IDossierNoteStatusUpdaterServiceProxy DossierNoteStatusUpdaterServiceProxy
        {
            get { return _dossierNoteStatusUpdaterServiceProxy ?? (_dossierNoteStatusUpdaterServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierNoteStatusUpdaterServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _dossierNoteStatusUpdaterServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get
            {
                return _loggingServiceProxy ?? (_loggingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _loggingServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// dossier result default method.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns dossier result view
        /// </returns>
        public ActionResult Index(DossierResultsRequest request)
        {
            if (request != null)
            {
                var dossierResultsViewModel = new DossierResultsViewModel
                {
                    Title = request.ShareTitle.RemoveHtml().RemoveNewLine(),
                    Url = request.Url,
                    NoteId = request.NoteId,
                    Description = request.Description,
                    IsShareViaLink = !string.IsNullOrEmpty(request.ShareTitle),
                    IsDocumentVisitedLogEnabled = CommonFunction.IsLogVisitedDocumentAndSource(),
                    UserId = SessionManager.UserId ?? 0
                };
                dossierResultsViewModel.NavigationLabels.AddRange(SearchController.GetNavigationLabels());
                CommonFunction.SetUserEligibleForNpsFeedbackCampaign();
                var dossierSearchRequestViewModel = new DossierSearchRequestViewModel
                {
                    DossierId = request.DossierId,
                    SubDossierId = request.SubDossierId,
                    SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText),
                    InitiatedFrom = CommonFunction.RemoveUnsafeCharacters(request.InitiateFrom),
                    ViewId = CommonFunction.RemoveUnsafeCharacters(request.ViewId),
                    SearchType = string.IsNullOrWhiteSpace(request.SearchType) ? Core.General.WebConstants.SearchType.DossierSearch : CommonFunction.RemoveUnsafeCharacters(request.SearchType),
                    AlertId = request.AlertId,
                    Days = request.Days,
                    ExecutionMode = CommonFunction.RemoveUnsafeCharacters(request.ExecutionMode),
                    LastSearchDate = request.LastSearchDate
                };
                dossierSearchRequestViewModel.Filters.AddRange(request.Filters);
                dossierSearchRequestViewModel.ExcludedFilters.AddRange(request.ExcludedFilters);
                dossierResultsViewModel.DossierSearchRequestViewModel = dossierSearchRequestViewModel;
                if (request.DossierId.HasValue && request.DossierId.Value > 0)
                {
                    DossierNoteStatusUpdaterServiceProxy.Update(request.DossierId.Value);
                }
                if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
                {
                    dossierResultsViewModel.IsTriggeredManually = request.EnableNpsManually;
                    dossierResultsViewModel.NpsUsageType = CommonFunction.GetNpsUsageTypeSanitized(request.NpsUsageType);
                    dossierResultsViewModel.IsNpsStored = request.IsNpsStored;
                }
                return View(dossierResultsViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the dossier note preview.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierNoteId">The dossier note identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns dossier note preview data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetDossierNotePreview(long dossierId, long dossierNoteId, string hash)
        {
            ActionResult notePreviewActionResult;
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                if (SessionManager.UserId.HasValue)
                {
                    var requestedData = new DossierNotePreviewRequest
                    {
                        DossierNoteId = dossierNoteId,
                        DossierId = dossierId,
                        UserId = SessionManager.UserId.Value
                    };
                    var dossierNotePreviewResponse = NoteService.GetDossierNotePreview(requestedData);
                    if (string.Equals(dossierNotePreviewResponse.AuthorizationStatus, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        notePreviewActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        LogDocumentPreviewButtonClick(requestedData.DossierNoteId.ToString(CultureInfo.InvariantCulture), string.Empty);
                        var dossierNotePreviewResponseViewModel = GetDossierNotePreviewResponseViewModel(dossierNotePreviewResponse);
                        notePreviewActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, false, dossierNotePreviewResponseViewModel), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                    }
                }
                else
                {
                    notePreviewActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
            }
            else
            {
                notePreviewActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return notePreviewActionResult;
        }

        /// <summary>
        /// Gets the sub dossier preview.
        /// </summary>
        /// <param name="subDossierDocumentId">The sub dossier document identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns sub dossier preview data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetSubDossierPreview(long subDossierDocumentId, long dossierId, string hash, ICollection<string> filters, string searchText)
        {
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                if (SessionManager.UserId.HasValue && SessionManager.CompanyId.HasValue)
                {
                    var requestedData = new SubDossierPreviewRequest
                    {
                        SubDossierDocumentId = subDossierDocumentId,
                        UserId = SessionManager.UserId.Value,
                        SearchText = searchText
                    };
                    requestedData.Filters.AddRange(filters);
                    var subDossierPreviewResponse = SubDossierService.GetSubDossierPreview(requestedData);
                    LogSubDossierPreviewButtonClick(subDossierDocumentId);
                    var subDossierPreviewResponseViewModel = GetSubDossierPreviewResponseViewModel(subDossierPreviewResponse);
                    return Json(Core.Results.LightBoxResult.GetResult(true, false, false, subDossierPreviewResponseViewModel), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                return Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the sub dossier preview.
        /// </summary>
        /// <param name="subDossierDocumentId">The sub dossier document identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns sub dossier preview data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetUnassignedSubDossierPreview(long subDossierDocumentId, long dossierId, string hash)
        {
            ActionResult result;
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var model = new SubDossierPreviewResponseViewModel { DossierId = dossierId, SubDossierId = subDossierDocumentId, PermalinkUrl = string.Format(CultureInfo.InvariantCulture, "Dossiers/{0}?subdossierid={1}", dossierId, subDossierDocumentId) };
                result = Json(Core.Results.LightBoxResult.GetResult(true, false, false, model), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return result;
        }

        /// <summary>
        /// Renders the Dossier Note light box.
        /// </summary>
        /// <param name="dossierNoteViewModel">The dossier note view model.</param>
        /// <returns>Returns DossierNote partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadDossierNote(DossierNoteViewModel dossierNoteViewModel)
        {
            if (dossierNoteViewModel != null && DataValidator.IsValid(dossierNoteViewModel.DossierId.ToString(CultureInfo.InvariantCulture), dossierNoteViewModel.Hash))
            {
                ModelState.Clear();
                if (dossierNoteViewModel.NoteId.HasValue && dossierNoteViewModel.NoteId > 0)
                {
                    var dossierNoteRequest = new DossierNoteDetailRequest
                    {
                        NoteId = dossierNoteViewModel.NoteId ?? 0,
                        Mode = dossierNoteViewModel.Mode.ToString(),
                        DossierId = dossierNoteViewModel.DossierId,
                        UserId = SessionManager.UserId ?? 0,
                        CompanyId = SessionManager.CompanyId ?? 0

                    };
                    var response = NoteService.GetDossierNoteDetails(dossierNoteRequest);
                    if (response != null)
                    {
                        if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                        {
                            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                        }
                        dossierNoteViewModel.Title = response.Title;
                        dossierNoteViewModel.Text = response.Text;
                        dossierNoteViewModel.IsPublic = response.IsPublic;
                        dossierNoteViewModel.PublicationDate = response.PublicationDate.HasValue ? response.PublicationDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : string.Empty;
                        dossierNoteViewModel.Url = response.Url;
                        dossierNoteViewModel.Authors = response.Authors;
                        dossierNoteViewModel.Text = response.Text;
                        dossierNoteViewModel.IsOwner = response.IsOwner;
                        if (response.AdditionalText != null)
                        {
                            dossierNoteViewModel.AdditionalText = response.AdditionalText;
                        }
                    }
                }
                return PartialView(PartialViewPath.DossierNote, dossierNoteViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Handles the post event of dossier note
        /// </summary>
        /// <param name="dossierNoteViewModel"></param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.DossierNoteResponseViewModel.set_Message(System.String)")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveDossierNote(DossierNoteViewModel dossierNoteViewModel)
        {
            ActionResult dossierNoteActionResult = null;
            if (dossierNoteViewModel != null && ModelState.IsValid && DataValidator.IsValid(dossierNoteViewModel.DossierId.ToString(CultureInfo.InvariantCulture), dossierNoteViewModel.Hash))
            {
                if (!string.IsNullOrWhiteSpace(dossierNoteViewModel.PublicationDate) && !SearchValidations.ValidateDate(dossierNoteViewModel.PublicationDate))
                {
                    dossierNoteActionResult = Json(new DossierNoteResponseViewModel { IsSuccess = false, IsInvalidDate = true }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                else
                {
                    var sanitizer = new HtmlSanitizer();
                    var requestData = new DossierNoteRequest
                    {
                        CompanyId = SessionManager.CompanyId ?? 0,
                        CompanyName = SessionManager.CompanyName,
                        UserId = SessionManager.UserId ?? 0,
                        UserEmail = SessionManager.UserEmailAddress,
                        DossierDocumentId = dossierNoteViewModel.DossierDocumentId ?? 0,
                        SubDossierDocumentId = dossierNoteViewModel.SubDossierDocumentId,
                        DossierId = dossierNoteViewModel.DossierId,
                        NoteId = dossierNoteViewModel.NoteId ?? 0,
                        Title = dossierNoteViewModel.Title.RemoveASCIIControlCharacters(),
                        Text = !string.IsNullOrWhiteSpace(dossierNoteViewModel.Text) ? sanitizer.Sanitize(dossierNoteViewModel.Text).RemoveASCIIControlCharacters() : string.Empty,
                        IsPublic = dossierNoteViewModel.IsPublic,
                        Authors = dossierNoteViewModel.Authors.RemoveASCIIControlCharacters(),
                        Url = (!string.IsNullOrWhiteSpace(dossierNoteViewModel.Url) && dossierNoteViewModel.Url.StartsWith("\\", StringComparison.OrdinalIgnoreCase)) ? dossierNoteViewModel.Url.RemoveASCIIControlCharacters() : GetFormattedDossierNoteUrl(dossierNoteViewModel.Url.RemoveASCIIControlCharacters()),
                        IsShareViaLink = dossierNoteViewModel.IsShareViaLink,
                        IsCallFromLibraryViewer = dossierNoteViewModel.IsCallFromLibraryViewer
                    };
                    if (!string.IsNullOrWhiteSpace(dossierNoteViewModel.PublicationDate))
                    {
                        if (DateTime.TryParseExact(dossierNoteViewModel.PublicationDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime publicationDate))
                        {
                            requestData.PublicationDate = publicationDate;
                        }
                    }
                    else
                    {
                        requestData.PublicationDate = null;
                    }

                    try
                    {
                        var response = NoteService.SaveDossierNote(requestData);
                        if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                        {
                            dossierNoteActionResult = Json(new DossierNoteResponseViewModel { IsSuccess = true, SaveDossierNoteResponse = response, IsDocumentAnnotationDossierNoteEditRequest = dossierNoteViewModel.IsDocumentAnnotationDossierNoteEditRequest }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                        }
                    }
                    catch (HttpException exception)
                    {
                        exception.Data.Add("DossierId", dossierNoteViewModel.DossierId);
                        if (dossierNoteViewModel.NoteId > 0)
                        {
                            exception.Data.Add("NoteId", dossierNoteViewModel.NoteId);
                        }
                        var errorId = LoggingManager.AddErrorId(exception);
                        LogManager.LogException(exception, ControllerContext.HttpContext);
                        dossierNoteActionResult = exception.Message.ToLower(CultureInfo.CurrentCulture).Contains("the operation has timed out") ? Json(new DossierNoteResponseViewModel { IsSuccess = false, IsTimeout = true }, ContentType.ApplicationJson, System.Text.Encoding.UTF8) : Json(new DossierNoteResponseViewModel { IsSuccess = false, Message = TextResources.ClientSideApplicationErrorMessage + " " + "[" + TextResources.ErrorId + "]" + ":" + " " + errorId + " " + "[" + TextResources.Timestamp + "]" + ":" + " " + CultureManager.GetLongDateTime(DateTime.Now) }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                    }
                }

            }
            return dossierNoteActionResult ?? (new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData));
        }

        /// <summary>
        /// Opens the delete document in dossier light box.
        /// </summary>
        /// <param name="deleteDocumentInDossierViewModel">The delete document in dossier view model.</param>
        /// <returns>delete document in dossier partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadDeleteDocumentInDossier(DeleteDocumentInDossierViewModel deleteDocumentInDossierViewModel)
        {
            if (deleteDocumentInDossierViewModel == null) throw new ArgumentNullException("deleteDocumentInDossierViewModel");
            else if (DataValidator.IsValid(deleteDocumentInDossierViewModel.DossierId.ToString(CultureInfo.InvariantCulture), deleteDocumentInDossierViewModel.Hash))
            {
                return PartialView(PartialViewPath.DeleteDocumentInDossier, deleteDocumentInDossierViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the changes for delete document in dossier.
        /// </summary>
        /// <param name="deleteDocumentRequest">The delete document request.</param>
        /// <returns> JSON Object </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DeleteDocumentInDossier(DeleteDocumentRequest deleteDocumentRequest)
        {
            if (deleteDocumentRequest != null && DataValidator.IsValid(deleteDocumentRequest.DossierId.ToString(CultureInfo.InvariantCulture), deleteDocumentRequest.Hash))
            {
                if (SessionManager.UserId.HasValue && SessionManager.CompanyId.HasValue && deleteDocumentRequest.DossierDocuments != null && deleteDocumentRequest.DossierDocuments.Count > 0)
                {
                    deleteDocumentRequest.UserId = SessionManager.UserId.Value;
                    deleteDocumentRequest.CompanyId = SessionManager.CompanyId.Value;
                    var processedNoteList = deleteDocumentRequest.DossierDocuments.Where(x => !x.IsPendingNote).ToList();
                    deleteDocumentRequest.DossierDocuments.Clear();
                    deleteDocumentRequest.DossierDocuments.AddRange(processedNoteList);
                    var response = DossierManagementService.DeleteDossierDocument(deleteDocumentRequest);
                    if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        return Json(Core.Results.LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                    }
                }
                return Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Opens the detach dossier note light box.
        /// </summary>
        /// <param name="detachDossierNoteViewModel">The detach dossier note view model.</param>
        /// <returns>detach dossier note partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadDetachDossierNote(DetachDossierNoteViewModel detachDossierNoteViewModel)
        {
            return detachDossierNoteViewModel != null && DataValidator.IsValid(detachDossierNoteViewModel.DossierId.ToString(CultureInfo.InvariantCulture), detachDossierNoteViewModel.Hash)
                ? PartialView(PartialViewPath.DetachDossierNote, detachDossierNoteViewModel)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the changes for detach dossier note.
        /// </summary>
        /// <param name="detachDossierNoteViewModel">The detach dossier note view model.</param>
        /// <returns>JSON object.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveDetachDossierNote(DetachDossierNoteViewModel detachDossierNoteViewModel)
        {
            if (detachDossierNoteViewModel != null && DataValidator.IsValid(detachDossierNoteViewModel.DossierId.ToString(CultureInfo.InvariantCulture), detachDossierNoteViewModel.Hash))
            {
                var requestData = new DossierNoteRequest
                {
                    NoteId = detachDossierNoteViewModel.NoteId,
                    DossierId = detachDossierNoteViewModel.DossierId,
                    UserId = SessionManager.UserId ?? 0
                };
                var response = NoteService.DetachDossierNote(requestData);
                return Json(Core.Results.LightBoxResult.GetResult(response != null, false, true, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the sub dossier delete.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadSubDossierDelete(long dossierId, long dossierDocId, string hash)
        {
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var subDossierDeleteViewModel = new SubDossierViewModel { DossierDocId = dossierDocId, DossierId = dossierId, Hash = hash };
                return PartialView(PartialViewPath.SubDossierDelete, subDossierDeleteViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Subs the dossier delete.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SubDossierDelete(long dossierId, long dossierDocId, string hash)
        {
            ActionResult dossierActionResult = null;
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var deleteSubDossierRequest = new DeleteSubDossierRequest
                {
                    DossierId = dossierId,
                    DossierDocumentId = dossierDocId,
                    UserId = SessionManager.UserId ?? 0
                };
                var response = SubDossierService.DeleteSubDossier(deleteSubDossierRequest);
                if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    dossierActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
            }
            return dossierActionResult ?? (new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData));
        }

        /// <summary>
        /// Opens the tag document in dossier light box.
        /// </summary>
        /// <param name="tagDocumentViewModel">The tag document view model.</param>
        /// <returns>tag document in dossier partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadTagDocumentsInDossier(TagDocumentViewModel tagDocumentViewModel)
        {
            if (tagDocumentViewModel != null && DataValidator.IsValid(tagDocumentViewModel.DossierId.ToString(CultureInfo.InvariantCulture), tagDocumentViewModel.Hash))
            {
                var requestData = new DocumentTagRequest
                {
                    DossierId = tagDocumentViewModel.DossierId,
                    DocumentsId = tagDocumentViewModel.DocumentsId,
                    UserId = SessionManager.UserId ?? 0
                };
                var response = DossierManagementService.GetDocumentTagDetails(requestData);
                if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                if (response.ExistingTagItems != null)
                {
                    tagDocumentViewModel.ExistingTagItems = new List<TristateCheckBox>();
                    foreach (var responseExistingTag in response.ExistingTagItems)
                    {
                        var modelExistingTag = new TristateCheckBox
                        {
                            Value = responseExistingTag.Id.ToString(CultureInfo.InvariantCulture),
                            Text = responseExistingTag.Name,
                            State = GetState(responseExistingTag)
                        };
                        tagDocumentViewModel.ExistingTagItems.Add(modelExistingTag);
                    }
                }
                if (response.OtherTagItems != null)
                {
                    tagDocumentViewModel.OtherTagItems = new List<TristateCheckBox>();
                    foreach (var responseOtherTag in response.OtherTagItems)
                    {
                        var modelOtherTag = new TristateCheckBox
                        {
                            Value = responseOtherTag.Id.ToString(CultureInfo.InvariantCulture),
                            Text = responseOtherTag.Name,
                            State = GetState(responseOtherTag)
                        };
                        tagDocumentViewModel.OtherTagItems.Add(modelOtherTag);
                    }
                }
                return PartialView(PartialViewPath.TagDocuments, tagDocumentViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the changes for tag document in dossier.
        /// </summary>
        /// <param name="tagDocumentViewModel">The tag document view model.</param>
        /// <returns>Action messages respectively.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveTagDocumentInDossier(TagDocumentViewModel tagDocumentViewModel)
        {
            ActionResult tagDocumentActionResult;
            if (tagDocumentViewModel != null && DataValidator.IsValid(tagDocumentViewModel.DossierId.ToString(CultureInfo.InvariantCulture), tagDocumentViewModel.Hash))
            {
                List<string> newtagList = null;
                if (tagDocumentViewModel.NewTags != null)
                {
                    newtagList = tagDocumentViewModel.NewTags.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
                }
                tagDocumentActionResult = CheckTagDocumentActionResult(newtagList, tagDocumentViewModel);
                if (tagDocumentActionResult == null)
                {
                    var requestData = new DocumentTagRequest
                    {
                        DossierId = tagDocumentViewModel.DossierId,
                        DocumentsId = tagDocumentViewModel.DocumentsId,
                        TagItems = newtagList ?? new List<string>(),
                        TagsId = new List<string>(),
                        UncheckedTagsId = new List<string>(),
                        UserId = SessionManager.UserId ?? 0
                    };
                    if (tagDocumentViewModel.ExistingTagItems != null)
                    {
                        foreach (var existingTag in tagDocumentViewModel.ExistingTagItems)
                        {
                            if (existingTag.State.Equals((int)TristateStatus.Selected))
                            {
                                requestData.TagsId.Add(existingTag.Value + ":F");
                            }
                            if (existingTag.State.Equals((int)TristateStatus.NotSelected))
                            {
                                requestData.UncheckedTagsId.Add(existingTag.Value);
                            }
                        }
                    }
                    if (tagDocumentViewModel.OtherTagItems != null)
                    {
                        foreach (var otherTag in tagDocumentViewModel.OtherTagItems.Where(otherTag => otherTag.State.Equals((int)TristateStatus.Selected)))
                        {
                            requestData.TagsId.Add(otherTag.Value + ":F");
                        }
                    }
                    var response = DossierManagementService.SaveDocumentTag(requestData);
                    if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        return Json(Core.Results.LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                    }
                }
            }
            else
            {
                tagDocumentActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return tagDocumentActionResult;
        }

        /// <summary>
        /// Loads the sub dossier.
        /// </summary>
        /// <param name="isOpenInAddMode">if set to <c>true</c> [is open in add mode].</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="dossierDocumentId">The dossier document identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadSaveSubDossier(bool isOpenInAddMode, long dossierId, long? subDossierId, long dossierDocumentId, string hash)
        {
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var dossierRenameViewModel = new SubDossierViewModel { IsOpenInAddMode = isOpenInAddMode, DossierId = dossierId, SubDossierId = subDossierId ?? 0, DossierDocId = dossierDocumentId };
                var isProcessOk = true;
                if (!isOpenInAddMode && subDossierId.HasValue)
                {
                    dossierRenameViewModel.SubDossierName = SubDossierService.GetSubDossierName(subDossierId.Value, dossierId, SessionManager.UserId ?? 0);
                    if (!string.IsNullOrWhiteSpace(dossierRenameViewModel.SubDossierName) && string.Equals(dossierRenameViewModel.SubDossierName, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        isProcessOk = false;
                    }
                }
                if (isProcessOk)
                {
                    return PartialView(PartialViewPath.SaveSubDossier, dossierRenameViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }


        /// <summary>
        /// Saves the sub dossier.
        /// </summary>
        /// <param name="subDossierView">The sub dossier view.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveSubDossier(SubDossierViewModel subDossierView)
        {
            ActionResult subDossierActionResult = null;
            if (subDossierView == null || subDossierView.DossierId == 0 || subDossierView.DossierId == -1)
            {
                return Json(Core.Results.LightBoxResult.GetResult(false, false, false, TextResources.SaveAlertNewsletterInvalidOption), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            if (subDossierView.IsOpenInAddMode)
            {
                var createSubDossierRequest = new CreateSubDossierRequest
                {
                    DossierId = subDossierView.DossierId,
                    ParentDossierDocumentId = subDossierView.DossierDocId,
                    SubDossierName = subDossierView.SubDossierName,
                    UserId = SessionManager.UserId ?? 0
                };
                var subdossierResponse = SubDossierService.CreateSubDossier(createSubDossierRequest);
                if (subdossierResponse != null)
                {
                    switch (subdossierResponse.Status)
                    {
                        case ResponseStatus.Success:
                            subDossierView.DossierDocId = subdossierResponse.DossierDocumentId;
                            subDossierActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, true, subdossierResponse.DossierDocumentId), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                            break;
                        case ResponseStatus.DuplicateDossierName:
                            subDossierActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                            break;
                    }
                }
            }
            else
            {
                var renameSubDossierRequest = new RenameSubDossierRequest
                {
                    DossierId = subDossierView.DossierId,
                    Name = subDossierView.SubDossierName,
                    DossierDocumentId = subDossierView.DossierDocId,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    UserId = SessionManager.UserId ?? 0
                };
                var renameSubDossierResponse = SubDossierService.RenameSubDossier(renameSubDossierRequest);
                if (renameSubDossierResponse != null)
                {
                    switch (renameSubDossierResponse.Status)
                    {
                        case ResponseStatus.Success:
                            LI.Model.BusinessModel.Search.Document response = renameSubDossierResponse.Document;
                            subDossierActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, true, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                            break;
                        case ResponseStatus.DuplicateDossierName:
                            subDossierActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                            break;
                    }
                }
            }
            return subDossierActionResult ?? (new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData));
        }

        /// <summary>
        /// Moves the dossier document.
        /// </summary>
        /// <param name="dossierDocumentRequest">The dossier document request.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns json data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult MoveDossierDocument(MoveDossierDocumentRequest dossierDocumentRequest, string hash)
        {
            if (dossierDocumentRequest != null && DataValidator.IsValid(dossierDocumentRequest.DossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                dossierDocumentRequest.UserId = SessionManager.UserId ?? 0;
                var response = DossierManagementService.MoveDossierDocument(dossierDocumentRequest);
                if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(Core.Results.LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the changes for move sub dossier.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// JSON object
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveMoveSubDossier(MoveSubDossierRequest model, string hash)
        {
            ActionResult moveDossierActionResult = null;
            if (model != null && DataValidator.IsValid(model.DossierId.ToString(CultureInfo.InvariantCulture), hash) && model.DossierDocumentId > 0)
            {
                if (model.DossierId <= 0 && !ModelState.IsValid)
                {
                    return Json(new { model });
                }
                model.UserId = SessionManager.UserId ?? 0;
                model.IsReorderSubDossier = false;
                var response = SubDossierService.MoveSubDossier(model);
                if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    moveDossierActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                else if (string.Equals(response, ResponseStatus.DuplicateDossierName, StringComparison.OrdinalIgnoreCase))
                {
                    moveDossierActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
            }
            return moveDossierActionResult ?? (new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData));
        }

        /// <summary>
        /// Re order the sub dossier.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns JSON object
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult ReorderSubDossier(MoveSubDossierRequest model, string hash)
        {
            if (model != null && DataValidator.IsValid(model.DossierId.ToString(CultureInfo.InvariantCulture), hash) && model.DossierDocumentId > 0)
            {
                if ((model.DossierId <= 0 && !ModelState.IsValid) || (model.DossierDocumentId == model.ReferenceId))
                {
                    return Json(new { model });
                }
                model.UserId = SessionManager.UserId ?? 0;
                model.IsReorderSubDossier = true;
                var response = SubDossierService.MoveSubDossier(model);
                if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(Core.Results.LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Attaches the note to document.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="noteId">The note identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Json Data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AttachNoteToDocument(long dossierId, long noteId, string documentId, string hash)
        {
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                if (SessionManager.UserId.HasValue && SessionManager.CompanyId.HasValue)
                {
                    var dossierNoteRequest = new DossierNoteRequest
                    {
                        UserId = SessionManager.UserId.Value,
                        CompanyId = SessionManager.CompanyId.Value,
                        DossierId = dossierId,
                        DocumentId = documentId,
                        NoteId = noteId
                    };
                    var response = NoteService.AttachDossierNote(dossierNoteRequest);
                    return Json(Core.Results.LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                return Json(Core.Results.LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Moves attached dossier note.
        /// </summary>
        /// <param name="dossierNoteRequest">The dossier note request.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns json data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult MoveAttachedDossierNote(MoveDossierNoteRequest dossierNoteRequest, string hash)
        {
            if (dossierNoteRequest != null && DataValidator.IsValid(dossierNoteRequest.DossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                dossierNoteRequest.UserId = SessionManager.UserId ?? 0;
                var result = NoteService.MoveAttachedDossierNote(dossierNoteRequest);
                return Json(Core.Results.LightBoxResult.GetResult(result, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Opens the link alert to dossier light box.
        /// </summary>
        /// <param name="linkAlertDossierViewModel">The link alert dossier view model.</param>
        /// <returns>link alert to dossier partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadLinkAlertToDossier(LinkAlertDossierViewModel linkAlertDossierViewModel)
        {
            if (linkAlertDossierViewModel != null && DataValidator.IsValid(linkAlertDossierViewModel.DossierId.ToString(CultureInfo.InvariantCulture), linkAlertDossierViewModel.Hash))
            {
                if (SessionManager.UserId.HasValue)
                {
                    var requestData = new DossierAlertMappingInformationRequest
                    {
                        DossierId = linkAlertDossierViewModel.DossierId,
                        SubDossierId = linkAlertDossierViewModel.SubDossierId,
                        UserId = SessionManager.UserId.Value
                    };
                    var response = AlertService.GetDossierAlertMapping(requestData);
                    linkAlertDossierViewModel.DossierName = response.DossierName;
                    linkAlertDossierViewModel.AlertList.AddRange(response.Alerts ?? new Dictionary<int, string>());
                    linkAlertDossierViewModel.HeaderText = TextResources.LinkAlertDossierHeader;
                    linkAlertDossierViewModel.AlertList.Add(0, "-- " + TextResources.LinkAlertDossierSelectAlert + " --");
                    linkAlertDossierViewModel.LinkedAlerts = Mapper.Map<ICollection<DossierLinkedAlert>, ICollection<LinkedAlertViewModel>>(response.LinkedAlerts);
                }
                return PartialView(PartialViewPath.LinkAlertToDossier, linkAlertDossierViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Opens the link alert to dossier light box.
        /// </summary>
        /// <param name="linkAlertDossierViewModel">The link alert dossier view model.</param>
        /// <returns>JSON object</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveLinkAlertToDossier(LinkAlertDossierViewModel linkAlertDossierViewModel)
        {
            if (linkAlertDossierViewModel != null && DataValidator.IsValid(linkAlertDossierViewModel.DossierId.ToString(CultureInfo.InvariantCulture), linkAlertDossierViewModel.Hash) && SessionManager.UserId.HasValue)
            {
                var requestSaveData = new DossierAlertMappingRequest
                {
                    MappedBy = SessionManager.UserId.Value,
                    DossierId = linkAlertDossierViewModel.DossierId,
                    SubDossierId = linkAlertDossierViewModel.SubDossierId,
                    DossierDocumentId = linkAlertDossierViewModel.DossierDocumentId
                };
                requestSaveData.LinkedAlerts.AddRange(Mapper.Map<ICollection<LinkedAlertViewModel>, ICollection<DossierLinkedAlert>>(linkAlertDossierViewModel.LinkedAlerts));
                var responseSaveData = AlertService.SaveDossierAlertMapping(requestSaveData);
                if (responseSaveData.Status.IsEqualWithoutCase(ResponseStatus.DossierHeaderAlertMappingAlreadyExist))
                {
                    linkAlertDossierViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        Message = TextResources.LinkAlertSubDossierSubDossierCannotBeLinkedToAlert,
                        MessageType = MessageType.Error
                    };
                    return Json(Core.Results.LightBoxResult.GetResult(false, false, false, linkAlertDossierViewModel), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                if (responseSaveData.Status.IsEqualWithoutCase(ResponseStatus.NoAccess))
                {
                    linkAlertDossierViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        Message = TextResources.InvalidData,
                        MessageType = MessageType.Error
                    };
                    return Json(Core.Results.LightBoxResult.GetResult(false, false, false, linkAlertDossierViewModel), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                if (responseSaveData.Status.IsEqualWithoutCase(ResponseStatus.Success))
                {
                    return Json(Core.Results.LightBoxResult.GetResult(true, false, false, responseSaveData), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
                if (responseSaveData.Status.IsEqualWithoutCase(ResponseStatus.Invalid))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Moves to sub dossier.
        /// </summary>
        /// <param name="dossierDocumentRequest">The dossier document request.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Json data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult MoveToSubDossier(MoveDossierDocumentRequest dossierDocumentRequest, string hash)
        {
            ActionResult subDossierActionResult = null;
            if (dossierDocumentRequest != null && DataValidator.IsValid(dossierDocumentRequest.DossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                dossierDocumentRequest.UserId = SessionManager.UserId ?? 0;
                var result = DossierManagementService.MoveToSubDossier(dossierDocumentRequest);
                subDossierActionResult = Json(Core.Results.LightBoxResult.GetResult(result, false, false), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return subDossierActionResult ?? (new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData));
        }

        /// <summary>
        /// Gets the sub dossier details for move.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns sub dossier details for move
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetSubDossierDetailsForMove(long dossierId, long subDossierId, string hash)
        {
            ActionResult moveDocumentActionResult = null;
            if (DataValidator.IsValid(dossierId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var response = SubDossierService.GetSubDossierDetailsForMove(dossierId, subDossierId);
                moveDocumentActionResult = Json(Core.Results.LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return moveDocumentActionResult ?? (new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData));
        }

        /// <summary>
        /// Gets the pending documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sortBy">The dossier identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetPendingDocuments(long dossierId, string sortBy)
        {
            ActionResult pendingDocumentActionResult = null;
            if (string.Equals(sortBy, TextSearchSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase) && SessionManager.UserId.HasValue && dossierId > 0)
            {
                var response = DossierSearchServiceProxy.GetPendingDocuments(dossierId, SessionManager.UserId.Value);
                pendingDocumentActionResult = Json(response, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return pendingDocumentActionResult ?? (Json(false, ContentType.ApplicationJson, System.Text.Encoding.UTF8));
        }

        /// <summary>
        /// Show dossiers note copy link information light box.
        /// </summary>
        /// <param name="documentInfo">The document information.</param>
        /// <returns>
        /// Returns dossiers note copy link information
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DossierNoteCopyInfo(string documentInfo)
        {
            var model = new CopyDocumentInfoViewModel
            {
                DocumentInfo = documentInfo
            };
            return PartialView(PartialViewPath.DossierNoteCopyInfo, model);
        }

        /// <summary>
        /// Dossiers the result option.
        /// </summary>
        /// <returns>Returns dossier result options.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDossierResultOption(DossierResultOptionViewModel dossierResultOptionViewModel)
        {
            if (dossierResultOptionViewModel != null && DataValidator.IsValid(dossierResultOptionViewModel.DossierId.ToString(CultureInfo.InvariantCulture), dossierResultOptionViewModel.DossierHash))
            {
                dossierResultOptionViewModel.UserId = SessionManager.UserId ?? 0;
                dossierResultOptionViewModel.CompanyId = SessionManager.CompanyId ?? 0;
                var dossierResultOptionRequest = Mapper.Map<DossierResultOptionViewModel, DossierResultOptionRequest>(dossierResultOptionViewModel);
                dossierResultOptionRequest.IsShowMoveOption = string.Equals(dossierResultOptionViewModel.SortBy, TextSearchSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase);
                var response = DossierManagementService.GetDossierResultOption(dossierResultOptionRequest);
                return Json(response, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Searches the specified dossier search request.
        /// </summary>
        /// <param name="dossierSearchRequest">The dossier search request.</param>
        /// <returns>Returns search result data</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult Search(DossierSearchRequestViewModel dossierSearchRequest)
        {
            if (dossierSearchRequest != null)
            {
                var searchResultViewModel = new ViewModel.Search.SearchResultViewModel
                {
                    IsSuccess = true,
                    LoggedInUser = SessionManager.UserId ?? 0,
                    IsShowMoveOption = string.Equals(dossierSearchRequest.SortBy, TextSearchSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase)
                };
                if (!string.IsNullOrEmpty(dossierSearchRequest.ViewId))
                {
                    searchResultViewModel.SearchResponse = ReplayAlert(dossierSearchRequest);
                    if (searchResultViewModel.SearchResponse.DossierData == null)
                    {
                        return Json(new ViewModel.Search.SearchResultViewModel { IsSuccess = false, ErrorMessage = TextResources.DossierResultNoAccess }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                    }
                    ProcessDocumentSearchResult(searchResultViewModel, dossierSearchRequest);
                }
                else if (dossierSearchRequest.AlertId.HasValue && dossierSearchRequest.AlertId.Value > 0 && !string.IsNullOrWhiteSpace(dossierSearchRequest.ExecutionMode) && !string.Equals(dossierSearchRequest.ExecutionMode, AwarenessExecutionMode.Edit, StringComparison.OrdinalIgnoreCase))
                {
                    searchResultViewModel.SearchResponse = ExecuteAlert(dossierSearchRequest);
                    ProcessDocumentSearchResult(searchResultViewModel, dossierSearchRequest);
                }
                else
                {
                    PerformDossierSearch(dossierSearchRequest, searchResultViewModel);
                }
                return Json(searchResultViewModel, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return Json(new ViewModel.Search.SearchResultViewModel { IsSuccess = false, ValidationMessage = TextResources.InvalidData }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the document search result.
        /// </summary>
        /// <param name="searchResultViewModel">The search result view model.</param>
        /// <param name="searchRequest">The search request.</param>
        private static void ProcessDocumentSearchResult(ViewModel.Search.SearchResultViewModel searchResultViewModel, DossierSearchRequestViewModel searchRequest)
        {
            SearchHelper.AddSearchTextV2(searchResultViewModel.SearchResponse.Documents, searchRequest.SearchText);
            if (searchResultViewModel.SearchResponse.DossierData != null && !string.IsNullOrWhiteSpace(searchResultViewModel.SearchResponse.DossierData.Note))
            {
                var formattedDossierNote = StringHelper.CheckMaxLengthAndApplyFormatText(searchResultViewModel.SearchResponse.DossierData.Note, ConfigurationParameter.MaxDossOverviewRemarksLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
                searchResultViewModel.SearchResponse.DossierData.Note = formattedDossierNote.Item1;
            }
            SetLanguageForSharingInfo(searchResultViewModel);
            if (searchResultViewModel.SearchResponse.AlertDetail != null)
            {
                if (!string.IsNullOrWhiteSpace(searchResultViewModel.SearchResponse.AlertDetail.SearchType))
                {
                    searchResultViewModel.SearchResponse.AlertDetail.SearchType = SearchHelper.GetResourceTextForSearchType(searchResultViewModel.SearchResponse.AlertDetail.SearchType);
                }
                if (searchResultViewModel.SearchResponse.AlertDetail.IsSiteChanged.HasValue && searchResultViewModel.SearchResponse.AlertDetail.IsSiteChanged.Value)
                {
                    searchResultViewModel.ValidationMessage = TextResources.SearchResultsReplayAlertSiteChanged;
                }
                if (searchResultViewModel.SearchResponse.AlertDetail.IsAlertCriteriaChanged.HasValue && searchResultViewModel.SearchResponse.AlertDetail.IsAlertCriteriaChanged.Value)
                {
                    searchResultViewModel.ValidationMessage = TextResources.SearchResultsReplayAlertCriteriaChanged;
                }
            }
            else if (searchRequest.StartOffset == 0 && IsCallFromAlertSection(searchRequest))
            {
                searchResultViewModel.IsSuccess = false;
                searchResultViewModel.ValidationMessage = TextResources.SearchResultsReplayAlertDenied;
            }
        }

        /// <summary>
        /// Sets the language for sharing information.
        /// </summary>
        /// <param name="searchResultViewModel">The search result view model.</param>
        private static void SetLanguageForSharingInfo(ViewModel.Search.SearchResultViewModel searchResultViewModel)
        {
            if (searchResultViewModel.SearchResponse.DossierData != null && !string.IsNullOrWhiteSpace(searchResultViewModel.SearchResponse.DossierData.SharingInfo))
            {
                if (string.Equals(searchResultViewModel.SearchResponse.DossierData.SharingInfo, SharingInfoTypes.NotShared, StringComparison.OrdinalIgnoreCase))
                {
                    searchResultViewModel.SearchResponse.DossierData.SharingInfo = TextResources.NotShared;
                }
                else if (string.Equals(searchResultViewModel.SearchResponse.DossierData.SharingInfo, SharingInfoTypes.Public, StringComparison.OrdinalIgnoreCase))
                {
                    searchResultViewModel.SearchResponse.DossierData.SharingInfo = TextResources.SharingTypePublic;
                }
                else if (string.Equals(searchResultViewModel.SearchResponse.DossierData.SharingInfo, SharingInfoTypes.SharedByMe, StringComparison.OrdinalIgnoreCase))
                {
                    searchResultViewModel.SearchResponse.DossierData.SharingInfo = TextResources.SharedByMe;
                }
                else if (string.Equals(searchResultViewModel.SearchResponse.DossierData.SharingInfo, SharingInfoTypes.SharedWithMe, StringComparison.OrdinalIgnoreCase))
                {
                    searchResultViewModel.SearchResponse.DossierData.SharingInfo = TextResources.SharedWithMe;
                }
            }
        }

        /// <summary>
        /// Gets the sub dossier preview response view model.
        /// </summary>
        /// <param name="subDossierPreviewResponse">The sub dossier preview response.</param>
        /// <returns>
        /// Returns Sub dossier preview response view model
        /// </returns>
        private static SubDossierPreviewResponseViewModel GetSubDossierPreviewResponseViewModel(SubDossierPreviewResponse subDossierPreviewResponse)
        {
            var subDossierPreviewResponseViewModel = new SubDossierPreviewResponseViewModel
            {
                SubDossierId = subDossierPreviewResponse.SubDossierId,
                DossierId = subDossierPreviewResponse.DossierId,
                PermalinkUrl = subDossierPreviewResponse.PermalinkUrl,
                SubDossierCount = subDossierPreviewResponse.SubDossierCount,
                SubDossierDocumentCount = subDossierPreviewResponse.SubDossierDocumentCount,
                SubDossierSourceCount = subDossierPreviewResponse.SubDossierSourceCount,
                SubDossierCatalogCount = subDossierPreviewResponse.SubDossierCatalogCount,
                SubDossierNoteCount = subDossierPreviewResponse.SubDossierNoteCount
            };
            subDossierPreviewResponseViewModel.LinkedAlerts.AddRange(new List<LinkedAlertViewModel>());
            if (subDossierPreviewResponse.LinkedOnDate != null)
            {
                subDossierPreviewResponseViewModel.LinkedOnDate = string.Concat(CultureManager.GetShortDate(subDossierPreviewResponse.LinkedOnDate.Value), " (", TextResources.DossierResultSubDossierPreviewLastLinkedDate, ")");
            }
            if (subDossierPreviewResponse.LastNewsletterSentOn != null)
            {
                subDossierPreviewResponseViewModel.LastNewsletterSentOn = string.Concat(CultureManager.GetShortDate(subDossierPreviewResponse.LastNewsletterSentOn.Value), " (", TextResources.DossierResultSubDossierPreviewLastDate, ")");
            }
            if (subDossierPreviewResponse.AlertInfo != null && subDossierPreviewResponse.AlertInfo.Count > 0)
            {
                var alertInfo = GetAlertInfo(subDossierPreviewResponse.AlertInfo);
                subDossierPreviewResponseViewModel.AlertInfo.AddRange(alertInfo);
            }
            if (subDossierPreviewResponse.LinkedAlerts != null && subDossierPreviewResponse.LinkedAlerts.Count > 0)
            {
                foreach (var linkedAlert in subDossierPreviewResponse.LinkedAlerts)
                {
                    var linkedAlertViewModel = Mapper.Map<DossierLinkedAlert, LinkedAlertViewModel>(linkedAlert);
                    linkedAlertViewModel.AlertInfo = GetAlertInfo(linkedAlert.AlertInfo);
                    subDossierPreviewResponseViewModel.LinkedAlerts.Add(linkedAlertViewModel);
                }
            }
            return subDossierPreviewResponseViewModel;
        }

        /// <summary>
        /// Gets the dossier note preview response view model.
        /// </summary>
        /// <param name="dossierNotePreviewResponse">The dossier note preview response.</param>
        /// <returns>Returns Dossier Note Preview Response View Model</returns>
        private static DossierNotePreviewResponseViewModel GetDossierNotePreviewResponseViewModel(DossierNotePreviewResponse dossierNotePreviewResponse)
        {
            var dossierNotePreviewResponseViewModel = new DossierNotePreviewResponseViewModel
            {
                DossierNoteUserId = dossierNotePreviewResponse.DossierNoteUserId,
                IsPublicNote = dossierNotePreviewResponse.IsPublicNote,
                UniqueId = dossierNotePreviewResponse.UniqueId,
                DossierDocDocumentId = dossierNotePreviewResponse.DossierDocDocumentId,
                DossierId = dossierNotePreviewResponse.DossierId,
                DossierDocId = dossierNotePreviewResponse.DossierDocId,
                Status = dossierNotePreviewResponse.Status,
                Url = dossierNotePreviewResponse.Url
            };
            if (!string.IsNullOrWhiteSpace(dossierNotePreviewResponse.Name))
            {
                var formattedDossierNote = StringHelper.CheckMaxLengthAndApplyFormatText(dossierNotePreviewResponse.Name, ConfigurationParameter.MaxDossOverviewRemarksLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
                dossierNotePreviewResponseViewModel.Name = formattedDossierNote.Item1;
            }
            if (!string.IsNullOrWhiteSpace(dossierNotePreviewResponse.DossierNoteAddedBy))
            {
                dossierNotePreviewResponseViewModel.DossierNoteAddedBy = string.Concat(TextResources.DossierResultNotePreviewCreatedBy, " ", dossierNotePreviewResponse.DossierNoteAddedBy);
            }
            if (!string.IsNullOrWhiteSpace(dossierNotePreviewResponse.LastModifiedByUser))
            {
                dossierNotePreviewResponseViewModel.LastModifiedByUser = string.Concat(TextResources.DossierResultNotePreviewLastUpdatedBy, " ", dossierNotePreviewResponse.LastModifiedByUser);
            }
            dossierNotePreviewResponseViewModel.DateAdded = string.Concat(CultureManager.GetShortDate(dossierNotePreviewResponse.DateAdded), " (", TextResources.DossierResultNotePreviewCreatedDate, ")");
            if (dossierNotePreviewResponse.DateModified != null)
            {
                dossierNotePreviewResponseViewModel.DateModified = string.Concat(CultureManager.GetShortDate(dossierNotePreviewResponse.DateModified.Value), " (", TextResources.DossierResultNotePreviewLastUpdatedDate, ")");
            }
            if (dossierNotePreviewResponse.Tags != null && dossierNotePreviewResponse.Tags.Any())
            {
                var tagsDict = new List<KeyValuePair>();
                foreach (var tag in dossierNotePreviewResponse.Tags)
                {
                    var displayText = StringHelper.CheckMaxLengthAndApplyFormatText(tag, ConfigurationParameter.DossierAndTagDisplayLength, false, ConfigurationParameter.IncreaseCharMaxLengthBy);
                    tagsDict.Add(new KeyValuePair { Key = displayText.Item1, Value = displayText.Item2 ? tag : "" });
                }
                dossierNotePreviewResponseViewModel.Tags = tagsDict;
                dossierNotePreviewResponseViewModel.IsDisplayMoreTagLink = dossierNotePreviewResponse.Tags.Count > ConfigurationParameter.DossierAndTagDisplayLinkLimit;
                dossierNotePreviewResponseViewModel.TagLinkDisplayLimit = ConfigurationParameter.DossierAndTagDisplayLinkLimit;
            }
            if (!string.IsNullOrWhiteSpace(dossierNotePreviewResponseViewModel.UniqueId))
            {
                var permaLinkUrl = string.Format(CultureInfo.InvariantCulture, "{0}Permalink?dnid={1}", WebsiteUrlManager.WebsiteBaseAddress, dossierNotePreviewResponseViewModel.UniqueId);
                dossierNotePreviewResponseViewModel.DossierNotePermalinkUrl = permaLinkUrl;
            }
            return dossierNotePreviewResponseViewModel;
        }

        /// <summary>
        /// Gets the alert information in list format.
        /// </summary>
        /// <param name="alertInfoDict">The alert information.</param>
        /// <returns>
        /// Returns Alert info.
        /// </returns>
        private static ICollection<string> GetAlertInfo(IDictionary<string, ICollection<string>> alertInfoDict)
        {
            return alertInfoDict != null ? Awareness.AwarenessController.GetAlertMetadata(alertInfoDict) : new List<string>();
        }

        /// <summary>
        /// Checks the tag document action result.
        /// </summary>
        /// <param name="newtagList">The newtag list.</param>
        /// <param name="tagDocumentViewModel">The tag document view model.</param>
        /// <returns>
        /// Return action result
        /// </returns>
        private ActionResult CheckTagDocumentActionResult(List<string> newtagList, TagDocumentViewModel tagDocumentViewModel)
        {
            ActionResult tagDocumentActionResult = null;
            if (newtagList != null && newtagList.Exists(item => item.Count() > ConfigurationParameter.TagMaxLength))
            {
                tagDocumentViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.TagMessageTagNameMoreThanMaxLength
                };
                tagDocumentActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false, tagDocumentViewModel), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else if (newtagList != null && newtagList.GroupBy(x => x).Any(x => x.Skip(1).Any()))
            {
                tagDocumentViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.TagMessageDuplicateTagName
                };
                tagDocumentActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false, tagDocumentViewModel), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else if (newtagList != null && tagDocumentViewModel.ExistingTagItems != null && (newtagList.Intersect(tagDocumentViewModel.ExistingTagItems.Select(x => x.Text)).Any() || (tagDocumentViewModel.OtherTagItems != null && newtagList.Intersect(tagDocumentViewModel.OtherTagItems.Select(x => x.Text)).Any())))
            {
                tagDocumentViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.TagMessageTagNameAlreadyExist
                };
                tagDocumentActionResult = Json(Core.Results.LightBoxResult.GetResult(false, false, false, tagDocumentViewModel), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return tagDocumentActionResult;
        }

        /// <summary>
        /// Gets the state of a tag.
        /// </summary>
        /// <param name="tag">The tag.</param>
        /// <returns>
        /// Returns the state (selected, not selected, ...) of a tag
        /// </returns>
        private static int GetState(DocumentTags tag)
        {
            var state = (int)TristateStatus.NotSelected;
            if (tag.IsSelected.HasValue && tag.IsPartialSelected.HasValue && tag.IsPartialSelected.Value && tag.IsSelected.Value)
            {
                state = (int)TristateStatus.PartialSelected;
            }
            else if (tag.IsSelected.HasValue && tag.IsSelected.Value)
            {
                state = (int)TristateStatus.Selected;
            }
            return state;
        }

        /// <summary>
        /// Gets the formatted dossier note URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns dossier note url formatting with http prefix
        /// </returns>
        private static string GetFormattedDossierNoteUrl(string url)
        {
            var returnUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(url))
            {
                if (url.StartsWith(CommonConstants.StartsWithHttp, StringComparison.OrdinalIgnoreCase) || url.StartsWith(CommonConstants.StartsWithHttps, StringComparison.OrdinalIgnoreCase))
                {
                    returnUrl = url;
                }
                else
                {
                    return string.Concat(CommonConstants.StartsWithHttp, url);
                }
            }
            return returnUrl;
        }

        /// <summary>
        /// Replays the alert.
        /// </summary>
        /// <param name="dossierSearchRequest">The dossier search request.</param>
        /// <returns>Returns search response</returns>
        private SearchResponse ReplayAlert(DossierSearchRequestViewModel dossierSearchRequest)
        {
            var searchRequest = new SearchRequest
            {
                UserId = SessionManager.UserId ?? 0,
                AlertSearch = new AlertSearch
                {
                    ViewId = dossierSearchRequest.ViewId
                },
                StartOffset = dossierSearchRequest.StartOffset,
                SearchOption = new SearchOption
                {
                    PreventLogging = false,
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = dossierSearchRequest.SearchAction
                }
            };
            searchRequest.Filters.AddRange(dossierSearchRequest.Filters);
            return TextSearchService.ReplayAlert(searchRequest);
        }

        /// <summary>
        /// Executes the alert.
        /// </summary>
        /// <param name="dossierSearchRequest">The dossier search request.</param>
        /// <returns>Return search response.</returns>
        private SearchResponse ExecuteAlert(DossierSearchRequestViewModel dossierSearchRequest)
        {
            var searchRequest = new SearchRequest
            {
                UserId = SessionManager.UserId ?? 0,
                AlertSearch = new AlertSearch
                {
                    AlertId = dossierSearchRequest.AlertId ?? 0,
                    Days = dossierSearchRequest.Days,
                    ExecutionMode = dossierSearchRequest.ExecutionMode,
                    IsCallFromPhp = string.Equals(dossierSearchRequest.InitiatedFrom, RequestInitiator.PersonalHomepage, StringComparison.OrdinalIgnoreCase)
                },
                StartOffset = dossierSearchRequest.StartOffset,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = dossierSearchRequest.SearchAction
                }
            };
            searchRequest.Filters.AddRange(dossierSearchRequest.Filters);
            if (searchRequest.AlertSearch.IsCallFromPhp)
            {
                searchRequest.AlertSearch.LastSearchDate = dossierSearchRequest.LastSearchDate;
            }
            return TextSearchService.ExecuteAlert(searchRequest);
        }

        /// <summary>
        /// Performs the dossier search.
        /// </summary>
        /// <param name="dossierSearchRequest">The dossier search request.</param>
        /// <param name="searchResultViewModel">The search result view model.</param>
        private void PerformDossierSearch(DossierSearchRequestViewModel dossierSearchRequest, ViewModel.Search.SearchResultViewModel searchResultViewModel)
        {
            if (dossierSearchRequest.DossierId.HasValue && dossierSearchRequest.DossierId.Value > 0)
            {
                var searchRequest = new SearchRequest
                {
                    StartOffset = dossierSearchRequest.StartOffset,
                    SearchText = CommonFunction.RemoveUnsafeCharacters(dossierSearchRequest.SearchText ?? string.Empty).ReplaceNewLine(" ").RemoveASCIIControlCharacters(),
                    UserId = SessionManager.UserId ?? 0,
                    SearchType = !string.IsNullOrWhiteSpace(dossierSearchRequest.SearchType) ? SearchHelper.GetValidSearchType(dossierSearchRequest.SearchType) : LI.Core.Common.Constants.SearchType.Dossier,
                    DossierId = dossierSearchRequest.DossierId,
                    Sort = dossierSearchRequest.SortBy,
                    SubDossierId = dossierSearchRequest.SubDossierId,
                    SearchOption = new SearchOption
                    {
                        IncludeSearchTypeInUrl = true
                    },
                    SearchLogging = new SearchLogging
                    {
                        SearchAction = dossierSearchRequest.SearchAction,
                        InitiatedFrom = dossierSearchRequest.InitiatedFrom
                    }
                };
                searchRequest.Filters.AddRange(dossierSearchRequest.Filters);
                searchRequest.ExcludedFilters.AddRange(dossierSearchRequest.ExcludedFilters);
                try
                {
                    searchResultViewModel.SearchResponse = DossierSearchServiceProxy.Execute(searchRequest);



                    if (string.Equals(searchResultViewModel.SearchResponse.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        searchResultViewModel.ValidationMessage = TextResources.DossierResultNoAccess;
                    }
                    else
                    {
                        ProcessDocumentSearchResult(searchResultViewModel, dossierSearchRequest);
                        if (searchResultViewModel.SearchResponse.Count == 0)
                        {
                            searchResultViewModel.ErrorMessage = (searchResultViewModel.SearchResponse.Documents != null && searchResultViewModel.SearchResponse.Documents.Any()) ? TextResources.DossierResultOnlySubsectionExists : TextResources.DossierResultNoResultExists;
                        }
                        if (!searchRequest.SubDossierId.HasValue && searchResultViewModel.SearchResponse.DossierData != null && searchResultViewModel.SearchResponse.DossierData.IsDossierCapacityFull)
                        {
                            searchResultViewModel.ErrorMessage = TextResources.DossierResultMaxNewsletterDocumentLimit;
                        }
                    }
                }
                catch (HttpException ex)
                {
                    var errorId = LoggingManager.AddErrorId(ex);
                    LogManager.LogException(ex, ControllerContext.HttpContext);
                    searchResultViewModel.IsSuccess = false;
                    searchResultViewModel.ErrorMessage = ex.ToString().Contains("org.apache.lucene.queryparser.classic.ParseException") || ex.ToString().Contains("org.apache.solr.search.SyntaxError")
                        ? TextResources.SolrSearchParseErrorMessage + "[" + TextResources.ErrorId + "]:" + " " + errorId + " [" + TextResources.Timestamp + "]:" + " " + CultureManager.GetLongDateTime(DateTime.Now)
                        : TextResources.ClientSideApplicationErrorMessage + "[" + TextResources.ErrorId + "]:" + " " + errorId + " [" + TextResources.Timestamp + "]:" + " " + CultureManager.GetLongDateTime(DateTime.Now);

                }
            }
        }

        /// <summary>
        /// Determines whether is call from alert section.
        /// </summary>
        /// <param name="searchRequestViewModel">The search request view model.</param>
        /// <returns>
        /// True, if is call from alert section; otherwise, false.
        /// </returns>
        private static bool IsCallFromAlertSection(DossierSearchRequestViewModel searchRequestViewModel)
        {
            return searchRequestViewModel.AlertId.HasValue || !string.IsNullOrWhiteSpace(searchRequestViewModel.ViewId);
        }

        /// <summary>
        /// Gets the sub dossier document count.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>Returns count of sub dossiers, documents and linked alert of the given sub dossier.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetSubDossierDocumentCount(SearchRequest searchRequest)
        {
            if (searchRequest != null && searchRequest.DossierId.HasValue && searchRequest.DossierId.Value > 0 && searchRequest.SubDossierId.HasValue && searchRequest.SubDossierId.Value > 0)
            {
                searchRequest.UserId = SessionManager.UserId ?? 0;
                var subdossierDocumentCountResponse = DossierSearchServiceProxy.GetSubDossierDocumentCount(searchRequest);
                var status = subdossierDocumentCountResponse != null && subdossierDocumentCountResponse.Status == ResponseStatus.Success;
                return Json(new { status, subdossierDocumentCountResponse }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return Json(new { status = false }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Logs the document preview button click.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="searchText">The search text.</param>
        private void LogDocumentPreviewButtonClick(string documentId, string searchText)
        {
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var logRequest = new AppUsageLogRequest
                {
                    DocumentId = documentId,
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    EventId = EventType.DocumentPreviewButtonClick,
                    LanguageCode = UiCultureCode
                };
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    logRequest.SearchText = searchText;
                }
                LoggingService.LogAppUsageEvent(logRequest);
            }
        }

        /// <summary>
        /// Logs the sub dossier preview button click.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        private void LogSubDossierPreviewButtonClick(long subDossierId)
        {
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                EventId = EventType.SubDossierPreviewButtonClick,
                LanguageCode = UiCultureCode,
                Remarks = "[SubDossier Id]: " + subDossierId.ToString(CultureInfo.InvariantCulture)
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        #endregion

    }
}