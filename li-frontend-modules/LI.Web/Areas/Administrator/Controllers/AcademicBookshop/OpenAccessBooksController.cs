using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel.AcademicBookshop;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.AcademicBookshop
{

    /// <summary>
    /// Open access books controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.AcademicEBookshopAdministrator, UserRole.PublisherShopAdministrator })]
    public class OpenAccessBooksController : BaseController
    {
        #region Member Variables

        /// <summary>
        /// The open access book service proxy
        /// </summary>
        private IOpenAccessBookServiceProxy _openAccessBookServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the open access book service.
        /// </summary>
        /// <value>
        /// The open access book service.
        /// </value>
        public IOpenAccessBookServiceProxy OpenAccessBookService
        {
            get { return _openAccessBookServiceProxy ?? (_openAccessBookServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IOpenAccessBookServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _openAccessBookServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for open access book list page.
        /// </summary>
        /// <returns>
        /// Returns the open access book list view.
        /// </returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns open access book list.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetOpenAccessBooks(int startOffset, string searchText)
        {
            var openAccessBookResponseViewModel = new OpenAccessBookResponseViewModel();
            var openAccessBookRequest = new OpenAccessBookRequest
            {
                StartOffset = startOffset,
                SearchText = searchText,
                UserId = SessionManager.UserId.Value,
                IsPublisherAdmin = SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.PublisherShopAdministrator)
            };
            var response = OpenAccessBookService.GetOpenAccessBooks(openAccessBookRequest);
            if (response.OpenAccessBooks.HasItem())
            {
                openAccessBookResponseViewModel.TotalResult = response.TotalResult;
                openAccessBookResponseViewModel.OpenAccessBooks = new List<OpenAccessBookViewModel>();
                foreach (var openAccessBook in response.OpenAccessBooks)
                {
                    var openAccessBookViewModel = Mapper.Map<OpenAccessBook, OpenAccessBookViewModel>(openAccessBook);
                    var book = AccessTypeOptions.FirstOrDefault(x => x.Value.Equals(openAccessBook.AccessType, StringComparison.OrdinalIgnoreCase));
                    if (book != null)
                    {
                        openAccessBookViewModel.AccessTypeText = book.Text;
                    }
                    openAccessBookResponseViewModel.OpenAccessBooks.Add(openAccessBookViewModel);
                }
            }
            return Json(openAccessBookResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Loads the delete open access book lightbox.
        /// </summary>
        /// <param name="deleteOpenAccessBookViewModel">The delete open access book view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteOpenAccessBook(DeleteOpenAccessBookViewModel deleteOpenAccessBookViewModel)
        {
            return PartialView(PartialViewPath.AdministratorDeleteOpenAccessBook, deleteOpenAccessBookViewModel);
        }

        /// <summary>
        /// Deletes the open access book.
        /// </summary>
        /// <param name="deleteOpenAccessBookViewModel">The delete open access book view model.</param>
        /// <returns>
        /// Returns success if delete operation performed successfully; otherwise bad request
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteOpenAccessBook(DeleteOpenAccessBookViewModel deleteOpenAccessBookViewModel)
        {
            ActionResult result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            if (deleteOpenAccessBookViewModel.OpenAccessBookId > 0 && SessionManager.UserId.HasValue)
            {
                var openAccessBookDeleteRequest = new OpenAccessBookDeleteRequest
                {
                    Id = deleteOpenAccessBookViewModel.OpenAccessBookId,
                    UserId = SessionManager.UserId.Value,
                    IsPublisherAdmin = SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.PublisherShopAdministrator)
                };
                var response = OpenAccessBookService.DeleteOpenAccessBook(openAccessBookDeleteRequest);
                if (response.IsEqualWithoutCase(ResponseStatus.Success))
                {
                    result = Json(LightBoxResult.GetResult(true, true, true), ContentType.ApplicationJson, Encoding.UTF8);
                }                
                else if (response.IsEqualWithoutCase(ResponseStatus.NotFound) || response.IsEqualWithoutCase(ResponseStatus.Invalid))
                {
                    deleteOpenAccessBookViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidRequestMessage };
                    result = PartialView(PartialViewPath.AdministratorDeleteOpenAccessBook, deleteOpenAccessBookViewModel);
                }
            }
            return result;
        }

        /// <summary>
        /// Loads the add open access book lightbox.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        public ActionResult LoadAddOpenAccessBook()
        {
            var addOpenAccessBookViewModel = new AddOpenAccessBookViewModel();
            addOpenAccessBookViewModel.AccessTypeList.AddRange(AccessTypeOptions);
            return PartialView(PartialViewPath.AdministratorAddOpenAccessBook, addOpenAccessBookViewModel);
        }

        /// <summary>
        /// Saves the open access book.
        /// </summary>
        /// <param name="addOpenAccessBookViewModel">The open access book view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveOpenAccessBook(AddOpenAccessBookViewModel addOpenAccessBookViewModel)
        {
            ActionResult result;
            if (ModelState.IsValid && SessionManager.UserId.HasValue && addOpenAccessBookViewModel != null)
            {
                var saveRequest = new SaveOpenAccessBookRequest
                {
                    Isbn = addOpenAccessBookViewModel.Isbn,
                    AccessType = AccessTypeOptions.Any(x => x.Value.Equals(addOpenAccessBookViewModel.AccessType, StringComparison.OrdinalIgnoreCase)) ? addOpenAccessBookViewModel.AccessType : OpenAccessType.All,
                    UserId = SessionManager.UserId.Value,
                    IsPublisherAdmin = SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.PublisherShopAdministrator)
                };
                var response = OpenAccessBookService.SaveOpenAccessBook(saveRequest);
                if (response.IsEqualWithoutCase(ResponseStatus.Success))
                {
                    result = Json(LightBoxResult.GetResult(true, true, true), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else if (response.IsEqualWithoutCase(ResponseStatus.AlreadyExist))
                {
                    addOpenAccessBookViewModel.AccessTypeList.AddRange(AccessTypeOptions);
                    addOpenAccessBookViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Warning, Message = TextResources.AdminOpenAccessBookAlreadyAddedMessage };
                    result = PartialView(PartialViewPath.AdministratorAddOpenAccessBook, addOpenAccessBookViewModel);
                }
                else if (response.IsEqualWithoutCase(ResponseStatus.Invalid))
                {
                    addOpenAccessBookViewModel.AccessTypeList.AddRange(AccessTypeOptions);
                    addOpenAccessBookViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidISBNNumberMessage };
                    result = PartialView(PartialViewPath.AdministratorAddOpenAccessBook, addOpenAccessBookViewModel);
                }
                else
                {
                    result = Json(LightBoxResult.GetResult(false, false, false));
                }
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false));
            }

            return result;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the access type options.
        /// </summary>
        /// <value>
        /// The access type options.
        /// </value>
        private static ICollection<SelectListItem> AccessTypeOptions => new List<SelectListItem>
                {
                    new SelectListItem {Text = TextResources.All, Value = OpenAccessType.All},
                    new SelectListItem {Text = TextResources.AccessTypeStudent, Value = OpenAccessType.Student},
                    new SelectListItem {Text = TextResources.AccessTypeEmployee, Value = OpenAccessType.Employee},
                    new SelectListItem {Text = TextResources.AccessTypeTeacher, Value = OpenAccessType.Teacher}
                };

        #endregion
    }

}