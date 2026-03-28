using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Library;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Library;
using LI.Web.Areas.Administrator.ViewModel.Library;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Public library catalog check out controller class
    /// </summary>
    /// <seealso cref="PublicLibraryCatalogCheckOutController" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LibraryCatalogPublicPageAdministrator })]
    public class PublicLibraryCatalogCheckOutController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The library catalog service proxy
        /// </summary>
        private ILibraryCatalogServiceProxy _libraryCatalogServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the library catalog service proxy.
        /// </summary>
        /// <value>
        /// The library catalog service proxy.
        /// </value>
        public ILibraryCatalogServiceProxy LibraryCatalogServiceProxy
        {
            get { return _libraryCatalogServiceProxy ?? (_libraryCatalogServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryCatalogServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _libraryCatalogServiceProxy = value; }
        }

        #endregion

        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <returns>
        /// Returns the View
        /// </returns>
        [HttpGet]
        public ActionResult Index()
        {
            var model = new LibraryCatalogCheckoutViewModel();
            ViewBag.PublicLibraryCatalogAdmin = true;
            return View(model);
        }

        /// <summary>
        /// Indexes the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="submit">The submit.</param>
        /// <returns>Return the checkout model.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult Index(LibraryCatalogCheckoutViewModel model, string submit)
        {
            ViewBag.PublicLibraryCatalogAdmin = true;
            if (model != null && ModelState.IsValid)
            {
                var searchDetail = LibraryCatalogServiceProxy.SearchBookInformation(model.BookCode, SessionManager.CompanyId ?? 0);
                if (!string.IsNullOrWhiteSpace(submit) && submit.Equals(TextResources.AdministratorCatalogCheckoutSearch))
                {
                    if (searchDetail != null)
                    {
                        var materialValue = AppSettingManager.LibraryCatalogMaterialValuesToDisableCheckInCheckout;
                        var placeValue = AppSettingManager.LibraryCatalogPlaceValuesToDisableCheckInCheckout;
                        if ((searchDetail.Material != null && !string.IsNullOrWhiteSpace(materialValue) && materialValue.Split(new[] { '#' }, System.StringSplitOptions.RemoveEmptyEntries).ContainsWithoutCase(searchDetail.Material)) || (searchDetail.Place != null && !string.IsNullOrWhiteSpace(placeValue) && placeValue.Split(new[] { '#' }, System.StringSplitOptions.RemoveEmptyEntries).ContainsWithoutCase(searchDetail.Place.Trim())))
                        {
                            ModelState.AddModelError("NotAllowed", TextResources.AdministratorCatalogNotAllowedToCheckOutMessage);
                            model.LibraryCatalogInformation = null;
                            return View(model);
                        }
                        if (searchDetail.BorrowedByUserId != null)
                        {
                            ModelState.AddModelError("Already Taken", TextResources.AdministratorCatalogCheckoutAlreadyTaken);
                            model.LibraryCatalogInformation = null;
                            return View(model);
                        }
                        model.LibraryCatalogInformation = searchDetail;
                    }
                    else
                    {
                        ModelState.AddModelError("NotFound", TextResources.AdministratorCatalogCheckoutNotAvailable);
                        model.LibraryCatalogInformation = null;
                        return View(model);
                    }
                }
                else
                {
                    if (searchDetail != null)
                    {
                        if (searchDetail.BorrowedByUserId != null)
                        {
                            ModelState.AddModelError("Already Taken", TextResources.AdministratorCatalogCheckoutAlreadyTaken);
                            model.LibraryCatalogInformation = null;
                            return View(model);
                        }
                        model.LibraryCatalogInformation = searchDetail;
                    }
                    else
                    {
                        ModelState.AddModelError("NotFound", TextResources.AdministratorCatalogCheckoutNotAvailable);
                        model.LibraryCatalogInformation = null;
                        return View(model);
                    }
                    if (model.UserId == null)
                    {
                        ModelState.AddModelError("User", TextResources.AdministratorCatalogCheckoutSelectUser);
                        return View(model);
                    }
                    var request = new LibraryCatalogCheckInCheckoutRequest { UserId = model.UserId ?? 0, LibraryCatalogInformationId = model.LibraryCatalogInformation.Id, Action = LibraryCatalogBorrowAction.Checkout, CurrentUserId = SessionManager.UserId ?? 0, CompanyId = SessionManager.CompanyId ?? 0 };
                    LibraryCatalogServiceProxy.CheckInCheckout(request);
                    var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdministratorCatalogCheckoutSuccess };
                    model.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                }
            }
            return View(model);
        }

        /// <summary>
        /// Automatics the complete user catalog list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return auto complete user list</returns>
        [HttpGet]
        public ActionResult AutoCompleteUserCatalogList(string query)
        {
            var autoCompleteUserList = LibraryCatalogServiceProxy.GetUserAutoCompleteListForCatalog(query, SessionManager.CompanyId ?? 0).ToList();
            var userList = new List<AutoCompleteUser>();
            if (autoCompleteUserList.HasItem())
            {
                userList.AddRange(autoCompleteUserList.Select(items => new AutoCompleteUser
                {
                    Data = items.UserId,
                    Value = items.UserName
                }));
            }
            var result = new AutoCompleteUserResults
            {
                Query = query,
                Suggestions = userList
            };
            return new JsonNetActionResult(result);
        }
    }
}