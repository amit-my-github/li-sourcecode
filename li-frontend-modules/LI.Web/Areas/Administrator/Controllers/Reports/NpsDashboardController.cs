using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Nps;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Nps;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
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
    /// NPS dashboard controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }, RestrictNpsAdmin = true)]
    public class NpsDashboardController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private INpsDashboardServiceProxy _npsDashboardServiceProxy;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the NPS dashboard service.
        /// </summary>
        /// <value>
        /// The NPS dashboard service.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public INpsDashboardServiceProxy NpsDashboardService
        {
            get
            {
                return _npsDashboardServiceProxy ?? (_npsDashboardServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsDashboardServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _npsDashboardServiceProxy = value; }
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
                return _companyManagementServiceProxy ?? (_companyManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementServiceProxy = value; }
        }


        #endregion

        #region Action

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>
        /// Return the view.
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index()
        {
            var npsDashboardViewModel = new NpsDashboardViewModel
            {
                CompanyId = IsCompanyAdminLogin ? SessionManager.CompanyId ?? 0 : 0,
                CompanyName = IsCompanyAdminLogin ? CompanyManagementService.GetCompanyName(SessionManager.CompanyId ?? 0) : string.Empty
            };
            npsDashboardViewModel.FeedbackPeriods.AddRange(GetReportPeriods());
            npsDashboardViewModel.CustomerSegmentItems.AddRange(GetCustomerSegments(CompanyManagementService.GetCustomerSegments()));
            npsDashboardViewModel.UserFeedbackRecordDisplayLimit.AddRange(GetUserDataLimit());
            npsDashboardViewModel.StartDate = DateTime.Now.AddDays(-30).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            npsDashboardViewModel.EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return View(npsDashboardViewModel);
        }

        /// <summary>
        /// Gets the company list based on search query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns the company list for auto complete.</returns>
        [HttpGet]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult AutoCompleteCompanyList(string query)
        {
            var companyData = CompanyManagementService.GetCompaniesForNpsDashboardByQuery(query);
            var autoCompleteSuggestionList = new List<AutoCompleteSuggestion>();
            if (companyData != null)
            {
                autoCompleteSuggestionList.AddRange(companyData.Select(items => new AutoCompleteSuggestion
                {
                    Value = items.CompanyName,
                    Data = items.CompanyId.ToString(CultureInfo.InvariantCulture)
                }));
            }
            var result = new AutoCompleteResultsAdvance
            {
                Query = query,
                Suggestions = autoCompleteSuggestionList
            };
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <param name="customerSegmentsGroup">The customer segments group.</param>
        /// <returns>Returns customer segments data</returns>
        private static ICollection<SelectListItem> GetCustomerSegments(ICollection<CustomerSegment> customerSegmentsGroup)
        {
            List<SelectListItem> selectedListItem = null;
            if (customerSegmentsGroup.HasItem())
            {
                selectedListItem = new List<SelectListItem>();
                foreach (var segmentGroup in customerSegmentsGroup.Select(x => x.CustomerSegmentUnitName).Distinct())
                {
                    var group = new SelectListGroup { Name = segmentGroup };
                    selectedListItem.AddRange(customerSegmentsGroup.Where(x => string.Equals(x.CustomerSegmentUnitName, segmentGroup, StringComparison.OrdinalIgnoreCase)).Select(x => new SelectListItem
                    {
                        Text = x.Name,
                        Value = x.Id.ToString(CultureInfo.InvariantCulture),
                        Group = group
                    }).ToList());
                }
            }
            return selectedListItem;
        }

        /// <summary>
        /// Get the report periods.
        /// </summary>
        /// <returns>The list of report periods.</returns>
        private static ICollection<SelectListItem> GetReportPeriods()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerMonth,
                    Value = ReportPeriod.Month
                },
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerQuarter,
                    Value = ReportPeriod.Quarter
                },
                new SelectListItem
                {
                    Text = TextResources.AdminReportTotalPerYear,
                    Value = ReportPeriod.Year
                }
            };
        }

        /// <summary>
        /// Gets the user campaigns.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetUserCampaigns(NpsDashboardRequest request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (IsCompanyAdminLogin)
                {
                    request.CompanyId = SessionManager.CompanyId ?? 0;
                }
                request.UserId = SessionManager.UserId ?? 0;
                var response = NpsDashboardService.GetUserCampaigns(request);
                if (!SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator) && response.Campaigns.Count > 0)
                {
                    var campaigns = response.Campaigns.Select(x => new CampaignData { AddedDate = x.AddedDate, Comment = x.Comment, Score = x.Score }).ToList();
                    response.Campaigns.Clear();
                    response.Campaigns.AddRange(campaigns);
                }
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the general list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetGeneralList(NpsDashboardRequest request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (IsCompanyAdminLogin)
                {
                    request.CompanyId = SessionManager.CompanyId ?? 0;
                    request.IsCompanyAdmin = true;
                }
                request.UserId = SessionManager.UserId ?? 0;
                var response = NpsDashboardService.GetGeneralStatistics(request);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }


        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Net promoter score chart data.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetNetPromoterScoreChartData(NpsDashboardRequest request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (IsCompanyAdminLogin)
                {
                    request.CompanyId = SessionManager.CompanyId ?? 0;
                }
                request.UserId = SessionManager.UserId ?? 0;
                var response = NpsDashboardService.GetNetPromoterScoreChartData(request);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetCompanyNetPromoterScore(NpsDashboardRequest request)
        {
            if (request == null)
            {
                return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
            if (!string.IsNullOrWhiteSpace(message))
            {
                return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            if (IsCompanyAdminLogin) { request.CompanyId = SessionManager.CompanyId ?? 0; }
            else if (request.CompanyId == null || request.CompanyId.Value <= 0) { return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8); }
            request.UserId = SessionManager.UserId ?? 0;
            var response = NpsDashboardService.GetCompanyNetPromoterScore(request);
            return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the user data limit.
        /// </summary>
        /// <returns>
        /// Returns user data limit
        /// </returns>
        private static ICollection<SelectListItem> GetUserDataLimit()
        {
            var userDataLimits = new[] { 20, 50, 100, 150 };
            var userDataLimitList = new List<SelectListItem>();
            userDataLimitList.AddRange(userDataLimits.Select(x => new SelectListItem { Text = x.ToString(CultureInfo.InvariantCulture), Value = x.ToString(CultureInfo.InvariantCulture) }).ToList());
            return userDataLimitList;
        }

        /// <summary>
        /// Gets a value indicating whether this instance is company admin login.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company admin login; otherwise, <c>false</c>.
        /// </value>
        private static bool IsCompanyAdminLogin => SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator) && SessionManager.IsAllowNpsDashboardToCompanyAdmin;

        #endregion
    }
}
