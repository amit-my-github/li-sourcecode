using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Reports;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Report export schedule controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    public class ReportExportScheduleController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The report export schedule service proxy
        /// </summary>
        private IReportExportScheduleServiceProxy _reportExportScheduleServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the report export schedule service proxy.
        /// </summary>
        /// <value>
        /// The report export schedule service proxy.
        /// </value>
        public IReportExportScheduleServiceProxy ReportExportScheduleServiceProxy
        {
            get => _reportExportScheduleServiceProxy ?? (_reportExportScheduleServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _reportExportScheduleServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Loads the save export schedule.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadSaveExportSchedule(long? id, string reportCode, string reportCodeHash)
        {
            if (!DataValidator.IsValid(reportCode, reportCodeHash))
            {
                return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            var reportExportSchedule = new ReportExportScheduleViewModel
            {
                Email = SessionManager.UserEmailAddress
            };
            if (id.HasValue)
            {
                var data = ReportExportScheduleServiceProxy.GetReportScheduleDetailsById(id.Value, SessionManager.UserId ?? 0);
                if (data != null)
                {
                    reportExportSchedule.Name = data.Name;
                    reportExportSchedule.Email = data.Email;
                    reportExportSchedule.ScheduleType = data.ScheduleType;
                    reportExportSchedule.IsEdit = true;
                    reportExportSchedule.Id = data.Id;
                    reportExportSchedule.ReportCode = data.ReportCode;
                }
            }
            reportExportSchedule.ReportCodeHash = reportCodeHash;
            reportExportSchedule.ReportPeriods.AddRange(GetReportPeriods());
            return PartialView(PartialViewPath.SaveReportExportSchedule, reportExportSchedule);
        }

        /// <summary>
        /// Updates the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <param name="isFromSalesReportPage">Set to true, is it is from sales report page.</param>
        /// <param name="salesReportPageHashCode">The sales report page hash code.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult UpdateReportExportSchedule(ReportExportScheduleViewModel request, string reportCodeHash, bool? isFromSalesReportPage, string salesReportPageHashCode)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                if ((!string.IsNullOrWhiteSpace(reportCodeHash) && !DataValidator.IsValid(request.ReportCode, reportCodeHash)) || (!string.IsNullOrWhiteSpace(salesReportPageHashCode) && !DataValidator.IsValid(isFromSalesReportPage.Value.ToString(), salesReportPageHashCode)))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (!CommonFunction.IsValidEmailAddress(request.Email))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                }
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledReportRequest = Mapper.Map<ReportExportScheduleViewModel, ReportExportScheduleDetails>(request);
                scheduledReportRequest.UserId = SessionManager.UserId ?? 0;
                scheduledReportRequest.ScheduledFor = ReportsHelper.GetScheduledFor(isFromSalesReportPage?? false);
                ReportExportScheduleServiceProxy.UpdateReportExportSchedule(scheduledReportRequest);
                response.Success = true;
            }
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Deletes the report export schedule.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="isFromSalesReportPage">Set to true, is it is from sales report page.</param>
        /// <param name="salesReportPageHashCode">The sales report page hash code.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        public JsonResult DeleteReportExportSchedule(int? id, bool? isFromSalesReportPage, string salesReportPageHashCode)
        {
            if (id != null && id > 0)
            {
                if (!string.IsNullOrWhiteSpace(salesReportPageHashCode) && !DataValidator.IsValid(isFromSalesReportPage.Value.ToString(), salesReportPageHashCode))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var request = new ReportExportScheduleDetails
                {
                    Id = id.Value,
                    UserId = SessionManager.UserId ?? 0,
                    ScheduledFor = ReportsHelper.GetScheduledFor(isFromSalesReportPage ?? false)
                };
                ReportExportScheduleServiceProxy.DeleteReportExportSchedule(request);
            }
            return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="status">if set to True, when status is active.</param>
        /// <param name="id">The identifier.</param>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult ChangeStatus(bool status, long id)
        {
            if (id > 0)
            {
                var data = new ReportExportScheduleDetails
                {
                    IsActive = status,
                    Id = id,
                    UserId = SessionManager.UserId ?? 0
                };
                ReportExportScheduleServiceProxy.ChangeStatus(data);
            }
            return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <returns>
        /// Returns report periods
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetReportPeriods()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.ReportExportScheduleOptionWeekly,
                    Value = ReportScheduleType.Weekly
                },
                new SelectListItem
                {
                    Text = TextResources.ReportExportScheduleOptionMonthly,
                    Value = ReportScheduleType.Monthly
                }
            };
        }

        #endregion
    }
}