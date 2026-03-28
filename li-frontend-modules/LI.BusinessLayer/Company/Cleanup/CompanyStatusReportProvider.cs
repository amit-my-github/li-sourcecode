using LI.BusinessLayer.Content;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Company;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Company cleanup status report provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IEmailStatusReportProvider" />
    public class CompanyStatusReportProvider : BusinessBase, ICompanyStatusReportProvider
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyStatusReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public CompanyStatusReportProvider(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Users the clean up report file.
        /// </summary>
        /// <param name="emailNotification">The email notification.</param>
        /// <returns></returns>
        public byte[] CleanUpReportFile(CleanupEmailNotification emailNotification)
        {
            byte[] reportData;
            ApplicationLogManager.Logger.Info("Excel sheet generation process is started");
            using (var package = new ExcelPackage())
            {
                SetWorkbookProperties(package);
                if (emailNotification != null)
                {
                    if (emailNotification.Company.Count > 0)
                    {
                        ApplicationLogManager.Logger.Info("DeletedCompanyReport process is started");
                        var deletedCompanyReport = package.Workbook.Worksheets.Add("DeletedCompanyReport");
                        CreateHeaderDeletedCompanyReport(deletedCompanyReport, 1);
                        CreateDataDeletedCompanyReport(deletedCompanyReport, 1, emailNotification.Company);
                        ApplicationLogManager.Logger.Info("DeletedCompanyReport process is completed");
                    }
                    if (emailNotification.Users?.Count > 0)
                    {
                        ApplicationLogManager.Logger.Info("DeletedUserReport process is started");
                        var deletedUserReport = package.Workbook.Worksheets.Add("DeletedUserReport");
                        CreateHeaderDeletedUserReport(deletedUserReport, 1);
                        CreateDataDeletedUserReport(deletedUserReport, 1, emailNotification.Users);
                        ApplicationLogManager.Logger.Info("DeletedUserReport process is completed");
                    }
                    if (emailNotification.Dossiers?.Count > 0)
                    {
                        ApplicationLogManager.Logger.Info("DossierChangeOwnershipReport process is started");
                        var dossierChangeOwnershipReport = package.Workbook.Worksheets.Add("DossierChangeOwnershipReport");
                        CreateHeaderDossierChangeOwnershipReport(dossierChangeOwnershipReport, 1);
                        CreateDataDossierChangeOwnershipReport(dossierChangeOwnershipReport, 1, emailNotification.Dossiers);
                        ApplicationLogManager.Logger.Info("DossierChangeOwnershipReport process is completed");
                    }
                    if (emailNotification.Alerts?.Count > 0)
                    {
                        ApplicationLogManager.Logger.Info("AlertChangeOwnershipReport process is started");
                        var alertChangeOwnershipReport = package.Workbook.Worksheets.Add("AlertChangeOwnershipReport");
                        CreateHeaderAlertChangeOwnershipReport(alertChangeOwnershipReport, 1);
                        CreateDataAlertChangeOwnershipReport(alertChangeOwnershipReport, 1, emailNotification.Alerts);
                        ApplicationLogManager.Logger.Info("AlertChangeOwnershipReport process is completed");
                    }
                    if (emailNotification.CustomFilters?.Count > 0)
                    {
                        ApplicationLogManager.Logger.Info("CustomFilterChangeOwnershipReport process is started");
                        var customFilterChangeOwnershipReport = package.Workbook.Worksheets.Add("CustomFilterChangeOwnershipReport");
                        CreateHeaderCustomFilterChangeOwnershipReport(customFilterChangeOwnershipReport, 1);
                        CreateDataCustomFilterChangeOwnershipReport(customFilterChangeOwnershipReport, 1, emailNotification.CustomFilters);
                        ApplicationLogManager.Logger.Info("CustomFilterChangeOwnershipReport process is completed");
                    }
                }
                reportData = package.GetAsByteArray();
            }
            ApplicationLogManager.Logger.Info("Excel sheet generation process is completed");
            return reportData;
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private static void CreateHeaderCustomFilterChangeOwnershipReport(ExcelWorksheet workSheet, int rowIndex)
        {
            GenerateHeader(workSheet, rowIndex, "CustomFilterId", 1);
            GenerateHeader(workSheet, rowIndex, "CustomFilterName", 2);
            GenerateHeader(workSheet, rowIndex, "OldOwnerUserid", 3);
            GenerateHeader(workSheet, rowIndex, "OldOwnerEmail", 4);
            GenerateHeader(workSheet, rowIndex, "NewOwnerUserid", 5);
            GenerateHeader(workSheet, rowIndex, "NewOwnerEmail", 6);
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="customFilter">The email report.</param>
        private static void CreateDataCustomFilterChangeOwnershipReport(ExcelWorksheet workSheet, int rowIndex, ICollection<CompanyCleanupDetail> customFilter)
        {
            rowIndex++;
            foreach (var data in customFilter)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                cell.Value = Convert.ToString(data.Id, CultureInfo.InvariantCulture);
                cell2.Value = Convert.ToString(data.Name, CultureInfo.InvariantCulture);
                cell3.Value = Convert.ToString(data.OldOwnerId, CultureInfo.InvariantCulture);
                cell4.Value = Convert.ToString(data.OldOwnerEmail, CultureInfo.InvariantCulture);
                cell5.Value = Convert.ToString(data.NewUserId, CultureInfo.InvariantCulture);
                cell6.Value = Convert.ToString(data.NewOwnerEmail, CultureInfo.InvariantCulture);
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="alert">The email report.</param>
        private static void CreateDataAlertChangeOwnershipReport(ExcelWorksheet workSheet, int rowIndex, ICollection<CompanyCleanupDetail> alert)
        {
            rowIndex++;
            foreach (var data in alert)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                cell.Value = Convert.ToString(data.Id, CultureInfo.InvariantCulture);
                cell2.Value = Convert.ToString(data.Name, CultureInfo.InvariantCulture);
                cell3.Value = Convert.ToString(data.OldOwnerId, CultureInfo.InvariantCulture);
                cell4.Value = Convert.ToString(data.OldOwnerEmail, CultureInfo.InvariantCulture);
                cell5.Value = Convert.ToString(data.NewUserId, CultureInfo.InvariantCulture);
                cell6.Value = Convert.ToString(data.NewOwnerEmail, CultureInfo.InvariantCulture);
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private static void CreateHeaderAlertChangeOwnershipReport(ExcelWorksheet workSheet, int rowIndex)
        {
            GenerateHeader(workSheet, rowIndex, "AlertId", 1);
            GenerateHeader(workSheet, rowIndex, "AlertName", 2);
            GenerateHeader(workSheet, rowIndex, "OldOwnerUserid", 3);
            GenerateHeader(workSheet, rowIndex, "OldOwnerEmail", 4);
            GenerateHeader(workSheet, rowIndex, "NewOwnerUserid", 5);
            GenerateHeader(workSheet, rowIndex, "NewOwnerEmail", 6);
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="dossier">The email report.</param>
        private static void CreateDataDossierChangeOwnershipReport(ExcelWorksheet workSheet, int rowIndex, ICollection<CompanyCleanupDetail> dossier)
        {
            rowIndex++;
            foreach (var data in dossier)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                cell.Value = Convert.ToString(data.Id, CultureInfo.InvariantCulture);
                cell2.Value = Convert.ToString(data.Name, CultureInfo.InvariantCulture);
                cell3.Value = Convert.ToString(data.OldOwnerId, CultureInfo.InvariantCulture);
                cell4.Value = Convert.ToString(data.OldOwnerEmail, CultureInfo.InvariantCulture);
                cell5.Value = Convert.ToString(data.NewUserId, CultureInfo.InvariantCulture);
                cell6.Value = Convert.ToString(data.NewOwnerEmail, CultureInfo.InvariantCulture);
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private static void CreateHeaderDossierChangeOwnershipReport(ExcelWorksheet workSheet, int rowIndex)
        {
            GenerateHeader(workSheet, rowIndex, "DossierId", 1);
            GenerateHeader(workSheet, rowIndex, "DossierName", 2);
            GenerateHeader(workSheet, rowIndex, "OldOwnerUserid", 3);
            GenerateHeader(workSheet, rowIndex, "OldOwnerEmail", 4);
            GenerateHeader(workSheet, rowIndex, "NewOwnerUserid", 5);
            GenerateHeader(workSheet, rowIndex, "NewOwnerEmail", 6);
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private static void CreateHeaderDeletedCompanyReport(ExcelWorksheet workSheet, int rowIndex)
        {
            GenerateHeader(workSheet, rowIndex, "CompanyId", 1);
            GenerateHeader(workSheet, rowIndex, "CompanyName", 2);
            GenerateHeader(workSheet, rowIndex, "DeletedType", 3);
            GenerateHeader(workSheet, rowIndex, "DeletedReason", 4);
            GenerateHeader(workSheet, rowIndex, "Status", 5);
            GenerateHeader(workSheet, rowIndex, "Error", 6);
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="emailReport">The email report.</param>
        private static void CreateDataDeletedUserReport(ExcelWorksheet workSheet, int rowIndex, ICollection<CleanupDetails> emailReport)
        {
            rowIndex++;
            foreach (var data in emailReport)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                var cell7 = workSheet.Cells[rowIndex, 7];
                var cell8 = workSheet.Cells[rowIndex, 8];
                cell.Value = Convert.ToString(data.UserId, CultureInfo.InvariantCulture);
                cell2.Value = Convert.ToString(data.UserEmail, CultureInfo.InvariantCulture);
                cell3.Value = Convert.ToString(data.CompanyId, CultureInfo.InvariantCulture);
                cell4.Value = Convert.ToString(data.CompanyName, CultureInfo.InvariantCulture);
                cell5.Value = Convert.ToString(data.DeletedType, CultureInfo.InvariantCulture);
                cell6.Value = Convert.ToString(data.DeletedReason, CultureInfo.InvariantCulture);
                cell7.Value = Convert.ToString(data.Status, CultureInfo.InvariantCulture);
                cell8.Value = Convert.ToString(data.Error, CultureInfo.InvariantCulture);
                rowIndex++;
            }
        }

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="emailReport">The email report.</param>
        private static void CreateDataDeletedCompanyReport(ExcelWorksheet workSheet, int rowIndex, ICollection<CleanupDetails> emailReport)
        {
            rowIndex++;
            foreach (var data in emailReport)
            {
                // Adding Data into rows
                var cell = workSheet.Cells[rowIndex, 1];
                var cell2 = workSheet.Cells[rowIndex, 2];
                var cell3 = workSheet.Cells[rowIndex, 3];
                var cell4 = workSheet.Cells[rowIndex, 4];
                var cell5 = workSheet.Cells[rowIndex, 5];
                var cell6 = workSheet.Cells[rowIndex, 6];
                cell.Value = Convert.ToString(data.CompanyId, CultureInfo.InvariantCulture);
                cell2.Value = Convert.ToString(data.CompanyName, CultureInfo.InvariantCulture);
                cell3.Value = Convert.ToString(data.DeletedType, CultureInfo.InvariantCulture);
                cell4.Value = Convert.ToString(data.DeletedReason, CultureInfo.InvariantCulture);
                cell5.Value = Convert.ToString(data.Status, CultureInfo.InvariantCulture);
                cell6.Value = Convert.ToString(data.Error, CultureInfo.InvariantCulture);
                rowIndex++;
            }
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        private static void SetWorkbookProperties(ExcelPackage package)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = "Companies Cleanup";
        }

        /// <summary>
        /// Creates the header.
        /// </summary>
        /// <param name="workSheet">The workSheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        private static void CreateHeaderDeletedUserReport(ExcelWorksheet workSheet, int rowIndex)
        {
            GenerateHeader(workSheet, rowIndex, "UserID", 1);
            GenerateHeader(workSheet, rowIndex, "UserEmail", 2);
            GenerateHeader(workSheet, rowIndex, "CompanyID", 3);
            GenerateHeader(workSheet, rowIndex, "CompanyName", 4);
            GenerateHeader(workSheet, rowIndex, "DeletedType", 5);
            GenerateHeader(workSheet, rowIndex, "DeleteReason", 6);
            GenerateHeader(workSheet, rowIndex, "Status", 7);
            GenerateHeader(workSheet, rowIndex, "Error", 8);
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
