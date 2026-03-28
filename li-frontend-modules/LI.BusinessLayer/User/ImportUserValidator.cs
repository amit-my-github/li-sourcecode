using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Model.BusinessModel.User;
using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using FieldSize = LI.Core.Database.Tables.AppUser;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Class for import user validator.
    /// </summary>
    public class ImportUserValidator : BusinessBase, IImportUserValidator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ImportUserValidator class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ImportUserValidator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether is user data valid the specified import user detail.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <returns>Returns true if invalidate data else false.</returns>
        public bool IsUserDataValid(ImportUserDetails importUserDetail)
        {
            bool status = true;
            var regexEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            var regexTelephone = new Regex(TelephoneRegex.Telephone, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (importUserDetail == null)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(importUserDetail.FullName))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.BlankName;
                status = false;
            }
            else if (string.IsNullOrWhiteSpace(importUserDetail.Email))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.BlankEmail;
                status = false;
            }
            else if (!regexEmail.IsMatch(importUserDetail.Email))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.InvalidEmail;
                status = false;
            }
            else if (!string.IsNullOrWhiteSpace(importUserDetail.Telephone) && !regexTelephone.IsMatch(importUserDetail.Telephone))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.InvalidTelephone;
                status = false;
            }
            else if (importUserDetail.FullName.Length > FieldSize.FullName || importUserDetail.Email.Length > FieldSize.Email || (!string.IsNullOrWhiteSpace(importUserDetail.Telephone) && importUserDetail.Telephone.Length > FieldSize.Telephone) || (!string.IsNullOrWhiteSpace(importUserDetail.Department) && importUserDetail.Department.Length > FieldSize.Department) || (!string.IsNullOrWhiteSpace(importUserDetail.FunctionArea) && importUserDetail.FunctionArea.Length > FieldSize.FunctionArea))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.MaxLength;
                status = false;
            }
            return status;
        }

        /// <summary>
        /// Determines whether is user date valid the specified import user detail.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <param name="companyDetailsForImport">The company details for import.</param>
        /// <returns>Returns true if invalidate data else false.</returns>
        public bool IsUserDateValid(ImportUserDetails importUserDetail, DataSet companyDetailsForImport)
        {
            if (importUserDetail == null || companyDetailsForImport == null)
            {
                return false;
            }
            var regexDate = new Regex(DateRegex.Date, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (!string.IsNullOrWhiteSpace(importUserDetail.StartDate))
            {
                if (regexDate.IsMatch(importUserDetail.StartDate))
                {
                    importUserDetail.FinalStartDate = DateTime.ParseExact(importUserDetail.StartDate, DateFormat.InputDateFormatWithoutMandatoryZeroPrefix, CultureInfo.InvariantCulture);
                }
                else
                {
                    importUserDetail.ImportUserDetailStatus = ResponseStatus.InvalidDate;
                    return false;
                }
            }
            else
            {
                importUserDetail.FinalStartDate = (companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_Start") - DateTime.Now.Date).TotalDays > 0 ? DateTime.MinValue : companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_Start");
            }

            if (!string.IsNullOrWhiteSpace(importUserDetail.EndDate))
            {
                if (regexDate.IsMatch(importUserDetail.EndDate))
                {
                    importUserDetail.FinalEndDate = DateTime.ParseExact(importUserDetail.EndDate, DateFormat.InputDateFormatWithoutMandatoryZeroPrefix, CultureInfo.InvariantCulture);
                }
                else
                {
                    importUserDetail.ImportUserDetailStatus = ResponseStatus.InvalidDate;
                    return false;
                }
            }
            return (importUserDetail.FinalStartDate == DateTime.MinValue && importUserDetail.FinalEndDate == DateTime.MinValue || IsStartAndEndDateValid(importUserDetail, companyDetailsForImport));
        }

        /// <summary>
        /// Determines whether is start and end date valid the specified import user detail.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <param name="companyDetailsForImport">The company details for import.</param>
        /// <returns>
        ///   <c>true</c> if is start and end date valid the specified import user detail; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsStartAndEndDateValid(ImportUserDetails importUserDetail, DataSet companyDetailsForImport)
        {
            if (importUserDetail.FinalStartDate != DateTime.MinValue && importUserDetail.FinalEndDate != DateTime.MinValue && (importUserDetail.FinalEndDate.HasValue && importUserDetail.FinalStartDate.HasValue && (importUserDetail.FinalEndDate.Value - importUserDetail.FinalStartDate.Value).TotalDays <= 0))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.InvalidDate;
                return false;
            }
            return IsValidateWithContractStartDate(importUserDetail, companyDetailsForImport) && IsValidateWithContractEndDate(importUserDetail, companyDetailsForImport);
        }

        /// <summary>
        /// Determines whether is validate with contract end date the specified import user detail.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <param name="companyDetailsForImport">The company details for import.</param>
        /// <returns>
        ///   <c>true</c> if is validate with contract end date the specified import user detail; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidateWithContractEndDate(ImportUserDetails importUserDetail, DataSet companyDetailsForImport)
        {
            if (companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_End") != DateTime.MinValue && importUserDetail.FinalEndDate != DateTime.MinValue && ((importUserDetail.FinalEndDate.HasValue && (importUserDetail.FinalEndDate.Value - companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_End")).TotalDays > 0) || (importUserDetail.FinalEndDate.HasValue && (importUserDetail.FinalEndDate.Value - companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_Start")).TotalDays < 0)))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.InvalidDate;
                return false;
            }
            return true;
        }

        /// <summary>
        /// Determines whether is validate with contract start date the specified import user detail.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <param name="companyDetailsForImport">The company details for import.</param>
        /// <returns>
        ///   <c>true</c> if is validate with contract start date the specified import user detail; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidateWithContractStartDate(ImportUserDetails importUserDetail, DataSet companyDetailsForImport)
        {
            if (companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_Start") != DateTime.MinValue && importUserDetail.FinalStartDate != DateTime.MinValue && ((importUserDetail.FinalStartDate.HasValue && (importUserDetail.FinalStartDate.Value - companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_Start")).TotalDays < 0) || (importUserDetail.FinalStartDate.HasValue && (importUserDetail.FinalStartDate.Value - companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_End")).TotalDays > 0)))
            {
                importUserDetail.ImportUserDetailStatus = ResponseStatus.InvalidDate;
                return false;
            }
            return true;
        }

        #endregion
    }
}
