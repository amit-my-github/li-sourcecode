using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.SessionState;
using PublisherContract = LI.Model.BusinessModel.Publisher.PublisherContract;

namespace LI.Web.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Publisher contract controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class PublisherContractController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The publisher contract management service proxy
        /// </summary>
        private IPublisherContractManagementServiceProxy _publisherContractManagementServiceProxy;

        #endregion

        #region Properties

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
        /// Gets or sets the publisher contract management service.
        /// </summary>
        /// <value>
        /// The publisher contract management service.
        /// </value>
        public IPublisherContractManagementServiceProxy PublisherContractManagementService
        {
            get
            {
                return _publisherContractManagementServiceProxy ?? (_publisherContractManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherContractManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _publisherContractManagementServiceProxy = value; }
        }

        #endregion

        #region Action

        // GET: Administrator/PublisherContract
        /// <summary>
        /// Indexes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>publisher contract view</returns>
        public ActionResult Index(int? id)
        {
            var subSiteAccesses = CompanyManagementService.GetSubSiteAccessByCompanyId(id ?? 0);

            var publisherContractViewModel = new PublisherContractViewModel
            {
                CompanyId = id ?? 0,
                SubSiteInformation = subSiteAccesses,
                CompanyName = CompanyManagementService.GetCompanyNameById(id ?? 0),
                SubSiteId = GetSubSiteId(subSiteAccesses)
            };
            var publisherContactsDetails = PublisherContractManagementService.GetContract(id ?? 0, publisherContractViewModel.SubSiteId);
            publisherContractViewModel.PublishersContracts = publisherContactsDetails;
            if (publisherContractViewModel.PublishersContracts == null)
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminPublisherContractNoAccessCodeAssignedMessage };
                publisherContractViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return View(publisherContractViewModel);
        }

        /// <summary>
        /// Gets the contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns publisher contract list
        /// </returns>
        public ActionResult GetPublisherContract(int? id, int subSiteId)
        {
            var publisherContractViewModel = new PublisherContractViewModel();
            var publisherContactsDetails = PublisherContractManagementService.GetContract(id ?? 0, subSiteId);
            publisherContractViewModel.PublishersContracts = publisherContactsDetails;
            if (publisherContractViewModel.PublishersContracts == null)
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminPublisherContractNoAccessCodeAssignedMessage };
                publisherContractViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return Json(publisherContractViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the access codes.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.FrontEndActionMessageViewModel.set_Message(System.String)")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SavePublisherContract(int? id, int subSiteId, SavePublisherContractRequestViewModel saveRequestViewModel)
        {
            var saveResponse = new SavePublisherContractResponseViewModel();
            if (saveRequestViewModel != null)
            {
                var saveRequest = new SavePublisherContractRequest
                {
                    SubSiteId = subSiteId,
                    CompanyId = id ?? 0,
                    AdminCompanyId = SessionManager.CompanyId ?? 0,
                    AdminId = SessionManager.UserId ?? 0
                };
                if (saveRequestViewModel.PublishersId.HasItem())
                {
                    saveRequest.PublishersIds = saveRequestViewModel.PublishersId;
                }
                if (saveRequestViewModel.PublisherContract.HasItem())
                {
                    if (!IsRequestContainValidDate(saveRequestViewModel.PublisherContract))
                    {
                        return InvalidDate(saveResponse);
                    }
                    var publisherContract = new List<PublisherContract>();
                    var publicationTitleItem = new List<PublicationTitleContract>();
                    foreach (var item in saveRequestViewModel.PublisherContract)
                    {
                        if (item.PublicationTitleContracts.HasItem())
                        {
                            publicationTitleItem = new List<PublicationTitleContract>();
                            foreach (var titleItem in item.PublicationTitleContracts)
                            {
                                publicationTitleItem.Add(Mapper.Map<SavePublicationTitleContractViewModel, PublicationTitleContract>(titleItem));
                            }
                        }
                        var publisherItem = Mapper.Map<SavePublisherContractViewModel, PublisherContract>(item);
                        if (publicationTitleItem.HasItem())
                        {
                            publisherItem.TitleContracts = publicationTitleItem;
                        }
                        publisherContract.Add(publisherItem);
                    }
                    saveRequest.PublishersContracts = publisherContract;
                    if (saveRequestViewModel.PublicationChanged.HasItem())
                    {
                        saveRequest.PublicationChanged = saveRequestViewModel.PublicationChanged;
                    }
                    if (saveRequestViewModel.PublisherChanged.HasItem())
                    {
                        saveRequest.PublisherChanged = saveRequestViewModel.PublisherChanged;
                    }
                    var response = PublisherContractManagementService.Save(saveRequest);
                    if (string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        var publisherContractViewModel = new PublisherContractViewModel();
                        var publisherContactsDetails = PublisherContractManagementService.GetContract(id ?? 0, subSiteId);
                        publisherContractViewModel.PublishersContracts = publisherContactsDetails;
                        saveResponse.Status = ResponseStatus.Success;
                        var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminPublisherContractSaveSuccessMessage + ' ' + TextResources.AdminPublisherContractSaveSuccessSubMessage };
                        saveResponse.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        saveResponse.PublisherContractViewModel = publisherContractViewModel;
                    }
                }
            }
            return Json(saveResponse, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>excel file contain publisher contract data site wise</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public FileResult Export(int? id, PublisherContractViewModel requestData)
        {
            var companyName = requestData.CompanyName;
            var subSiteAccesses = CompanyManagementService.GetSubSiteAccessByCompanyId(id ?? 0);
            var reportRequest = new PublisherContractReportRequest
            {
                CompanyId = id ?? 0,
                SubSiteId = requestData.SubSiteId
            };
            var response = PublisherContractManagementService.Export(reportRequest);
            var subSiteName = subSiteAccesses.HasItem() ? subSiteAccesses.Where(x => x.Id == requestData.SubSiteId).Select(x => x.Name).First() : string.Empty;
            return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), "Contract_" + (!string.IsNullOrWhiteSpace(subSiteName) ? CommonFunction.RemoveUnsafeCharacters(companyName) + "_" + subSiteName : CommonFunction.RemoveUnsafeCharacters(companyName)) + ".xlsx");
        }

        /// <summary>
        /// Determines whether specified dates is valid or not.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <returns>
        /// true when start date is greater then end date
        /// </returns>
        private static bool IsValidDate(string start, string end)
        {
            if (!string.IsNullOrWhiteSpace(start) && !string.IsNullOrWhiteSpace(end))
            {
                var startDate = DateTime.ParseExact(start, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                var endDate = DateTime.ParseExact(end, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                return (startDate - endDate).TotalDays <= 0;
            }
            return true;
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
                var regExpression = @"(((0[1-9]|[12][0-9]|3[01])([-./])(0[13578]|10|12)([-./])(\d{4}))|(([0][1-9]|[12][0-9]|30)([-./])(0[469]|11)([-./])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([-./])(02)([-./])(\d{4}))|((29)(\.|-|\/)(02)([-./])([02468][048]00))|((29)([-./])(02)([-./])([13579][26]00))|((29)([-./])(02)([-./])([0-9][0-9][0][48]))|((29)([-./])(02)([-./])([0-9][0-9][2468][048]))|((29)([-./])(02)([-./])([0-9][0-9][13579][26])))";
                var regExp = new Regex(regExpression, RegexOptions.None, TimeSpan.FromSeconds(60));
                var match = regExp.Match(date);
                return match.Success;
            }
            return true;
        }

        /// <summary>
        /// Invalids the date.
        /// </summary>
        /// <param name="saveResponse">The save response.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.FrontEndActionMessageViewModel.set_Message(System.String)")]
        private JsonResult InvalidDate(SavePublisherContractResponseViewModel saveResponse)
        {
            saveResponse.Status = ResponseStatus.InvalidContractDate;
            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminPublisherContractInvalidDataMessage + ' ' + TextResources.AdminPublisherContractInvalidDataSubMessage };
            saveResponse.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            return Json(saveResponse, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Determines whether request contain valid publisher contract date.
        /// </summary>
        /// <param name="publisherContract">The publisher contract.</param>
        /// <returns>
        ///  return false if request has nay invalid date format
        /// </returns>
        private static bool IsRequestContainValidDate(ICollection<SavePublisherContractViewModel> publisherContract)
        {
            bool isValid = true;
            foreach (var item in publisherContract)
            {
                if (!(ParseDate(item.StartDate) && ParseDate(item.EndDate)))
                {
                    isValid = false;
                    break;
                }
                if (!IsValidDate(item.StartDate, item.EndDate))
                {
                    isValid = false;
                    break;
                }
                if (!item.PublicationTitleContracts.HasItem()) continue;
                foreach (var titleItem in item.PublicationTitleContracts)
                {
                    if (!(ParseDate(titleItem.StartDate) && ParseDate(titleItem.EndDate)))
                    {
                        isValid = false;
                        break;
                    }
                    if (!string.IsNullOrWhiteSpace(titleItem.StartDate) || !string.IsNullOrWhiteSpace(titleItem.EndDate))
                    {
                        if (IsValidDate(titleItem.StartDate, titleItem.EndDate)) continue;
                        isValid = false;
                        break;
                    }
                }
            }
            return isValid;
        }

        /// <summary>
        /// Gets the sub site identifier.
        /// </summary>
        /// <param name="subSiteAccesses">The sub site accesses.</param>
        /// <returns>
        /// Returns subSiteId
        /// </returns>
        private static int GetSubSiteId(ICollection<SubSiteInformation> subSiteAccesses)
        {
            var subSiteId = 0;
            if (subSiteAccesses.HasItem())
            {
                if (subSiteAccesses.Any(x => x.IsDefault))
                {
                    subSiteId = subSiteAccesses.Where(x => x.IsDefault).Select(y => y.Id).First();
                }
                else
                {
                    subSiteId = subSiteAccesses.Select(y => y.Id).First();
                }
            }
            return subSiteId;
        }

        #endregion

    }
}