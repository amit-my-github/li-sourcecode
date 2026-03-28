using AutoMapper;
using Ganss.Xss;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Content;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.FileUpload;
using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Core.Extensions;
using LI.Core.FileUpload;
using LI.Core.FileUpload.Data;
using LI.Core.IO;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Content;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.Web.Areas.Administrator.ViewModel.Content;
using LI.Web.Controllers.Search;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Search;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// Load internal content controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.InternalContentAdministrator })]
    public class InternalContentController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The automatic complete data service proxy
        /// </summary>
        private IAutoCompleteDataServiceProxy _autoCompleteDataServiceProxy;
        
        /// <summary>
        /// The document information service proxy
        /// </summary>
        private IDocumentInformationServiceProxy _documentInformationServiceProxy;

        /// <summary>
        /// The internal content service proxy
        /// </summary>
        private IInternalContentServiceProxy _internalContentServiceProxy;

        /// <summary>
        /// The file upload
        /// </summary>
        private IFileUploader _fileUploader;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the automatic complete data service.
        /// </summary>
        /// <value>
        /// The automatic complete data service.
        /// </value>
        public IAutoCompleteDataServiceProxy AutoCompleteDataService
        {
            get { return _autoCompleteDataServiceProxy ?? (_autoCompleteDataServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoCompleteDataServiceProxy>()); }
            set { _autoCompleteDataServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the document information service proxy.
        /// </summary>
        /// <value>
        /// The document information service proxy.
        /// </value>
        public IDocumentInformationServiceProxy DocumentInformationServiceProxy
        {
            get { return _documentInformationServiceProxy ?? (_documentInformationServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDocumentInformationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _documentInformationServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the internal content service.
        /// </summary>
        /// <value>
        /// The internal content service.
        /// </value>
        public IInternalContentServiceProxy InternalContentService
        {
            get
            {
                return _internalContentServiceProxy ?? (_internalContentServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IInternalContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _internalContentServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the file uploader.
        /// </summary>
        /// <value>
        /// The file uploader.
        /// </value>
        public IFileUploader FileUploader
        {
            get
            {
                return _fileUploader ?? (_fileUploader = ObjectFactory.Container.GetInstance<IFileUploader>());
            }
            set { _fileUploader = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Default action method for Internal contents page.
        /// </summary>
        /// <returns>
        /// Returns searchResults index view
        /// </returns>
        public ActionResult Index(SearchRequest request)
        {
            var searchViewModel = new SearchViewModel
            {
                NavigationLabels = new Collection<KeyValuePair<string, string>>(),
                IsDocumentVisitedLogEnabled = CommonFunction.IsLogVisitedDocumentAndSource()
            };
            searchViewModel.NavigationLabels.AddRange(SearchController.GetNavigationLabels());
            if (request != null)
            {
                var searchRequestViewModel = new SearchRequestViewModel
                {
                    SearchType = Core.General.WebConstants.SearchType.InternalContents,
                    Sort = TextSearchSortOrder.RelevanceDesc,
                    ActionMessage = TempData[GeneralTempDataKeyName.ActionMessage]?.ToString() ?? string.Empty
                };
                TempData.Remove(GeneralTempDataKeyName.ActionMessage);
                searchRequestViewModel.SearchText = request.SearchText;
                searchRequestViewModel.Filters.AddRange(request.Filters);
                searchRequestViewModel.ExcludedFilters.AddRange(request.ExcludedFilters);
                searchRequestViewModel.SearchBy = SearchByOption.IsValid(request.SearchBy) ? request.SearchBy.ToUpper(CultureInfo.InvariantCulture) : null;
                searchViewModel.SearchRequest = searchRequestViewModel;
            }
            return View("~/Views/Search/Index.cshtml", searchViewModel);
        }
                
        /// <summary>
        /// Adds internal content.
        /// </summary>
        /// <returns>Return a internal content upload form to add</returns>
        [HttpGet]
        public ActionResult Add()
        {
            var model = new InternalContentViewModel();
            SetFormData(model);
            model.FileOperation = FileOperation.Upload;
            return View("Upload", model);
        }

        /// <summary>
        /// Edits the specified document identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Return a internal content upload form to edit
        /// </returns>
        [HttpGet]
        public ActionResult Edit(long id)
        {
            if (id > 0)
            {
                var internalContentRequest = new InternalContentRequest
                {
                    InternalContentId = id,
                    CompanyId = SessionManager.CompanyId ?? 0
                };
                var internalContentDetail = InternalContentService.GetInternalContent(internalContentRequest);
                if (internalContentDetail != null)
                {
                    var model = Mapper.Map<InternalContentDetail, InternalContentViewModel>(internalContentDetail);
                    SetFormData(model);
                    if(string.Equals(InternalContentVersion.Version1, internalContentDetail.Version, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(internalContentDetail.DocumentId))
                    {
                        model.PdfDocumentUrl = string.Format(CultureInfo.InvariantCulture, @"{0}/{1}?{2}", WebsiteUrlManager.WebsiteBaseAddress + CommonConstants.Documents, internalContentDetail.DocumentId, InternalContentQueryStringParameter.PreventViewer);
                    }
                    if (internalContentDetail.PublicationDate.HasValue)
                    {
                        model.PublicationDate = internalContentDetail.PublicationDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }
                    if (internalContentDetail.EnactmentDate.HasValue)
                    {
                        model.EnactmentDate = internalContentDetail.EnactmentDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }                    
                    return View("Upload", model);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Uploads the content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Return internal content upload result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadContent(long? id, InternalContentViewModel model)
        {
            if (model != null && ModelState.IsValid)
            {
                model.FrontEndActionMessageViewModel = null;
                InternalContentDetail existingInternalContentDetails = null;
                var isUpdate = id.HasValue && id.Value > 0;
                if (IsValidInternalContentRequest(model))
                {
                    if (isUpdate)
                    {
                        var internalContentRequest = new InternalContentRequest
                        {
                            InternalContentId = id.Value,
                            CompanyId = SessionManager.CompanyId ?? 0
                        };
                        existingInternalContentDetails = InternalContentService.GetInternalContent(internalContentRequest);
                        if (existingInternalContentDetails == null)
                        {
                            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                        }
                    }
                    var saveInternalContentRequest = GetSaveInternalContentRequest(model, existingInternalContentDetails);
                    PerformFileOperation(model, existingInternalContentDetails, saveInternalContentRequest);
                    var response = InternalContentService.Save(saveInternalContentRequest);
                    if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        TempData[GeneralTempDataKeyName.ActionMessage] = TextResources.InternalContentSuccessfullyUploadedMessage;
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.InvalidResponseMessage, MessageType = MessageType.Error };
                    }
                }
            }
            SetFormData(model);
            return View("Upload", model);
        }

        /// <summary>
        /// Loads the delete internal content view.
        /// </summary>
        /// <param name="internalContentDocumentIds">The internal content document ids.</param>
        /// <returns>
        /// Returns delete internal content view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadDeleteInternalContent(ICollection<string> internalContentDocumentIds)
        {
            return internalContentDocumentIds?.Count > 0
                ? PartialView(PartialViewPath.AdministratorDeleteInternalContent, internalContentDocumentIds)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Deletes the content of the internal.
        /// </summary>
        /// <param name="internalContentDocumentIds">The internal content document ids.</param>
        /// <returns>
        /// Returns action message
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Delete(ICollection<string> internalContentDocumentIds)
        {
            if (internalContentDocumentIds != null && internalContentDocumentIds.Count > 0)
            {
                var deleteInternalContentRequest = new DeleteInternalContentRequest { CompanyId = SessionManager.CompanyId ?? 0, UserId = SessionManager.UserId ?? 0 };
                deleteInternalContentRequest.DocumentIds.AddRange(internalContentDocumentIds);
                var authorisedDocumentCount = InternalContentService.GetInternalContentDocumentCount(deleteInternalContentRequest);
                if (authorisedDocumentCount == internalContentDocumentIds.Count)
                {
                    var deletedDocuments = InternalContentService.Delete(deleteInternalContentRequest);
                    var status = deletedDocuments?.Count > 0;
                    var message = TextResources.InternalContentUnableToPerformDeleteMessage;
                    if(deletedDocuments != null && deletedDocuments.Count > 0)
                    {

                        message = deletedDocuments.Count == internalContentDocumentIds.Count ? TextResources.AdminInternalContentDeleteContentMessage : TextResources.InternalContentIncompleteDeleteOperationMessage;
                    }                    
                    return Json(Core.Results.LightBoxResult.GetResult(status, false, false, message), ContentType.ApplicationJson, Encoding.UTF8);
                }                
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Auto complete author search suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns list of auto complete author search suggestions.
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetAuthors(string searchText)
        {
            var safeQuery = CommonFunction.RemoveUnsafeCharacters(searchText);
            var result = new List<string>();
            if (!string.IsNullOrWhiteSpace(safeQuery))
            {
                var autocompleteAuthors = AutoCompleteDataService.GetAuthors(safeQuery);
                if (autocompleteAuthors?.Count > 0)
                {
                    result.AddRange(autocompleteAuthors);
                }
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the laws.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns list of auto complete law search suggestions.
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLaws(string searchText)
        {
            var safeQuery = CommonFunction.RemoveUnsafeCharacters(searchText);
            var result = new List<string>();
            if (!string.IsNullOrWhiteSpace(safeQuery))
            {
                var autocompleteLaws = AutoCompleteDataService.GetLaws(safeQuery);
                if (autocompleteLaws?.Count > 0)
                {
                    result.AddRange(autocompleteLaws);
                }
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return document types</returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetDocumentTypes(string searchText)
        {
            var safeQuery = CommonFunction.RemoveUnsafeCharacters(searchText);
            var result = new List<string>();
            if (!string.IsNullOrWhiteSpace(safeQuery))
            {
                var autocompleteDocumentTypes = AutoCompleteDataService.GetDocumentTypes(SessionManager.CompanyId ?? 0, safeQuery);
                if (autocompleteDocumentTypes?.Count > 0)
                {
                    result.AddRange(autocompleteDocumentTypes);
                }
            }
            return new JsonNetActionResult(result);
        }/// <summary>
        /// Gets the document sub-types.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return document sub-types</returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetDocumentSubtypes(string searchText)
        {
            var safeQuery = CommonFunction.RemoveUnsafeCharacters(searchText);
            var result = new List<string>();
            if (!string.IsNullOrWhiteSpace(safeQuery))
            {
                var autocompleteDocumentSubtypes = AutoCompleteDataService.GetDocumentSubtypes(SessionManager.CompanyId ?? 0, safeQuery);
                if (autocompleteDocumentSubtypes?.Count > 0)
                {
                    result.AddRange(autocompleteDocumentSubtypes);
                }
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Verifies the ecli.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return Ecli search result</returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [ValidateHttpAntiForgeryToken]
        public ActionResult VerifyEcli(string searchText)
        {
            var result = new JsonResponse();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                result.Success = DocumentInformationServiceProxy.IsEcliNumberExist(searchText);
            }
            return Json(result, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the text without special character.
        /// </summary>
        /// <param name="word">The word.</param>
        /// <returns>Returns without special character string.</returns>
        public static string GetTextWithoutSpecialCharacter(string word)
        {
            return Regex.Replace(word, FileRegex.ValidFileName, "", RegexOptions.None, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Parses the date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns true if date string is valid date otherwise return false
        /// </returns>
        private static bool ParseDate(string date)
        {
            if (!string.IsNullOrWhiteSpace(date))
            {
                var regExpression = DateRegex.Date;
                var regExp = new Regex(regExpression, RegexOptions.None, TimeSpan.FromSeconds(60));
                var match = regExp.Match(date);
                return match.Success;
            }
            return true;
        }

        /// <summary>
        /// Sets the form data.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetFormData(InternalContentViewModel model)
        {
            var lawAreas = AutoCompleteDataService.GetLawAreas();
            if (lawAreas != null && lawAreas.Count > 0)
            {
                model.LawAreaOptions.AddRange(lawAreas);
            }

            model.DocumentRelationOptions.AddRange(new List<SelectListItem>
            {
                new SelectListItem {Text = TextResources.OptionNone, Value = DocumentRelation.None},
                new SelectListItem {Text = TextResources.Law, Value = DocumentRelation.Law},
                new SelectListItem {Text = TextResources.Ecli, Value = DocumentRelation.Ecli}
            });
            if (string.IsNullOrWhiteSpace(model.RelationType))
            {
                model.DocumentRelationOptions.First().Selected = true;
            }            
        }

        /// <summary>
        /// Determines whether is valid internal content request.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        ///   <c>true</c> if is valid internal content request; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidInternalContentRequest(InternalContentViewModel model)
        {
            var isValid = true;
            var messages = new List<string>();
            if (!string.IsNullOrWhiteSpace(model.Topic) && model.Topic.Length > InternalContent.Topic)
            {
                messages.Add(TextResources.CategoryMaxLengthMessage);
            }
            ValidateContentDateInformation(model, messages);
            ValidateDocumentRelationInput(model, messages);
            ValidateMultipleValueProperties(model, messages);
            ValidateUploadedFile(model.Document, messages);
            if (messages.HasItem())
            {
                isValid = false;
                model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Messages = messages };
                SetFormData(model);
            }
            return isValid;
        }

        /// <summary>
        /// Validates the uploaded file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="message">The message.</param>
        private static void ValidateUploadedFile(HttpPostedFileBase file, ICollection<string> message)
        {
            if (file != null && !string.IsNullOrWhiteSpace(file.FileName) && !(string.Equals(Path.GetExtension(file.FileName), FileExtension.Pdf, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(file.FileName), FileExtension.Docx, StringComparison.OrdinalIgnoreCase)))
            {
                message.Add(TextResources.AdminInternalContentInvalidFileTypeMessage);
            }
        }

        /// <summary>
        /// Validates the content date information.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="messages">The messages.</param>
        private static void ValidateContentDateInformation(InternalContentViewModel model, ICollection<string> messages)
        {
            if (!(ParseDate(model.PublicationDate) && ParseDate(model.EnactmentDate)))
            {
                messages.Add(string.Join(" ", new List<string> { TextResources.AdminInternalContentInvalidDataMessage, TextResources.AdminInternalContentInvalidDataSubMessage }));
            }
        }

        /// <summary>
        /// Validates the document relation input.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="messages">The messages.</param>
        private static void ValidateDocumentRelationInput(InternalContentViewModel model, ICollection<string> messages)
        {
            if (!string.IsNullOrWhiteSpace(model.RelationType) && !string.Equals(model.RelationType, DocumentRelation.None))
            {
                if (string.Equals(model.RelationType, DocumentRelation.Ecli, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(model.SearchNumber))
                    {
                        messages.Add(TextResources.EcliEmptyMessage);
                    }
                    else if (model.SearchNumber.Length > InternalContent.SearchNumber)
                    {
                        messages.Add(TextResources.EcliMaxLengthMessage);
                    }

                    if (string.IsNullOrWhiteSpace(model.Institution))
                    {
                        messages.Add(TextResources.InstitutionEmptyMessage);
                    }
                    else if (model.Institution.Length > InternalContent.Institution)
                    {
                        messages.Add(TextResources.InstitutionMaxLengthMessage);
                    }
                    model.LawName = null;
                }
                else if (string.Equals(model.RelationType, DocumentRelation.Law, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(model.LawName))
                    {
                        messages.Add(TextResources.LawEmptyMessage);
                    }
                    else if (model.LawName.Length > InternalContent.Law)
                    {
                        messages.Add(TextResources.LawMaxLengthMessage);
                    }
                    model.SearchNumber = null;
                    model.Institution = null;
                }
            }
            else
            {
                model.RelationType = DocumentRelation.None;
                model.SearchNumber = null;
                model.Institution = null;
                model.LawName = null;
            }
        }

        /// <summary>
        /// Validates the multiple value properties.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="messages">The messages.</param>
        private static void ValidateMultipleValueProperties(InternalContentViewModel model, ICollection<string> messages)
        {
            if (model.Authors != null && model.Authors.Count > 0)
            {
                if (model.Authors.Any(x => x.Length > InternalContent.Author))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.AuthorMaxLengthMessage, InternalContent.Author));
                }
                var uniqueAuthors = model.Authors.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueAuthors.Count != model.Authors.Count)
                {
                    messages.Add(TextResources.DuplicateAuthorValidationMessage);
                }
            }
            if (model.Keywords != null && model.Keywords.Count > 0)
            {
                if (model.Keywords.Any(x => x.Length > InternalContent.Keyword))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.KeywordMaxLengthMessage, InternalContent.Keyword));
                }
                var uniqueKeywords = model.Keywords.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueKeywords.Count != model.Keywords.Count)
                {
                    messages.Add(TextResources.DuplicateKeywordValidationMessage);
                }
            }
            if (model.LawAreas != null && model.LawAreas.Count > 0)
            {
                if (model.LawAreas.Any(x => x.Length > InternalContent.LawArea))
                {
                    messages.Add(string.Format(CultureInfo.InvariantCulture, TextResources.LawAreaMaxLengthMessage, InternalContent.LawArea));
                }
                var uniqueLawAreas = model.LawAreas.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (uniqueLawAreas.Count != model.LawAreas.Count)
                {
                    messages.Add(TextResources.DuplicateLawAreaValidationMessage);
                }
            }
        }

        /// <summary>
        /// Gets the save internal content request.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="existingInternalContentDetails">The existing internal content details.</param>
        /// <returns>
        /// Return save internal content request
        /// </returns>  
        private static SaveInternalContentRequest GetSaveInternalContentRequest(InternalContentViewModel model, InternalContentDetail existingInternalContentDetails)
        {
            var sanitizer = new HtmlSanitizer();
            var saveInternalContentRequest = Mapper.Map<InternalContentViewModel, SaveInternalContentRequest>(model);
            saveInternalContentRequest.Id = existingInternalContentDetails?.Id;
            saveInternalContentRequest.CompanyId = SessionManager.CompanyId ?? 0;
            saveInternalContentRequest.Action =  saveInternalContentRequest.Id.HasValue && saveInternalContentRequest.Id.Value > 0 ? CrabActionType.Update : CrabActionType.Upload;
            if (existingInternalContentDetails == null)
            {
                saveInternalContentRequest.UploadedByUserId = SessionManager.UserId ?? 0;
            }
            saveInternalContentRequest.UserId = SessionManager.UserId ?? 0;
            saveInternalContentRequest.Text = !string.IsNullOrWhiteSpace(model.Summary) ? sanitizer.Sanitize(model.Summary) : string.Empty;
            saveInternalContentRequest.UniqueId = existingInternalContentDetails?.Id  > 0 && !string.IsNullOrWhiteSpace(existingInternalContentDetails.UniqueId) ? existingInternalContentDetails.UniqueId : Guid.NewGuid().ToString();
            if (!string.IsNullOrWhiteSpace(model.PublicationDate))
            {
                var dtPublication = DateTime.ParseExact(model.PublicationDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                saveInternalContentRequest.PublicationDate = dtPublication;
            }
            if (!string.IsNullOrWhiteSpace(model.EnactmentDate))
            {
                var dtEnactment = DateTime.ParseExact(model.EnactmentDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                saveInternalContentRequest.EnactmentDate = dtEnactment;
            }
            return saveInternalContentRequest;
        }

        /// <summary>
        /// Gets the name of the uploaded file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Return uploaded file name
        /// </returns>
        private static string GetUploadedFileName(string fileName)
        {
            return GetTextWithoutSpecialCharacter(Path.GetFileName(LI.Core.Text.IsoLatin1AccentFilter.RemoveAccents(fileName)));
        }
        
        /// <summary>
        /// Uploads the user file.
        /// </summary>
        /// <param name="saveInternalContentRequest">The save internal content request.</param>
        /// <param name="document">The document.</param>
        private void UploadUserFile(SaveInternalContentRequest saveInternalContentRequest, HttpPostedFileBase document)
        {
            if (!string.IsNullOrWhiteSpace(saveInternalContentRequest.UniqueId) && document != null && document.ContentLength > 0)
            {
                saveInternalContentRequest.IsFileUploaded = true;
                var data = GetBytes(document);
                var fileUploadRequest = new FileUploadRequest
                {
                    BasePath = AppSettingManager.OwnCloudPathForFileUpload,
                    UserName = AppSettingManager.OwnCloudUserNameForFileUpload,
                    Password = AppSettingManager.OwnCloudPasswordForFileUpload,
                    Data = data,
                    FileName = string.Concat(saveInternalContentRequest.UniqueId, Path.GetExtension(document.FileName)),
                };
                fileUploadRequest.Directories.AddRange(new List<string> { saveInternalContentRequest.CompanyId.ToString(CultureInfo.InvariantCulture), FileUploadBaseDirectory.Knowhow });
                try
                {
                    var uploadedLocation = FileUploader.Upload(fileUploadRequest);
                    if (!string.IsNullOrWhiteSpace(uploadedLocation))
                    {                        
                        saveInternalContentRequest.FileLocation = uploadedLocation;
                        saveInternalContentRequest.IsUploadedToBackEnd = true;
                        saveInternalContentRequest.UploadedFileName = GetUploadedFileName(document.FileName);
                    }
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Getting error while uploading  document([InternalContentId]:{0}) associated file uploading at base path {1} and directory {2} location. [Error-Message]:{3}", !string.IsNullOrWhiteSpace(saveInternalContentRequest.DocumentId) ? saveInternalContentRequest.DocumentId : "NOT_SET", fileUploadRequest.BasePath, string.Join(" > ", fileUploadRequest.Directories), ex.Message));
                    throw;
                }
            }
        }

        /// <summary>
        /// Removes the uploaded file.
        /// </summary>
        /// <param name="internalContentDetails">The internal content details.</param>
        /// <returns>
        /// Return status of remove uploaded file
        /// </returns>
        private bool RemoveUploadedFile(InternalContentDetail internalContentDetails)
        {
            var deleteInternalContentRequest = new DeleteInternalContentRequest { CompanyId = SessionManager.CompanyId ?? 0, UserId = SessionManager.UserId ?? 0, InternalContentId = internalContentDetails.Id};
            return InternalContentService.RemoveInternalContentAttachment(deleteInternalContentRequest);
        }

        /// <summary>
        /// Gets the bytes.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>Return document in bytes</returns>
        private static byte[] GetBytes(HttpPostedFileBase document)
        {
            byte[] data;
            using (var inputStream = document.InputStream)
            {
                if (!(inputStream is MemoryStream memoryStream))
                {
                    memoryStream = new MemoryStream();
                    inputStream.CopyTo(memoryStream);
                }
                data = memoryStream.ToArray();
            }
            return data;
        }

        /// <summary>
        /// Performs the file operation.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="existingInternalContentDetails">The existing internal content details.</param>
        /// <param name="saveInternalContentRequest">The save internal content request.</param>
        private void PerformFileOperation(InternalContentViewModel model, InternalContentDetail existingInternalContentDetails, SaveInternalContentRequest saveInternalContentRequest)
        {
            if (string.Equals(FileOperation.Upload, model.FileOperation, StringComparison.OrdinalIgnoreCase) && model.Document != null)
            {
                var removeUploadedFile = false;
                var isFileWasUploadedAlready = existingInternalContentDetails != null && existingInternalContentDetails.IsUploadedToBackEnd && !string.IsNullOrWhiteSpace(existingInternalContentDetails.FileLocation);
                if (isFileWasUploadedAlready)
                {
                    removeUploadedFile = RemoveUploadedFile(existingInternalContentDetails);
                }
                if (!isFileWasUploadedAlready || removeUploadedFile)
                {
                    UploadUserFile(saveInternalContentRequest, model.Document);
                }
            }
            else if (existingInternalContentDetails != null)
            {
                saveInternalContentRequest.IsFileUploaded = existingInternalContentDetails.IsFileUploaded;
                saveInternalContentRequest.FileLocation = existingInternalContentDetails.FileLocation;
                saveInternalContentRequest.IsUploadedToBackEnd = existingInternalContentDetails.IsUploadedToBackEnd;
                saveInternalContentRequest.UploadedFileName = existingInternalContentDetails.UploadedFileName;
            }
        }

        #endregion
    }
}