using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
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
using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Controllers.AcademicBookshop
{
    /// <summary>
    /// Checkout Controller Class
    /// </summary>
    [AcademicBookshopAuthorization]
    public class CheckoutController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The basket service proxy
        /// </summary>
        private IBasketServiceProxy _basketServiceProxy;

        /// <summary>
        /// The bank provider service proxy
        /// </summary>
        private IBankProviderServiceProxy _bankProviderServiceProxy;

        /// <summary>
        /// The order management service proxy
        /// </summary>
        private IOrderManagementServiceProxy _orderManagementServiceProxy;

        /// <summary>
        /// The checkout service proxy
        /// </summary>
        private ICheckoutServiceProxy _checkoutServiceProxy;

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

        /// <summary>
        /// Gets or sets the bank provider service proxy.
        /// </summary>
        /// <value>
        /// The bank provider service proxy.
        /// </value>
        public IBankProviderServiceProxy BankProviderServiceProxy
        {
            get
            {
                return _bankProviderServiceProxy ?? (_bankProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBankProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _bankProviderServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the order management service proxy.
        /// </summary>
        /// <value>
        /// The order management service proxy.
        /// </value>
        public IOrderManagementServiceProxy OrderManagementServiceProxy
        {
            get
            {
                return _orderManagementServiceProxy ?? (_orderManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IOrderManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _orderManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the checkout service proxy.
        /// </summary>
        /// <value>
        /// The checkout service proxy.
        /// </value>
        public ICheckoutServiceProxy CheckoutServiceProxy
        {
            get
            {
                return _checkoutServiceProxy ?? (_checkoutServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICheckoutServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _checkoutServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Loads the checkout page.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>Returns the view</returns>
        [HttpGet]
        public ActionResult Index(string token)
        {
            var checkoutViewModel = new CheckoutViewModel();
            if (TempData[GeneralTempDataKeyName.CheckoutPageToken] == null || token != TempData[GeneralTempDataKeyName.CheckoutPageToken].ToString())
            {
                checkoutViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel {MessageType = MessageType.Error, Message = TextResources.CheckoutPageTokenExpiredMessage};
                return View(checkoutViewModel);
            }
            checkoutViewModel.Banks.Add(new BankViewModel { Code = string.Empty, Name = TextResources.CheckoutBankSelectionAlternativeText });
            var banks = BankProviderServiceProxy.GetBanks(SessionManager.UserId ?? 0);
            if (banks.HasItem())
            {
                checkoutViewModel.Banks.AddRange(Mapper.Map<ICollection<Bank>, ICollection<BankViewModel>>(banks));
            }
            SessionManager.CheckoutSessionTimeout = DateTime.Now;
            return View(checkoutViewModel);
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
            var checkoutViewModel = new CheckoutViewModel();
            var response = BasketServiceProxy.GetBasket(SessionManager.UserId ?? 0);
            if (response != null)
            {
                checkoutViewModel = Mapper.Map<BookshopBasket, CheckoutViewModel>(response);
            }
            return Json(checkoutViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Pays the order.
        /// </summary>
        /// <param name="bankCode">The bank code.</param>
        /// <param name="isUserConsent">if set to <c>true</c> is user consent.</param>
        /// <returns>Returns the payment response view model.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult PayOrder(string bankCode, bool isUserConsent)
        {
            var paymentResponseViewModel = new PaymentResponseViewModel { Status = OperationStatus.InvalidRequest };
            if (!string.IsNullOrWhiteSpace(bankCode))
            {
                if (isUserConsent)
                {
                    var dateDiff = DateTime.Now - SessionManager.CheckoutSessionTimeout;
                    if (dateDiff.TotalMinutes < IntershopActivity.SessionTimeoutAfterMinute)
                    {
                        var response = OrderManagementServiceProxy.PayOrder(new OrderPaymentRequest { UserId = SessionManager.UserId ?? 0, BankCode = bankCode });
                        if (response != null)
                        {
                            paymentResponseViewModel.Status = response.Status;
                            paymentResponseViewModel.ProviderRedirectUrl = response.ProviderRedirectUrl;
                        }
                    }
                    else
                    {
                        paymentResponseViewModel.Status = OperationStatus.SessionTimeout;
                    }
                }
                else
                {
                    paymentResponseViewModel.Status = OperationStatus.NoUserConsent;
                }
            }
            return Json(paymentResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the checkout token.
        /// </summary>
        /// <returns>Returns the checkout token.</returns>
        [HttpGet]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public ActionResult GetCheckoutToken()
        {
            var token = Guid.NewGuid().ToString();
            TempData[GeneralTempDataKeyName.CheckoutPageToken] = token;
            CheckoutServiceProxy.LogCheckoutDetails(SessionManager.UserId ?? 0);
            return Json(token, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}