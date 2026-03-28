using LI.Core.Extensions;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using WoltersKluwerAccessRightValidator.Configuration;
using WoltersKluwerAccessRightValidator.Constants;
using WoltersKluwerAccessRightValidator.Data;
using WoltersKluwerAccessRightValidator.Logging;
using WoltersKluwerAccessRightValidator.Subscription;

namespace WoltersKluwerAccessRightValidator
{
    /// <summary>
    /// Processor class
    /// </summary>
    public class Processor : IProcessor
    {
        #region Member variables
        
        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;
        
        /// <summary>
        /// The command line parser
        /// </summary>
        private readonly ICommandLineParser _commandLineParser;

        /// <summary>
        /// The summary worksheet columns
        /// </summary>
        private readonly Dictionary<string, int> _summaryWorksheetColumns = new Dictionary<string, int>
        {
            {"CompanyId", 5},
            {"CompanyName", 50},
            {"SubscriptionId", 10},
            {"SubscriptionEmail", 50},
            {"HasDeviation", 5},
            {"Remarks", 50},
        };

        /// <summary>
        /// The detail worksheet columns
        /// </summary>
        private readonly Dictionary<string, int> _detailWorksheetColumns = new Dictionary<string, int>
        {
            {"CompanyId", 5},
            {"CompanyName", 50},
            {"SubscriptionId", 10},
            {"SubscriptionEmail", 50},
            {"ExternalCode", 30},
            {"Status", 20},
            {"Remarks", 40}
        };

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Processor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="commandLineParser">The command line parser.</param>
        public Processor(ILogger logger, ICommandLineParser commandLineParser)
        {
            _logger = logger;
            _commandLineParser = commandLineParser;
        }

        #endregion
        
        #region Methods

        /// <summary>
        /// Processes the specified command line arguments.
        /// </summary>
        /// <param name="commandLineArguments">The command line arguments.</param>
        public void Process(IEnumerable<string> commandLineArguments)
        {
            _logger.InitializeLogging();
            try
            {
                if (!_commandLineParser.Parse(commandLineArguments))
                {
                    return;
                }
                _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Request Parameters => Companies: {0}", CommandLineArgument.CompanyIds.HasItem() ? string.Join(", ", CommandLineArgument.CompanyIds.ToList()) : "Not Set") });
                var companies = GetCompanies();
                if (companies.HasData())
                {
                    var verifiedCompanyCount = 0;
                    var verificationFailedForCompanyIds = new List<int>();
                    var companiesAccessRightsDetails = GetCompaniesDetails(companies);
                    _logger.Info(new LogData { Message = "Total " + companiesAccessRightsDetails.Count + " companies found for verification process." });
                    foreach (var companyAccessRightDetail in companiesAccessRightsDetails)
                    {
                        if (!FillAndVerifyCompanyAccessCodeDetails(companyAccessRightDetail))
                        {
                            verificationFailedForCompanyIds.Add(companyAccessRightDetail.CompanyId);
                        }
                        verifiedCompanyCount++;
                        _logger.Info(new LogData {Message = string.Format(CultureInfo.InvariantCulture, "Verification progress: {0} companies / {1} companies", verifiedCompanyCount, companiesAccessRightsDetails.Count)});
                    }
                    if (verificationFailedForCompanyIds.Count > 0)
                    {
                        _logger.Info(new LogData { Message = string.Format(CultureInfo.InvariantCulture, "Total {0} companies / {1} companies are being not verified due to some technical issues. Please check logs for more information", verificationFailedForCompanyIds.Count, companiesAccessRightsDetails.Count) });
                    }
                    GenerateExcel(companiesAccessRightsDetails);
                    LogSummary(companiesAccessRightsDetails);
                }
                else
                {
                    _logger.Warning(new LogData { Message = "No Kluwer Navigator subscribed company found." });
                }
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
        }

        /// <summary>
        /// Fills the and verify company access code details.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>Return status </returns>
        private bool FillAndVerifyCompanyAccessCodeDetails(CompanyDetail companyDetail)
        {
            var isSuccess = false;
            try
            {
                var customersExternalCode = FetchCustomerExternalCodeAccess(companyDetail);
                ProcessExternalCodes(companyDetail, customersExternalCode);
                isSuccess = true;
            }
            catch (WebException ex)
            {
                var exceptionResponse = (HttpWebResponse) ex.Response;
                var responseTextException = new StringBuilder();
                if (exceptionResponse != null)
                {
                    if (exceptionResponse.StatusCode != HttpStatusCode.OK)
                    {
                        responseTextException.Append($"Status Code: { (int) exceptionResponse.StatusCode} - {exceptionResponse.StatusCode}");
                        responseTextException.Append($" and Status description: {exceptionResponse.StatusDescription}");
                    }
                    var responseStream = exceptionResponse.GetResponseStream();
                    if (responseStream != null)
                    {
                        using (var reader = new StreamReader(responseStream))
                        {
                            responseTextException.Append(reader.ReadToEnd());
                        }
                    }
                    exceptionResponse.Close();
                }
                _logger.Error(new LogData {Message = responseTextException.ToString(), CompanyId = companyDetail.CompanyId, CustomerId = companyDetail.CustomerId});
            }
            return isSuccess;
        }

        /// <summary>
        /// Processes the external codes.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="customersExternalCode">The customers external code.</param>
        private void ProcessExternalCodes(CompanyDetail companyDetail, CustomerExternalCode customersExternalCode)
        {
            if (companyDetail != null)
            {
                _logger.Info(new LogData {Message = "Verifying company external codes process has been started.", CompanyId = companyDetail.CompanyId, CustomerId = companyDetail.CustomerId});
                
                foreach (var oldExternalCode in customersExternalCode.OldExternalCodes)
                {
                    var product = new Product {Code = oldExternalCode, ExistInOld = true, ExistInNew = customersExternalCode.NewExternalCodes.Any(x => string.Equals(x, oldExternalCode, StringComparison.Ordinal))};
                    product.IsFound = product.ExistInOld == product.ExistInNew;
                    product.Remarks = product.IsFound ? ProductRemark.Ok : ProductRemark.NotFoundInScim;
                    companyDetail.Products.Add(product);
                }

                foreach (var newExternalCode in customersExternalCode.NewExternalCodes.Except(companyDetail.Products.Select(x => x.Code),  StringComparer.Ordinal))
                {
                    var product = new Product { Code = newExternalCode, ExistInOld = customersExternalCode.OldExternalCodes.Any(x => string.Equals(x, newExternalCode, StringComparison.Ordinal)), ExistInNew = true };
                    product.IsFound = product.ExistInOld == product.ExistInNew;
                    product.Remarks = product.IsFound ? ProductRemark.Ok : ProductRemark.NotFoundPingFederate;
                    companyDetail.Products.Add(product);
                }

                var remarks = new List<string>();
                if (!customersExternalCode.OldExternalCodes.Any())
                {
                    remarks.Add("OLD CODES NOT FOUND");
                }
                if (!customersExternalCode.NewExternalCodes.Any())
                {
                    remarks.Add("NEW CODES NOT FOUND");
                }
                companyDetail.Remarks = string.Join(" AND ", remarks);
                companyDetail.HasDeviation = companyDetail.Products.Any(x => !x.IsFound);
                _logger.Info(new LogData { Message = "Verifying company external codes process has been completed.", CompanyId = companyDetail.CompanyId, CustomerId = companyDetail.CustomerId });
            }
        }

        /// <summary>
        /// Gets the companies details.
        /// </summary>
        /// <returns>Return companies details</returns>
        private DataSet GetCompanies()
        {
            _logger.Info(new LogData { Message = "Collecting companies information process has been started." });
            var filterQuery = GetFilterQuery();
            var sqlQuery = $"SELECT C.CompID, C.Name, CS.SessionRequestVariable FROM Company C JOIN CompanySSO CS ON C.CompID = CS.CompanyID {filterQuery} ORDER BY C.CompID";
            _logger.Info(new LogData { Message = "Collecting companies information process has been completed." });
            return DatabaseHelper.GetDataSet(sqlQuery, ApplicationSetting.DatabaseConnectionString);
        }

        /// <summary>
        /// Gets the filter query.
        /// </summary>
        /// <returns>Return company selection filter query</returns>
        private string GetFilterQuery()
        {
            var filters = new List<string>
            {
                "C.MarkDeleted = 'N'",
                $"CS.SSOID = {GetWoltersKluwerSsoDetailIdentifier()}",
                "C.IsExcludeKluwerAccessrightsCheck = 0"
            };
            if (CommandLineArgument.CompanyIds.HasItem())
            {
                filters.Add(string.Format(CultureInfo.InvariantCulture, "C.CompId IN ({0})", string.Join(",", CommandLineArgument.CompanyIds)));
            }

            var filterQuery = filters.Count > 0 ? $"WHERE {string.Join(" AND ", filters)}" : "";
            return filterQuery;
        }

        /// <summary>
        /// Gets the companies details.
        /// </summary>
        /// <param name="companyDataSet">The company data set.</param>
        /// <returns>Return companies details</returns>
        private static ICollection<CompanyDetail> GetCompaniesDetails(DataSet companyDataSet)
        {
            var companiesDetail = new List<CompanyDetail>();
            if (companyDataSet.HasData())
            {
                foreach (DataRow dataRow in companyDataSet.Tables[0].Rows)
                {
                    var companyDetail = new CompanyDetail
                    {
                        CompanyId = dataRow.Field<int>("CompId"),
                        CompanyName = dataRow.Field<string>("Name"),
                        CustomerId = dataRow.Field<string>("SessionRequestVariable")?.Trim()
                    };
                    companyDetail.Email = GetCustomerEmail(companyDetail.CustomerId);
                    companiesDetail.Add(companyDetail);
                }
            }
            return companiesDetail;
        }

        /// <summary>
        /// Gets the customer email.
        /// </summary>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>Return customer email account name</returns>
        private static string GetCustomerEmail(string customerId)
        {
            return string.Format(CultureInfo.InvariantCulture, "LI{0}@hybridkluwer.nl", customerId);
        }

        /// <summary>
        /// Fetch the customer external code access.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>
        /// Return customers external code from all provider
        /// </returns>
        private CustomerExternalCode FetchCustomerExternalCodeAccess(CompanyDetail companyDetail)
        {
            _logger.Info(new LogData {Message = "Fetching external codes from provider process has been started.", CustomerId = companyDetail.CustomerId, CompanyId = companyDetail.CompanyId});
            var customerExternalCode = new CustomerExternalCode { CustomerId = companyDetail.CustomerId };
            try
            {
                var oldCustomerExternalCodes = SubscriptionClient.GetExternalCodesFromPingFederate(companyDetail.CustomerId);
                if (oldCustomerExternalCodes != null && oldCustomerExternalCodes.Count > 0)
                {
                    customerExternalCode.OldExternalCodes.AddRange(oldCustomerExternalCodes);
                }
                else
                {
                    _logger.Warning(new LogData { Message = "Old external codes not getting from provider(PingFederate).", CustomerId = companyDetail.CustomerId, CompanyId = companyDetail.CompanyId });
                }
            }
            catch (Exception)
            {
                companyDetail.Remarks = "ERROR WHILE FETCHING CODES FROM PING-FEDERATE";
                throw;
            }

            try
            {
                var client = new SubscriptionClient();
                var newCustomerExternalCodes = client.GetExternalCodesFromScim(companyDetail.CustomerId);
                if (newCustomerExternalCodes != null && newCustomerExternalCodes.Count > 0)
                {
                    customerExternalCode.NewExternalCodes.AddRange(newCustomerExternalCodes);
                }
                else
                {
                    _logger.Warning(new LogData { Message = "New external codes not getting from provider(SCIM).", CustomerId = companyDetail.CustomerId, CompanyId = companyDetail.CompanyId });
                }
            }
            catch (Exception)
            {
                companyDetail.Remarks = "ERROR WHILE FETCHING CODES FROM PING-FEDERATE";
                throw;
            }
            _logger.Info(new LogData { Message = "Fetching external codes from provider process has been completed.", CustomerId = companyDetail.CustomerId, CompanyId = companyDetail.CompanyId });
            return customerExternalCode;
        }

        /// <summary>
        /// Generates the excel.
        /// </summary>
        /// <param name="companies">The companies.</param>
        private void GenerateExcel(ICollection<CompanyDetail> companies)
        {
            using (var package = new ExcelPackage())
            {
                _logger.Info(new LogData { Message = "Companies deviation report is being prepared." });
                package.Workbook.Worksheets.Add("Summary");
                var summaryWorksheet = GetWorksheet(package, _summaryWorksheetColumns, 1);
                AddCompanyExternalCodesDeviationSummary(summaryWorksheet, companies);

                package.Workbook.Worksheets.Add("Code-Deviations");
                var codeDeviationWorksheet = GetWorksheet(package, _detailWorksheetColumns, 2);
                AddCompanyExternalCodesDeviationInformation(codeDeviationWorksheet, companies);

                SaveDeviationReport(package);
                _logger.Info(new LogData { Message = "Companies deviation report is prepared and ready to review." });
            }
        }

        /// <summary>
        /// Gets the worksheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="worksheetColumns">The worksheet columns.</param>
        /// <param name="position">The position.</param>
        /// <returns>Return excel worksheet as report.</returns>
        private static ExcelWorksheet GetWorksheet(ExcelPackage package, Dictionary<string, int> worksheetColumns, int position)
        {
            var worksheet = package.Workbook.Worksheets[position];
            worksheet.Cells.Style.Font.Size = 11;
            worksheet.Cells.Style.Font.Name = "Calibri";
            var columnIndex = 1;
            foreach (var column in worksheetColumns)
            {
                GenerateHeader(worksheet, column.Key, column.Value, columnIndex);
                columnIndex++;
            }
            return worksheet;
        }
        
        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colMinWidth">Minimum width of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        private static void GenerateHeader(ExcelWorksheet workSheet, string colName, int colMinWidth, int colIndex)
        {
            var cell = workSheet.Cells[1, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(colMinWidth);
            cell.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Adds the company external codes deviation summary.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="companies">The companies.</param>
        private static void AddCompanyExternalCodesDeviationSummary(ExcelWorksheet worksheet, ICollection<CompanyDetail> companies)
        {
            var rowIndex = 2;
            foreach (var company in companies)
            {
                SetCellData(worksheet.Cells[rowIndex, 1], company.CompanyId.ToString(CultureInfo.InvariantCulture));
                SetCellData(worksheet.Cells[rowIndex, 2], company.CompanyName);
                SetCellData(worksheet.Cells[rowIndex, 3], company.CustomerId);
                SetCellData(worksheet.Cells[rowIndex, 4], company.Email);
                SetCellData(worksheet.Cells[rowIndex, 5], company.Products?.Count > 0 ? (company.HasDeviation ? "YES" : "NO") : "N/A");
                SetCellData(worksheet.Cells[rowIndex, 6], company.Remarks);
                rowIndex++;
            }
        }

        /// <summary>
        /// Adds the company external codes deviation information.
        /// </summary>
        /// <param name="worksheet">The worksheet.</param>
        /// <param name="companies">The companies.</param>
        private static void AddCompanyExternalCodesDeviationInformation(ExcelWorksheet worksheet, ICollection<CompanyDetail> companies)
        {
            var rowIndex = 2;
            foreach (var company in companies.OrderBy(x => x.CompanyId))
            {
                foreach (var product in company.Products)
                {
                    SetCellData(worksheet.Cells[rowIndex, 1], company.CompanyId.ToString(CultureInfo.InvariantCulture));
                    SetCellData(worksheet.Cells[rowIndex, 2], company.CompanyName);
                    SetCellData(worksheet.Cells[rowIndex, 3], company.CustomerId);
                    SetCellData(worksheet.Cells[rowIndex, 4], company.Email);
                    SetCellData(worksheet.Cells[rowIndex, 5], product.Code);
                    SetCellData(worksheet.Cells[rowIndex, 6], product.IsFound ? "FOUND" : "NOT_FOUND");
                    SetCellData(worksheet.Cells[rowIndex, 7], product.Remarks);
                    rowIndex++;
                }
            }
        }

        /// <summary>
        /// Sets the cell value.
        /// </summary>
        /// <param name="cell">The cell.</param>
        /// <param name="value">The value.</param>
        private static void SetCellData(ExcelRange cell, string value)
        {
            cell.Value = value;
            cell.Style.WrapText = true;
            cell.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
        }
        
        /// <summary>
        /// Saves the deviation report.
        /// </summary>
        /// <param name="package">The package.</param>
        private static void SaveDeviationReport(ExcelPackage package)
        {
            var path = AppDomain.CurrentDomain.BaseDirectory + @"Excel\";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            var excelFile = new FileInfo(path + @"WoltersKluwerAccessRightValidatorReport_" + DateTime.Now.ToString("dd-MM-yyyy-HHmmss") + ".xlsx");
            package.SaveAs(excelFile);
        }

        /// <summary>
        /// Logs the summary.
        /// </summary>
        /// <param name="companiesDetail">The companies details.</param>
        private void LogSummary(ICollection<CompanyDetail> companiesDetail)
        {
            _logger.Info(new LogData { Message = $"Total {companiesDetail.Count} companies processed." });
            
            var matchAllCodesMessage = new StringBuilder($"Total {companiesDetail.Count(x => x.Products.Count > 0 && !x.HasDeviation)} / {companiesDetail.Count}  companies codes completely matched." );
            
            if (companiesDetail.Count(x => x.Products.Count > 0 && !x.HasDeviation) > 0)
            {
                matchAllCodesMessage.Append($" [Company Ids]: {string.Join(",", companiesDetail.Where(x => x.Products.Count > 0 && !x.HasDeviation).Select(x => x.CompanyId))}");
            }
            _logger.Info(new LogData { Message = matchAllCodesMessage.ToString() });

            var notMatchAllCodesMessage = new StringBuilder($"Total {companiesDetail.Count(x => x.Products.Count > 0 && x.HasDeviation)} / {companiesDetail.Count} companies codes either completely or partially not matched.");
            if (companiesDetail.Count(x => x.Products.Count > 0 && x.HasDeviation) > 0)
            {
                notMatchAllCodesMessage.Append($" [Company Ids]: {string.Join(",", companiesDetail.Where(x => x.Products.Count > 0 && x.HasDeviation).Select(x => x.CompanyId))}");
            }
            _logger.Info(new LogData { Message = notMatchAllCodesMessage.ToString() });

            var failedToFetchCodesMessage = new StringBuilder($"Total {companiesDetail.Count(x => x.Products.Count == 0)} / {companiesDetail.Count}  companies codes not fetched.");
            if (companiesDetail.Count(x => x.Products.Count == 0) > 0)
            {
                failedToFetchCodesMessage.Append($" [Company Ids]: {string.Join(",", companiesDetail.Where(x => x.Products.Count == 0).Select(x => x.CompanyId))}");
            }
            _logger.Info(new LogData { Message = failedToFetchCodesMessage.ToString() });
        }


        /// <summary>
        /// Gets the wolters kluwer sso detail identifier.
        /// </summary>
        /// <returns>Return wolters kluwer sso detail identifier</returns>
        private long GetWoltersKluwerSsoDetailIdentifier()
        {
            _ = long.TryParse(ApplicationSetting.WoltersKluwerSsoDetailId, out var id);
            return id;
        }

        #endregion
    }
}