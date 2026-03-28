using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using OfficeOpenXml;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User details Excel generator class
    /// </summary>
    public class ExcelGenerator : BusinessBase, IExcelGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExcelGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExcelGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Exports the specified users.
        /// </summary>
        /// <param name="users">users.</param>
        /// <returns>
        /// Byte array of user details
        /// </returns>
        public byte[] Export(List<UserData> users)
        {
            byte[] reportData = null;
            if (users != null)
            {
                using (var package = new ExcelPackage())
                {
                    SetWorkbookProperties(package, UiCultureCode);
                    var workSheet = CreateSheet(package, TextResourceManager.GetResource(TextResourceKeys.UserExportReportName, UiCultureCode));
                    const int rowIndex = 1;
                    CreateHeader(workSheet, rowIndex, UiCultureCode);
                    if (users.Any())
                    {
                        CreateData(workSheet, rowIndex, users, UiCultureCode);
                    }
                    reportData = package.GetAsByteArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Sets the workbook properties.
        /// </summary>
        /// <param name="package">The package.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetWorkbookProperties(ExcelPackage package, string uiCultureCode)
        {
            package.Workbook.Properties.Author = Core.Common.Constants.Export.FileAuthor;
            package.Workbook.Properties.Title = TextResourceManager.GetResource(TextResourceKeys.UserExportReportName, uiCultureCode);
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
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportEmailAddressHeader, uiCultureCode), 1);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportUserNameHeader, uiCultureCode), 2);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportTelephoneHeader, uiCultureCode), 3);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportDepartmentHeader, uiCultureCode), 4);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportFunctionHeader, uiCultureCode), 5);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportStartDateHeader, uiCultureCode), 6);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportEndDateHeader, uiCultureCode), 7);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportUserStatusHeader, uiCultureCode), 8);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportAdministratorIndicatorHeader, uiCultureCode), 9);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportFreeAccountHeader, uiCultureCode), 10);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserExportReportLastActivityHeader, uiCultureCode), 11);
            GenerateHeader(workSheet, rowIndex, TextResourceManager.GetResource(TextResourceKeys.UserListDeletedOnText, uiCultureCode), 12);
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

        /// <summary>
        /// Creates the data.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void CreateData(ExcelWorksheet workSheet, int rowIndex, List<UserData> userData, string uiCultureCode)
        {
            rowIndex++;
            foreach (var user in userData)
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
                var cell9 = workSheet.Cells[rowIndex, 9];
                var cell10 = workSheet.Cells[rowIndex, 10];
                var cell11 = workSheet.Cells[rowIndex, 11];
                var cell12 = workSheet.Cells[rowIndex, 12];
                cell.Value = user.Email;
                cell2.Value = user.Name;
                cell3.Value = user.Telephone;
                cell4.Value = user.Department;
                cell5.Value = user.FunctionArea;
                cell6.Value = user.StartDate.HasValue ? CultureHelper.GetShortDate(uiCultureCode, user.StartDate.Value) : string.Empty;
                cell7.Value = user.EndDate.HasValue ? CultureHelper.GetShortDate(uiCultureCode, user.EndDate.Value) : string.Empty;
                cell8.Value = ParseUserStatus(user.Status.ToString(), uiCultureCode, user);
                cell9.Value = user.IsAdmin ? TextResourceManager.GetResource(TextResourceKeys.UserExportReportAdminUser, uiCultureCode) : string.Empty;
                cell10.Value = user.IsFree ? TextResourceManager.GetResource(TextResourceKeys.UserExportReportFreeUser, uiCultureCode) : string.Empty;
                cell11.Value = user.LastActivityDate.HasValue ? CultureHelper.GetShortDate(uiCultureCode, user.LastActivityDate.Value) : string.Empty;
                cell12.Value = user.DeletedOn.HasValue ? CultureHelper.GetShortDate(uiCultureCode, user.DeletedOn.Value) : string.Empty;
                rowIndex++;
            }
        }

        /// <summary>
        /// Parses the user status.
        /// </summary>
        /// <param name="statusCode">The status code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="user">The user.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        private static string ParseUserStatus(string statusCode, string uiCultureCode, UserData user)
        {
            string status;
            switch (statusCode)
            {
                case UserStatusCode.Deactivated:
                    status = string.Join(" ", TextResourceManager.GetResource(TextResourceKeys.UserExportReportDeactivatedUser, uiCultureCode), user.DeactivationDate.HasValue ? $"({CultureHelper.GetShortDateTime(uiCultureCode, user.DeactivationDate.Value)})" : string.Empty);
                    break;
                case UserStatusCode.Blocked:
                    status = string.Join(" ", TextResourceManager.GetResource(TextResourceKeys.UserExportReportBlockedUser, uiCultureCode), user.BlockedOnDate.HasValue ? $"({CultureHelper.GetShortDateTime(uiCultureCode, user.BlockedOnDate.Value)})" : string.Empty);
                    break;
                case UserStatusCode.Released:
                    status = TextResourceManager.GetResource(TextResourceKeys.UserExportReportReleaseUser, uiCultureCode);
                    break;
                case UserStatusCode.New:
                    status = TextResourceManager.GetResource(TextResourceKeys.UserExportReportNewUser, uiCultureCode);
                    break;
                case UserStatusCode.Valid:
                    status = TextResourceManager.GetResource(TextResourceKeys.UserExportReportValidUser, uiCultureCode);
                    break;
                case UserStatusCode.Unconfirmed:
                    status = TextResourceManager.GetResource(TextResourceKeys.UserExportReportUnconfirmedUser, uiCultureCode);
                    break;
                case UserStatusCode.NotYetActive:
                    status = TextResourceManager.GetResource(TextResourceKeys.UserExportReportNotActiveYetUser, uiCultureCode);
                    break;
                default:
                    status = "";
                    break;
            }
            return status;
        }

        #endregion
    }
}
