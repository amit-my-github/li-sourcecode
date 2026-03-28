using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Report export schedule service proxy class
    /// </summary>
    public class ReportExportScheduleServiceProxy : ServiceProxyBase, IReportExportScheduleServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportExportScheduleServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ReportExportScheduleServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/ReportExportSchedule/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the report schedule details by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        public ReportExportScheduleDetails GetReportScheduleDetailsById(long id, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ReportExportScheduleDetails>("GetReportScheduleDetailsById", queryParam);
        }

        /// <summary>
        /// Updates the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        public void UpdateReportExportSchedule(ReportExportScheduleDetails request)
        {
            MakeRequest<object, ReportExportScheduleDetails>("UpdateReportExportSchedule", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Deletes the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        public void DeleteReportExportSchedule(ReportExportScheduleDetails request)
        {
            MakeRequest<object, ReportExportScheduleDetails>("DeleteReportExportSchedule", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="request">The request.</param>
        public void ChangeStatus(ReportExportScheduleDetails request)
        {
            MakeRequest<object, ReportExportScheduleDetails>("ChangeStatus", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
