using AutoMapper;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Data.Entity;
using LI.Data.Repository.Logging;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;

namespace LI.BusinessLayer.Report.ApplicationUsage
{
    /// <summary>
    /// Application usage report export class.
    /// </summary>
    public class ApplicationUsageReportExport : BusinessBase, IApplicationUsageReportExport
    {
        #region Member variables

        /// <summary>
        /// The export
        /// </summary>
        private readonly IExport _export;

        /// <summary>
        /// The search type repository.
        /// </summary>
        private readonly ISearchTypeRepository _searchTypeRepository;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The _excel generator
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The event producer
        /// </summary>
        private readonly IEventProducer _eventProducer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageReportExport"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="export">The export.</param>
        /// <param name="searchTypeRepository">The search type repository.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="eventProducer">The event producer.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public ApplicationUsageReportExport(string subSiteCode, IExport export, ISearchTypeRepository searchTypeRepository, ICompanyListProvider companyListProvider, IExcelGenerator excelGenerator, IAppUserRepository appUserRepository, IMailManager mailManager, IEventProducer eventProducer)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _export = export;
            _searchTypeRepository = searchTypeRepository;
            _companyListProvider = companyListProvider;
            _excelGenerator = excelGenerator;
            _appUserRepository = appUserRepository;
            _mailManager = mailManager;
            _eventProducer = eventProducer;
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
            _export.SubSiteCode = subSiteCode;
            _companyListProvider.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _eventProducer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _export.UiCultureCode = uiCultureCode;
            _companyListProvider.UiCultureCode = uiCultureCode;
            _excelGenerator.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _eventProducer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the application usage report.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        public void SendApplicationUsageReport(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            var data = Mapper.Map<ApplicationUsageReportRequest, ExportClassicApplicationUsageReportEvent> (applicationUsageReportRequest);
            _eventProducer.Produce(ExportReportName.ClassicApplicationUsageReport, ExportReportRoutingKey.GetKey(ExportReportName.ClassicApplicationUsageReport), data);
        }

        /// <summary>
        /// Sends the application usage report.
        /// </summary>
        public void Send(ApplicationUsageReportRequest request)
        {
            if (request != null)
            {
                var companyIds = request.CompanyIds as List<int>;
                if (request.CompanyIds == null || request.CompanyIds.Count == 0)
                {
                    var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                    request.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
                }
                else if (companyIds != null && companyIds[0] == Core.Common.Constants.GovernmentCompanyIdentity.GovernmentCompany)
                {
                    var companyData = _companyListProvider.GetGovernmentCompanies();
                    request.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
                }
                request.SearchTypeIds = ReportUtility.GetSearchIdsBySearchType(request.SearchTypeName);
                var applicationExportSolrData = _export.GetApplicationDataToExport(request);
                var searchTypeIds = request.SearchTypeIds.Select(decimal.Parse).ToList();
                var searchType = _searchTypeRepository.GetSearchTypes(searchTypeIds);
                if (applicationExportSolrData != null)
                {
                    GetFinalDataForExport(applicationExportSolrData.WeeklyData, Core.Solr.Field.AppUsageIndex.Week, searchType, applicationExportSolrData);
                    GetFinalDataForExport(applicationExportSolrData.MonthlyData, Core.Solr.Field.AppUsageIndex.Month, searchType, applicationExportSolrData);
                    GetFinalDataForExport(applicationExportSolrData.QuarterlyData, Core.Solr.Field.AppUsageIndex.Quarter, searchType, applicationExportSolrData);
                    GetFinalDataForExport(applicationExportSolrData.YearlyData, Core.Solr.Field.AppUsageIndex.Year, searchType, applicationExportSolrData);
                }
                var export = _excelGenerator.Export(request, applicationExportSolrData, searchType);
                Send(request.UserId, export);
            }
        }

        /// <summary>
        /// Gets the final data for export.
        /// </summary>
        /// <param name="exportDatas">The export datas.</param>
        /// <param name="periodColName">Name of the period column.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="exportReportData">The export report data.</param>
        private static void GetFinalDataForExport(List<ExportData> exportDatas, string periodColName, IEnumerable<SearchType> searchTypes, ExportReportData exportReportData)
        {
            var enumerable = searchTypes as SearchType[] ?? searchTypes.ToArray();
            var totalData = GetExportData(exportDatas, enumerable, false);
            if (periodColName == Core.Solr.Field.AppUsageIndex.Week)
            {
                exportReportData.ExportWeeklyData = totalData;
                exportReportData.ExportWeeklyUserData = GetExportData(exportDatas, enumerable, true);
            }
            else if (periodColName == Core.Solr.Field.AppUsageIndex.Month)
            {
                exportReportData.ExportMonthlyData = totalData;
                exportReportData.ExportMonthlyUserData = GetExportData(exportDatas, enumerable, true);
            }
            else if (periodColName == Core.Solr.Field.AppUsageIndex.Quarter)
            {
                exportReportData.ExportQuarterlyData = totalData;
                exportReportData.ExportQuarterlyUserData = GetExportData(exportDatas, enumerable, true);
            }
            else if (periodColName == Core.Solr.Field.AppUsageIndex.Year)
            {
                exportReportData.ExportYearlyData = totalData;
                exportReportData.ExportYearlyUserData = GetExportData(exportDatas, enumerable, true);
            }
        }

        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <param name="exportDatas">The export datas.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="isUniqueUser">if set to <c>true</c> [is unique user].</param>
        /// <returns>Returns the total record of export data based on search type</returns>
        private static List<ExportData> GetExportData(List<ExportData> exportDatas, IEnumerable<SearchType> searchTypes, bool isUniqueUser)
        {
            var exportReportData = new List<ExportData>();
            var applicationUsageExportData = new Dictionary<string, string>();

            if (exportDatas != null && exportDatas.Count > 0)
            {
                foreach (var item in searchTypes)
                {
                    applicationUsageExportData.Add(Convert.ToString(item.SearchTypeID, CultureInfo.InvariantCulture), item.Name);
                }
                exportReportData = GetExportReportData(exportDatas, applicationUsageExportData, isUniqueUser);
            }
            return exportReportData;
        }

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <param name="exportDatas">The export datas.</param>
        /// <param name="applicationUsageExportData">The application usage export data.</param>
        /// <param name="isUniqueUser">if set to <c>true</c> [is unique user].</param>
        /// <returns>Returns the total record of export data based on search type</returns>
        private static List<ExportData> GetExportReportData(List<ExportData> exportDatas, Dictionary<string, string> applicationUsageExportData, bool isUniqueUser)
        {
            var exportReportData = new List<ExportData>();
            var subType = 0;
            var year = 0;
            foreach (var dr in exportDatas)
            {
                if (dr.Year == year && dr.Subtype == subType)
                {
                    subType = dr.Subtype;
                    year = dr.Year;
                }
                else
                {
                    var data = new ExportData { ReportType = dr.Subtype == 0 ? Convert.ToString(dr.Year, CultureInfo.InvariantCulture) : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Convert.ToString(dr.Year, CultureInfo.InvariantCulture), "-", dr.Subtype) };
                    if (isUniqueUser)
                    {

                        var allSearchType = exportDatas.Where(item => item.Year == dr.Year && item.Subtype == dr.Subtype)
                        .Where(i => applicationUsageExportData.ContainsKey(Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)))
                        .ToDictionary(i => applicationUsageExportData[Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)], i => Convert.ToInt32(i.UniqueUsers, CultureInfo.InvariantCulture));
                        data.TotalSearchTypes = allSearchType;
                        exportReportData.Add(data);
                    }
                    else
                    {
                        var allSearchType = exportDatas.Where(item => item.Year == dr.Year && item.Subtype == dr.Subtype)
                       .Where(i => applicationUsageExportData.ContainsKey(Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)))
                       .ToDictionary(i => applicationUsageExportData[Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)], i => i.SearchesTotal);
                        data.TotalSearchTypes = allSearchType;
                        exportReportData.Add(data);
                    }
                    subType = dr.Subtype;
                    year = dr.Year;
                }
            }
            return exportReportData;
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="reportData">The report data.</param>
        private void Send(int exportedBy, byte[] reportData)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(Core.Common.Constants.ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(Core.Common.Constants.ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.ApplicationUsageReport;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, TextResourceManager.GetResource(TextResourceKeys.AdminApplicationUsageHeader, UiCultureCode) }, { Core.Common.Constants.Placeholder.MessageText, TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode) } };
            _mailManager.Subject = TextResourceManager.GetResource(TextResourceKeys.AdminApplicationUsageHeader, UiCultureCode);
            using (var stream = new MemoryStream(reportData))
            {
                mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", TextResourceManager.GetResource(TextResourceKeys.AdminApplicationUsageHeader, UiCultureCode), Core.Common.Constants.FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(Core.Common.Constants.ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        #endregion
    }
}
