using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company expiry report generator.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ICompanyExpiryReportGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Companies the expiry report file.
        /// </summary>
        /// <param name="companyExpiryReportData">The company expiry report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns byte array of company expiry report data.
        /// </returns>
        byte[] CompanyExpiryReportFile(ICollection<CompanyExpiryReportData> companyExpiryReportData, string fileName);

        #endregion
    }
}
