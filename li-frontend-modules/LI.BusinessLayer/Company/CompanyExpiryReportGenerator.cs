using LI.Core.Extensions;
using LI.Resources.Localization;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company expiry report generator class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ICompanyExpiryReportGenerator" />
    public class CompanyExpiryReportGenerator : BusinessBase, ICompanyExpiryReportGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyExpiryReportGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public CompanyExpiryReportGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Companies the expiry report file.
        /// </summary>
        /// <param name="companyExpiryReportData">The company expiry report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns byte array of company expiry report data.
        /// </returns>
        public byte[] CompanyExpiryReportFile(ICollection<CompanyExpiryReportData> companyExpiryReportData, string fileName)
        {
            byte[] reportData = null;
            if (companyExpiryReportData.HasItem())
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, fileName);
                    using (var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportName, UiCultureCode)))
                    {
                        const int rowIndex = 1;
                        CreateHeader(workSheet, rowIndex, UiCultureCode);
                        CreateData(workSheet, rowIndex, companyExpiryReportData);
                        reportData = package.GetAsByteArray();
                    }
                }
            }
            return reportData;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="companyExpiryReportData">The company expiry report data.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, IEnumerable<CompanyExpiryReportData> companyExpiryReportData)
        {
            rowIndex++;
            foreach (var companyData in companyExpiryReportData)
            {
                // Adding Data into rows
                var cell1 = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                var cell7 = workSheet.Cells[rowIndex, 7];
                var cell8 = workSheet.Cells[rowIndex, 8];
                var cell9 = workSheet.Cells[rowIndex, 9];
                cell1.Value = Convert.ToString(companyData.CompanyName, CultureInfo.InvariantCulture);
                cell2.Value = Convert.ToString(companyData.CompanyType, CultureInfo.InvariantCulture);
                cell3.Value = Convert.ToString(companyData.UserEmail, CultureInfo.InvariantCulture);
                cell4.Value = Convert.ToString(companyData.UserName, CultureInfo.InvariantCulture);
                cell5.Value = Convert.ToString(companyData.PublisherName, CultureInfo.InvariantCulture);
                cell6.Value = Convert.ToString(companyData.PublicationTitle, CultureInfo.InvariantCulture);
                cell7.Value = Convert.ToString(companyData.PublicationDisplayCode, CultureInfo.InvariantCulture);
                cell8.Value = Convert.ToString(companyData.EndDate, CultureInfo.InvariantCulture);
                cell9.Value = Convert.ToString(companyData.MessageText, CultureInfo.InvariantCulture);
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
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportCompanyNameHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportCompanyTypeHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportUserIdentifierHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportUserNameHeader, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportPublisherNameHeader, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportPublicationTitleHeader, uiCultureCode), 6);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportPublicationDisplayCodeHeader, uiCultureCode), 7);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportEndDateHeader, uiCultureCode), 8);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportMessageHeader, uiCultureCode), 9);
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
            cell.AutoFitColumns(colIndex == 2 || colIndex == 8 ? 15 : 40);
            cell.Style.Font.Bold = true;
        }

        #endregion

    }
}
