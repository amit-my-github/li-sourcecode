using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Library
{
    /// <summary>
    /// Library catalog excel generator class
    /// </summary>
    public class LibraryCatalogExcelGenerator : BusinessBase, ILibraryCatalogExcelGenerator
    {
        #region Member variables

        /// <summary>
        /// The library catalog provider
        /// </summary>
        private readonly ILibraryCatalogProvider _libraryCatalogProvider;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogExcelGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryCatalogProvider">The library catalog provider.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public LibraryCatalogExcelGenerator(string subSiteCode, ILibraryCatalogProvider libraryCatalogProvider, IAppUserRepository appUserRepository, IMailManager mailManager)
        {
            _libraryCatalogProvider = libraryCatalogProvider;
            _appUserRepository = appUserRepository;
            _mailManager = mailManager;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// The excel worksheet
        /// </summary>
        private ExcelWorksheet _excelWorksheet;

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _libraryCatalogProvider.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryCatalogProvider.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Exports library catalog data for the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        public string Export(LibraryCatalogExportRequest request)
        {
            if (request != null)
            {
                var libraryCatalogDetails = _libraryCatalogProvider.GetLibraryCatalogDetails(request);
                if (libraryCatalogDetails.HasItem()) 
                {
                    var export = Export(libraryCatalogDetails);
                    SendReportToUser(request.UserId, export);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.UserImportNoData;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Exports the library catalog.
        /// </summary>
        /// <returns>
        /// Return byte array of library catalog data.
        /// </returns>
        private byte[] Export(ICollection<LibraryCatalogExportItem> catalogs)
        {
            byte[] reportData;
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package, UiCultureCode);
                const int rowIndex = 1;
                using (_excelWorksheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogExportReportName, UiCultureCode)))
                {
                    CreateHeader(rowIndex, UiCultureCode);
                    CreateData(catalogs);
                    reportData = package.GetAsByteArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Sends the report to user.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="response">The response.</param>
        private void SendReportToUser(int exportedBy, byte[] response)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Template.LibraryCatalogExport;
            using (var stream = new MemoryStream(response))
            {
                mailData.MailAttachment.Add(new Attachment(stream, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogExportReportName, UiCultureCode) + ContentTypeHelper.GetExtension(ContentType.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogExportReportName, uiCultureCode);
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
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private void CreateHeader(int rowIndex, string uiCultureCode)
        {
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.Title, uiCultureCode), 1);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.Publisher, uiCultureCode), 2);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogOtherPublisher, uiCultureCode), 3);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.Authors, uiCultureCode), 4);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogSeriesName, uiCultureCode), 5);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogSeriesNumber, uiCultureCode), 6);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.IsbnIssn, uiCultureCode), 7);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.PublicationDate, uiCultureCode), 8);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogIssueYear, uiCultureCode), 9);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.DocumentOpenLibraryCatalogDocumentType, uiCultureCode), 10);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.PlaceCode, uiCultureCode), 11);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.Location, uiCultureCode), 12);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogPlaceTitle, uiCultureCode), 13);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.LibraryCatalogDepotTitle, uiCultureCode), 14);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.BookCode, uiCultureCode), 15);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserName, uiCultureCode), 16);
            GenerateHeader(rowIndex, TextResourceManager.GetResource(TextResourceKeys.DocumentOpenLibraryCatalogCheckoutDate, uiCultureCode), 17);
        }

        /// <summary>
        /// Generates the header.
        /// </summary>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="colName">Name of the col.</param>
        /// <param name="colIndex">Index of the col.</param>
        private void GenerateHeader(int rowIndex, string colName, int colIndex)
        {
            var cell = _excelWorksheet.Cells[rowIndex, colIndex];
            cell.Value = colName;
            cell.AutoFitColumns(colIndex == 1 ? 50 : 40);
            cell.Style.Font.Bold = true;
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="libraryCatalogs">The user data.</param>
        private void CreateData(IEnumerable<LibraryCatalogExportItem> libraryCatalogs)
        {
            var rowIndex = 2;
            foreach (var catalog in libraryCatalogs)
            {
                var cell1 = _excelWorksheet.Cells[rowIndex, 1];
                var cell2 = _excelWorksheet.Cells[rowIndex, 2];
                var cell3 = _excelWorksheet.Cells[rowIndex, 3];
                var cell4 = _excelWorksheet.Cells[rowIndex, 4];
                var cell5 = _excelWorksheet.Cells[rowIndex, 5];
                var cell6 = _excelWorksheet.Cells[rowIndex, 6];
                var cell7 = _excelWorksheet.Cells[rowIndex, 7];
                var cell8 = _excelWorksheet.Cells[rowIndex, 8];
                var cell9 = _excelWorksheet.Cells[rowIndex, 9];
                var cell10 = _excelWorksheet.Cells[rowIndex, 10];
                var cell11 = _excelWorksheet.Cells[rowIndex, 11];
                var cell12 = _excelWorksheet.Cells[rowIndex, 12];
                var cell13 = _excelWorksheet.Cells[rowIndex, 13];
                var cell14 = _excelWorksheet.Cells[rowIndex, 14];
                var cell15 = _excelWorksheet.Cells[rowIndex, 15];
                var cell16 = _excelWorksheet.Cells[rowIndex, 16];
                var cell17 = _excelWorksheet.Cells[rowIndex, 17];
                cell1.Value = catalog.Title;
                cell2.Value = catalog.Publisher;
                cell3.Value = catalog.OtherPublisher;
                cell4.Value = catalog.Authors;
                cell5.Value = catalog.SeriesName;
                cell6.Value = catalog.SeriesNumber;
                cell7.Value = catalog.Isbn;
                cell8.Value = catalog.PublicationDate;
                cell9.Value = catalog.IssueYear;
                cell10.Value = catalog.DocumentType;
                cell11.Value = catalog.PlaceCode;
                cell12.Value = catalog.Location;
                cell13.Value = catalog.Place;
                cell14.Value = catalog.Depot ? TextResourceManager.GetResource(TextResourceKeys.Yes, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.No, UiCultureCode);
                cell15.Value = catalog.BookCode;
                cell16.Value = catalog.UserName;
                cell17.Value = catalog.CheckOutDate;
                cell9.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                rowIndex++;
            }
        }

        #endregion

    }
}
