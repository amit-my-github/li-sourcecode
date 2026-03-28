using LI.BusinessLayer.AccessRights.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Settings;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Resources.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net.Mail;
using System.Net.Mime;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Wolters kluwer access-rights report sender.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IWoltersKluwerAccessRightReportSender" />
    public class WoltersKluwerAccessRightReportSender : BusinessBase, IWoltersKluwerAccessRightReportSender
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The report title
        /// </summary>
        private const string ReportTitle = "WoltersKluwerAccessRightsDeviationReport";

        /// <summary>
        /// The batch job report uploader
        /// </summary>
        private readonly IBatchJobReportUploader _batchJobReportUploader;

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerAccessRightReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        public WoltersKluwerAccessRightReportSender(string subSiteCode, IMailManager mailManager, IBatchJobRepository batchJobRepository, IBatchJobReportUploader batchJobReportUploader)
        {
            _mailManager = mailManager;
            _batchJobReportUploader = batchJobReportUploader;
            _batchJobRepository = batchJobRepository;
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
            _mailManager.SubSiteCode = subSiteCode;
            _batchJobReportUploader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the specified access right deviation data.
        /// </summary>
        /// <param name="accessRightDeviationData">The access right deviation data.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return report email sent status
        /// </returns>
        public string Send(ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData, WoltersKluwerAccessRightSynchronizeRequest request)
        {
            var status = ResponseStatus.NoDataFound;
            if (accessRightDeviationData.HasItem() && request != null)
            {
                var workbookData = GenerateWorkbook(accessRightDeviationData);
                if (workbookData != null && workbookData.Length > 0)
                {
                    var batchJobDetails = _batchJobRepository.GetRecipients(BatchJobCodes.KluwerAccessRightsDeviationReportService);
                    var reportFileName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", ReportTitle, DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Excel);
                    request.FileName = reportFileName;
                    if (!request.CompanyId.HasValue)
                    {
                        request.IsFileUploaded = UploadReport(workbookData, reportFileName);
                    }
                    if (batchJobDetails != null && !string.IsNullOrWhiteSpace(batchJobDetails.ToRecipients))
                    {
                        status = SendReport(workbookData, reportFileName, request.Mode, batchJobDetails.ToRecipients, batchJobDetails.CcRecipients);
                    }
                    else
                    {
                        status = ResponseStatus.FailedToSendEmail;
                        ApplicationLogManager.Logger.Warn("To recipients value can not be null in DB");
                    }

                }
            }
            return status;
        }

        /// <summary>
        /// Sends the report.
        /// </summary>
        /// <param name="workbookData">The workbook data.</param>
        /// <param name="reportFileName">Name of the report file.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="toRecipients">To recipients.</param>
        /// <param name="ccEmails">The cc emails.</param>
        /// <returns>
        /// Return send report status.
        /// </returns>
        private string SendReport(byte[] workbookData, string reportFileName, string mode, string toRecipients, string ccEmails)
        {
            var status = ResponseStatus.FailedToSendEmail;
            if (workbookData != null && workbookData.Length > 0)
            {
                var mailData = new MailData
                {
                    ToEmail = toRecipients,
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true
                };
                if (!string.IsNullOrWhiteSpace(ccEmails))
                {
                    mailData.Cc = ccEmails;
                }
                AttachReport(workbookData, reportFileName, mailData);
                _mailManager.TemplateText = string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportEmailBody, UiCultureCode), DateTime.Now.ToString(DateFormat.ApplicationGeneralShortDateTime, CultureInfo.InvariantCulture), string.Equals(mode, ExecutionMode.Process, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.ExecutionModeProcess, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ExecutionModeReadonly, UiCultureCode));
                _mailManager.Subject = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportEmailSubject, UiCultureCode);
                _mailManager.SendMail(mailData);
                status = ResponseStatus.Success;
            }
            return status;
        }

        /// <summary>
        /// Attaches the report.
        /// </summary>
        /// <param name="workbookData">The workbook data.</param>
        /// <param name="reportFileName">Name of the report file.</param>
        /// <param name="mailData">The mail data.</param>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times")]
        private static void AttachReport(byte[] workbookData, string reportFileName, MailData mailData)
        {
            using (var stream = new MemoryStream())
            {
                using (var zipArchive = new ZipArchive(stream, ZipArchiveMode.Create))
                {
                    var zipArchiveEntry = zipArchive.CreateEntry(reportFileName);
                    using (var binaryWriter = new BinaryWriter(zipArchiveEntry.Open()))
                    {
                        binaryWriter.Write(workbookData);
                    }
                }

                var attachmentStream = new MemoryStream(stream.ToArray());
                var attachment = new Attachment(attachmentStream, string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", ReportTitle, DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Zip), MediaTypeNames.Application.Zip);
                mailData.MailAttachment.Add(attachment);
            }
        }

        /// <summary>
        /// Creates the package.
        /// </summary>
        /// <param name="accessRightDeviationData">The access right deviation data.</param>
        /// <returns>
        /// Return workbook bytes
        /// </returns>
        private byte[] GenerateWorkbook(ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData)
        {
            byte[] fileBytes;
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package);
                using (var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetTitle, UiCultureCode)))
                {
                    CreateHeader(workSheet);
                    SetAccessRightDeviationData(workSheet, accessRightDeviationData);
                    fileBytes = package.GetAsByteArray();
                }
            }
            return fileBytes;
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        private void CreateHeader(ExcelWorksheet workSheet)
        {
            var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnCustomerName, UiCultureCode), 60},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnSite, UiCultureCode), 5},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnLIContract, UiCultureCode), 15},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnCompanyContractStartDate, UiCultureCode), 20},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnCompanyContractEndDate, UiCultureCode), 20},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnPublisherContract, UiCultureCode), 20},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnCtCode, UiCultureCode), 20},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnAutocorrectAccessRights, UiCultureCode), 5},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnFallback, UiCultureCode), 10},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnDifference, UiCultureCode), 30},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnPublicationStatus, UiCultureCode), 20},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnPublicationTitle, UiCultureCode), 60},
                {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnPublicationCode, UiCultureCode), 30}
            };

            var index = 1;
            foreach (var column in columns)
            {
                GenerateHeader(workSheet, column.Key, column.Value, index);
                index++;
            }
        }

        /// <summary>
        /// Sets the access right deviation data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="accessRightDeviationData">The access right deviation data.</param>
        private void SetAccessRightDeviationData(ExcelWorksheet workSheet, ICollection<WoltersKluwerAccessRightDeviation> accessRightDeviationData)
        {
            if (accessRightDeviationData != null && accessRightDeviationData.Count > 0)
            {
                var rowIndex = 2;
                foreach (var accessRightDeviation in accessRightDeviationData)
                {
                    SetCellData(workSheet.Cells[rowIndex, 1], accessRightDeviation.CompanyName);
                    SetCellData(workSheet.Cells[rowIndex, 2], accessRightDeviation.SubSiteCode);
                    SetCellData(workSheet.Cells[rowIndex, 3], accessRightDeviation.LegalIntelligenceContract);
                    SetCellData(workSheet.Cells[rowIndex, 4], accessRightDeviation.CompanyContractStartDate.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture));
                    SetCellData(workSheet.Cells[rowIndex, 5], accessRightDeviation.CompanyContractEndDate.HasValue ? accessRightDeviation.CompanyContractEndDate.Value.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture) : string.Empty);
                    SetCellData(workSheet.Cells[rowIndex, 6], accessRightDeviation.PublisherContract);
                    SetCellData(workSheet.Cells[rowIndex, 7], accessRightDeviation.SessionRequestVariable);
                    SetCellData(workSheet.Cells[rowIndex, 8], accessRightDeviation.IsAutocorrectAccessRights ? TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportSheetColumnAutocorrectAccessRights, UiCultureCode) : string.Empty);
                    SetCellData(workSheet.Cells[rowIndex, 9], accessRightDeviation.Fallback);
                    SetCellData(workSheet.Cells[rowIndex, 10], accessRightDeviation.Difference);
                    SetCellData(workSheet.Cells[rowIndex, 11], accessRightDeviation.PublicationStatus);
                    SetCellData(workSheet.Cells[rowIndex, 12], accessRightDeviation.PublicationTitle);
                    SetCellData(workSheet.Cells[rowIndex, 13], accessRightDeviation.PublicationTitleCode);
                    ++rowIndex;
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
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        private void SetWorkbookProperties(ExcelPackage package)
        {
            package.Workbook.Properties.Author = Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerDeviationReportWorkbookTitle, UiCultureCode);
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] reportData, string fileName)
        {
            var isFileUploaded = false;
            if (reportData.HasItem())
            {
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = reportData,
                    FileName = fileName,
                    BatchJobCode = BatchJobCodes.KluwerAccessRightsDeviationReportService
                };
                try
                {
                    isFileUploaded = _batchJobReportUploader.Upload(batchReportDetails);
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error("WoltersKluwerAccessRightsDeviationReport : Exception ERROR : " + ex);
                }
            }
            return isFileUploaded;
        }

        #endregion

    }
}