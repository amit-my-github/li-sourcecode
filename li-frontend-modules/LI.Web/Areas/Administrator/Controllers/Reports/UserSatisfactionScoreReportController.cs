using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// User satisfaction score report controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class UserSatisfactionScoreReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The user satisfaction score report service proxy
        /// </summary>
        private IUserSatisfactionScoreReportServiceProxy _userSatisfactionScoreReportServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the default criteria provider service proxy.
        /// </summary>
        /// <value>
        /// The default criteria provider service proxy.
        /// </value>
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderServiceProxy
        {
            get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _defaultCriteriaProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the user satisfaction score report service proxy.
        /// </summary>
        /// <value>
        /// The user satisfaction score report service proxy.
        /// </value>
        public IUserSatisfactionScoreReportServiceProxy UserSatisfactionScoreReportServiceProxy
        {
            get => _userSatisfactionScoreReportServiceProxy ?? (_userSatisfactionScoreReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSatisfactionScoreReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _userSatisfactionScoreReportServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>
        /// Return user satisfaction score report main page
        /// </returns>
        public ActionResult Index()
        {
            var userSatisfactionScoreReportViewModel = new UserSatisfactionScoreReportViewModel();
            var userSatisfactionScoreReportData = DefaultCriteriaProviderServiceProxy.GetUserSatisfactionScoreReportGeneralFilters();
            if (userSatisfactionScoreReportData != null)
            {
                userSatisfactionScoreReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData, UserSatisfactionScoreReportViewModel>(userSatisfactionScoreReportData);
                userSatisfactionScoreReportViewModel.CustomerSegments.Clear();
                userSatisfactionScoreReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(userSatisfactionScoreReportData.CustomerSegmentItems));
                userSatisfactionScoreReportViewModel.CustomerSegmentUnits.Clear();
                userSatisfactionScoreReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(userSatisfactionScoreReportData.CustomerSegmentUnitItems));
                userSatisfactionScoreReportViewModel.Companies.Clear();
                userSatisfactionScoreReportViewModel.Companies.AddRange(GetCompanies(userSatisfactionScoreReportData.Companies));
                userSatisfactionScoreReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
            }
            var currentDate = DateTime.Now;
            var firstDayOfYear = new DateTime(currentDate.Year, 1, 1);
            userSatisfactionScoreReportViewModel.StartDate = firstDayOfYear.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            userSatisfactionScoreReportViewModel.EndDate = currentDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return View(userSatisfactionScoreReportViewModel);
        }

        /// <summary>
        /// Gets the user satisfaction score report data.
        /// </summary>
        /// <param name="request">The user satisfaction score report request.</param>
        /// <returns>
        /// Returns user satisfaction score report data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetUserSatisfactionScoreReportData(UserSatisfactionScoreReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var userSatisfactionScoreReportRequest = Mapper.Map<UserSatisfactionScoreReportRequest, LI.Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreReportRequest>(request);
                    userSatisfactionScoreReportRequest.UserId = SessionManager.UserId ?? 0;
                    var responseData = UserSatisfactionScoreReportServiceProxy.GetChartData(userSatisfactionScoreReportRequest);
                    if (responseData != null)
                    {
                        response.Success = true;
                        response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreData, UserSatisfactionScoreReportResponse>(responseData);
                    }
                }
                else
                {
                    response.Message = message;
                }
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Users the satisfaction score report export.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        public JsonResult UserSatisfactionScoreReportExport(UserSatisfactionScoreReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var userSatisfactionScoreReportRequest = Mapper.Map<UserSatisfactionScoreReportRequest, LI.Model.BusinessModel.Reports.UserSatisfactionScore.UserSatisfactionScoreReportRequest>(request);
                    userSatisfactionScoreReportRequest.UserId = SessionManager.UserId ?? 0;
                    UserSatisfactionScoreReportServiceProxy.SendReportData(userSatisfactionScoreReportRequest);
                    response.Success = true;
                }
                else
                {
                    response.Message = message;
                }
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>
        /// Returns list of companies.
        /// </returns>
        private static ICollection<SelectListItem> GetCompanies(ICollection<CompanyData> companyData)
        {
            var companies = new List<SelectListItem>();
            if (companyData.HasItem())
            {
                companies.AddRange(companyData.Select(item => new SelectListItem
                {
                    Text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", item.CompanyName, item.CompanyType),
                    Value = item.CompanyId.ToString(CultureInfo.InvariantCulture)
                }));
            }
            return companies;
        }

        #endregion
    }
}