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
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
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
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage export report class.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class SourceUsageReportExport : BusinessBase, ISourceUsageReportExport
    {
        #region Member variables

        /// <summary>
        /// The export
        /// </summary>
        private readonly IExport _export;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The _excel generator
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        /// <summary>
        /// The source list provider
        /// </summary>
        private readonly ISourceListProvider _sourceListProvider;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The is government company
        /// </summary>
        private bool _isGovernmentCompany;

        /// <summary>
        /// The department name
        /// </summary>
        private string _departmentName = DepartmentType.All;

        /// <summary>
        /// The yearly list
        /// </summary>
        private List<string> _yearlyList;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The event producer
        /// </summary>
        private readonly IEventProducer _eventProducer;

        /// <summary>
        /// The publisher and publication cache
        /// </summary>
        private readonly IUsageLogPublisherAndPublicationCache _publisherAndPublicationCache;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportExport"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="export">The export.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        /// <param name="sourceListProvider">The source list provider.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="publisherAndPublicationCache">The publisher and publication cache.</param>
        /// <param name="companyRepository">The company repository.</param>
        public SourceUsageReportExport(string subSiteCode, IExport export, ICompanyListProvider companyListProvider, IExcelGenerator excelGenerator, ISourceListProvider sourceListProvider, IPublisherRepository publisherRepository, IMailManager mailManager, IAppUserRepository appUserRepository,
            IEventProducer eventProducer, IUsageLogPublisherAndPublicationCache publisherAndPublicationCache, ICompanyRepository companyRepository)
        {
            _export = export;
            _companyListProvider = companyListProvider;
            _excelGenerator = excelGenerator;
            _sourceListProvider = sourceListProvider;
            _publisherRepository = publisherRepository;
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _eventProducer = eventProducer;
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
            _export.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
            _companyListProvider.SubSiteCode = subSiteCode;
            _sourceListProvider.SubSiteCode = subSiteCode;
            _eventProducer.SubSiteCode = subSiteCode;
            _publisherAndPublicationCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _export.UiCultureCode = uiCultureCode;
            _excelGenerator.UiCultureCode = uiCultureCode;
            _companyListProvider.UiCultureCode = uiCultureCode;
            _sourceListProvider.UiCultureCode = uiCultureCode;
            _eventProducer.UiCultureCode = uiCultureCode;
            _publisherAndPublicationCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the source usage report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        public void SendSourceUsageReport(SourceUsageReportRequest sourceUsageReportRequest)
        {
            var data = Mapper.Map<SourceUsageReportRequest, ExportClassicSourceUsageReportEvent>(sourceUsageReportRequest);
            _eventProducer.Produce(ExportReportName.ClassicSourceUsageReport, ExportReportRoutingKey.GetKey(ExportReportName.ClassicSourceUsageReport), data);
        }

        /// <summary>
        /// Sends the specified source usage report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        public void Send(SourceUsageReportRequest sourceUsageReportRequest)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                if (sourceUsageReportRequest != null)
                {
                    _isGovernmentCompany = false;
                    _yearlyList = new List<string>();
                    _departmentName = sourceUsageReportRequest.DepartmentName;
                    sourceUsageReportRequest.ReportPeriod = ReportUtility.TransformToFieldName(sourceUsageReportRequest.ReportPeriod);
                    var exportRequest = new ExportRequest
                    {
                        IsPublicationTitleAvailable = (sourceUsageReportRequest.CompanyIds == null || sourceUsageReportRequest.CompanyIds.Count == 0 || sourceUsageReportRequest.CompanyIds.ElementAt(0) == GovernmentCompanyIdentity.GovernmentCompany) && sourceUsageReportRequest.PublicationTitle != "0",
                        IsSingleCompanySelected = true
                    };
                    string fileName;
                    if (sourceUsageReportRequest.CompanyIds != null && sourceUsageReportRequest.CompanyIds.Count == 1)
                    {
                        var companyName = _companyRepository.GetCompanyNameById(sourceUsageReportRequest.CompanyIds.First());
                        fileName = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageHeader, UiCultureCode), Regex.Replace(companyName, FileRegex.ValidFileName, "", RegexOptions.None, TimeSpan.FromSeconds(60)));
                    }
                    else
                    {
                        fileName = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageHeader, UiCultureCode);
                    }
                    if (!IsPublisherCompanyValid(sourceUsageReportRequest))
                    {
                        SendSourceUsageReportToUser(sourceUsageReportRequest.ExportedBy, _excelGenerator.Export(exportRequest), fileName);
                    }
                    if (sourceUsageReportRequest.CompanyIds == null || sourceUsageReportRequest.CompanyIds.Count == 0)
                    {
                        exportRequest.IsSingleCompanySelected = false;
                        var companyData = _companyListProvider.GetCompaniesByName(string.Empty, sourceUsageReportRequest.IsPublisher, sourceUsageReportRequest.LoggedInUserCompanyId ?? 0, false);
                        sourceUsageReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
                    }
                    else if (sourceUsageReportRequest.CompanyIds != null && sourceUsageReportRequest.CompanyIds.ElementAt(0) == GovernmentCompanyIdentity.GovernmentCompany)
                    {
                        exportRequest.IsSingleCompanySelected = false;
                        var companyData = _companyListProvider.GetGovernmentCompanies();
                        sourceUsageReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
                        _isGovernmentCompany = true;
                    }
                    exportRequest.IsSingleCompanySelectedWithMultipleDepartment = exportRequest.IsSingleCompanySelected && string.Equals(sourceUsageReportRequest.DepartmentName, "all", StringComparison.OrdinalIgnoreCase);
                    SetPublisherName(sourceUsageReportRequest);
                    exportRequest.SourceUsageReportRequest = sourceUsageReportRequest;
                    var sourceExportSolrData = exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? _export.GetExportDataForPublisherWithAllDepartments(exportRequest) : _export.GetExportDataForPublisher(exportRequest);
                    if (sourceExportSolrData != null && sourceExportSolrData.SourceUsageExportData.Count > 0)
                    {
                        exportRequest.SourceUsageReportExportData = SourceUsageReportDataForExport(exportRequest, sourceExportSolrData);
                    }
                    var export = _excelGenerator.Export(exportRequest);
                    SendSourceUsageReportToUser(sourceUsageReportRequest.ExportedBy, export, fileName);
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [Send]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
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
        private SourceUsageReportExportData SourceUsageReportDataForExport(ExportRequest exportRequest, SourceUsageReportExportData sourceExportSolrData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var sourceUsageReportExportData = new SourceUsageReportExportData();
                var allSearchTypes = new Dictionary<string, string>();
                var sourceUsageExportData = sourceExportSolrData.SourceUsageExportData;
                var allPublisherWithTitle = _publisherAndPublicationCache.GetPublisherWithTitleCache(!string.IsNullOrWhiteSpace(exportRequest.SourceUsageReportRequest.Publisher) && !string.Equals(exportRequest.SourceUsageReportRequest.Publisher, "0", StringComparison.OrdinalIgnoreCase) ? new List<string> { exportRequest.SourceUsageReportRequest.Publisher } : new List<string>());
                if (string.Equals(exportRequest.SourceUsageReportRequest.ReportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
                {
                    _yearlyList = CreateTableForYearExport(exportRequest.SourceUsageReportRequest.StartDate, exportRequest.SourceUsageReportRequest.EndDate, allSearchTypes);
                    if (sourceUsageExportData != null)
                    {
                        sourceUsageReportExportData = exportRequest.IsPublicationTitleAvailable || exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? ProcessYearDataForPublicationTitleOrAllDepartments(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, true)], allPublisherWithTitle, allSearchTypes, exportRequest) : ProcessDataForSourceUsageYearExport(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, true)], allPublisherWithTitle, allSearchTypes);
                        sourceUsageReportExportData.ViewHeader = allSearchTypes;
                    }
                }
                else
                {
                    var allSearchTypesView = CreateTableForExport(exportRequest.SourceUsageReportRequest.ReportPeriod, exportRequest.SourceUsageReportRequest.StartDate, exportRequest.SourceUsageReportRequest.EndDate);
                    if (sourceUsageExportData != null)
                    {
                        sourceUsageReportExportData = exportRequest.IsPublicationTitleAvailable || exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? ProcessDataForPublicationTitleOrAllDepartments(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, false)], allPublisherWithTitle, allSearchTypesView, sourceUsageReportExportData, exportRequest, UiCultureCode) : ProcessDataForSourceUsageExport(sourceUsageExportData[GetSourceUsageExportPeriod(exportRequest, false)], allPublisherWithTitle, allSearchTypesView, sourceUsageReportExportData);
                    }
                    sourceUsageReportExportData.ViewHeader = allSearchTypesView;
                }
                if (!exportRequest.IsSingleCompanySelected && string.Equals(exportRequest.SourceUsageReportRequest.Publisher, SourceUsageReport.AllPublishers, StringComparison.OrdinalIgnoreCase) && exportRequest.SourceUsageReportRequest.PublicationTitle.Equals(SourceUsageReport.AllPublications, StringComparison.OrdinalIgnoreCase) && !exportRequest.SourceUsageReportRequest.SourceTypes.HasItem())
                {
                    AppendPublicationTitles(allPublisherWithTitle, sourceUsageReportExportData, exportRequest.SourceUsageReportRequest.ReportPeriod);
                }
                else if (exportRequest.IsSingleCompanySelected)
                {
                    var sourceUsagesData = GetSourceSelectionData(exportRequest.SourceUsageReportRequest.CompanyIds.ElementAt(0), exportRequest.SourceUsageReportRequest.SubSiteId, exportRequest.SourceUsageReportRequest.Publisher, exportRequest.SourceUsageReportRequest.SourceTypes);
                    if (exportRequest.SourceUsageReportRequest.PublicationTitle.Equals(SourceUsageReport.AllPublications, StringComparison.OrdinalIgnoreCase))
                    {
                        AppendPublicationTitles(sourceUsagesData, sourceUsageReportExportData, exportRequest.SourceUsageReportRequest.ReportPeriod);
                    }
                }
                return sourceUsageReportExportData;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [SourceUsageReportDataForExport]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the source usage export period.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="isYearly">if set to <c>true</c> [is yearly].</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string GetSourceUsageExportPeriod(ExportRequest exportRequest, bool isYearly)
        {
            if (isYearly)
            {
                const string separator = ",";
                if (exportRequest.IsPublicationTitleAvailable)
                {
                    return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.CompanyId, separator, AppUsageIndex.UniqueUsers);
                }
                return exportRequest.IsSingleCompanySelectedWithMultipleDepartment
                    ? string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Department, separator, AppUsageIndex.UniqueUsers)
                    : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers);
            }
            else
            {
                if (exportRequest.IsPublicationTitleAvailable)
                {
                    return AppUsageIndex.CompanyId;
                }
                return exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? AppUsageIndex.Department : AppUsageIndex.Year;
            }
        }

        /// <summary>
        /// Determines whether is publisher company valid or not.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns true if exists else false</returns>
        private bool IsPublisherCompanyValid(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (sourceUsageReportRequest.IsPublisher && sourceUsageReportRequest.CompanyIds != null && sourceUsageReportRequest.CompanyIds.Count > 0)
            {
                var publisherCompanyData = _companyListProvider.GetCompaniesByName(string.Empty, sourceUsageReportRequest.IsPublisher, sourceUsageReportRequest.LoggedInUserCompanyId ?? 0, false);
                if (publisherCompanyData == null || !publisherCompanyData.Any(item => sourceUsageReportRequest.CompanyIds != null && item.CompanyId == sourceUsageReportRequest.CompanyIds.ElementAt(0)))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Gets the source selection data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="sourceTypes">The source types.</param>
        /// <returns>
        /// Returns the source selection data.
        /// </returns>
        private List<PublicationData> GetSourceSelectionData(int companyId, int? subSiteId, string publisher, ICollection<string> sourceTypes)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var sourceRequest = new SourceRequest { CompanyId = companyId, PreventSorting = true, PreventFaceting = true, IsCompanyAccessRequested = true, IsAllSubSiteAccessRequested = !subSiteId.HasValue || subSiteId.Value == 0, SubSiteId = subSiteId };
                if (!string.IsNullOrWhiteSpace(publisher) && !string.Equals(publisher, SourceUsageReport.AllPublishers, StringComparison.OrdinalIgnoreCase))
                {
                    sourceRequest.NavigationFilters.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", SearchIndex.Publisher, NavigationSeparator.FieldValueSeparator, publisher));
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
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [GetSourceSelectionData]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Appends the publication titles.
        /// </summary>
        /// <param name="dtAllPublishersWithTitles">The dt all publishers with titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="reportPeriod">The report period.</param>
        private void AppendPublicationTitles(ICollection<PublicationData> dtAllPublishersWithTitles, SourceUsageReportExportData sourceUsageReportExportData, string reportPeriod)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                if (dtAllPublishersWithTitles.Count > 0)
                {
                    if (string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
                    {
                        AppendPublicationTitleYearView(dtAllPublishersWithTitles, sourceUsageReportExportData, UiCultureCode);
                        AppendPublicationTitleYearViewUser(dtAllPublishersWithTitles, sourceUsageReportExportData, UiCultureCode);
                    }
                    else
                    {
                        AppendPublicationTitleView(dtAllPublishersWithTitles, sourceUsageReportExportData, UiCultureCode);
                        AppendPublicationTitleViewUser(dtAllPublishersWithTitles, sourceUsageReportExportData, UiCultureCode);
                    }
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [AppendPublicationTitles]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }

        }

        /// <summary>
        /// Appends the publication title view.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private void AppendPublicationTitleView(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if ((sourceUsageReportExportData.ExportViewData != null) && sourceUsageReportExportData.ExportViewData.Count > 0)
            {
                displayCodesViews = sourceUsageReportExportData.ExportViewData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewExportData = new SourceUsageExportData
                {
                    Sources = publicationData.DisplayCode.Trim(),
                    OtherSources = publicationData.DisplayCode.Trim(),
                    Publisher = publicationData.PublisherName.Trim(),
                    Department = _departmentName == DepartmentType.All ? TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode) : _departmentName,
                    Title = publicationData.PublicationTitle,
                    SourceType = publicationData.SourceType,
                    Isbn = publicationData.Isbn
                };
                UpdateSourceData(viewExportData);
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportViewData?.Add(viewExportData);
            }
        }

        /// <summary>
        /// Appends the publication title view user.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private void AppendPublicationTitleViewUser(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if ((sourceUsageReportExportData.ExportUserData != null) && sourceUsageReportExportData.ExportUserData.Count > 0)
            {
                displayCodesViews = sourceUsageReportExportData.ExportUserData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewUserExportData = new SourceUsageExportData
                {
                    Sources = publicationData.DisplayCode.Trim(),
                    OtherSources = publicationData.DisplayCode.Trim(),
                    Publisher = publicationData.PublisherName.Trim(),
                    Department = _departmentName == DepartmentType.All ? TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode) : _departmentName,
                    Title = publicationData.PublicationTitle,
                    SourceType = publicationData.SourceType,
                    Isbn = publicationData.Isbn
                };
                UpdateSourceData(viewUserExportData);
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportUserData?.Add(viewUserExportData);
            }
        }

        /// <summary>
        /// Appends the publication title year view.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private void AppendPublicationTitleYearView(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if ((sourceUsageReportExportData.ExportViewData != null) && sourceUsageReportExportData.ExportViewData.Count > 0)
            {
                displayCodesViews = sourceUsageReportExportData.ExportViewData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewYearExportData = new SourceUsageExportData
                {
                    Sources = publicationData.DisplayCode.Trim(),
                    OtherSources = publicationData.DisplayCode.Trim(),
                    Publisher = publicationData.PublisherName.Trim(),
                    Department = _departmentName == DepartmentType.All ? TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode) : _departmentName,
                    Title = publicationData.PublicationTitle,
                    SourceType = publicationData.SourceType,
                    Isbn = publicationData.Isbn
                };
                if (viewYearExportData.Title != null && viewYearExportData.Sources != null && string.Equals(viewYearExportData.Title.Trim(), viewYearExportData.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    viewYearExportData.Sources = string.Empty;
                }
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportViewData?.Add(viewYearExportData);
            }
        }

        /// <summary>
        /// Appends the publication title year view user.
        /// </summary>
        /// <param name="publisherWithPublicationTitles">The publisher with publication titles.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private void AppendPublicationTitleYearViewUser(ICollection<PublicationData> publisherWithPublicationTitles, SourceUsageReportExportData sourceUsageReportExportData, string uiCultureCode)
        {
            var displayCodesViews = new List<string>();
            if ((sourceUsageReportExportData.ExportUserData != null) && sourceUsageReportExportData.ExportUserData.Count > 0)
            {
                displayCodesViews = sourceUsageReportExportData.ExportUserData.Where(item => !string.Equals(item.Department, TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode), StringComparison.OrdinalIgnoreCase)).Select(item => item.OtherSources.Trim()).Distinct().ToList();
            }
            foreach (var publicationData in publisherWithPublicationTitles.Where(publicationData => !displayCodesViews.Exists(s => s.Equals(publicationData.DisplayCode.Trim(), StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(publicationData.PublisherName)))
            {
                var viewYearUserExportData = new SourceUsageExportData
                {
                    Sources = publicationData.DisplayCode.Trim(),
                    OtherSources = publicationData.DisplayCode.Trim(),
                    Publisher = publicationData.PublisherName.Trim(),
                    Department = _departmentName == DepartmentType.All ? TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, uiCultureCode) : _departmentName,
                    Title = publicationData.PublicationTitle,
                    SourceType = publicationData.SourceType,
                    Isbn = publicationData.Isbn
                };
                if (viewYearUserExportData.Title != null && viewYearUserExportData.Sources != null && string.Equals(viewYearUserExportData.Title.Trim(), viewYearUserExportData.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    viewYearUserExportData.Sources = string.Empty;
                }
                displayCodesViews.Add(publicationData.DisplayCode.Trim());
                sourceUsageReportExportData.ExportUserData?.Add(viewYearUserExportData);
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
        /// Processes the data for source usage year export.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publisherData">The publisher data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <returns>
        /// Returns the source usage export data year wise.
        /// </returns>
        private SourceUsageReportExportData ProcessDataForSourceUsageYearExport(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publisherData, Dictionary<string, string> searchTypes)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var sourceUsageReportExportData = new SourceUsageReportExportData();
                var yearlyViewExport = new List<SourceUsageExportData>();
                var yearlyViewUserExport = new List<SourceUsageExportData>();
                foreach (var key in resultData.OrderBy(item => item.Key).Select(item => item.Key))
                {
                    var yearlyExport = new SourceUsageExportData();
                    var yearlyUserExport = new SourceUsageExportData();
                    var publicationTitleData = new PublicationData();
                    var keySplit = key.Split('±');
                    yearlyExport.Publisher = keySplit[0].Trim();
                    var title = keySplit[1].Trim();
                    if (publisherData != null && publisherData.Any())
                    {
                        publicationTitleData = publisherData.FirstOrDefault(item => item.DisplayCode == title.ToString(CultureInfo.InvariantCulture));
                        YearlyExport(yearlyExport, publicationTitleData);
                    }
                    if (_departmentName != DepartmentType.All)
                    {
                        yearlyExport.Department = _departmentName;
                        yearlyUserExport.Department = _departmentName;
                    }
                    yearlyExport.Sources = keySplit[1].Trim();
                    yearlyExport.OtherSources = keySplit[1].Trim();
                    if (yearlyExport.Title != null && yearlyExport.Sources != null && string.Equals(yearlyExport.Title.Trim(), yearlyExport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        yearlyExport.Sources = string.Empty;
                    }
                    yearlyUserExport.Publisher = keySplit[0].Trim();
                    if (publicationTitleData != null && !string.IsNullOrWhiteSpace(publicationTitleData.PublicationTitle))
                    {
                        yearlyUserExport.Title = publicationTitleData.PublicationTitle.Trim();
                        if (!string.IsNullOrWhiteSpace(publicationTitleData.SourceType))
                        {
                            yearlyUserExport.SourceType = publicationTitleData.SourceType.Trim();
                        }
                        if (!string.IsNullOrWhiteSpace(publicationTitleData.Isbn))
                        {
                            yearlyUserExport.Isbn = publicationTitleData.Isbn.Trim();
                        }
                    }
                    yearlyUserExport.Sources = keySplit[1].Trim();
                    yearlyUserExport.OtherSources = keySplit[1].Trim();
                    if (yearlyUserExport.Title != null && yearlyUserExport.Sources != null && string.Equals(yearlyUserExport.Title.Trim(), yearlyUserExport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        yearlyUserExport.Sources = string.Empty;
                    }
                    yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, key);
                    yearlyUserExport.TotalSearchTypes = GetSearchTypesYearUser(resultData, key);
                    yearlyViewExport.Add(yearlyExport);
                    yearlyViewUserExport.Add(yearlyUserExport);
                }
                sourceUsageReportExportData.ExportViewData = yearlyViewExport;
                sourceUsageReportExportData.ExportUserData = yearlyViewUserExport;
                return sourceUsageReportExportData;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [ProcessDataForSourceUsageYearExport]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// The yearly export.
        /// </summary>
        /// <param name="yearlyExport">The yearly export.</param>
        /// <param name="publicationTitleData">The publication title data.</param>
        private static void YearlyExport(SourceUsageExportData yearlyExport, PublicationData publicationTitleData)
        {
            if (publicationTitleData != null && !string.IsNullOrWhiteSpace(publicationTitleData.PublicationTitle))
            {
                yearlyExport.Title = publicationTitleData.PublicationTitle.Trim();
                if (!string.IsNullOrWhiteSpace(publicationTitleData.SourceType))
                {
                    yearlyExport.SourceType = publicationTitleData.SourceType.Trim();
                }
                if (!string.IsNullOrWhiteSpace(publicationTitleData.Isbn))
                {
                    yearlyExport.Isbn = publicationTitleData.Isbn.Trim();
                }
            }
        }

        /// <summary>
        /// Processes the data for publication title or all departments
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publisherData">The publisher data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <returns>
        /// Returns the source usage export data year wise.
        /// </returns>
        private SourceUsageReportExportData ProcessYearDataForPublicationTitleOrAllDepartments(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publisherData, Dictionary<string, string> searchTypes, ExportRequest exportRequest)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var sourceUsageReportExportData = new SourceUsageReportExportData();
                var yearlyViewExport = new List<SourceUsageExportData>();
                var yearlyViewUserExport = new List<SourceUsageExportData>();
                var companyData = _isGovernmentCompany ? _companyListProvider.GetGovernmentCompanies().ToList() : _companyListProvider.GetCompaniesByName(string.Empty, exportRequest.SourceUsageReportRequest.IsPublisher, exportRequest.SourceUsageReportRequest.LoggedInUserCompanyId ?? 0, false).ToList();
                foreach (var key in resultData.OrderBy(item => item.Key).Select(item => item.Key))
                {
                    var yearlyExport = new SourceUsageExportData();
                    var yearlyUserExport = new SourceUsageExportData();
                    var publicationTitleData = new PublicationData();
                    var publisherAndPublicationTitle = resultData[key].Select(count => count.PublisherAndPublicationTitle).FirstOrDefault();
                    var keySplit = key.Split('±');
                    if (!string.Equals(key, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                    {
                        AddSourceUsageYearExport(exportRequest, yearlyExport, companyData, keySplit, yearlyUserExport, UiCultureCode);
                        if (publisherAndPublicationTitle != null)
                        {
                            GetUserExportDataYearly(publisherData, publisherAndPublicationTitle, yearlyExport, publicationTitleData, yearlyUserExport);
                        }
                        if (yearlyUserExport.Title != null && yearlyUserExport.Sources != null && string.Equals(yearlyUserExport.Title.Trim(), yearlyUserExport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            yearlyUserExport.Sources = string.Empty;
                        }
                        yearlyExport.IsSourceUsage = true;
                        yearlyUserExport.IsSourceUsage = true;
                        yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, key);
                        yearlyUserExport.TotalSearchTypes = GetSearchTypesYearUser(resultData, key);
                    }
                    else
                    {
                        yearlyExport.Company = CompanyFilterType.AllCompanies;
                        yearlyUserExport.Company = CompanyFilterType.AllCompanies;
                        yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, key);
                        yearlyUserExport.TotalSearchTypes = GetSearchTypesYearUser(resultData, key);
                    }
                    yearlyViewExport.Add(yearlyExport);
                    yearlyViewUserExport.Add(yearlyUserExport);
                }
                sourceUsageReportExportData.ExportViewData = yearlyViewExport;
                sourceUsageReportExportData.ExportUserData = yearlyViewUserExport;
                if (exportRequest.IsSingleCompanySelectedWithMultipleDepartment)
                {
                    GetTotalUsageOfEachTitleYearly(sourceUsageReportExportData);
                }
                return sourceUsageReportExportData;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [ProcessYearDataForPublicationTitleOrAllDepartments]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the total usage of each title yearly.
        /// </summary>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        private void GetTotalUsageOfEachTitleYearly(SourceUsageReportExportData sourceUsageReportExportData)
        {
            var titlesList = sourceUsageReportExportData.ExportViewData.Select(x => x.Title).Distinct().ToList();
            foreach (var item in titlesList)
            {
                var exportYearlyViewDataForSelectedTitle = sourceUsageReportExportData.ExportViewData.Where(x => x.Title == item).ToList();
                var exportYearlyUserDataForSelectedTitle = sourceUsageReportExportData.ExportUserData.Where(x => x.Title == item).ToList();
                sourceUsageReportExportData.ExportViewData.Add(FillSourceUsageExportData(item, exportYearlyViewDataForSelectedTitle, true));
                sourceUsageReportExportData.ExportUserData.Add(FillSourceUsageExportData(item, exportYearlyUserDataForSelectedTitle, true));
            }
        }

        /// <summary>
        /// Fills the source usage export data.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="userDataForSelectedTitle">The user data for selected title.</param>
        /// <param name="isYearlyExport">if set to <c>true</c> [is yearly export].</param>
        /// <returns>
        /// Returns Source usage export data
        /// </returns>
        private SourceUsageExportData FillSourceUsageExportData(string item, ICollection<SourceUsageExportData> userDataForSelectedTitle, bool isYearlyExport)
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
                TotalSearchTypes = isYearlyExport ? GetEachTitleSearchTypesYearly(userDataForSelectedTitle) : GetEachTitleSearchTypes(userDataForSelectedTitle)
            };
        }

        /// <summary>
        /// Gets the total usage of each title.
        /// </summary>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        private void GetTotalUsageOfEachTitle(SourceUsageReportExportData sourceUsageReportExportData)
        {
            var titlesList = sourceUsageReportExportData.ExportViewData.Select(x => x.Title).Distinct().ToList();
            foreach (var item in titlesList)
            {
                var exportYearlyViewDataForSelectedTitle = sourceUsageReportExportData.ExportViewData.Where(x => x.Title == item).ToList();
                var exportYearlyUserDataForSelectedTitle = sourceUsageReportExportData.ExportUserData.Where(x => x.Title == item).ToList();
                sourceUsageReportExportData.ExportViewData.Add(FillSourceUsageExportData(item, exportYearlyViewDataForSelectedTitle, false));
                sourceUsageReportExportData.ExportUserData.Add(FillSourceUsageExportData(item, exportYearlyUserDataForSelectedTitle, false));
            }
        }

        /// <summary>
        /// Adds the source usage year export.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="yearlyExport">The yearly export.</param>
        /// <param name="companyData">The company data.</param>
        /// <param name="keySplit">The key split.</param>
        /// <param name="yearlyUserExport">The yearly user export.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void AddSourceUsageYearExport(ExportRequest exportRequest, SourceUsageExportData yearlyExport, ICollection<CompanyData> companyData, string[] keySplit, SourceUsageExportData yearlyUserExport, string uiCultureCode)
        {
            if (exportRequest.IsPublicationTitleAvailable)
            {
                yearlyExport.Company = companyData.FirstOrDefault(item => item.CompanyId == Convert.ToInt32(keySplit[0], CultureInfo.InvariantCulture))?.CompanyName;
                GetCompanyType(companyData, keySplit[0], yearlyExport, uiCultureCode);
                GetCompanyType(companyData, keySplit[0], yearlyUserExport, uiCultureCode);
            }
            else
            {
                yearlyExport.Department = keySplit[0];
                yearlyUserExport.Department = keySplit[0];
            }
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
            string typeOfCompany = string.Empty;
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
        /// Gets the user export data yearly.
        /// </summary>
        /// <param name="publisherData">The publisher data.</param>
        /// <param name="publisherAndPublicationTitle">The publisher and publication title.</param>
        /// <param name="yearlyExport">The yearly export.</param>
        /// <param name="publicationTitleData">The publication title data.</param>
        /// <param name="yearlyUserExport">The yearly user export.</param>
        private static void GetUserExportDataYearly(ICollection<PublicationData> publisherData, string publisherAndPublicationTitle, SourceUsageExportData yearlyExport, PublicationData publicationTitleData, SourceUsageExportData yearlyUserExport)
        {
            var keySplit = publisherAndPublicationTitle.Split('±');
            yearlyExport.Publisher = keySplit[0].Trim();
            var title = keySplit[1].Trim();
            if (publisherData.HasItem())
            {
                publicationTitleData = publisherData.FirstOrDefault(item => item.DisplayCode == title.ToString(CultureInfo.InvariantCulture));
                if (publicationTitleData != null && !string.IsNullOrWhiteSpace(publicationTitleData.PublicationTitle))
                {
                    yearlyExport.Title = publicationTitleData.PublicationTitle.Trim();
                    if (!string.IsNullOrWhiteSpace(publicationTitleData.SourceType))
                    {
                        yearlyExport.SourceType = publicationTitleData.SourceType.Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(publicationTitleData.Isbn))
                    {
                        yearlyExport.Isbn = publicationTitleData.Isbn.Trim();
                    }
                }
            }
            yearlyExport.Sources = keySplit[1].Trim();
            yearlyExport.OtherSources = keySplit[1].Trim();

            if (yearlyExport.Title != null && yearlyExport.Sources != null && string.Equals(yearlyExport.Title.Trim(), yearlyExport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                yearlyExport.Sources = string.Empty;
            }
            yearlyUserExport.Company = yearlyExport.Company;
            yearlyUserExport.Publisher = keySplit[0].Trim();

            if (publicationTitleData != null && !string.IsNullOrWhiteSpace(publicationTitleData.PublicationTitle))
            {
                yearlyUserExport.Title = publicationTitleData.PublicationTitle.Trim();
                if (!string.IsNullOrWhiteSpace(publicationTitleData.SourceType))
                {
                    yearlyUserExport.SourceType = publicationTitleData.SourceType.Trim();
                }
                if (!string.IsNullOrWhiteSpace(publicationTitleData.Isbn))
                {
                    yearlyUserExport.Isbn = publicationTitleData.Isbn.Trim();
                }
            }
            yearlyUserExport.Sources = keySplit[1].Trim();
            yearlyUserExport.OtherSources = keySplit[1].Trim();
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
            foreach (var year in _yearlyList)
            {
                var totalCount = resultData[key].Where(item => item.Year == year).Select(count => count.TotalViewCount).ToList();
                if (totalCount.Count > 0)
                {
                    foreach (var item in totalCount)
                    {
                        if (searchTypes.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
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
        /// Gets the each title search types yearly.
        /// </summary>
        /// <param name="sourceUsageExportData">The source usage export data.</param>
        /// <returns>
        /// Returns the list of search type for each title.
        /// </returns>
        private Dictionary<string, string> GetEachTitleSearchTypesYearly(ICollection<SourceUsageExportData> sourceUsageExportData)
        {
            var allSearchTypesYear = new Dictionary<string, string>();
            foreach (var year in _yearlyList)
            {
                var totalSearchType = 0;
                var selectedYear = year;
                foreach (var item in sourceUsageExportData.Where(item => item.TotalSearchTypes.ContainsKey(Convert.ToString(selectedYear, CultureInfo.InvariantCulture))))
                {
                    if (!allSearchTypesYear.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                    {
                        totalSearchType += Convert.ToInt32(item.TotalSearchTypes[year], CultureInfo.InvariantCulture);
                        allSearchTypesYear.Add(Convert.ToString(year, CultureInfo.InvariantCulture), item.TotalSearchTypes[year].ToString(CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        totalSearchType += Convert.ToInt32(item.TotalSearchTypes[year], CultureInfo.InvariantCulture);
                        allSearchTypesYear[year] = totalSearchType.ToString(CultureInfo.InvariantCulture);
                    }
                }
            }
            return allSearchTypesYear;
        }

        /// <summary>
        /// Gets the each title search types.
        /// </summary>
        /// <param name="sourceUsageExportData">The source usage export data.</param>
        /// <returns>
        /// Returns list of each title search type.
        /// </returns>
        private static Dictionary<string, string> GetEachTitleSearchTypes(ICollection<SourceUsageExportData> sourceUsageExportData)
        {
            var allSearchTypesYear = new Dictionary<string, string>();
            foreach (var rec in sourceUsageExportData.SelectMany(item => item.TotalSearchTypes))
            {
                if (!allSearchTypesYear.ContainsKey(Convert.ToString(rec.Key, CultureInfo.InvariantCulture)))
                {
                    allSearchTypesYear.Add(Convert.ToString(rec.Key, CultureInfo.InvariantCulture), rec.Value);
                }
                else
                {
                    var totalSearchType = Convert.ToInt32(allSearchTypesYear[rec.Key], CultureInfo.InvariantCulture) + Convert.ToInt32(rec.Value, CultureInfo.InvariantCulture);
                    allSearchTypesYear[rec.Key] = totalSearchType.ToString(CultureInfo.InvariantCulture);
                }
            }
            return allSearchTypesYear;
        }

        /// <summary>
        /// Gets the search types year user for selected condition.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns the list of user search types year based.
        /// </returns>
        private Dictionary<string, string> GetSearchTypesYearUser(Dictionary<string, List<SourceReportExportData>> resultData, string key)
        {
            var allSearchTypesYearUser = new Dictionary<string, string>();
            foreach (var year in _yearlyList)
            {
                var totalCount = resultData[key].Where(item => item.Year == year).Select(count => count.TotalViewCount).ToList();
                var uniqueUserCount = resultData[key].Where(item => item.Year == year).Select(count => count.UniqueUserViewCount).ToList();
                if (totalCount.Any())
                {
                    foreach (var item in uniqueUserCount)
                    {
                        if (!allSearchTypesYearUser.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                        {
                            allSearchTypesYearUser.Add(Convert.ToString(year, CultureInfo.InvariantCulture), item.ToString(CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            var countValue = Convert.ToInt32(allSearchTypesYearUser[year], CultureInfo.InvariantCulture) + item;
                            allSearchTypesYearUser[year] = countValue.ToString(CultureInfo.InvariantCulture);
                        }
                    }
                }
            }
            return allSearchTypesYearUser;
        }

        /// <summary>
        /// Processes the data for source usage export.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publisherData">The publisher data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <returns>
        /// Returns the source usage export data month wise.
        /// </returns>
        private SourceUsageReportExportData ProcessDataForSourceUsageExport(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publisherData, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var viewExport = new List<SourceUsageExportData>();
                var viewUserExport = new List<SourceUsageExportData>();
                foreach (var key in resultData.Keys)
                {
                    var allSearchTypesMonthly = new Dictionary<string, string>();
                    var allSearchTypesMonthlyUser = new Dictionary<string, string>();
                    var exportReport = new SourceUsageExportData();
                    var userExportReport = new SourceUsageExportData();
                    var publicationAllTitles = new PublicationData();
                    var keySplit = key.Split('±');
                    exportReport.Publisher = keySplit[0].Trim();
                    var title = keySplit[1].Trim();
                    if (publisherData.HasItem())
                    {
                        publicationAllTitles = publisherData.FirstOrDefault(item => item.DisplayCode == title);
                        if (publicationAllTitles != null && !string.IsNullOrWhiteSpace(publicationAllTitles.PublicationTitle))
                        {
                            exportReport.Title = publicationAllTitles.PublicationTitle.Trim();
                            if (!string.IsNullOrWhiteSpace(publicationAllTitles.SourceType))
                            {
                                exportReport.SourceType = publicationAllTitles.SourceType.Trim();
                            }
                            if (!string.IsNullOrWhiteSpace(publicationAllTitles.Isbn))
                            {
                                exportReport.Isbn = publicationAllTitles.Isbn.Trim();
                            }
                        }
                    }
                    if (_departmentName != DepartmentType.All)
                    {
                        exportReport.Department = _departmentName;
                        userExportReport.Department = _departmentName;
                    }
                    exportReport.Sources = keySplit[1].Trim();
                    exportReport.OtherSources = keySplit[1].Trim();
                    if (exportReport.Title != null && exportReport.Sources != null && string.Equals(exportReport.Title.Trim(), exportReport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        exportReport.Sources = string.Empty;
                    }
                    userExportReport.Publisher = keySplit[0].Trim();
                    if (publicationAllTitles != null && !string.IsNullOrWhiteSpace(publicationAllTitles.PublicationTitle))
                    {
                        userExportReport.Title = publicationAllTitles.PublicationTitle.Trim();
                        if (!string.IsNullOrWhiteSpace(publicationAllTitles.SourceType))
                        {
                            userExportReport.SourceType = publicationAllTitles.SourceType.Trim();
                        }
                        if (!string.IsNullOrWhiteSpace(publicationAllTitles.Isbn))
                        {
                            userExportReport.Isbn = publicationAllTitles.Isbn.Trim();
                        }
                    }
                    userExportReport.Sources = keySplit[1].Trim();
                    userExportReport.OtherSources = keySplit[1].Trim();
                    if (userExportReport.Title != null && userExportReport.Sources != null && string.Equals(userExportReport.Title.Trim(), userExportReport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        userExportReport.Sources = string.Empty;
                    }
                    foreach (var reportData in resultData[key])
                    {
                        var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                        if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                        allSearchTypesMonthly.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.TotalViewCount.ToString(CultureInfo.InvariantCulture));
                        allSearchTypesMonthlyUser.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.UniqueUserViewCount.ToString(CultureInfo.InvariantCulture));
                    }
                    exportReport.TotalSearchTypes = allSearchTypesMonthly;
                    userExportReport.TotalSearchTypes = allSearchTypesMonthlyUser;
                    viewExport.Add(exportReport);
                    viewUserExport.Add(userExportReport);
                }
                sourceUsageReportExportData.ExportViewData = viewExport;
                sourceUsageReportExportData.ExportUserData = viewUserExport;
                return sourceUsageReportExportData;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [ProcessDataForSourceUsageExport]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }


        /// <summary>
        /// Processes the data for publication title or all departments.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="publisherData">The publisher data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="sourceUsageReportExportData">The source usage report export data.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns the source usage export data month wise.
        /// </returns>
        private SourceUsageReportExportData ProcessDataForPublicationTitleOrAllDepartments(Dictionary<string, List<SourceReportExportData>> resultData, ICollection<PublicationData> publisherData, Dictionary<string, string> searchTypes, SourceUsageReportExportData sourceUsageReportExportData, ExportRequest exportRequest, string uiCultureCode)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var viewExport = new List<SourceUsageExportData>();
                var viewUserExport = new List<SourceUsageExportData>();
                var companyData = _isGovernmentCompany ? _companyListProvider.GetGovernmentCompanies().ToList() : _companyListProvider.GetCompaniesByName(string.Empty, exportRequest.SourceUsageReportRequest.IsPublisher, exportRequest.SourceUsageReportRequest.LoggedInUserCompanyId ?? 0, false).ToList();
                foreach (var key in resultData.Keys)
                {
                    var allSearchTypesMonthly = new Dictionary<string, string>();
                    var allSearchTypesMonthlyUser = new Dictionary<string, string>();
                    var exportReport = new SourceUsageExportData();
                    var userExportReport = new SourceUsageExportData();
                    var publicationAllTitles = new PublicationData();
                    if (!string.Equals(key, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                    {
                        var publisherAndPublicationTitle = resultData[key].Select(count => count.PublisherAndPublicationTitle).FirstOrDefault();
                        if (publisherAndPublicationTitle != null)
                        {
                            GetUserExportData(publisherData, exportRequest, publisherAndPublicationTitle, key, exportReport, companyData, publicationAllTitles, userExportReport, uiCultureCode);
                        }
                        if (userExportReport.Title != null && userExportReport.Sources != null && string.Equals(userExportReport.Title.Trim(), userExportReport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            userExportReport.Sources = string.Empty;
                        }
                        exportReport.IsSourceUsage = true;
                        userExportReport.IsSourceUsage = true;
                    }
                    else
                    {
                        exportReport.Company = CompanyFilterType.AllCompanies;
                        userExportReport.Company = CompanyFilterType.AllCompanies;
                    }
                    GetSearchTypeMonthlyCount(resultData, searchTypes, key, allSearchTypesMonthly, allSearchTypesMonthlyUser);
                    exportReport.TotalSearchTypes = allSearchTypesMonthly;
                    userExportReport.TotalSearchTypes = allSearchTypesMonthlyUser;
                    viewExport.Add(exportReport);
                    viewUserExport.Add(userExportReport);
                }
                sourceUsageReportExportData.ExportViewData = viewExport;
                sourceUsageReportExportData.ExportUserData = viewUserExport;
                if (exportRequest.IsSingleCompanySelectedWithMultipleDepartment)
                {
                    GetTotalUsageOfEachTitle(sourceUsageReportExportData);
                }
                return sourceUsageReportExportData;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [ProcessDataForPublicationTitleOrAllDepartments]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the search type monthly count.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="key">The key.</param>
        /// <param name="allSearchTypesMonthly">All search types monthly.</param>
        /// <param name="allSearchTypesMonthlyUser">All search types monthly user.</param>
        private static void GetSearchTypeMonthlyCount(Dictionary<string, List<SourceReportExportData>> resultData, Dictionary<string, string> searchTypes, string key, Dictionary<string, string> allSearchTypesMonthly, Dictionary<string, string> allSearchTypesMonthlyUser)
        {
            foreach (var reportData in resultData[key])
            {
                var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                if (allSearchTypesMonthly.ContainsKey(column))
                {
                    var countValueSearchTypeMonthly = Convert.ToInt32(allSearchTypesMonthly[column], CultureInfo.InvariantCulture) + reportData.TotalViewCount;
                    var countValueForAllSearchTypeMonthlyUser = Convert.ToInt32(allSearchTypesMonthlyUser[column], CultureInfo.InvariantCulture) + reportData.UniqueUserViewCount;
                    allSearchTypesMonthly[column] = countValueSearchTypeMonthly.ToString(CultureInfo.InvariantCulture);
                    allSearchTypesMonthlyUser[column] = countValueForAllSearchTypeMonthlyUser.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    allSearchTypesMonthly.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.TotalViewCount.ToString(CultureInfo.InvariantCulture));
                    allSearchTypesMonthlyUser.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.UniqueUserViewCount.ToString(CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>
        /// Gets the user export data.
        /// </summary>
        /// <param name="publisherData">The publisher data.</param>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="publisherAndPublicationTitle">The publisher and publication title.</param>
        /// <param name="key">The key.</param>
        /// <param name="exportReport">The export report.</param>
        /// <param name="companyData">The company data.</param>
        /// <param name="publicationAllTitles">The publication all titles.</param>
        /// <param name="userExportReport">The user export report.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GetUserExportData(ICollection<PublicationData> publisherData, ExportRequest exportRequest, string publisherAndPublicationTitle, string key, SourceUsageExportData exportReport, ICollection<CompanyData> companyData, PublicationData publicationAllTitles, SourceUsageExportData userExportReport, string uiCultureCode)
        {
            var publisherKeySplit = publisherAndPublicationTitle.Split('±');
            var keySplit = key.Split('±');
            if (exportRequest.IsPublicationTitleAvailable)
            {
                exportReport.Company = companyData.FirstOrDefault(item => item.CompanyId == Convert.ToInt32(keySplit[0].Trim(), CultureInfo.InvariantCulture))?.CompanyName;
                GetCompanyType(companyData, keySplit[0], exportReport, uiCultureCode);
                GetCompanyType(companyData, keySplit[0], userExportReport, uiCultureCode);
                userExportReport.Company = exportReport.Company;
            }
            else
            {
                exportReport.Department = keySplit[0];
                userExportReport.Department = keySplit[0];
            }
            exportReport.Publisher = publisherKeySplit[0].Trim();
            var title = publisherKeySplit[1].Trim();
            if (publisherData.HasItem())
            {
                publicationAllTitles = publisherData.FirstOrDefault(item => item.DisplayCode == title);
                if (publicationAllTitles != null && !string.IsNullOrWhiteSpace(publicationAllTitles.PublicationTitle))
                {
                    exportReport.Title = publicationAllTitles.PublicationTitle.Trim();
                    if (!string.IsNullOrWhiteSpace(publicationAllTitles.SourceType))
                    {
                        exportReport.SourceType = publicationAllTitles.SourceType.Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(publicationAllTitles.Isbn))
                    {
                        exportReport.Isbn = publicationAllTitles.Isbn.Trim();
                    }
                }
            }
            exportReport.Sources = publisherKeySplit[1].Trim();
            exportReport.OtherSources = publisherKeySplit[1].Trim();
            if (exportReport.Title != null && exportReport.Sources != null && string.Equals(exportReport.Title.Trim(), exportReport.Sources.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                exportReport.Sources = string.Empty;
            }
            userExportReport.Publisher = publisherKeySplit[0].Trim();
            if (publicationAllTitles != null && !string.IsNullOrWhiteSpace(publicationAllTitles.PublicationTitle))
            {
                userExportReport.Title = publicationAllTitles.PublicationTitle.Trim();
                if (!string.IsNullOrWhiteSpace(publicationAllTitles.SourceType))
                {
                    userExportReport.SourceType = publicationAllTitles.SourceType.Trim();
                }
                if (!string.IsNullOrWhiteSpace(publicationAllTitles.Isbn))
                {
                    userExportReport.Isbn = publicationAllTitles.Isbn.Trim();
                }
            }
            userExportReport.Sources = publisherKeySplit[1].Trim();
            userExportReport.OtherSources = publisherKeySplit[1].Trim();
        }

        /// <summary>
        /// Creates the table for export.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns the periods for export.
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
        /// Sets the name of the publisher.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        private void SetPublisherName(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (sourceUsageReportRequest != null && sourceUsageReportRequest.IsPublisher)
            {
                var publisherData = _publisherRepository.GetPublisherByCompanyId(sourceUsageReportRequest.LoggedInUserCompanyId ?? 0);
                if (publisherData != null)
                {
                    sourceUsageReportRequest.Publisher = publisherData.Name;
                }
            }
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
        /// Sends the source usage report to user.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="response">The response.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendSourceUsageReportToUser(int exportedBy, byte[] response, string fileName)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Template.SourceUsageReport;
            _mailManager.SubSiteCode = SubSiteCode;
            using (var stream = new MemoryStream(response))
            {
                mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        #endregion
    }
}