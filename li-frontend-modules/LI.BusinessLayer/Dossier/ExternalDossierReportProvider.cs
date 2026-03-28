using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Reports.Dossier;
using System.Globalization;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// External dossier report provider class
    /// </summary>
    public class ExternalDossierReportProvider : BusinessBase, IExternalDossierReportProvider
    {

        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The export dossier report provider
        /// </summary>
        private readonly IExportExternalDossierReportProvider _exportDossierReportProvider;

        /// <summary>
        /// The external dossier notification sender
        /// </summary>
        private readonly IExternalDossierNotificationSender _externalDossierNotificationSender;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ExternalDossierReportProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="exportDossierReportProvider">The export dossier report provider.</param>
        /// <param name="sharedDossierRepository">The shared dossier repository.</param>
        /// <param name="externalDossierNotificationSender">The external dossier notification sender.</param>
        public ExternalDossierReportProvider(string subSiteCode, IDossierRepository dossierRepository, IExportExternalDossierReportProvider exportDossierReportProvider, ISharedDossierRepository sharedDossierRepository,IExternalDossierNotificationSender externalDossierNotificationSender)
        {
            _dossierRepository = dossierRepository;
            _exportDossierReportProvider = exportDossierReportProvider;
            _sharedDossierRepository = sharedDossierRepository;
            _externalDossierNotificationSender = externalDossierNotificationSender;
            SubSiteCode = subSiteCode;
        }

        #endregion.

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _exportDossierReportProvider.SubSiteCode = subSiteCode;
            _externalDossierNotificationSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _exportDossierReportProvider.UiCultureCode = uiCultureCode;
            _externalDossierNotificationSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets external dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns dossier report data
        /// </returns>
        public ExternalDossierReportResponse GetExternalDossiers(ExternalDossierReportRequest reportRequest)
        {
            if (reportRequest == null)
            {
                return new ExternalDossierReportResponse();
            }
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var startOffset = reportRequest.StartOffset;
            var dossierOverviewData = Mapper.Map<ExternalDossierReportRequest, ExternalDossierReportCriteria>(reportRequest);
            dossierOverviewData.PageSize = startOffset + ConfigurationParameter.PageSizeForAdminModule - 1;
            var dossiersData = _dossierRepository.GetExternalDossierData(dossierOverviewData);
            return GetExternalDossierResponse(dossiersData);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        public byte[] Export(ExternalDossierReportRequest reportRequest)
        {
            if (reportRequest == null)
            {
                return new byte[0];
            }
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierOverviewData = Mapper.Map<ExternalDossierReportRequest, ExternalDossierReportCriteria>(reportRequest);
            dossierOverviewData.StartOffset = 0;
            dossierOverviewData.PageSize = null;
            var dossiersData = GetExternalDossierResponse(_dossierRepository.GetExternalDossierData(dossierOverviewData));
            return _exportDossierReportProvider.Export(dossiersData, reportRequest.ReportHeader);
        }

        /// <summary>
        /// Updates the approval status.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string UpdateApprovalStatus(ExternalDossierReportRequest reportRequest)
        {
            if (reportRequest != null)
            {
                var connectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _sharedDossierRepository.ConnectionString = connectionString;
                var dossierOverviewData = Mapper.Map<ExternalDossierReportRequest, ExternalDossierReportCriteria>(reportRequest);
                if (reportRequest.IsCompanyAdmin)
                {
                    _dossierRepository.ConnectionString = connectionString;
                    dossierOverviewData.StartOffset = 0;
                    dossierOverviewData.PageSize = null;
                    var approvalStatus = dossierOverviewData.ApprovalStatus;
                    dossierOverviewData.ApprovalStatus = null;
                    var dossiersData = GetExternalDossierResponse(_dossierRepository.GetExternalDossierData(dossierOverviewData));
                    dossierOverviewData.ApprovalStatus = approvalStatus;
                    if ((dossiersData != null && dossiersData.Dossiers != null && dossiersData.Dossiers.TrueForAll(item => item.Id != reportRequest.SharedId)) || !(approvalStatus == ExternalDossierSharingApprovalStatus.Accepted || approvalStatus == ExternalDossierSharingApprovalStatus.Rejected))
                    {
                        return ResponseStatus.Failure;
                    }
                }

                var result = _sharedDossierRepository.UpdateApprovalStatus(dossierOverviewData);
                if (result > 0)
                {
                    var mailSentStatus = _externalDossierNotificationSender.SendStatusChangeNotificationToUser(reportRequest.SharedId, reportRequest.ApprovalStatus, reportRequest.GlobalPlaceholders);
                    return mailSentStatus ? ResponseStatus.Success : ResponseStatus.Failure;
                }
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Gets the dossier list response.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static ExternalDossierReportResponse GetExternalDossierResponse(DataSet dossierData)
        {
            var reportResponse = new ExternalDossierReportResponse();
            if (dossierData != null && dossierData.Tables[0] != null && dossierData.Tables[0].Rows.Count > 0)
            {
                reportResponse = new ExternalDossierReportResponse
                {
                    Dossiers = ParseDossierData(dossierData.Tables["DossiersData"]),
                    TotalResult = ParseTotalCount(dossierData.Tables["DossiersTotal"])
                };
            }
            return reportResponse;
        }

        /// <summary>
        /// Parses the dossier data.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <returns>
        /// Returns list of dossiers
        /// </returns>
        private static List<ExternalDossierReport> ParseDossierData(DataTable dataTable)
        {
            var externaldossierResponses = new List<ExternalDossierReport>();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                externaldossierResponses.AddRange(dataTable.Rows.Cast<DataRow>().Select(Mapper.Map<DataRow, ExternalDossierReport>).Where(externalDossierReport => externalDossierReport != null));
            }
            return externaldossierResponses;
        }

        /// <summary>
        /// Parses the total count.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <returns>
        /// Returns total dossiers count
        /// </returns>
        private static int ParseTotalCount(DataTable dataTable)
        {
            return (dataTable != null && dataTable.Rows.Count > 0) ? Convert.ToInt32(dataTable.Rows[0]["Count"], CultureInfo.InvariantCulture) : 0;
        }

        #endregion

    }
}