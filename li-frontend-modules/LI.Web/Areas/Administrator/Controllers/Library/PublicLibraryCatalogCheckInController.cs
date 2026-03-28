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
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Public library catalog check in controller class
    /// </summary>
    /// <seealso cref="PublicLibraryCatalogCheckInController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LibraryCatalogPublicPageAdministrator })]
    public class PublicLibraryCatalogCheckInController : BaseController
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
            var model = new LibraryCatalogCheckInViewModel();
            ViewBag.PublicLibraryCatalogAdmin = true;
            return View(model);
        }

        /// <summary>
        /// Indexes the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>Returns the view model with search result.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult Index(LibraryCatalogCheckInViewModel model)
        {
            if (model != null && ModelState.IsValid)
            {
                ViewBag.PublicLibraryCatalogAdmin = true;
                var searchDetail = LibraryCatalogServiceProxy.SearchBookInformation(model.BookCode, SessionManager.CompanyId ?? 0);
                if (searchDetail != null)
                {
                    var materialValue = AppSettingManager.LibraryCatalogMaterialValuesToDisableCheckInCheckout;
                    var placeValue = AppSettingManager.LibraryCatalogPlaceValuesToDisableCheckInCheckout;
                    if ((searchDetail.Material != null && !string.IsNullOrWhiteSpace(materialValue) && materialValue.Split(new[] { '#' }, System.StringSplitOptions.RemoveEmptyEntries).ContainsWithoutCase(searchDetail.Material)) || (searchDetail.Place != null && !string.IsNullOrWhiteSpace(placeValue) && placeValue.Split(new[] { '#' }, System.StringSplitOptions.RemoveEmptyEntries).ContainsWithoutCase(searchDetail.Place.Trim())))
                    {
                        ModelState.AddModelError("NotAllowed", TextResources.AdministratorCatalogNotAllowedToCheckInMessage);
                        model.LibraryCatalogInformation = null;
                        return View(model);
                    }
                    if (searchDetail.BorrowedByUserId == null)
                    {
                        ModelState.AddModelError("Already Given", TextResources.AdministratorCatalogCheckInAlreadyGiven);
                        model.LibraryCatalogInformation = null;
                        return View("Index", model);
                    }
                    model.LibraryCatalogInformation = searchDetail;
                }
                else
                {
                    ModelState.AddModelError("NotFound", TextResources.AdministratorCatalogCheckoutNotAvailable);
                    model.LibraryCatalogInformation = null;
                    return View("Index", model);
                }
            }
            return View("Index", model);
        }

        /// <summary>
        /// Updates the check in status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="bookCode">The book code.</param>
        /// <returns>Returns status</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCheckInStatus(long id, string bookCode)
        {
            if (id > 0 && !string.IsNullOrWhiteSpace(bookCode))
            {
                var searchDetail = LibraryCatalogServiceProxy.SearchBookInformation(bookCode, SessionManager.CompanyId ?? 0);
                if (searchDetail?.BorrowedByUserId != null)
                {
                    var checkInRequest = new LibraryCatalogCheckInCheckoutRequest { LibraryCatalogInformationId = id, Action = LibraryCatalogBorrowAction.CheckIn, CurrentUserId = SessionManager.UserId ?? 0, CompanyId = SessionManager.CompanyId ?? 0 };
                    LibraryCatalogServiceProxy.CheckInCheckout(checkInRequest);
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the catalog check in confirmation.
        /// </summary>
        /// <param name="checkInConfirmationViewModel">The check in confirmation view model.</param>
        /// <returns>Returns partial view for check in confirmation</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadCatalogCheckInConfirmation(CheckInConfirmationViewModel checkInConfirmationViewModel)
        {
            return PartialView(PartialViewPath.CheckInConfirmation, checkInConfirmationViewModel);
        }
    }
}