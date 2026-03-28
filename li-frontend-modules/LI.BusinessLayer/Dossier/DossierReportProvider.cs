using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Reports.Dossier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier report provider class
    /// </summary>
    public class DossierReportProvider : BusinessBase, IDossierReportProvider
    {
        #region Member variables

        /// <summary>
        /// The dossier repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        /// <summary>
        /// The export dossier report provider
        /// </summary>
        private readonly IExportDossierReportProvider _exportDossierReportProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        /// <param name="exportDossierReportProvider">The export dossier report provider.</param>
        public DossierReportProvider(string subSiteCode, IDossierRepository dossierRepository, IExportDossierReportProvider exportDossierReportProvider)
        {
            _dossierRepository = dossierRepository;
            _exportDossierReportProvider = exportDossierReportProvider;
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
            _exportDossierReportProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _exportDossierReportProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns dossier report data
        /// </returns>
        public ReportResponse GetDossiers(ReportRequest reportRequest)
        {
            if (reportRequest == null)
            {
                return new ReportResponse();
            }
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var startOffset = reportRequest.StartOffset;
            var dossierOverviewData = Mapper.Map<ReportRequest, DossierOverviewReportCriteria>(reportRequest);
            dossierOverviewData.PageSize = startOffset + ConfigurationParameter.PageSizeForAdminModule - 1;
            var dossiersData = _dossierRepository.GetDossierOverviewReportData(dossierOverviewData);
            return GetDossierListResponse(dossiersData);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of dossiers.
        /// </returns>
        public byte[] Export(ReportRequest reportRequest)
        {
            _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossierOverviewData = Mapper.Map<ReportRequest, DossierOverviewReportCriteria>(reportRequest);
            dossierOverviewData.StartOffset = 0;
            dossierOverviewData.PageSize = null;
            var dossiersData = GetDossierListResponse(_dossierRepository.GetDossierOverviewReportData(dossierOverviewData));
            return dossiersData != null && dossiersData.Dossiers?.Count > 0 ? _exportDossierReportProvider.Export(dossiersData) : new byte[0];
        }

        /// <summary>
        /// Gets the dossier list response.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static ReportResponse GetDossierListResponse(DataSet dossierData)
        {
            var reportResponse = new ReportResponse();
            if (dossierData != null && dossierData.Tables[0] != null && dossierData.Tables[0].Rows.Count > 0)
            {
                reportResponse = new ReportResponse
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
        private static List<DossierReport> ParseDossierData(DataTable dataTable)
        {
            var dossierListResponses = new List<DossierReport>();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                dossierListResponses.AddRange(from DataRow dataRow in dataTable.Rows
                                              select new DossierReport
                                              {
                                                  Id = Convert.ToInt64(dataRow["Id"], CultureInfo.InvariantCulture) ,
                                                  Name = Convert.ToString(dataRow["Name"], CultureInfo.InvariantCulture),
                                                  Owner = Convert.ToString(dataRow["FullName"], CultureInfo.InvariantCulture),
                                                  SharingType = dataRow["Type"] != DBNull.Value ? Convert.ToString(dataRow["Type"], CultureInfo.InvariantCulture) : null,
                                                  TotalDocuments = dataRow["TotalDocs"] != DBNull.Value ? Convert.ToInt32(dataRow["TotalDocs"], CultureInfo.InvariantCulture) : 0,
                                                  SharedUserCount = dataRow["TotalSharedDoc"] != DBNull.Value ? Convert.ToInt32(dataRow["TotalSharedDoc"], CultureInfo.InvariantCulture) : 0,
                                                  LastChangedDate = dataRow["LastChangeddate"] != DBNull.Value ? Convert.ToDateTime(dataRow["LastChangeddate"], CultureInfo.InvariantCulture) : (DateTime?)null,
                                                  ParentNewsletterId = dataRow["ParentNewsletterId"] != DBNull.Value ? Convert.ToInt64(dataRow["ParentNewsletterId"], CultureInfo.InvariantCulture) : 0
                                              });
            }
            return dossierListResponses;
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