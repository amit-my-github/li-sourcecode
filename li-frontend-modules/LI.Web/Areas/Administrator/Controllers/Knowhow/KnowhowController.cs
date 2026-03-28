using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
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

namespace LI.Web.Areas.Administrator.Controllers.Knowhow
{
    /// <summary>
    /// Knowhow controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class KnowhowController : BaseController
    {
        #region Member variables


        /// <summary>
        /// The knowhow management service
        /// </summary>
        private IKnowhowManagementServiceProxy _knowhowManagementService;
        
        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties


        /// <summary>
        /// Gets or sets the knowhow management service.
        /// </summary>
        /// <value>
        /// The knowhow management service.
        /// </value>
        public IKnowhowManagementServiceProxy KnowhowManagementService
        {
            get { return _knowhowManagementService ?? (_knowhowManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IKnowhowManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode})); }
            set { _knowhowManagementService = value; }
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
                return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _companyManagementService = value; }
        }
        #endregion

        #region Actions

        /// <summary>
        /// Indexes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isSendMailMode">indicate whether mail send or not.</param>
        /// <returns></returns>
        public ActionResult Index(int id, bool? isSendMailMode)
        {
            ActionResult knowhowResult;
            if (id > 0)
            {
                var knowhowViewModel = new KnowhowViewModel
                {
                    CompanyId = id,
                    CompanyName = CompanyManagementService.GetCompanyNameById(id)
                };
                var responseResult = KnowhowManagementService.GetKnowhowDetailsByCompanyId(id);
                if (responseResult != null && !string.Equals(responseResult.Status, ResponseStatus.Invalid, StringComparison.OrdinalIgnoreCase))
                {
                    if (responseResult.KnowhowCustomerDetails != null)
                    {
                        knowhowViewModel.Name = responseResult.KnowhowCustomerDetails.ContactPersonName;
                        knowhowViewModel.Email = responseResult.KnowhowCustomerDetails.ContactPersonEmail;
                        knowhowViewModel.Telephone = responseResult.KnowhowCustomerDetails.ContactPersonTelephone;
                        knowhowViewModel.TechnicalPersonName = responseResult.KnowhowCustomerDetails.TechnicalPersonName;
                        knowhowViewModel.TechnicalPersonEmail = responseResult.KnowhowCustomerDetails.TechnicalPersonEmail;
                        knowhowViewModel.TechnicalPersonTelephone = responseResult.KnowhowCustomerDetails.TechnicalPersonTelephone;
                        knowhowViewModel.SyncProgramDownloadPath = responseResult.KnowhowCustomerDetails.SyncProgramDownloadPath;
                        knowhowViewModel.CustomerId = responseResult.KnowhowCustomerDetails.Id;
                        knowhowViewModel.IsNewKnowhowCustomer = responseResult.KnowhowCustomerDetails.IsNewKnowhowCustomer;
                        if (responseResult.SyncProgramRegistrationCodeId.HasValue)
                        {
                            knowhowViewModel.RegistrationCodeId = responseResult.SyncProgramRegistrationCodeId.Value;
                        }

                    }
                    if (responseResult.SyncProgramRegistrationList != null && responseResult.SyncProgramRegistrationList.Count > 0)
                    {
                        knowhowViewModel.RegistrationCodes = responseResult.SyncProgramRegistrationList;
                    }
                    knowhowViewModel.CompanyId = id;
                    if (responseResult.KnowhowCustomerIntegrationList != null && responseResult.KnowhowCustomerIntegrationList.Count > 0)
                    {
                        knowhowViewModel.IntegrationItems = Mapper.Map<ICollection<KnowhowCustomerIntegrationData>, ICollection<KnowhowCustomerIntegrationDataViewModel>>(responseResult.KnowhowCustomerIntegrationList);
                    }
                    if (responseResult.KnowhowLibrarySystemList != null && responseResult.KnowhowLibrarySystemList.Count > 0)
                    {
                        if (knowhowViewModel.LibraryItems == null)
                        {
                            knowhowViewModel.LibraryItems = new List<KnowhowLibrarySystem>();
                        }
                        knowhowViewModel.LibraryItems.AddRange(responseResult.KnowhowLibrarySystemList.Select(p => new KnowhowLibrarySystem { Id = p.Key, Name = p.Value }).OrderBy(p => p.Name).ToList());
                    }
                    if (isSendMailMode.HasValue && isSendMailMode.Value)
                    {
                        knowhowViewModel.SendMail = true;
                        var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.KnowhowSendMailConfirmationMessage };
                        knowhowViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    }
                    knowhowResult = View(knowhowViewModel);
                }
                else
                {
                    knowhowResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                knowhowResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return knowhowResult;
        }

        /// <summary>
        /// Saves the knowhow library information.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveKnowhow(KnowhowViewModel knowhowViewModel)
        {
            ActionResult knohowActionResult;
            FrontEndActionMessageViewModel frontEndActionMessageViewModel;                
            if(ModelState.IsValid)
            {
                var knowhowRequest = new KnowhowRequest { CompanyId = knowhowViewModel.CompanyId };
                if (knowhowRequest.KnowhowCustomerDetails == null)
                {
                    knowhowRequest.KnowhowCustomerDetails = new KnowhowCustomerData();
                }
                if (knowhowRequest.KnowhowCustomerIntegrationData == null)
                {
                    knowhowRequest.KnowhowCustomerIntegrationData = new List<KnowhowCustomerIntegrationData>();
                }
                knowhowRequest.KnowhowCustomerDetails.ContactPersonName = knowhowViewModel.Name;
                knowhowRequest.KnowhowCustomerDetails.ContactPersonEmail = knowhowViewModel.Email;
                knowhowRequest.KnowhowCustomerDetails.ContactPersonTelephone = knowhowViewModel.Telephone;
                knowhowRequest.KnowhowCustomerDetails.TechnicalPersonName = knowhowViewModel.TechnicalPersonName;
                knowhowRequest.KnowhowCustomerDetails.TechnicalPersonEmail = knowhowViewModel.TechnicalPersonEmail;
                knowhowRequest.KnowhowCustomerDetails.TechnicalPersonTelephone = knowhowViewModel.TechnicalPersonTelephone;
                knowhowRequest.KnowhowCustomerDetails.SyncProgramDownloadPath = knowhowViewModel.SyncProgramDownloadPath;
                knowhowRequest.KnowhowCustomerIntegrationData = Mapper.Map<ICollection<KnowhowCustomerIntegrationDataViewModel>, ICollection<KnowhowCustomerIntegrationData>>(knowhowViewModel.IntegrationItems);
                knowhowRequest.SyncProgramRegistrationCodeId = knowhowViewModel.RegistrationCodeId;
                var status = KnowhowManagementService.Save(knowhowRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    if (knowhowViewModel.SendMail)
                    {
                        knohowActionResult = Json(LightBoxResult.GetResult(true, false, false, knowhowViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    else
                    {
                        var responseResult = KnowhowManagementService.GetKnowhowDetailsByCompanyId(knowhowViewModel.CompanyId);
                        knowhowViewModel.IntegrationItems = new List<KnowhowCustomerIntegrationDataViewModel>();
                        if (responseResult.KnowhowCustomerIntegrationList != null && responseResult.KnowhowCustomerIntegrationList.Count > 0)
                        {
                            knowhowViewModel.IntegrationItems = Mapper.Map<ICollection<KnowhowCustomerIntegrationData>, ICollection<KnowhowCustomerIntegrationDataViewModel>>(responseResult.KnowhowCustomerIntegrationList);
                        }
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.KnowhowSaveSuccessfully };
                        knowhowViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        knohowActionResult = Json(LightBoxResult.GetResult(true, false, false, knowhowViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    knohowActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData };
                knowhowViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                knohowActionResult = Json(LightBoxResult.GetResult(false, false, false, knowhowViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return knohowActionResult;
        }

        /// <summary>
        /// Deletes the knowhow object.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteKnowhow(int id)
        {
            ActionResult knohowActionResult;
            var status = KnowhowManagementService.DeleteKnowhowByCompanyId(id);
            knohowActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? (ActionResult)Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8) : new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            return knohowActionResult;

        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="knowhowViewModel">The knowhow view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendMail(KnowhowViewModel knowhowViewModel)
        {
            var knowhowMailDetails = new KnowhowMailDetails {Note = knowhowViewModel.Note, ContactPersonName = knowhowViewModel.Name, ContactPersonEmail = knowhowViewModel.Email, ContactPersonTelephone = knowhowViewModel.Telephone, TechnicalPersonName = knowhowViewModel.TechnicalPersonName, TechnicalPersonEmail = knowhowViewModel.TechnicalPersonEmail, TechnicalPersonTelephone = knowhowViewModel.TechnicalPersonTelephone, SyncProgramDownloadPath = knowhowViewModel.SyncProgramDownloadPath, KnowhowCustomerIntegrationData = Mapper.Map<ICollection<KnowhowCustomerIntegrationDataViewModel>, ICollection<KnowhowCustomerIntegrationData>>(knowhowViewModel.IntegrationItems)};
            //SyncProgramRegistrationData
            if (knowhowViewModel.RegistrationCodes != null)
            {
                var regData = knowhowViewModel.RegistrationCodes.Where(item => item.Id == knowhowViewModel.RegistrationCodeId).Select(item => item).FirstOrDefault();
                if (regData != null)
                {
                    knowhowMailDetails.RegistrationCode = regData.RegistrationCode;
                    knowhowMailDetails.RegistrationName = regData.RegistrationName;
                }
            }
            var status = KnowhowManagementService.SendKnowhowMail(knowhowMailDetails);
            ActionResult knohowActionResult;
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.KnowhowSendMailSuccessfully };
                knowhowViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                knohowActionResult = Json(LightBoxResult.GetResult(true, false, false, knowhowViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else
            {
                knohowActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return knohowActionResult;
        }

        #endregion

    }
}