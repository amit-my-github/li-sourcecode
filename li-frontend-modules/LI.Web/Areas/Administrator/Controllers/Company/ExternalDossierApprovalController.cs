using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.Dossier;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// External dossier approval controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.CompanyAdministrator, UserRole.LegalIntelligenceAdministrator })]
    public class ExternalDossierApprovalController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The _external dossier email domain whitelist management service proxy
        /// </summary>
        private IExternalDossierEmailDomainWhitelistManagementServiceProxy _externalDossierEmailDomainWhitelistManagementServiceProxy;

        /// <summary>
        /// The external dossier overview report service
        /// </summary>
        private IExternalDossierOverviewProxy _externalDossierOverviewReportService;

        /// <summary>
        /// The user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the external dossier email domain whitelist management service proxy.
        /// </summary>
        /// <value>
        /// The external dossier email domain whitelist management service proxy.
        /// </value>
        public IExternalDossierEmailDomainWhitelistManagementServiceProxy ExternalDossierEmailDomainWhitelistManagementServiceProxy
        {
            get
            {
                return _externalDossierEmailDomainWhitelistManagementServiceProxy ?? (_externalDossierEmailDomainWhitelistManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierEmailDomainWhitelistManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _externalDossierEmailDomainWhitelistManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the dossier overview report service.
        /// </summary>
        /// <value>
        /// The dossier overview report service.
        /// </value>
        public IExternalDossierOverviewProxy ExternalDossierOverviewService
        {
            get
            {
                return _externalDossierOverviewReportService ?? (_externalDossierOverviewReportService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierOverviewProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _externalDossierOverviewReportService = value; }
        }

        /// <summary>
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public IUserManagementServiceProxy UserManagementService
        {
            get
            {
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userManagementService = value; }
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
        /// Gets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// true then it's company admin otherwise not.
        /// </value>
        private static bool IsCompanyAdmin
        {
            get { return SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator); }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is legal intelligence administrator.
        /// </summary>
        /// <value>
        /// true then it's li admin otherwise not.
        /// </value>
        private static bool IsLegalIntelligenceAdministrator
        {
            get { return SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator); }
        }


        /// <summary>
        /// Gets the dossier report sort options.
        /// </summary>
        /// <value>
        /// The dossier report sort options.
        /// </value>
        public static Dictionary<string, string> SortOptions
        {
            get
            {
                if (IsLegalIntelligenceAdministrator)
                {
                    return new Dictionary<string, string>
                    {
                        {ExternalDossierReportSortOptions.Name, TextResources.ExternalDossierOverviewReportDossierName},
                        {ExternalDossierReportSortOptions.SharedUser, TextResources.ExternalDossierOverviewReportSharedUser},
                        {ExternalDossierReportSortOptions.Company, TextResources.ExternalDossierOverviewReportSharedUserCompanyName},
                    };
                }
                return new Dictionary<string, string>
                {
                        {ExternalDossierReportSortOptions.Name, TextResources.ExternalDossierOverviewReportDossierName},
                        {ExternalDossierReportSortOptions.SharedUser, TextResources.ExternalDossierOverviewReportSharedUser},
                };
            }
        }

        /// <summary>
        /// Gets the approval status.
        /// </summary>
        /// <value>
        /// The approval status.
        /// </value>
        public static Dictionary<string, string> ApprovalStatus
        {
            get
            {
                return new Dictionary<string, string>
                {
                    {ExternalDossierSharingApprovalStatus.Accepted, TextResources.ExternalDossierOverviewReportAccepted},
                    {ExternalDossierSharingApprovalStatus.Awaited, TextResources.ExternalDossierOverviewReportAwaited},
                    {ExternalDossierSharingApprovalStatus.Rejected, TextResources.ExternalDossierOverviewReportRejected}
                };
            }
        }

        #endregion

        #region Action

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns external dossier approval view
        /// </returns>
        public ActionResult Index(int? id)
        {
            var externalDossierApprovalViewModel = new ExternalDossierApprovalViewModel { ExternalDossierViewModel = new ExternalDossierOverviewReportViewModel() };
            var companyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : id ?? 0;
            var companyName = CompanyManagementService.GetCompanyNameById(companyId);
            externalDossierApprovalViewModel.CompanyId = companyId;
            externalDossierApprovalViewModel.ExternalDossierViewModel.CompanyName = companyName;
            externalDossierApprovalViewModel.ExternalDossierViewModel.SortOptions = SortOptions;
            externalDossierApprovalViewModel.ExternalDossierViewModel.ApprovalStatus = ApprovalStatus;
            return View(externalDossierApprovalViewModel);
        }

        /// <summary>
        /// Gets the external dossier approval data.
        /// </summary>
        /// <returns>Returns the external dossier approval list.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate"), ValidateAntiForgeryToken]
        public ActionResult GetExternalDossierEmailDomainWhitelist()
        {
            var response = ExternalDossierEmailDomainWhitelistManagementServiceProxy.GetExternalDossierEmailDomainWhitelist(SessionManager.CompanyId ?? 0);
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// To delete the external dossier approval.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var externalDossierEmailDomainData = new ExternalDossierEmailDomainWhitelist
            {
                CompanyId = SessionManager.CompanyId ?? 0,
                SendExternalDossierWhitelistRemoveData = new SendExternalDossierWhitelistRemoveData
                {
                    CompanyName = SessionManager.CompanyName,
                    GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                },
                Id = id
            };
            var status = ExternalDossierEmailDomainWhitelistManagementServiceProxy.Delete(externalDossierEmailDomainData);
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var externalDossierData = new ExternalDossierApprovalViewModel();
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminExternalDossierDeleteSuccessfully };
                externalDossierData.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                return Json(LightBoxResult.GetResult(true, false, false, externalDossierData), ContentType.ApplicationJson, Encoding.UTF8);
            }
            if (string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase))
            {
                var externalDossierData = new ExternalDossierApprovalViewModel();
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminExternalDossierNotFound };
                externalDossierData.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                return Json(LightBoxResult.GetResult(true, false, false, externalDossierData), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the specified external dossier approval view models.
        /// </summary>
        /// <param name="externalDossierApprovalViewModels">The external dossier approval view models.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(ICollection<ExternalDossierApprovalViewModel> externalDossierApprovalViewModels)
        {
            var externalDossierData = new ExternalDossierApprovalViewModel();
            FrontEndActionMessageViewModel frontEndActionMessageViewModel;
            if (ModelState.IsValid)
            {
                if (externalDossierApprovalViewModels != null && externalDossierApprovalViewModels.Any())
                {
                    var externalDossierApprovalData = Mapper.Map<ICollection<ExternalDossierApprovalViewModel>, ICollection<ExternalDossierEmailDomainWhitelist>>(externalDossierApprovalViewModels);
                    foreach (var item in externalDossierApprovalData)
                    {
                        item.CompanyId = SessionManager.CompanyId ?? 0;
                        item.CreatedBy = SessionManager.UserId ?? 0;
                    }
                    var status = ExternalDossierEmailDomainWhitelistManagementServiceProxy.Save(externalDossierApprovalData);
                    if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminExternalDossierSaveSuccessfully };
                        externalDossierData.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        return Json(LightBoxResult.GetResult(true, false, false, externalDossierData), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminExternalDossierNotFound };
                externalDossierData.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                return Json(LightBoxResult.GetResult(true, false, false, externalDossierData), ContentType.ApplicationJson, Encoding.UTF8);
            }
            frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData };
            externalDossierData.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            return Json(LightBoxResult.GetResult(false, false, false, externalDossierData), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="externalDossierReportRequestViewModel">The dossier overview report request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetExternalDossiers(int? id, ExternalDossierReportRequestViewModel externalDossierReportRequestViewModel)
        {
            var response = new ExternalDossierReportResponse();
            if (ModelState.IsValid)
            {
                var reportRequest = Mapper.Map<ExternalDossierReportRequestViewModel, ExternalDossierReportRequest>(externalDossierReportRequestViewModel);
                reportRequest.CompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : id ?? 0;
                reportRequest.IsCompanyAdmin = IsCompanyAdmin;
                response = ExternalDossierOverviewService.GetExternalDossiers(reportRequest);
                if (response.Dossiers == null)
                {
                    response.ErrorMessage = TextResources.AdminReportsRecordsNotFoundMessage;
                }
            }
            else
            {
                response.ErrorMessage = TextResources.ExternalDossierInvalidData;
            }
            return Json(response);
        }

        /// <summary>
        /// Exports the specified dossier overview report view model.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="dossierOverviewReportViewModel">The dossier overview report view model.</param>
        /// <returns>
        /// Returns report list in format of excel
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public FileResult Export(int? id, ExternalDossierOverviewReportViewModel dossierOverviewReportViewModel)
        {
            var reportRequest = new ExternalDossierReportRequest
            {
                CompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : id ?? 0,
                Sort = dossierOverviewReportViewModel.Sort,
                IsCompanyAdmin = IsCompanyAdmin,
                ReportHeader = new List<string> { TextResources.ExternalDossierOverviewReportDossierName, TextResources.ExternalDossierOverviewReportOwner, TextResources.ExternalDossierOverviewReportSharedUser, TextResources.ExternalDossierOverviewReportApprovalStatus },
            };

            if (IsLegalIntelligenceAdministrator)
            {
                reportRequest.ReportHeader.Add(TextResources.ExternalDossierOverviewReportSharedUserCompanyName);
            }
            var response = ExternalDossierOverviewService.Export(reportRequest);
            return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), TextResources.ExternalDossiersExportFilePrefix + ".xlsx");
        }

        /// <summary>
        /// Updates the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="externalDossierReportRequestViewModel">The external dossier report request view model.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult UpdateApprovalStatus(int? id, ExternalDossierReportRequestViewModel externalDossierReportRequestViewModel)
        {
            if (ModelState.IsValid)
            {
                var reportRequest = Mapper.Map<ExternalDossierReportRequestViewModel, ExternalDossierReportRequest>(externalDossierReportRequestViewModel);
                reportRequest.CompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : id ?? 0;
                if (SessionManager.UserId.HasValue)
                {
                    reportRequest.ApprovalStatusChangedBy = SessionManager.UserId.Value;
                }
                reportRequest.IsCompanyAdmin = IsCompanyAdmin;
                reportRequest.GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder;
                var response = ExternalDossierOverviewService.UpdateApprovalStatus(reportRequest);
                if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.Success))
                {
                    return Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(false, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);

        }

        #endregion

    }
}
