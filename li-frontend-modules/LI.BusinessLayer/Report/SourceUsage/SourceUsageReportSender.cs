using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Search.Source;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using static System.FormattableString;
using NewExportRequest = LI.Model.BusinessModel.Reports.SourceUsage.ExportRequest;
using NewSourceUsageReportRequest = LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report sender class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISourceUsageReportSender" />
    public class SourceUsageReportSender : BusinessBase, ISourceUsageReportSender
    {
        #region Member variables

        /// <summary>
        /// The event producer
        /// </summary>
        private readonly IEventProducer _eventProducer;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The application user repository
        /// </summary>
        /// 
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The source usage report exporter
        /// </summary>
        private readonly ISourceUsageReportExporter _sourceUsageReportExporter;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The _excel generator
        /// </summary>
        private readonly ISourceUsageReportExcelGenerator _excelGenerator;

        /// <summary>
        /// The source list provider
        /// </summary>
        private readonly ISourceListProvider _sourceListProvider;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The yearly list
        /// </summary>
        private List<string> _yearlyList;

        /// <summary>
        /// The publisher and publication cache
        /// </summary>
        private readonly IUsageLogPublisherAndPublicationCache _publisherAndPublicationCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="sourceUsageReportExporter">The source usage report exporter.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="sourceListProvider">The source list provider.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        /// <param name="publisherAndPublicationCache">The publisher and publication cache.</param>
        /// <param name="companyRepository">The company repository.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public SourceUsageReportSender(string subSiteCode, IMailManager mailManager, IAppUserRepository appUserRepository,
            IEventProducer eventProducer, ISourceUsageReportExporter sourceUsageReportExporter,
            ICompanyListProvider companyListProvider,
            ISourceListProvider sourceListProvider, ISourceUsageReportExcelGenerator excelGenerator, IUsageLogPublisherAndPublicationCache publisherAndPublicationCache, ICompanyRepository companyRepository)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _eventProducer = eventProducer;
            _sourceUsageReportExporter = sourceUsageReportExporter;
            _companyListProvider = companyListProvider;
            _sourceListProvider = sourceListProvider;
            _excelGenerator = excelGenerator;
            _publisherAndPublicationCache = publisherAndPublicationCache;
            _companyRepository = companyRepository;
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
            _eventProducer.SubSiteCode = subSiteCode;
            _sourceUsageReportExporter.SubSiteCode = subSiteCode;
            _sourceListProvider.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
            _publisherAndPublicationCache.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _companyListProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _eventProducer.UiCultureCode = uiCultureCode;
            _sourceUsageReportExporter.UiCultureCode = uiCultureCode;
            _sourceListProvider.UiCultureCode = uiCultureCode;
            _excelGenerator.UiCultureCode = uiCultureCode;
            _publisherAndPublicationCache.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _companyListProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        public void SendChartData(NewSourceUsageReportRequest sourceUsageReportRequest)
        {
            if (sourceUsageReportRequest != null)
            {
                var data = Mapper.Map<NewSourceUsageReportRequest, ExportSourceUsageReportEvent>(sourceUsageReportRequest);
                _eventProducer.Produce(ExportReportName.SourceUsageReport, ExportReportRoutingKey.GetKey(ExportReportName.SourceUsageReport), data);
            }
        }

        /// <summary>
        /// Sends the specified source usage report request.
        /// </summary>
        /// <param name="request">The request.</param>
        public void Send(NewSourceUsageReportRequest request)
        {
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                var exportRequest = new NewExportRequest
                {
                    IsPublicationTitleAvailable = request.CompanyIds.Count == 0 && request.PublicationTitles.HasItem(),
                    IsCompanySelected = true,
                    IsApplyUniqueUser = request.IsApplyUniqueUser
                };
                if (request.AccountManagers.Any())
                {
                    SetCompanyIdsByAccountManagers(request);
                }
                else if (!request.CompanyIds.Any())
                {
                    exportRequest.IsCompanySelected = false;
                    var companyIds = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                    if (companyIds.HasItem())
                    {
                        request.CompanyIds.AddRange(companyIds.Select(item => item.CompanyId).ToList());
                    }
                }
                exportRequest.SourceUsageReportRequest = request;
                var sourceExportSolrData = exportRequest.IsCompanySelected ? _sourceUsageReportExporter.GetExportDataWithAllDepartments(exportRequest) : _sourceUsageReportExporter.GetExportDataForPublisher(exportRequest);
                string fileName;
                if (request.CompanyIds.Count == 1)
                {
                    var companyName = _companyRepository.GetCompanyNameById(request.CompanyIds.First());
                    fileName = Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(request.IsApplyUniqueUser ? TextResourceKeys.UniqueUsersReportChartHeaderText : TextResourceKeys.TotalUsageReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)} - {Regex.Replace(companyName, FileRegex.ValidFileName, "", RegexOptions.None, TimeSpan.FromSeconds(60))}");
                }
                else
                {
                    fileName = Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(request.IsApplyUniqueUser ? TextResourceKeys.UniqueUsersReportChartHeaderText : TextResourceKeys.TotalUsageReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}");
                }
                if (sourceExportSolrData != null && sourceExportSolrData.SourceUsageExportData.Count > 0)
                {
                    exportRequest.SourceUsageReportExportData = SourceUsageReportDataForExport(exportRequest, sourceExportSolrData);
                    var export = _excelGenerator.Export(exportRequest);
                    Send(request, export, fileName);
                }
                else
                {
                    Send(request, fileName);
                }

            }
        }

        /// <summary>
        /// Sets the company ids by account managers.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        private void SetCompanyIdsByAccountManagers(NewSourceUsageReportRequest request)
        {
            var companyIds = _companyListProvider.GetCompanyIdsByAccountManagers(request.AccountManagers);
            if (companyIds.HasItem())
            {
                request.CompanyIds.AddRange(companyIds);
            }
        }

        /// <summary>
        /// Source usage report data for export.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="sourceExportSolrData">The source export solr data.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        private SourceUsageReportExportData SourceUsageReportDataForExport(NewExportRequest exportRequest, SourceUsageReportExportData sourceExportSolrData)
        {
            var sourceUsageReportExportData = new SourceUsageReportExportData();
            var allSearchTypes = new Dictionary<string, string>();
            var sourceUsageExportData = sourceExportSolrData.SourceUsageExportData;
            var allPublisherWithTitle = _publisherAndPublicationCache.GetPublisherWithTitleCache(exportRequest.SourceUsageReportRequest.Publishers);
            if (string.Equals(exportRequest.SourceUsageReportRequest.ReportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                _yearlyList = CreateTableForYearExport(exportRequest.SourceUsageReportRequest.StartDate, exportRequest.SourceUsageReportRequest.EndDate, allSearchTypes);
                if (sourceUsageExportData != null)
                {
                    sourceUsageReportExportData = exportRequest.IsPublicationTitleAvailable || exportRequest.IsCompanySelected ?
                          ProcessYearWiseDataForPublicationTitle(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, true)], allPublisherWithTitle, allSearchTypes, exportRequest)
                        : ProcessDataForSourceUsageYearExport(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, true)], allPublisherWithTitle, allSearchTypes, exportRequest.IsApplyUniqueUser);
                    sourceUsageReportExportData.ViewHeader = allSearchTypes;
                }
            }
            else
            {
                var allSearchTypesView = CreateTableForExport(exportRequest.SourceUsageReportRequest.ReportPeriod, exportRequest.SourceUsageReportRequest.StartDate, exportRequest.SourceUsageReportRequest.EndDate);
                if (sourceUsageExportData != null)
                {
                    sourceUsageReportExportData = exportRequest.IsPublicationTitleAvailable || exportRequest.IsCompanySelected ?
                      ProcessDataForPublicationTitle(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, false)], allPublisherWithTitle, allSearchTypesView, sourceUsageReportExportData, exportRequest, UiCultureCode)
                    : ProcessDataForSourceUsageExport(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, false)], allPublisherWithTitle, allSearchTypesView, sourceUsageReportExportData, exportRequest.IsApplyUniqueUser);
                }
                sourceUsageReportExportData.ViewHeader = allSearchTypesView;
            }
            if (!exportRequest.IsCompanySelected && !exportRequest.SourceUsageReportRequest.Publishers.HasItem() && !exportRequest.SourceUsageReportRequest.PublicationTitles.HasItem() && !exportRequest.SourceUsageReportRequest.SourceTypes.HasItem())
            {
                AppendPublicationTitles(allPublisherWithTitle, sourceUsageReportExportData, exportRequest.IsApplyUniqueUser, exportRequest.SourceUsageReportRequest.ReportPeriod);
            }
            else if (exportRequest.IsCompanySelected)
            {
                var sourceUsagesData = GetSourceSelectionData(exportRequest.SourceUsageReportRequest.CompanyIds.ElementAt(0), exportRequest.SourceUsageReportRequest.SubSiteId, exportRequest.SourceUsageReportRequest.Publishers, exportRequest.SourceUsageReportRequest.SourceTypes);
                if (!exportRequest.SourceUsageReportRequest.PublicationTitles.HasItem())
                {
                    AppendPublicationTitles(sourceUsagesData, sourceUsageReportExportData, exportRequest.IsApplyUniqueUser, exportRequest.SourceUsageReportRequest.ReportPeriod);
                }
            }
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Gets the source usage export period.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="isYearly">if set to <c>true</c> [is yearly].</param>
        /// <returns>
        /// Returns String
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S3358:Ternary operators should not be nested")]
        public static string GetSourceUsageExportPeriod(NewExportRequest exportRequest, bool isYearly)
        {
            if (isYearly)
            {
                const string separator = ",";
                return exportRequest.IsPublicationTitleAvailable
                    ? string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.CompanyId, separator, AppUsageIndex.UniqueUsers)
                    : exportRequest.IsCompanySelected
                    ? string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Department, separator, AppUsageIndex.UniqueUsers)
                    : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers);
            }
            else
            {
                return exportRequest.IsPublicationTitleAvailable
                    ? AppUsageIndex.CompanyId
                    : exportRequest.IsCompanySelected ? AppUsageIndex.Department : AppUsageIndex.Year;
            }
        }

        /// <summary>
        /// Processes the data for publication title.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns the source usage export data.
        /// </returns>
        private SourceUsageReportExportData ProcessDataForPublicationTitle(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData, NewExportRequest exportRequest, string uiCultureCode)
        {
            return exportRequest.IsApplyUniqueUser ? ProcessDataForPublicationTitleForUniqueUser(resultData, publishers, searchTypes, sourceUsageReportExportData, exportRequest, uiCultureCode) : ProcessDataForPublicationTitleForTotalView(resultData, publishers, searchTypes, sourceUsageReportExportData, exportRequest, uiCultureCode);
        }

        /// <summary>
        /// Processes the data for publication title for unique user.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns the source usage export data.
        /// </returns>
        private SourceUsageReportExportData ProcessDataForPublicationTitleForUniqueUser(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData, NewExportRequest exportRequest, string uiCultureCode)
        {
            var viewUserExport = new List<SourceUsageExportData>();
            var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
            foreach (var key in resultData.Keys)
            {
                var allSearchTypesMonthlyUser = new Dictionary<string, string>();
                var userExportReport = new SourceUsageExportData();
                if (!string.Equals(key, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                {
                    userExportReport.IsSourceUsage = true;
                    var publisherAndPublicationTitle = resultData[key].Select(count => count.PublisherAndPublicationTitle).FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(publisherAndPublicationTitle))
                    {
                        GetUserExportDataForUniqueUser(publishers, exportRequest, publisherAndPublicationTitle, key, companyData, userExportReport, uiCultureCode);
                    }
                }
                else
                {
                    userExportReport.Company = CompanyFilterType.AllCompanies;
                }
                GetSearchTypeMonthlyCountForUniqueUser(resultData, searchTypes, key, allSearchTypesMonthlyUser);
                userExportReport.TotalSearchTypes = allSearchTypesMonthlyUser;
                viewUserExport.Add(userExportReport);
            }
            sourceUsageReportExportData.ExportUserData = viewUserExport;
            if (exportRequest.IsCompanySelected)
            {
                GetTotalUsageFromTitlesForUniqueUser(sourceUsageReportExportData);
            }
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Processes the data for publication title for total view.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        private SourceUsageReportExportData ProcessDataForPublicationTitleForTotalView(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData, NewExportRequest exportRequest, string uiCultureCode)
        {
            var viewExport = new List<SourceUsageExportData>();
            var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
            foreach (var key in resultData.Keys)
            {
                var allSearchTypesMonthly = new Dictionary<string, string>();
                var exportReport = new SourceUsageExportData();
                if (!string.Equals(key, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                {
                    var publisherAndPublicationTitle = resultData[key].Select(count => count.PublisherAndPublicationTitle).FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(publisherAndPublicationTitle))
                    {
                        GetUserExportDataForTotalView(publishers, exportRequest, publisherAndPublicationTitle, key, exportReport, companyData, uiCultureCode);
                    }
                    exportReport.IsSourceUsage = true;
                }
                else
                {
                    exportReport.Company = CompanyFilterType.AllCompanies;
                }
                GetSearchTypeMonthlyCountForTotalView(resultData, searchTypes, key, allSearchTypesMonthly);
                exportReport.TotalSearchTypes = allSearchTypesMonthly;
                viewExport.Add(exportReport);
            }
            sourceUsageReportExportData.ExportViewData = viewExport;
            if (exportRequest.IsCompanySelected)
            {
                GetTotalUsageFromTitlesForTotalView(sourceUsageReportExportData);
            }
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Gets the search type monthly total view count.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="key">The key.</param>
        /// <param name="allSearchTypesMonthly">All search types monthly.</param>
        private static void GetSearchTypeMonthlyCountForTotalView(Dictionary<string, List<SourceReportExportData>> resultData, Dictionary<string, string> searchTypes, string key, Dictionary<string, string> allSearchTypesMonthly)
        {
            foreach (var reportData in resultData[key])
            {
                var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                if (allSearchTypesMonthly.ContainsKey(column))
                {
                    var countValueSearchTypeMonthly = Convert.ToInt32(allSearchTypesMonthly[column], CultureInfo.InvariantCulture) + reportData.TotalViewCount;
                    allSearchTypesMonthly[column] = countValueSearchTypeMonthly.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    allSearchTypesMonthly.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.TotalViewCount.ToString(CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>
        /// Gets the search type monthly count for unique user.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="key">The key.</param>
        /// <param name="allSearchTypesMonthlyUser">All search types monthly user.</param>
        private static void GetSearchTypeMonthlyCountForUniqueUser(Dictionary<string, List<SourceReportExportData>> resultData, Dictionary<string, string> searchTypes, string key, Dictionary<string, string> allSearchTypesMonthlyUser)
        {
            foreach (var reportData in resultData[key])
            {
                var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                if (allSearchTypesMonthlyUser.ContainsKey(column))
                {
                    var countValueForAllSearchTypeMonthlyUser = Convert.ToInt32(allSearchTypesMonthlyUser[column], CultureInfo.InvariantCulture) + reportData.UniqueUserViewCount;
                    allSearchTypesMonthlyUser[column] = countValueForAllSearchTypeMonthlyUser.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    allSearchTypesMonthlyUser.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.UniqueUserViewCount.ToString(CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>
        /// Gets the user export data for total view.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="publisherAndPublicationTitle">The publisher and publication title.</param>
        /// <param name="key">The key.</param>
        /// <param name="exportReport">The export report.</param>
        /// <param name="companyData">The company data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GetUserExportDataForTotalView(ICollection<PublicationData> publishers, NewExportRequest exportRequest, string publisherAndPublicationTitle, string key, SourceUsageExportData exportReport, ICollection<CompanyData> companyData, string uiCultureCode)
        {
            var publisherKeySplit = publisherAndPublicationTitle.Split('±');
            var keySplit = key.Split('±');
            if (exportRequest.IsPublicationTitleAvailable)
            {
                exportReport.Company = companyData.FirstOrDefault(item => item.CompanyId == Convert.ToInt32(keySplit[0].Trim(), CultureInfo.InvariantCulture))?.CompanyName;
                GetCompanyType(companyData, keySplit[0], exportReport, uiCultureCode);
            }
            else
            {
                exportReport.Department = keySplit[0];
            }
            exportReport.Publisher = publisherKeySplit[0].Trim();
            SetSourceUsageExportData(exportReport, publishers, publisherKeySplit[1].Trim());
        }

        /// <summary>
        /// Gets the user export data for unique user.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="publisherAndPublicationTitle">The publisher and publication title.</param>
        /// <param name="key">The key.</param>
        /// <param name="companyData">The company data.</param>
        /// <param name="userExportReport">The user export report.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GetUserExportDataForUniqueUser(ICollection<PublicationData> publishers, NewExportRequest exportRequest, string publisherAndPublicationTitle, string key, ICollection<CompanyData> companyData, SourceUsageExportData userExportReport, string uiCultureCode)
        {
            var publisherKeySplit = publisherAndPublicationTitle.Split('±');
            var keySplit = key.Split('±');
            if (exportRequest.IsPublicationTitleAvailable)
            {
                userExportReport.Company = companyData.FirstOrDefault(item => item.CompanyId == Convert.ToInt32(keySplit[0].Trim(), CultureInfo.InvariantCulture))?.CompanyName;
                GetCompanyType(companyData, keySplit[0], userExportReport, uiCultureCode);
            }
            else
            {
                userExportReport.Department = keySplit[0];
            }
            userExportReport.Publisher = publisherKeySplit[0].Trim();
            SetSourceUsageExportData(userExportReport, publishers, publisherKeySplit[1].Trim());
        }

        /// <summary>
        /// Gets the total usage from titles for unique user.
        /// </summary>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        private void GetTotalUsageFromTitlesForUniqueUser(SourceUsageReportExportData sourceUsageReportExportData)
        {
            var titlesList = sourceUsageReportExportData.ExportUserData.Select(x => x.Title).Distinct().ToList();
            foreach (var item in titlesList)
            {
                var exportYearlyUserDataForSelectedTitle = sourceUsageReportExportData.ExportUserData.Where(x => x.Title == item).ToList();
                sourceUsageReportExportData.ExportUserData.Add(SetSourceUsageExportData(item, exportYearlyUserDataForSelectedTitle, false));
            }
        }

        /// <summary>
        /// Gets the total usage from titles for total view.
        /// </summary>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        private void GetTotalUsageFromTitlesForTotalView(SourceUsageReportExportData sourceUsageReportExportData)
        {
            var titlesList = sourceUsageReportExportData.ExportViewData.Select(x => x.Title).Distinct().ToList();
            foreach (var item in titlesList)
            {
                var exportYearlyViewDataForSelectedTitle = sourceUsageReportExportData.ExportViewData.Where(x => x.Title == item).ToList();
                sourceUsageReportExportData.ExportViewData.Add(SetSourceUsageExportData(item, exportYearlyViewDataForSelectedTitle, false));
            }
        }

        /// <summary>
        /// Processes the data for source usage export.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns the source usage export data month wise.
        /// </returns>
        private static SourceUsageReportExportData ProcessDataForSourceUsageExport(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData, bool isApplyUniqueUser)
        {
            return isApplyUniqueUser ? ProcessDataForSourceUsageExportUniqueUser(resultData, publishers, searchTypes, sourceUsageReportExportData) : ProcessDataForSourceUsageExportTotalView(resultData, publishers, searchTypes, sourceUsageReportExportData);
        }

        /// <summary>
        /// Processes the data for source usage export unique user.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <returns>
        /// Returns the source usage export data month wise.
        /// </returns>
        private static SourceUsageReportExportData ProcessDataForSourceUsageExportUniqueUser(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData)
        {
            var viewUserExport = new List<SourceUsageExportData>();
            foreach (var key in resultData.Keys)
            {
                var allSearchTypesMonthlyUser = new Dictionary<string, string>();
                var keySplit = key.Split('±');
                var userExportReport = new SourceUsageExportData
                {
                    Publisher = keySplit[0].Trim(),
                };
                SetSourceUsageExportData(userExportReport, publishers, keySplit[1].Trim());
                foreach (var reportData in resultData[key])
                {
                    var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                    if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                    allSearchTypesMonthlyUser.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.UniqueUserViewCount.ToString(CultureInfo.InvariantCulture));
                }
                userExportReport.TotalSearchTypes = allSearchTypesMonthlyUser;
                viewUserExport.Add(userExportReport);
            }
            sourceUsageReportExportData.ExportUserData = viewUserExport;
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Processes the data for source usage export view.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <returns>
        /// Returns the source usage export data month wise.
        /// </returns>
        private static SourceUsageReportExportData ProcessDataForSourceUsageExportTotalView(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData)
        {
            var viewExport = new List<SourceUsageExportData>();
            foreach (var key in resultData.Keys)
            {
                var allSearchTypesMonthly = new Dictionary<string, string>();
                var keySplit = key.Split('±');
                var exportReport = new SourceUsageExportData
                {
                    Publisher = keySplit[0].Trim(),
                };
                SetSourceUsageExportData(exportReport, publishers, keySplit[1].Trim());
                foreach (var reportData in resultData[key])
                {
                    var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                    if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                    allSearchTypesMonthly.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.TotalViewCount.ToString(CultureInfo.InvariantCulture));
                }
                exportReport.TotalSearchTypes = allSearchTypesMonthly;
                viewExport.Add(exportReport);
            }
            sourceUsageReportExportData.ExportViewData = viewExport;
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Processes the year wise data for publication title.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <returns>
        /// Returns Source usage report export year wise data
        /// </returns>
        private SourceUsageReportExportData ProcessYearWiseDataForPublicationTitle(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, NewExportRequest exportRequest)
        {
            return exportRequest.IsApplyUniqueUser ? ProcessYearWiseDataForPublicationTitleForUniqueUser(resultData, publishers, exportRequest) : ProcessYearWiseDataForPublicationTitleForTotalView(resultData, publishers, searchTypes, exportRequest);
        }

        /// <summary>
        /// Processes the year wise data for publication title for total view.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        private SourceUsageReportExportData ProcessYearWiseDataForPublicationTitleForTotalView(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, NewExportRequest exportRequest)
        {
            var sourceUsageReportExportData = new SourceUsageReportExportData();
            var yearlyViewExport = new List<SourceUsageExportData>();
            var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
            foreach (var key in resultData.OrderBy(item => item.Key).Select(item => item.Key))
            {
                var yearlyExport = new SourceUsageExportData();
                var publisherAndPublicationTitle = resultData[key].Select(count => count.PublisherAndPublicationTitle).FirstOrDefault();
                var keySplit = key.Split('±');
                if (!string.Equals(key, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                {
                    AddSourceUsageYearExportForTotalView(exportRequest, yearlyExport, companyData, keySplit, UiCultureCode);
                    if (!string.IsNullOrWhiteSpace(publisherAndPublicationTitle))
                    {
                        GetUserExportDataYearlyForTotalView(publishers, publisherAndPublicationTitle, yearlyExport);
                    }
                    yearlyExport.IsSourceUsage = true;
                    yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, key);
                }
                else
                {
                    yearlyExport.Company = CompanyFilterType.AllCompanies;
                    yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, key);
                }
                yearlyViewExport.Add(yearlyExport);
            }
            sourceUsageReportExportData.ExportViewData = yearlyViewExport;
            if (exportRequest.IsCompanySelected)
            {
                GetYearlyTotalUsageTitlesForTotalView(sourceUsageReportExportData);
            }
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Processes the year wise data for publication title for unique user.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        private SourceUsageReportExportData ProcessYearWiseDataForPublicationTitleForUniqueUser(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, NewExportRequest exportRequest)
        {
            var sourceUsageReportExportData = new SourceUsageReportExportData();
            var yearlyViewUserExport = new List<SourceUsageExportData>();
            var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
            foreach (var key in resultData.OrderBy(item => item.Key).Select(item => item.Key))
            {
                var yearlyUserExport = new SourceUsageExportData();
                var publisherAndPublicationTitle = resultData[key].Select(count => count.PublisherAndPublicationTitle).FirstOrDefault();
                var keySplit = key.Split('±');
                if (!string.Equals(key, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                {
                    AddSourceUsageYearExportForUniqueUser(exportRequest, companyData, keySplit, yearlyUserExport, UiCultureCode);
                    if (!string.IsNullOrWhiteSpace(publisherAndPublicationTitle))
                    {
                        GetUserExportDataYearlyForUniqueUser(publishers, publisherAndPublicationTitle, yearlyUserExport);
                    }
                    yearlyUserExport.IsSourceUsage = true;
                    yearlyUserExport.TotalSearchTypes = GetYearlyTotalSearchTypesForUniqueUser(resultData, key);
                }
                else
                {
                    yearlyUserExport.Company = CompanyFilterType.AllCompanies;
                    yearlyUserExport.TotalSearchTypes = GetYearlyTotalSearchTypesForUniqueUser(resultData, key);
                }
                yearlyViewUserExport.Add(yearlyUserExport);
            }
            sourceUsageReportExportData.ExportUserData = yearlyViewUserExport;
            if (exportRequest.IsCompanySelected)
            {
                GetYearlyTotalUsageTitlesForUniqueUser(sourceUsageReportExportData);
            }
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Gets the yearly total usage titles for total view.
        /// </summary>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        private void GetYearlyTotalUsageTitlesForTotalView(SourceUsageReportExportData sourceUsageReportExportData)
        {
            var titlesList = sourceUsageReportExportData.ExportViewData.Select(x => x.Title).Distinct().ToList();
            foreach (var item in titlesList)
            {
                var exportYearlyViewDataForSelectedTitle = sourceUsageReportExportData.ExportViewData.Where(x => x.Title == item).ToList();
                sourceUsageReportExportData.ExportViewData.Add(SetSourceUsageExportData(item, exportYearlyViewDataForSelectedTitle, true));
            }
        }

        /// <summary>
        /// Gets the yearly total usage titles for unique user.
        /// </summary>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        private void GetYearlyTotalUsageTitlesForUniqueUser(SourceUsageReportExportData sourceUsageReportExportData)
        {
            var titlesList = sourceUsageReportExportData.ExportUserData.Select(x => x.Title).Distinct().ToList();
            foreach (var item in titlesList)
            {
                var exportYearlyUserDataForSelectedTitle = sourceUsageReportExportData.ExportUserData.Where(x => x.Title == item).ToList();
                sourceUsageReportExportData.ExportUserData.Add(SetSourceUsageExportData(item, exportYearlyUserDataForSelectedTitle, true));
            }
        }

        /// <summary>
        /// Gets the user export data yearly for total view.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <param name="publisherAndPublicationTitle">The publisher and publication title.</param>
        /// <param name="yearlyExport">The yearly export.</param>
        private static void GetUserExportDataYearlyForTotalView(ICollection<PublicationData> publishers, string publisherAndPublicationTitle, SourceUsageExportData yearlyExport)
        {
            var keySplit = publisherAndPublicationTitle.Split('±');
            yearlyExport.Publisher = keySplit[0].Trim();
            SetSourceUsageExportData(yearlyExport, publishers, keySplit[1].Trim());
        }

        /// <summary>
        /// Gets the user export data yearly for unique user.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <param name="publisherAndPublicationTitle">The publisher and publication title.</param>
        /// <param name="yearlyUserExport">The yearly user export.</param>
        private static void GetUserExportDataYearlyForUniqueUser(ICollection<PublicationData> publishers, string publisherAndPublicationTitle, SourceUsageExportData yearlyUserExport)
        {
            var keySplit = publisherAndPublicationTitle.Split('±');
            yearlyUserExport.Publisher = keySplit[0].Trim();
            SetSourceUsageExportData(yearlyUserExport, publishers, keySplit[1].Trim());
        }

        /// <summary>
        /// Adds the source usage year export.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="companyData">The company data.</param>
        /// <param name="keySplit">The key split.</param>
        /// <param name="yearlyUserExport">The yearly user export.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void AddSourceUsageYearExportForUniqueUser(NewExportRequest exportRequest, ICollection<CompanyData> companyData, string[] keySplit, SourceUsageExportData yearlyUserExport, string uiCultureCode)
        {
            if (exportRequest.IsPublicationTitleAvailable)
            {
                yearlyUserExport.Company = companyData.FirstOrDefault(item => item.CompanyId == Convert.ToInt32(keySplit[0], CultureInfo.InvariantCulture))?.CompanyName;
                GetCompanyType(companyData, keySplit[0], yearlyUserExport, uiCultureCode);
            }
            else
            {
                yearlyUserExport.Department = keySplit[0];
            }
        }

        /// <summary>
        /// Adds the source usage year export.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="yearlyExport">The yearly export.</param>
        /// <param name="companyData">The company data.</param>
        /// <param name="keySplit">The key split.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void AddSourceUsageYearExportForTotalView(NewExportRequest exportRequest, SourceUsageExportData yearlyExport, ICollection<CompanyData> companyData, string[] keySplit, string uiCultureCode)
        {
            if (exportRequest.IsPublicationTitleAvailable)
            {
                yearlyExport.Company = companyData.FirstOrDefault(item => item.CompanyId == Convert.ToInt32(keySplit[0], CultureInfo.InvariantCulture))?.CompanyName;
                GetCompanyType(companyData, keySplit[0], yearlyExport, uiCultureCode);
            }
            else
            {
                yearlyExport.Department = keySplit[0];
            }
        }

        /// <summary>
        /// Processes the data for source usage year export.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns the source usage export data year wise.
        /// </returns>
        private SourceUsageReportExportData ProcessDataForSourceUsageYearExport(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes, bool isApplyUniqueUser)
        {
            return isApplyUniqueUser ? ProcessDataForSourceUsageYearExportForUniqueUser(resultData, publishers) : ProcessDataForSourceUsageYearExportForTotalUsage(resultData, publishers, searchTypes);
        }

        /// <summary>
        /// Processes the data for source usage year export for total usage.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        private SourceUsageReportExportData ProcessDataForSourceUsageYearExportForTotalUsage(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers, Dictionary<string, string> searchTypes)
        {
            var sourceUsageReportExportData = new SourceUsageReportExportData();
            var yearlyViewExport = new List<SourceUsageExportData>();
            foreach (var key in resultData.OrderBy(item => item.Key).Select(item => item.Key))
            {
                var yearlyExport = new SourceUsageExportData();
                var keySplit = key.Split('±');
                yearlyExport.Publisher = keySplit[0].Trim();
                SetSourceUsageExportData(yearlyExport, publishers, keySplit[1].Trim());
                yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, key);
                yearlyViewExport.Add(yearlyExport);
            }
            sourceUsageReportExportData.ExportViewData = yearlyViewExport;
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Processes the data for source usage year export for unique user.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        private SourceUsageReportExportData ProcessDataForSourceUsageYearExportForUniqueUser(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publishers)
        {
            var sourceUsageReportExportData = new SourceUsageReportExportData();
            var yearlyViewUserExport = new List<SourceUsageExportData>();
            foreach (var key in resultData.OrderBy(item => item.Key).Select(item => item.Key))
            {
                var yearlyUserExport = new SourceUsageExportData();
                var keySplit = key.Split('±');
                yearlyUserExport.Publisher = keySplit[0].Trim();
                SetSourceUsageExportData(yearlyUserExport, publishers, keySplit[1].Trim());
                yearlyUserExport.TotalSearchTypes = GetYearlyTotalSearchTypesForUniqueUser(resultData, key);
                yearlyViewUserExport.Add(yearlyUserExport);
            }
            sourceUsageReportExportData.ExportUserData = yearlyViewUserExport;
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Sets the source usage export data.
        /// </summary>
        /// <param name="sourceUsageExportData">The source usage export data.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="title">The title.</param>
        private static void SetSourceUsageExportData(SourceUsageExportData sourceUsageExportData, ICollection<PublicationData> publishers, string title)
        {
            sourceUsageExportData.Sources = title;
            sourceUsageExportData.OtherSources = title;
            if (publishers.HasItem())
            {
                var publicationTitleData = publishers.FirstOrDefault(item => item.DisplayCode == title.ToString(CultureInfo.InvariantCulture));
                if (publicationTitleData != null && !string.IsNullOrWhiteSpace(publicationTitleData.PublicationTitle))
                {
                    sourceUsageExportData.Title = publicationTitleData.PublicationTitle.Trim();
                    sourceUsageExportData.SourceType = !string.IsNullOrWhiteSpace(publicationTitleData.SourceType) ? publicationTitleData.SourceType.Trim() : null;
                    sourceUsageExportData.Isbn = !string.IsNullOrWhiteSpace(publicationTitleData.Isbn) ? publicationTitleData.Isbn.Trim() : null;
                }
            }
            if (sourceUsageExportData.Title != null && sourceUsageExportData.Sources != null && string.Equals(sourceUsageExportData.Title.Trim(), sourceUsageExportData.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                sourceUsageExportData.Sources = string.Empty;
            }
        }

        /// <summary>
        /// Creates the table for year export.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="allSearchTypes">All search types.</param>
        /// <returns>Returns the list of total year report.</returns>
        private static List<string> CreateTableForYearExport(DateTime startDate, DateTime endDate, Dictionary<string, string> allSearchTypes)
        {
            var periods = new List<string>();
            for (var year = startDate.Year; year <= endDate.Year; year++)
            {
                allSearchTypes.Add(year.ToString(CultureInfo.InvariantCulture), string.Empty);
                periods.Add(year.ToString(CultureInfo.InvariantCulture));
            }
            return periods;
        }

        /// <summary>
        /// Gets the source selection data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="sourceTypes">The source types.</param>
        /// <returns>
        /// Returns the source selection data.
        /// </returns>
        private List<PublicationData> GetSourceSelectionData(int companyId, int? subSiteId, ICollection<string> publishers, ICollection<string> sourceTypes)
        {
            var sourceRequest = new SourceRequest { CompanyId = companyId, PreventSorting = true, PreventFaceting = true, IsCompanyAccessRequested = true, IsAllSubSiteAccessRequested = !subSiteId.HasValue || subSiteId.Value == 0, SubSiteId = subSiteId };
            if (publishers.HasItem())
            {
                sourceRequest.NavigationFilters.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", SearchIndex.Publisher, NavigationSeparator.FieldValueSeparator, string.Join(NavigationSeparator.MultipleFilterSeparator, publishers)));
            }
            if (sourceTypes.HasItem())
            {
                sourceRequest.NavigationFilters.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", SearchIndex.SourceType, NavigationSeparator.FieldValueSeparator, string.Join(NavigationSeparator.MultipleFilterSeparator, sourceTypes)));
            }
            var sourceUsages = _sourceListProvider.GetSources(sourceRequest);
            var publisherData = new List<PublicationData>();
            if (sourceUsages != null && sourceUsages.Sources.Any())
            {
                publisherData.AddRange(sourceUsages.Sources.Select(source => new PublicationData
                {
                    PublisherName = source.PublisherName,
                    PublicationTitle = source.Title,
                    DisplayCode = source.DisplayCode,
                    Isbn = source.IsbnIssn,
                    SourceType = source.SourceType
                }));
            }
            return publisherData;
        }

        /// <summary>
        /// Appends the publication titles.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="isApplyUniqueUser">if set to <c>true</c> [is apply unique user].</param>
        /// <param name="reportPeriod">The report period.</param>
        private void AppendPublicationTitles(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, bool isApplyUniqueUser, string reportPeriod)
        {
            if (publisherWithPublicationTitles.HasItem())
            {
                if (string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
                {
                    if (isApplyUniqueUser)
                    {
                        AppendPublicationTitleYearForUniqueUser(publisherWithPublicationTitles, sourceUsageReportExportData, UiCultureCode);
                    }
                    else
                    {
                        AppendPublicationTitleYearForTotalView(publisherWithPublicationTitles, sourceUsageReportExportData, UiCultureCode);
                    }
                }
                else
                {
                    if (isApplyUniqueUser)
                    {
                        AppendPublicationTitleForUniqueUser(publisherWithPublicationTitles, sourceUsageReportExportData, UiCultureCode);
                    }
                    else
                    {
                        AppendPublicationTitleForTotalView(publisherWithPublicationTitles, sourceUsageReportExportData, UiCultureCode);
                    }
                }
            }
        }

        /// <summary>
        /// Appends the publication title for total view.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void AppendPublicationTitleForTotalView(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if (sourceUsageReportExportData.ExportViewData.HasItem())
            {
                displayCodesViews = sourceUsageReportExportData.ExportViewData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewExportData = SetSourceUsageExportDataByPublicationData(publicationData, uiCultureCode);
                UpdateSourceData(viewExportData);
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportViewData?.Add(viewExportData);
            }
        }

        /// <summary>
        /// Appends the publication title for unique user.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void AppendPublicationTitleForUniqueUser(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if (sourceUsageReportExportData.ExportUserData.HasItem())
            {
                displayCodesViews = sourceUsageReportExportData.ExportUserData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewUserExportData = SetSourceUsageExportDataByPublicationData(publicationData, uiCultureCode);
                UpdateSourceData(viewUserExportData);
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportUserData?.Add(viewUserExportData);
            }
        }

        /// <summary>
        /// Appends the publication title year for total view.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void AppendPublicationTitleYearForTotalView(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if (sourceUsageReportExportData.ExportViewData.HasItem())
            {
                displayCodesViews = sourceUsageReportExportData.ExportViewData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewYearExportData = SetSourceUsageExportDataByPublicationData(publicationData, uiCultureCode);
                UpdateSourceData(viewYearExportData);
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportViewData?.Add(viewYearExportData);
            }
        }

        /// <summary>
        /// Appends the publication title year for unique user.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void AppendPublicationTitleYearForUniqueUser(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if (sourceUsageReportExportData.ExportUserData.HasItem())
            {
                displayCodesViews = sourceUsageReportExportData.ExportUserData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewYearUserExportData = SetSourceUsageExportDataByPublicationData(publicationData, uiCultureCode);
                UpdateSourceData(viewYearUserExportData);
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportUserData?.Add(viewYearUserExportData);
            }
        }

        /// <summary>
        /// Sets the source usage export data by publication data.
        /// </summary>
        /// <param name="publicationData">The publication data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns Source usage export data
        /// </returns>
        private static SourceUsageExportData SetSourceUsageExportDataByPublicationData(PublicationData publicationData, string uiCultureCode)
        {
            return new SourceUsageExportData
            {
                Sources = publicationData.DisplayCode.Trim(),
                OtherSources = publicationData.DisplayCode.Trim(),
                Publisher = publicationData.PublisherName.Trim(),
                Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode),
                Title = publicationData.PublicationTitle,
                SourceType = publicationData.SourceType,
                Isbn = publicationData.Isbn
            };
        }

        /// <summary>
        /// Sets the source usage export data.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="userDataForSelectedTitle">The user data for selected title.</param>
        /// <param name="isYearlyExport">if set to <c>true</c> [is yearly export].</param>
        /// <returns>
        /// Returns Source usage export data
        /// </returns>
        private SourceUsageExportData SetSourceUsageExportData(string item, ICollection<SourceUsageExportData> userDataForSelectedTitle, bool isYearlyExport)
        {
            var sourceUsageExportData = userDataForSelectedTitle.ElementAt(0);
            return new SourceUsageExportData
            {
                Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, UiCultureCode),
                Title = item,
                Publisher = sourceUsageExportData.Publisher,
                SourceType = sourceUsageExportData.SourceType,
                Sources = sourceUsageExportData.Sources,
                Isbn = sourceUsageExportData.Isbn,
                IsSourceUsage = true,
                TotalSearchTypes = isYearlyExport ? GetYearlySearchTypes(userDataForSelectedTitle) : GetSearchTypes(userDataForSelectedTitle)
            };
        }

        /// <summary>
        /// Gets the type of the company.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <param name="companyKeySplit">The company key split.</param>
        /// <param name="userExport">The user export.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GetCompanyType(ICollection<CompanyData> companyData, string companyKeySplit, SourceUsageExportData userExport, string uiCultureCode)
        {
            var companyRecord = companyData.FirstOrDefault(item => item.CompanyId == Convert.ToInt32(companyKeySplit, CultureInfo.InvariantCulture));
            if (companyRecord != null)
            {
                userExport.CompanyType = !string.IsNullOrWhiteSpace(companyRecord.PilotType)
                    ? TextResourceManager.GetResource(TextResourceKeys.SourceUsageReportExportPilot, uiCultureCode)
                    : GetCompanyType(companyRecord.CompanyType, uiCultureCode);
            }
        }

        /// <summary>
        /// Sets the type of the company.
        /// </summary>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns the type of company
        /// </returns>
        private static string GetCompanyType(string companyType, string uiCultureCode)
        {
            var typeOfCompany = string.Empty;
            switch (companyType)
            {
                case CompanyType.Government:
                    typeOfCompany = TextResourceManager.GetResource(TextResourceKeys.SourceUsageReportExportGovernmentCompany, uiCultureCode);
                    break;
                case CompanyType.Regular:
                    typeOfCompany = TextResourceManager.GetResource(TextResourceKeys.SourceUsageReportExportRegularCompany, uiCultureCode);
                    break;
                case CompanyType.University:
                    typeOfCompany = TextResourceManager.GetResource(TextResourceKeys.SourceUsageReportExportUniversityCompany, uiCultureCode);
                    break;
            }
            return typeOfCompany;
        }

        /// <summary>
        /// Gets the search types year for selected condition.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns the list of search types.
        /// </returns>
        private Dictionary<string, string> GetSearchTypesYear(Dictionary<string, List<SourceReportExportData>> resultData, Dictionary<string, string> searchTypes, string key)
        {
            var allSearchTypesYear = new Dictionary<string, string>();
            var years = _yearlyList.Where(x => searchTypes.ContainsKey(Convert.ToString(x, CultureInfo.InvariantCulture))).ToList();
            if (years.Count > 0)
            {
                foreach (var year in years)
                {
                    var totalCounts = resultData[key].Where(item => item.Year == year).Select(count => count.TotalViewCount).ToList();
                    if (totalCounts.Count > 0)
                    {
                        foreach (var item in totalCounts)
                        {
                            if (!allSearchTypesYear.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                            {
                                allSearchTypesYear.Add(Convert.ToString(year, CultureInfo.InvariantCulture), item.ToString(CultureInfo.InvariantCulture));
                            }
                            else
                            {
                                var countValue = Convert.ToInt32(allSearchTypesYear[year], CultureInfo.InvariantCulture) + item;
                                allSearchTypesYear[year] = countValue.ToString(CultureInfo.InvariantCulture);
                            }
                        }
                    }
                }
            }
            return allSearchTypesYear;
        }

        /// <summary>
        /// Gets yearly the search types.
        /// </summary>
        /// <param name="sourceUsageExportData">The source usage export data.</param>
        /// <returns>
        /// Returns the list of search type.
        /// </returns>
        private Dictionary<string, string> GetYearlySearchTypes(ICollection<SourceUsageExportData> sourceUsageExportData)
        {
            var searchTypes = new Dictionary<string, string>();
            foreach (var year in _yearlyList)
            {
                var totalSearchType = 0;
                foreach (var item in sourceUsageExportData.Where(item => item.TotalSearchTypes.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture))).Select(item => item.TotalSearchTypes[year]))
                {
                    if (!searchTypes.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                    {
                        totalSearchType += Convert.ToInt32(item, CultureInfo.InvariantCulture);
                        searchTypes.Add(Convert.ToString(year, CultureInfo.InvariantCulture), item.ToString(CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        totalSearchType += Convert.ToInt32(item, CultureInfo.InvariantCulture);
                        searchTypes[year] = totalSearchType.ToString(CultureInfo.InvariantCulture);
                    }
                }
            }
            return searchTypes;
        }

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <param name="sourceUsageExportData">The source usage export data.</param>
        /// <returns>
        /// Returns the list of search types.
        /// </returns>
        private static Dictionary<string, string> GetSearchTypes(ICollection<SourceUsageExportData> sourceUsageExportData)
        {
            var searchTypes = new Dictionary<string, string>();
            foreach (var rec in sourceUsageExportData.SelectMany(item => item.TotalSearchTypes))
            {
                if (!searchTypes.ContainsKey(Convert.ToString(rec.Key, CultureInfo.InvariantCulture)))
                {
                    searchTypes.Add(Convert.ToString(rec.Key, CultureInfo.InvariantCulture), rec.Value);
                }
                else
                {
                    var totalSearchType = Convert.ToInt32(searchTypes[rec.Key], CultureInfo.InvariantCulture) + Convert.ToInt32(rec.Value, CultureInfo.InvariantCulture);
                    searchTypes[rec.Key] = totalSearchType.ToString(CultureInfo.InvariantCulture);
                }
            }
            return searchTypes;
        }

        /// <summary>
        /// Gets yearly total search types for unique user.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns the list of search types.
        /// </returns>
        private Dictionary<string, string> GetYearlyTotalSearchTypesForUniqueUser(Dictionary<string, List<SourceReportExportData>> resultData, string key)
        {
            var searchTypes = new Dictionary<string, string>();
            foreach (var year in _yearlyList)
            {
                var uniqueUserCount = resultData[key].Where(item => item.Year == year).Select(count => count.UniqueUserViewCount).ToList();
                if (uniqueUserCount.HasItem())
                {
                    foreach (var item in uniqueUserCount)
                    {
                        if (!searchTypes.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                        {
                            searchTypes.Add(Convert.ToString(year, CultureInfo.InvariantCulture), item.ToString(CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            var countValue = Convert.ToInt32(searchTypes[year], CultureInfo.InvariantCulture) + item;
                            searchTypes[year] = countValue.ToString(CultureInfo.InvariantCulture);
                        }
                    }
                }
            }
            return searchTypes;
        }

        /// <summary>
        /// Creates the table for export.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns the filter of month or week for export.
        /// </returns>
        private static Dictionary<string, string> CreateTableForExport(string reportPeriod, DateTime startDate, DateTime endDate)
        {
            var periods = new List<string>();
            switch (reportPeriod)
            {
                case AppUsageIndex.Week:
                    periods.AddRange(ReportUtility.GetWeeksForExport(startDate, endDate, false));
                    break;
                case AppUsageIndex.Month:
                    periods.AddRange(ReportUtility.GetMonthsForExport(startDate, endDate, false));
                    break;
                case AppUsageIndex.Quarter:
                    periods.AddRange(ReportUtility.GetQuartersForExport(startDate, endDate, false));
                    break;
            }
            return periods.ToDictionary(period => period.ToString(CultureInfo.InvariantCulture), period => string.Empty);
        }

        /// <summary>
        /// Updates the source data.
        /// </summary>
        /// <param name="sourceUsageExportData">The source usage export data.</param>
        private static void UpdateSourceData(SourceUsageExportData sourceUsageExportData)
        {
            if (sourceUsageExportData.Title != null && sourceUsageExportData.Sources != null && string.Equals(sourceUsageExportData.Title.Trim(), sourceUsageExportData.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                sourceUsageExportData.Sources = string.Empty;
            }
        }

        /// <summary>
        /// Sends the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void Send(NewSourceUsageReportRequest request, byte[] reportData, string fileName)
        {
            var toEmails = SetToEmails(request.UserId, request.IsScheduledReportRequest, request.Email);
            foreach (var toEmail in toEmails)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
                var messageText = request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName, request.StartDate, request.EndDate, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode);
                var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText }, { Core.Common.Constants.Placeholder.MessageText, messageText } };
                _mailManager.Subject = fileName;
                using (var stream = new MemoryStream(reportData))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
        }

        /// <summary>
        /// Sends the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="subject">The subject.</param>
        private void Send(NewSourceUsageReportRequest request, string subject)
        {
            var toEmails = SetToEmails(request.UserId, request.IsScheduledReportRequest, request.Email);
            foreach (var toEmail in toEmails)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
                var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, subject) : subject;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText } };
                _mailManager.Subject = subject;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sets to emails.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="isScheduledReportRequest">if set to true, then it is scheduled report request.</param>
        /// <param name="emails">The emails.</param>
        /// <returns>
        /// Returns to emails
        /// </returns>
        private ICollection<string> SetToEmails(int exportedBy, bool isScheduledReportRequest, ICollection<string> emails)
        {
            var toEmails = new List<string>();
            if (isScheduledReportRequest)
            {
                toEmails.AddRange(emails);
            }
            else
            {
                toEmails.Add(_appUserRepository.GetEmailByUserId(exportedBy));
            }
            return toEmails;
        }

        /// <summary>
        /// Sets the subject text.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns subject text
        /// </returns>
        private string SetSubjectText(string scheduleType, string fileName)
        {
            var subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeWeekly, UiCultureCode), fileName);
            if (string.Equals(scheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase))
            {
                subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeMonthly, UiCultureCode), fileName);
            }
            return subjectText;
        }

        #endregion
    }
}
