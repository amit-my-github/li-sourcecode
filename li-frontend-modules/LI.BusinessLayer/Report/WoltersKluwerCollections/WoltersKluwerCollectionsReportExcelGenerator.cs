using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using LI.Resources.Localization;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report excel generator class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IWoltersKluwerCollectionsReportExcelGenerator" />
    public class WoltersKluwerCollectionsReportExcelGenerator : BusinessBase, IWoltersKluwerCollectionsReportExcelGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerCollectionsReportExcelGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public WoltersKluwerCollectionsReportExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified wolters kluwer collections report response.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportResponse">The wolters kluwer collections report response.</param>
        /// <returns>
        /// Returns the byte array of the report
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public byte[] Generate(WoltersKluwerCollectionsReportResponse woltersKluwerCollectionsReportResponse)
        {
            using (var package = new ExcelPackage())
            {
                var rowIndex = 1;
                SetWorkbookProperties(package, UiCultureCode);
                var sheetNameDetails = new Dictionary<string, int>();
                var collections = woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.OrderBy(c => c.CollectionName).Select(x => x.CollectionName).Distinct().ToList();
                foreach (var collection in collections.Select((value, index) => new { index, value }))
                {
                    var reportDetails = woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Where(x => string.Equals(x.CollectionName, collection.value, StringComparison.OrdinalIgnoreCase)).Select(x => x).OrderBy(x => x.Publication).ToList();
                    if (reportDetails.HasItem())
                    {
                        rowIndex = 1;
                        CreateSheet(package, collection.value, collection.index + 1, sheetNameDetails);
                        CreateHeader(package, rowIndex, UiCultureCode, collection.index + 1);
                        foreach (var woltersKluwerResponse in reportDetails)
                        {
                            rowIndex++;
                            CreateData(package, rowIndex, woltersKluwerResponse, collection.index + 1);
                        }
                    }

                }
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {
            package.Workbook.Properties.Author = Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerCollectionsReportTitle, uiCultureCode);
        }

        /// <summary>
        /// Creates excel worksheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="series">The series.</param>
        /// <param name="sheetNameDetails">The sheet name details.</param>
        private static void CreateSheet(ExcelPackage package, string sheetName, int series, IDictionary<string, int> sheetNameDetails)
        {
            if (Regex.IsMatch(sheetName, TextAnalysisRegex.SpecialCharactersForExcel, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
            {
                sheetName = Regex.Replace(sheetName, TextAnalysisRegex.SpecialCharactersForExcel, " ", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            sheetName = ValidateSheetName(sheetName, sheetNameDetails);
            package.Workbook.Worksheets.Add(sheetName);
            ExcelWorksheet workSheet = package.Workbook.Worksheets[series];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
        }

        /// <summary>
        /// Validates excel worksheet name.
        /// </summary>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="sheetNameDetails">The sheet name details.</param>
        /// <returns>
        /// Returns sheetName
        /// </returns>
        private static string ValidateSheetName(string sheetName, IDictionary<string, int> sheetNameDetails)
        {
            sheetName = sheetName.Length > 31 ? sheetName.Trim().Substring(0, 25) : sheetName;
            if (sheetNameDetails.ContainsKey(sheetName))
            {
                var count = sheetNameDetails[sheetName];
                count++;
                sheetNameDetails[sheetName] = count;
                sheetName = sheetName + "-" + count.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                sheetNameDetails.Add(sheetName, 0);
            }
            return sheetName;
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="sheetNumber">The sheet number.</param>
        private static void CreateHeader(ExcelPackage package, int rowIndex, string uiCultureCode, int sheetNumber)
        {
            GenerateHeader(package, rowIndex, TextResourceManager.GetResource(TextResourceKeys.PublicationTitleText, uiCultureCode), 1, sheetNumber);
            GenerateHeader(package, rowIndex, TextResourceManager.GetResource(TextResourceKeys.CollectionLabel, uiCultureCode), 2, sheetNumber);
            GenerateHeader(package, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceType, uiCultureCode), 3, sheetNumber);
            GenerateHeader(package, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LawArea, uiCultureCode), 4, sheetNumber);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="package"></param>
        /// <param name="rowIndex"></param>
        /// <param name="colName"></param>
        /// <param name="colIndex"></param>
        /// <param name="sheetNumber"></param>
        private static void GenerateHeader(ExcelPackage package, int rowIndex, string colName, int colIndex, int sheetNumber)
        {
            var cell = package.Workbook.Worksheets[sheetNumber].Cells[rowIndex, colIndex];
            var width = (colIndex == 5 || colIndex == 2) ? 40 : 15;
            cell.Value = colName;
            cell.AutoFitColumns(width);
            cell.Style.WrapText = true;
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="package"></param>
        /// <param name="rowIndex"></param>
        /// <param name="details"></param>
        /// <param name="sheetNumber"></param>
        private static void CreateData(ExcelPackage package, int rowIndex, WoltersKluwerCollectionsReportData details, int sheetNumber)
        {
            var workSheet = package.Workbook.Worksheets[sheetNumber];
            var cell = workSheet.Cells[rowIndex, 1];
            var cell2 = workSheet.Cells[rowIndex, 2];
            var cell3 = workSheet.Cells[rowIndex, 3];
            var cell4 = workSheet.Cells[rowIndex, 4];

            cell.Value = details.Publication;
            cell2.Value = details.CollectionName;
            cell3.Value = details.SourceType;
            cell4.Value = details.LawArea;

            cell.Style.WrapText = true;
            cell4.Style.WrapText = true;
        }

        #endregion
    }
}
