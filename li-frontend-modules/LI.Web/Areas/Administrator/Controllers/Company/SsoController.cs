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
using LI.Web.Core.Resources;
using LI.Web.Core.Validators;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;
using ResponseStatus = LI.Core.Common.Constants.ResponseStatus;

namespace LI.Web.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Sso controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SsoAdministrator })]
    public class SsoController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The customer sso service proxy
        /// </summary>
        private ICompanySsoServiceProxy _companySsoService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the customer sso service.
        /// </summary>
        /// <value>
        /// The customer sso service.
        /// </value>
        public ICompanySsoServiceProxy CompanySsoService
        {
            get
            {
                return _companySsoService ?? (_companySsoService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanySsoServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companySsoService = value; }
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
        /// Gets the password generation options.
        /// </summary>
        /// <value>
        /// The password generation options.
        /// </value>
        public static Dictionary<string, string> PasswordGenerationOptions
        {
            get
            {
                return new Dictionary<string, string>
                {
                    {string.Empty, TextResources.AdminCompanySsoPasswordGenerationNo},
                    {SsoPasswordGenerationOptions.Company, TextResources.Company},
                    {SsoPasswordGenerationOptions.User, TextResources.User}
                };
            }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes the specified company identifier.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <returns>Returns company sso details in page</returns>
        [HttpGet]
        public ActionResult Index(int id)
        {
            var response = CompanySsoService.GetCompanySso(id);
            var companySsoDetailViewModel = Mapper.Map<CompanySso, CompanySsoDetailViewModel>(response) ?? new CompanySsoDetailViewModel { IsNewRecord = true };
            companySsoDetailViewModel.CompanyName = CompanyManagementService.GetCompanyName(id);
            companySsoDetailViewModel.CompanyId = id;
            companySsoDetailViewModel.PasswordGenerationOptions = PasswordGenerationOptions;
            companySsoDetailViewModel.CompanySsoConfiguration = Mapper.Map<CustomerSsoConfiguration, CompanySsoConfigurationViewModel>(response.CustomerSsoConfiguration) ?? new CompanySsoConfigurationViewModel();
            companySsoDetailViewModel.CompanySsoConfiguration.CustomerSsoSetups = response.CustomerSsoConfiguration.CustomerSsoSetups.Select(p => new CustomerSsoSetup() { Id = p.Key, Name = p.Value }).ToList();
            return View(companySsoDetailViewModel);
        }

        /// <summary>
        /// Saves the specified save company sso view model.
        /// </summary>
        /// <param name="saveCompanySsoViewModel">The save company sso view model.</param>
        /// <returns>
        /// Returns status as success if company sso successfully saved in db
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(SaveCompanySsoViewModel saveCompanySsoViewModel)
        {
            if (ModelState.IsValid && saveCompanySsoViewModel != null)
            {
                var response = string.Empty;
                if (!CompanySsoValidator.IsValidIpAddress(saveCompanySsoViewModel.CompanyIps))
                {
                    response = TextResources.AdminCompanySsoInvalidIpAddressMessage;
                }
                if (!CompanySsoValidator.IsValidEmailSuffix(saveCompanySsoViewModel.CompanyEmailSuffixes))
                {
                    response = TextResources.AdminCompanySsoInvalidEmailSuffixMessage;
                }
                if (string.IsNullOrWhiteSpace(response))
                {
                    var companySsoData = Mapper.Map<SaveCompanySsoViewModel, CompanySso>(saveCompanySsoViewModel);
                    companySsoData.LoggedInUserId = SessionManager.UserId;
                    companySsoData.CustomerSsoConfiguration = Mapper.Map<CompanySsoConfigurationViewModel, CustomerSsoConfiguration>(saveCompanySsoViewModel.CustomerSsoConfiguration);
                    if (string.IsNullOrWhiteSpace(saveCompanySsoViewModel.SsoPasswordGeneration))
                    {
                        companySsoData.SsoPasswordGeneration = null;
                    }
                    response = CompanySsoService.Save(companySsoData);
                    if (response.Equals(ResponseStatus.EmailSuffixAlreadyExists))
                    {
                        response = TextResources.AdminCompanySsoEmailSuffixAlreadyUsedMessage;
                    }
                    else if (response.Equals(ResponseStatus.IpAlreadyExists))
                    {
                        response = TextResources.AdminCompanySsoIpAddressAlreadyUsedMessage;
                    }
                    else if (response.Equals(ResponseStatus.CompanyCodeAlreadyExists))
                    {
                        response = TextResources.AdminCompanySsoCompanyCodeAlreadyUsedMessage;
                    }
                    else if (response.Equals(ResponseStatus.UrlCodeAlreadyExists))
                    {
                        response = TextResources.AdminCompanySsoUrlCodeAlreadyUsedMessage;
                    }
                    else if (response.Equals(ResponseStatus.Success))
                    {
                        response = TextResources.AdminCompanySsoSuccessfullySavedMessage;
                    }
                }
                return Json(new { response });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Determines whether is email suffix exists the specified for customer email suffixes.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <returns>
        /// Returns status as true if email suffix is exists else false
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IsEmailSuffixExists(CompanyEmailSuffix emailSuffix)
        {
            if (emailSuffix != null)
            {
                var response = CompanySsoService.IsEmailSuffixExists(emailSuffix);
                return Json(new { response });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Determines whether is ip address exists for the specified customer ips.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>
        /// Returns status as true if ip address is exists else false
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IsIpAddressExists(CompanyIp companyIp)
        {
            if (companyIp != null)
            {
                var response = CompanySsoService.IsIpAddressExists(companyIp);
                return Json(new { response });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Generates the sso company code.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GenerateSsoCompanyCode()
        {
            bool isExist;
            var companySsoDetails = new CompanySsoDetails();
            do
            {
                companySsoDetails.CompanyCode = Guid.NewGuid().ToString("n").Substring(0, 20);
                companySsoDetails.CompanyId = SessionManager.CompanyId ?? 0;
                isExist = CompanySsoService.IsCompanyCodeExists(companySsoDetails);
            } while (isExist);
            return Json(companySsoDetails.CompanyCode, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

    }
}