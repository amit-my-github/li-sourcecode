using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Validators;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Publisher sso setting controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class PublisherSsoSettingController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The publisher sso service proxy
        /// </summary>
        private IPublisherSsoServiceProxy _publisherSsoServiceProxy;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The saml management service proxy
        /// </summary>
        private ISsoSamlManagementServiceProxy _samlManagementServiceProxy;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The publisher sso validator
        /// </summary>
        private IPublisherSsoValidator _publisherSsoValidator;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publisher sso service proxy.
        /// </summary>
        /// <value>
        /// The publisher sso service proxy.
        /// </value>
        public IPublisherSsoServiceProxy PublisherSsoServiceProxy
        {
            get
            {
                return _publisherSsoServiceProxy ?? (_publisherSsoServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherSsoServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _publisherSsoServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get
            {
                return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the sso saml management service proxy.
        /// </summary>
        /// <value>
        /// The sso saml management service proxy.
        /// </value>
        public ISsoSamlManagementServiceProxy SsoSamlManagementServiceProxy
        {
            get
            {
                return _samlManagementServiceProxy ?? (_samlManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISsoSamlManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _samlManagementServiceProxy = value; }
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
        /// Gets or sets the publisher sso validator.
        /// </summary>
        /// <value>
        /// The publisher sso validator.
        /// </value>
        public IPublisherSsoValidator PublisherSsoValidator
        {
            get { return _publisherSsoValidator ?? (_publisherSsoValidator = new PublisherSsoValidator()); }
            set { _publisherSsoValidator = value; }
        }


        #endregion

        #region Actions

        /// <summary>
        /// Indexes the specified identifier.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <returns>
        /// Returns publisher sso details
        /// </returns>
        public ActionResult Index(int id)
        {
            if (id > 0)
            {
                var publisherSso = new CompanyPublisherSsoResponseViewModel { CompanyId = id, CompanyName = CompanyManagementService.GetCompanyName(id), PublisherSsoResponses = PublisherSsoServiceProxy.GetSso(id) };
                return View(publisherSso);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Save the publisher sso details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="savePublisherSsoRequest">The save publisher sso view model.</param>
        /// <returns>
        /// Returns response as success if save operation performed successfully; otherwise bad request
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(int id, SavePublisherSsoRequestViewModel savePublisherSsoRequest)
        {
            string response;
            if (ModelState.IsValid)
            {
                if (savePublisherSsoRequest != null && id > 0)
                {
                    var publisherSsoRequestViewModel = new SavePublisherSsoRequestViewModel { CompanyId = id, SsoIdsToDelete = savePublisherSsoRequest.SsoIdsToDelete, PublisherSsoDetails = savePublisherSsoRequest.PublisherSsoDetails };
                    var samlDetailViewModel = Mapper.Map<SavePublisherSsoRequestViewModel, SavePublisherSsoRequest>(publisherSsoRequestViewModel);
                    response = PublisherSsoServiceProxy.Save(samlDetailViewModel);
                }
                else
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                response = TextResources.InvalidData;
            }
            return Json(response);
        }

        /// <summary>
        /// Loads the saml parameter detail.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns saml details of selected sso
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadSamlParameterDetail(int id, long ssoId)
        {
            if (id > 0 && ssoId > 0)
            {
                var companySsoSamlDetails = SsoSamlManagementServiceProxy.GetSsoSaml(id, ssoId);
                var samlDetailViewModel = Mapper.Map<ICollection<CompanySsoSamlData>, ICollection<CompanySsoSamlDataViewModel>>(companySsoSamlDetails);
                return PartialView(PartialViewPath.AdministratorCompanySsoSaml, samlDetailViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the sso saml details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="saveSsoSamlRequest">The save sso saml details.</param>
        /// <returns>
        /// Returns response as success if save operation performed successfully; otherwise bad request
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveSsoSamlDetails(int id, SaveSsoSamlRequestViewModel saveSsoSamlRequest)
        {
            string response;
            if (ModelState.IsValid)
            {
                if (saveSsoSamlRequest != null && id > 0 && saveSsoSamlRequest.SsoSamlDetails.Count > 0 && saveSsoSamlRequest.SsoId > 0)
                {
                    saveSsoSamlRequest.CompanyId = id;
                    var samlDetail = Mapper.Map<SaveSsoSamlRequestViewModel, SaveSsoSamlRequest>(saveSsoSamlRequest);
                    response = SsoSamlManagementServiceProxy.Save(samlDetail);
                }
                else
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                response = TextResources.InvalidData;
            }
            return Json(response);
        }

        /// <summary>
        /// Gets the default sso saml.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns default saml data.
        /// </returns>
        [HttpGet]
        public ActionResult GetDefaultSsoSaml(long ssoId)
        {
            if (ssoId > 0)
            {
                var response = SsoSamlManagementServiceProxy.GetSsoSamlBySsoId(ssoId);
                return Json(response, JsonRequestBehavior.AllowGet);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Validates the saml value.
        /// </summary>
        /// <param name="samlParameterValue">The saml parameter value.</param>
        /// <returns>
        /// Returns response as ture when saml value is valid otherwise false.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ValidateSamlValue(string samlParameterValue)
        {
            var response = PublisherSsoValidator.IsValidSamlParameterValue(samlParameterValue);
            return Json(response);
        }

        /// <summary>
        /// Gets the subscription details.
        /// </summary>
        /// <returns>
        /// Returns sso subscription details
        /// </returns>
        public ActionResult GetSubscriptionDetails(int id, long ssoId)
        {
            var ssoSubscriptionViewModel = new SsoSubscriptionViewModel();
            try
            {
                ssoSubscriptionViewModel.SsoSubscriptionDetails = PublisherSsoServiceProxy.GetSubscriptionDetails(id, ssoId);
                foreach (var subscription in ssoSubscriptionViewModel.SsoSubscriptionDetails)
                {
                    subscription.Name = string.Equals(subscription.Name, subscription.DisplayCode, StringComparison.Ordinal) ? subscription.Name : subscription.DisplayCode + "-" + subscription.Name;
                }
                ssoSubscriptionViewModel.SsoSubscriptionDetails = ssoSubscriptionViewModel.SsoSubscriptionDetails.OrderBy(x => x.Name).ThenBy(x => x.Code).ToList();
            }
            catch (HttpException ex)
            {
                var errorId = LoggingManager.AddErrorId(ex);
                LogManager.LogException(ex, ControllerContext.HttpContext);
                ssoSubscriptionViewModel.ErrorMessage = TextResources.AdministratorCompanyPublisherSsoSubscriptionErrorMessage + TextResources.ErrorId + ":" + " " + errorId + TextResources.Timestamp + ":" + " " + CultureManager.GetLongDateTime(DateTime.Now);
            }
            return PartialView(PartialViewPath.AdministratorSsoSubscription, ssoSubscriptionViewModel);
        }

        #endregion

    }
}