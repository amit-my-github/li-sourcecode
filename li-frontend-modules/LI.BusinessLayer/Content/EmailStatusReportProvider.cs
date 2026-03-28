using LI.Resources.Localization;
using OfficeOpenXml;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Email status report provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IEmailStatusReportProvider" />d
    public class EmailStatusReportProvider : BusinessBase, IEmailStatusReportProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailStatusReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public EmailStatusReportProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Emails the status report file.
        /// </summary>
        /// <param name="emailReport">The email report.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns byte array of email status report.
        /// </returns>
        public byte[] EmailStatusReportFile(DataTable emailReport, string fileName)
        {
            byte[] reportData = null;
            if (emailReport != null && emailReport.Rows.Count > 0)
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, fileName);
                    using (var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.EmailStatusReportReportName, UiCultureCode)))
                    {
                        const int rowIndex = 1;
                        CreateHeader(workSheet, rowIndex, UiCultureCode);
                        CreateData(workSheet, rowIndex, emailReport);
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
        /// <param name="emailReport">The email report.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, DataTable emailReport)
        {
            rowIndex++;
            foreach (DataRow dr in emailReport.Rows)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                cell.Value = Convert.ToString(dr["Company name"], CultureInfo.InvariantCulture);
                cell2.Value = Convert.ToString(dr["Email address"], CultureInfo.InvariantCulture);
                cell3.Value = Convert.ToString(dr["Email status"], CultureInfo.InvariantCulture);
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.EmailStatusReportCompanyNameHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.EmailStatusReportEmailAddressHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.EmailStatusReportEmailStatusHeader, uiCultureCode), 3);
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
            cell.AutoFitColumns(colIndex == 1 ? 50 : 40);
            cell.Style.Font.Bold = true;
        }

        #endregion
    }
}