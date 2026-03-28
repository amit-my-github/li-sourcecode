using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.ProductOverview
{
    /// <summary>
    /// Product overview report excel generator class.
    /// </summary>
    public class ProductOverviewReportExcelGenerator : BusinessBase, IProductOverviewReportExcelGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewReportExcelGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ProductOverviewReportExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified product overview report response.
        /// </summary>
        /// <param name="productOverviewReportResponse">The product overview report response.</param>
        /// <returns>
        /// Returns the byte array
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public byte[] Generate(ProductOverviewReportResponse productOverviewReportResponse)
        {
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, UiCultureCode);
                var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportTitle, UiCultureCode), 1);
                const int rowIndex = 1;
                CreateHeader(workSheet, rowIndex, UiCultureCode);
                if (productOverviewReportResponse != null && productOverviewReportResponse.ProductOverviewReportData != null && productOverviewReportResponse.ProductOverviewReportData.Count > 0)
                {
                    CreateData(workSheet, rowIndex, productOverviewReportResponse.ProductOverviewReportData);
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
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportTitle, uiCultureCode);
        }
        
        /// <summary>
        /// Creates the sheet.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="series">The series.</param>
        /// <returns>
        /// Returns Excel worksheet
        /// </returns>
        private static ExcelWorksheet CreateSheet(ExcelPackage package, string sheetName, int series)
        {
            package.Workbook.Worksheets.Add(sheetName);
            ExcelWorksheet workSheet = package.Workbook.Worksheets[series];
            workSheet.Name = sheetName;
            workSheet.Cells.Style.Font.Size = 11;
            workSheet.Cells.Style.Font.Name = "Calibri";
            workSheet.Cells.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            workSheet.Cells.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Id, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.PublicationTitleText, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportSecondaryTitleHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.Authors, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportIsbnHeader, uiCultureCode), 6);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.AccessType, uiCultureCode), 7);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.SourceType, uiCultureCode), 8);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.LawArea, uiCultureCode), 9);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportDatePublicationHeader, uiCultureCode), 10);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportIssueYearHeader, uiCultureCode), 11);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportIssueNumberHeader, uiCultureCode), 12);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportSummaryTextHeader, uiCultureCode), 13);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportPermalinkHeader, uiCultureCode), 14);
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
            cell.AutoFitColumns();
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="productDetails">The product details.</param>
        private void CreateData(ExcelWorksheet workSheet, int rowIndex, ICollection<ProductOverviewReportData> productDetails)
        {
            rowIndex++;
            foreach (var productDetail in productDetails)
            {
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                var cell7 = workSheet.Cells[rowIndex, 7];
                var cell8 = workSheet.Cells[rowIndex, 8];
                var cell9 = workSheet.Cells[rowIndex, 9];
                var cell10 = workSheet.Cells[rowIndex, 10];
                var cell11 = workSheet.Cells[rowIndex, 11];
                var cell12 = workSheet.Cells[rowIndex, 12];
                var cell13 = workSheet.Cells[rowIndex, 13];
                var cell14 = workSheet.Cells[rowIndex, 14];

                cell.Value = productDetail.SourceId;
                cell.AutoFitColumns(10);
                cell2.Value = productDetail.PublicationName;
                cell2.AutoFitColumns(60);
                cell3.Value = productDetail.SecondaryTitle;
                cell3.AutoFitColumns(40);
                cell4.Value = productDetail.PublisherName;
                cell4.AutoFitColumns(25);
                cell5.Value = productDetail.Authors;
                cell5.AutoFitColumns(40);
                cell6.Value = productDetail.Isbn;
                cell6.AutoFitColumns(15);
                cell7.Value = productDetail.AccessType;
                cell7.AutoFitColumns(15);
                cell8.Value = productDetail.SourceType;
                cell8.AutoFitColumns(15);
                cell9.Value = productDetail.LawArea;
                cell9.AutoFitColumns(30);
                cell10.Value = productDetail.PublicationDate;
                cell10.AutoFitColumns(20);
                cell11.Value = productDetail.IssueYear;
                cell11.AutoFitColumns(15);
                cell12.Value = productDetail.IssueNumber;
                cell12.AutoFitColumns(30);
                cell13.Value = productDetail.Summary;
                cell13.AutoFitColumns(100);
                if (!string.IsNullOrWhiteSpace(productDetail.Id))
                {
                    cell14.Value = $"{ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray())}/{DocumentUtility.GetSourcePermalink(productDetail.Id)}";
                    cell14.AutoFitColumns(55);
                }
                cell2.Style.WrapText = true;
                cell3.Style.WrapText = true;
                cell5.Style.WrapText = true;
                cell9.Style.WrapText = true;
                cell13.Style.WrapText = true;
                rowIndex++;
            }
        }

        #endregion
    }
}
