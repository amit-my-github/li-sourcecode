using LI.Core.Common.Constants;
using System;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company utility class
    /// </summary>
    public static class CompanyUtility
    {
        #region Methods

        /// <summary>
        /// Gets the type of the company.
        /// </summary>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="isPublisher">true if company is publisher type; otherwise null or false.</param>
        /// <param name="pilotType">Type of the pilot.</param>
        /// <returns>
        /// Type of company
        /// </returns>
        public static string GetCompanyType(string companyType, bool? isPublisher, string pilotType)
        {
            var company = CompanyType.Regular;
            if (isPublisher.HasValue && isPublisher.Value)
            {
                company = CompanyType.Publisher;
            }
            if (!string.IsNullOrWhiteSpace(pilotType))
            {
                company = pilotType;
            }
            else if (string.Equals(companyType, CompanyType.University, StringComparison.Ordinal))
            {
                company = CompanyType.University;
            }
            if (string.Equals(companyType, CompanyType.Government, StringComparison.Ordinal))
            {
                company = CompanyType.Government;
            }
            if (string.Equals(companyType, CompanyType.Alumni, StringComparison.Ordinal))
            {
                company = CompanyType.Alumni;
            }
            return company;
        }

        /// <summary>
        /// Gets the company status.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>
        /// Returns company status
        /// </returns>
        public static string GetCompanyStatus(DateTime startDate, DateTime? endDate, DateTime currentDate)
        {
            var status = CompanyStatus.Valid;

            if (IsCompanyNotYetStart(startDate, currentDate))
            {
                status = CompanyStatus.NotYetActive;
            }
            else if (endDate.HasValue && IsCompanyExpired(endDate.Value, currentDate))
            {
                status = CompanyStatus.Expired;
            }
            return status;
        }

        /// <summary>
        /// Gets the number of days to complete company contract.
        /// </summary>
        /// <param name="endDate">The end date.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>
        /// Returns number of days to complete company contract.
        /// </returns>
        public static int? GetNumberOfDaysToCompleteCompanyContract(DateTime? endDate, DateTime currentDate)
        {
            return endDate.HasValue ? Convert.ToInt32(Math.Ceiling((endDate.Value - currentDate).TotalDays)) : (int?)null;
        }

        /// <summary>
        /// Determines whether company is expired or not.
        /// </summary>
        /// <param name="endDate">The end date.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>
        /// Returns true if company expired; otherwise false.
        /// </returns>
        public static bool IsCompanyExpired(DateTime endDate, DateTime currentDate)
        {
            return (endDate.Date - currentDate.Date).Days < 0;
        }

        /// <summary>
        /// Determines whether company is started or not.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="currentDate">The current date.</param>
        /// <returns>
        /// Returns true if company is not yet started; otherwise false.
        /// </returns>
        public static bool IsCompanyNotYetStart(DateTime startDate, DateTime currentDate)
        {
            return (currentDate.Date - startDate.Date).Days < 0;
        }

        #endregion
    }
}