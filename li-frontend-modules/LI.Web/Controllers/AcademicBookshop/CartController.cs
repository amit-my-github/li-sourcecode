using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using LI.Web.ViewModel.AcademicBookshop;
using StructureMap;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.AcademicBookshop
{
    /// <summary>
    /// Cart Controller Class
    /// </summary>
    [AcademicBookshopAuthorization]
    public class CartController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The basket service proxy
        /// </summary>
        private IBasketServiceProxy _basketServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the basket service proxy.
        /// </summary>
        /// <value>
        /// The basket service proxy.
        /// </value>
        public IBasketServiceProxy BasketServiceProxy
        {
            get
            {
                return _basketServiceProxy ?? (_basketServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBasketServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _basketServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Loads shopping cart page.
        /// </summary>
        /// <returns>Returns the view.</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index()
        {
            return View(new BasketViewModel());
        }

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <returns>Returns the basket.</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public ActionResult GetBasket()
        {
            var basketViewModel = new BasketViewModel();
            var response = BasketServiceProxy.GetBasket(SessionManager.UserId ?? 0);
            if (response != null)
            {
                basketViewModel = Mapper.Map<BookshopBasket, BasketViewModel>(response);
            }
            return Json(basketViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Removes the product.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult RemoveProduct(string id)
        {
            var status = BasketServiceProxy.RemoveProduct(new DeleteBasketItemRequest { UserId = SessionManager.UserId ?? 0, ProductId = id });
            return Json(status, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the email verification status.
        /// </summary>
        /// <returns>Returns the email verification status.</returns>
        [HttpGet]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public ActionResult GetEmailVerificationStatus()
        {
            var isNonVerifiedEmailAddress = CommonFunction.IsNonVerifiedEmailAddress;
            return Json(isNonVerifiedEmailAddress, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Loads the user email verification.
        /// </summary>
        /// <returns>Returns the user email verification partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadUserEmailVerification()
        {
            var bookshopUserEmailVerificationViewModel = new BookshopUserEmailVerificationViewModel
            {
                Status = BookshopResponseStatus.UserEmailNotVerified,
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.BookshopUserEmailVerificationMessage }
            };
            return PartialView(PartialViewPath.BookshopUserEmailVerification, bookshopUserEmailVerificationViewModel);
        }


        /// <summary>
        /// Gets the basket item count.
        /// </summary>
        /// <param name="reset">if set to true then update basket item count</param>
        /// <returns>
        /// Returns basket item count
        /// </returns>
        [HttpGet]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public ActionResult GetBasketItemCount(bool reset)
        {
            return Json(CommonFunction.GetBasketItemCount(reset), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }


        #endregion
    }
}