using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Source;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static System.FormattableString;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Source access right change report provider class
    /// </summary>
    public class SourceAccessRightChangeReportProvider : BusinessBase, ISourceAccessRightChangeReportProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The source access rights change repository
        /// </summary>
        private readonly ISourceAccessRightsChangeRepository _sourceAccessRightsChangeRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAccessRightChangeReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="sourceAccessRightsChangeRepository">The source access rights change repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public SourceAccessRightChangeReportProvider(string subSiteCode, ISourceAccessRightsChangeRepository sourceAccessRightsChangeRepository, ISolrSearcher solrSearcher)
        {
            _sourceAccessRightsChangeRepository = sourceAccessRightsChangeRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Source access right change report file.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns byte array of source access right change report.
        /// </returns>
        public byte[] SourceAccessRightChangeReportFile(ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData, string fileName, string cultureCode)
        {
            byte[] reportData = null;
            if (sourceAccessRightsChangeReportData.HasItem())
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, fileName);
                    using (var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportName, cultureCode)))
                    {
                        const int rowIndex = 1;
                        CreateHeader(workSheet, rowIndex, cultureCode);
                        CreateData(workSheet, rowIndex, sourceAccessRightsChangeReportData);
                        reportData = package.GetAsByteArray();
                    }
                }
            }
            return reportData;
        }

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        public ICollection<SourceAccessRightsChange> GetReportPeriods(int companyId)
        {
            List<SourceAccessRightsChange> sourceAccessRightsChanges = null;
            if (companyId > 0)
            {
                _sourceAccessRightsChangeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var data = _sourceAccessRightsChangeRepository.GetReportPeriods(companyId, SourceAccessRightsChangeReport.NoOfReport - 1);
                if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
                {
                    sourceAccessRightsChanges = data.Tables[0].AsEnumerable().Select(dr => new SourceAccessRightsChange { DateAdded = dr.Field<DateTime>("DateAdded"), RunId = dr.Field<long>("RunId") }).ToList();
                }
            }
            return sourceAccessRightsChanges;
        }

        /// <summary>
        /// Gets the company wise source access rights change.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the company wise source access rights change.
        /// </returns>
        public ICollection<SourceAccessRightsChange> GetSourceAccessRightsChangeReport(long runId, int companyId)
        {
            var reportData = new List<SourceAccessRightsChange>();
            if (runId > 0 && companyId > 0)
            {
                var sourceAccessRightsChangeReportData = GetSourceAccessRightsChangeReportData(runId, companyId);
                if (sourceAccessRightsChangeReportData.HasItem())
                {
                    reportData = Mapper.Map<ICollection<SourceAccessRightsChangeDTO>, ICollection<SourceAccessRightsChange>>(sourceAccessRightsChangeReportData).ToList();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Gets the source access rights change report export data.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the byte array of source access rights change report.
        /// </returns>
        public byte[] GetSourceAccessRightsChangeReportExportData(long runId, int companyId)
        {
            var reportData = new byte[0];
            if (runId > 0 && companyId > 0)
            {
                var sourceAccessRightsChangeReportData = GetSourceAccessRightsChangeReportData(runId, companyId);
                if (sourceAccessRightsChangeReportData.HasItem())
                {
                    reportData = SourceAccessRightChangeReportFile(sourceAccessRightsChangeReportData, string.Empty, UiCultureCode);
                }
            }
            return reportData;
        }

        /// <summary>
        /// Gets the source access rights change report data.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the source access rights change report data.
        /// </returns>
        private ICollection<SourceAccessRightsChangeDTO> GetSourceAccessRightsChangeReportData(long runId, int companyId)
        {
            var sourceAccessRightsChangeData = _sourceAccessRightsChangeRepository.GetSourceAccessRightsChange(runId, companyId);
            var previousRunId = _sourceAccessRightsChangeRepository.GetPreviousRunId(companyId, runId);
            var previousSourceAccessRightsChangeData = _sourceAccessRightsChangeRepository.GetSourceAccessRightsChange(previousRunId, companyId);
            var sourceAccessRightsChangeReportData = new List<SourceAccessRightsChangeDTO>();
            NewAddedSourceAccessRights(companyId, sourceAccessRightsChangeData, previousSourceAccessRightsChangeData, sourceAccessRightsChangeReportData, UiCultureCode);
            RemovedSourceAccessRights(companyId, sourceAccessRightsChangeData, previousSourceAccessRightsChangeData, sourceAccessRightsChangeReportData, UiCultureCode);
            return SetSolrData(sourceAccessRightsChangeReportData);
        }

        /// <summary>
        /// Sets the solr data.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <returns>Return the source access right data from solr </returns>
        public ICollection<SourceAccessRightsChangeDTO> SetSolrData(ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData)
        {
            var sourceAccessData = new List<SourceAccessRightsChangeDTO>();
            if (sourceAccessRightsChangeReportData.HasItem())
            {
                var sources = sourceAccessRightsChangeReportData.Select(x => x.Source).Distinct().ToList();
                ApplicationLogManager.WriteLog(LogType.Info, "SourceAccessRightChangeReportProvider.SetSolrData : Solr call is started.");
                var timer = new System.Diagnostics.Stopwatch();
                timer.Start();
                var results = GetSourceInformation(sources);
                timer.Stop();
                ApplicationLogManager.WriteLog(LogType.Info, Invariant($"SourceAccessRightChangeReportProvider.SetSolrData : Solr call is completed. [Time taken]: {timer.ElapsedMilliseconds} [Sources]: {sources.Count}"));
                if (results != null && results.NumberFound > 0)
                {
                    timer.Reset();
                    timer.Start();
                    ApplicationLogManager.WriteLog(LogType.Info, "SourceAccessRightChangeReportProvider.SetSolrData : for loop is started.");
                    var texts = SourceUtility.GetSourceTypesText(UiCultureCode);
                    var sourceDictionary = results.Documents.ConvertToDictionaryMultivalued<string>(SearchIndex.Source);
                    foreach (var source in sourceAccessRightsChangeReportData)
                    {                        
                        var solrSource = sourceDictionary.ContainsKey(source.Source) ? sourceDictionary[source.Source].FirstOrDefault() : null;
                        var sourceAccessRightsChange = new SourceAccessRightsChangeDTO
                        {
                            Source = source.Source,
                            Publisher = source.Publisher,
                            DateAdded = source.DateAdded,
                            RunId = source.RunId,
                            Id = source.Id,
                            CompanyId = source.CompanyId,
                            Title = source.Title,
                            ChangeType = source.ChangeType
                        };
                        if (solrSource != null)
                        {
                            var sourceType = solrSource.GetValue<string>(SearchIndex.SourceType);
                            sourceAccessRightsChange.SourceType = sourceType != null && texts.ContainsKey(sourceType) ? texts[sourceType] : sourceType;
                            sourceAccessRightsChange.IssueYear = solrSource.GetValue<string>(SearchIndex.IssueYear);
                            sourceAccessRightsChange.Isbn = solrSource.GetValue<string>(SearchIndex.IsbnIssn);
                        }
                        sourceAccessData.Add(sourceAccessRightsChange);
                    }
                    timer.Stop();
                    ApplicationLogManager.WriteLog(LogType.Info, Invariant($"SourceAccessRightChangeReportProvider.SetSolrData : for loop is completed. [Time taken]: {timer.ElapsedMilliseconds} [Report data count]: {sourceAccessRightsChangeReportData.Count} [Solr data count]: {results.NumberFound}"));
                }
                else
                {
                    sourceAccessData.AddRange(sourceAccessRightsChangeReportData);
                }
            }
            return sourceAccessData;
        }

        /// <summary>
        /// Gets the source information.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <returns>Return the source information</returns>
        private SolrResult GetSourceInformation(IList<string> sources)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = sources.Count,
                Fields = new[] { SearchIndex.SourceType, SearchIndex.Source, SearchIndex.IsbnIssn, SearchIndex.IssueYear }
            };
            if (sources.HasItem())
            {
                queryBuilder.FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] {new SolrMultipleValueFieldQuery(SearchIndex.Source, sources)})
                };
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData)
        {
            rowIndex++;
            foreach (var sourceAccessRightsChange in sourceAccessRightsChangeReportData)
            {
                var cell1 = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                cell1.Value = sourceAccessRightsChange.Publisher;
                cell2.Value = sourceAccessRightsChange.Title;
                cell3.Value = sourceAccessRightsChange.SourceType;
                cell4.Value = sourceAccessRightsChange.IssueYear;
                cell5.Value = sourceAccessRightsChange.Isbn;
                cell6.Value = sourceAccessRightsChange.ChangeType;
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="fileName">Name of the file.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string fileName)
        {
            package.Workbook.Properties.Author = Export.FileAuthor;
            package.Workbook.Properties.Title = fileName;
        }

        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <returns>
        /// Returns Excel worksheet
        /// </returns>
        private static ExcelWorksheet CreateSheet(ExcelPackage package, string sheetName)
        {
            package.Workbook.Worksheets.Add(sheetName);
            var workSheet = package.Workbook.Worksheets[1];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            return workSheet;
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateHeader(ExcelWorksheet workSheet, int rowIndex, string uiCultureCode)
        {
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportPublisherHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportTitleHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportSourceTypeHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportIssueYearHeader, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportIsbnHeader, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportChangeHeader, uiCultureCode), 6);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        private static void GenerateHeader(ExcelWorksheet workSheet, int rowIndex, string colName, int colIndex)
        {
            var cell = workSheet.Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(colIndex > 2 ? 20 : 50);
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// New added source access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceAccessRightsChangeData">The source access rights change data.</param>
        /// <param name="previousSourceAccessRightsChangeData">The previous source access rights change data.</param>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void NewAddedSourceAccessRights(int companyId, ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeData, ICollection<SourceAccessRightsChangeDTO> previousSourceAccessRightsChangeData, ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData, string uiCultureCode)
        {
            foreach (var source in sourceAccessRightsChangeData)
            {
                var newSourcesCount = previousSourceAccessRightsChangeData.Count(x => x.CompanyId == companyId && string.Equals(x.Publisher, source.Publisher, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Source, source.Source, StringComparison.OrdinalIgnoreCase));
                if (newSourcesCount == 0)
                {
                    var newAddedSource = new SourceAccessRightsChangeDTO
                    {
                        CompanyId = companyId,
                        Publisher = source.Publisher,
                        Source = source.Source,
                        Title = source.Title,
                        ChangeType = TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightTitleAdded, uiCultureCode)
                    };
                    sourceAccessRightsChangeReportData.Add(newAddedSource);
                }
            }
        }

        /// <summary>
        /// Removed source access rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sourceAccessRightsChangeData">The source access rights change data.</param>
        /// <param name="previousSourceAccessRightsChangeData">The previous source access rights change data.</param>
        /// <param name="sourceAccessRightsChangeReportData">The source access rights change report data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void RemovedSourceAccessRights(int companyId, ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeData, ICollection<SourceAccessRightsChangeDTO> previousSourceAccessRightsChangeData, ICollection<SourceAccessRightsChangeDTO> sourceAccessRightsChangeReportData, string uiCultureCode)
        {
            foreach (var source in previousSourceAccessRightsChangeData)
            {
                var newSourcesCount = sourceAccessRightsChangeData.Count(x => x.CompanyId == companyId && string.Equals(x.Publisher, source.Publisher, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Source, source.Source, StringComparison.OrdinalIgnoreCase));
                if (newSourcesCount == 0)
                {
                    var newAddedSource = new SourceAccessRightsChangeDTO
                    {
                        CompanyId = companyId,
                        Publisher = source.Publisher,
                        Source = source.Source,
                        Title = source.Title,
                        ChangeType = TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightTitleDeleted, uiCultureCode)
                    };
                    sourceAccessRightsChangeReportData.Add(newAddedSource);
                }
            }
        }

        #endregion
    }
}
