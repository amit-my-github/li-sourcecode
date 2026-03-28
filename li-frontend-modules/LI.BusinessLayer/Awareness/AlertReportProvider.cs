using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Reports.Alert;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert report provider class
    /// </summary>
    public class AlertReportProvider : BusinessBase, IAlertReportProvider
    {
        #region Memeber variables

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The export alert report provider
        /// </summary>
        private readonly IExportAlertReportProvider _exportAlertReportProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="exportAlertReportProvider">The alert report provider.</param>
        public AlertReportProvider(string subSiteCode, IAlertRepository alertRepository, IExportAlertReportProvider exportAlertReportProvider)
        {
            _alertRepository = alertRepository;
            _exportAlertReportProvider = exportAlertReportProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _exportAlertReportProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _exportAlertReportProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns alert report data
        /// </returns>
        public ReportResponse GetAlerts(ReportRequest reportRequest)
        {
            if (reportRequest == null)
            {
                return null;
            }
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var startOffset = reportRequest.StartOffset;
            var alertOverviewData = Mapper.Map<ReportRequest, AlertOverviewReportCriteria>(reportRequest);
            alertOverviewData.PageSize = startOffset + ConfigurationParameter.PageSizeForAdminModule - 1;
            var alertsData = _alertRepository.GetAlertOverviewReportData(alertOverviewData);
            return GetAlertListResponse(alertsData, UiCultureCode);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        public byte[] Export(ReportRequest reportRequest)
        {
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alertOverviewData = Mapper.Map<ReportRequest, AlertOverviewReportCriteria>(reportRequest);
            alertOverviewData.StartOffset = 0;
            alertOverviewData.PageSize = null;
            var alertsData = GetAlertListResponse(_alertRepository.GetAlertOverviewReportData(alertOverviewData), UiCultureCode);
            return alertsData != null && alertsData.Alerts.HasItem() ? _exportAlertReportProvider.Export(alertsData) : new byte[0];
        }

        /// <summary>
        /// Gets the alert list response.
        /// </summary>
        /// <param name="alertData">The alert data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns alert report response
        /// </returns>
        private static ReportResponse GetAlertListResponse(DataSet alertData, string uiCultureCode)
        {
            var reportResponse = new ReportResponse();
            if (alertData != null && alertData.Tables[0] != null && alertData.Tables[0].Rows.Count > 0)
            {
                reportResponse = new ReportResponse
                {
                    Alerts = ParseAlertData(alertData.Tables["AlertData"], uiCultureCode),
                    TotalResult = ParseTotalCount(alertData.Tables["AlertTotal"])
                };
            }
            return reportResponse;
        }

        /// <summary>
        /// Parses the alert data.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns list of alerts
        /// </returns>
        private static List<AlertReport> ParseAlertData(DataTable dataTable, string uiCultureCode)
        {
            var alertListResponses = new List<AlertReport>();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                alertListResponses.AddRange(from DataRow dataRow in dataTable.Rows
                                            select new AlertReport
                                            {
                                                Id = dataRow.Field<int>("Id"),
                                                Name = dataRow.Field<string>("Name"),
                                                UserName = dataRow.Field<string>("UserName"),
                                                FullName = dataRow.Field<string>("FullName"),
                                                SharingType = dataRow["Type"] != DBNull.Value ? dataRow.Field<int>("Type").ToString(CultureInfo.InvariantCulture) : null,
                                                SendAlertEmail = dataRow.Field<bool>("SendAlertEmail"),
                                                Status = GetAlertStatus(dataRow.Field<bool>("SendAlertEmail"), uiCultureCode),
                                                Active = dataRow.Field<bool>("Active"),
                                                TotalSharedDocuments = dataRow.Field<int>("TotalSharedDocuments"),
                                                Department = dataRow.Field<string>("Department"),
                                                CriteriaModifiedOn = dataRow.Field<DateTime?>("CriteriaModifiedOn"),
                                                Site = dataRow.Field<string>("Code"),
                                                UserId = dataRow.Field<int>("UserId"),
                                                DateCreated = dataRow.Field<DateTime>("DateCreated"),
                                                SearchType = dataRow.Field<string>("SearchType")
                                            });
            }
            return alertListResponses;
        }

        /// <summary>
        /// Gets the alert status.
        /// </summary>
        /// <param name="sendAlertMail">Send Alert Mail</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns alert status
        /// </returns>
        private static string GetAlertStatus(bool sendAlertMail, string uiCultureCode)
        {
            return sendAlertMail ? string.Empty : TextResourceManager.GetResource(TextResourceKeys.NoEmailsText, uiCultureCode);
        }
        
        /// <summary>
        /// Parses the total count.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <returns>
        /// Returns total alerts count
        /// </returns>
        private static int ParseTotalCount(DataTable dataTable)
        {
            return (dataTable != null && dataTable.Rows.Count > 0) ? Convert.ToInt32(dataTable.Rows[0]["Count"], CultureInfo.InvariantCulture) : 0;
        }

        #endregion
    }
}
