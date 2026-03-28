namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the i company expiry report sender.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ICompanyExpiryReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the specified company type.
        /// </summary>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="days">The days.</param>
        /// <returns>Returns status of operation.</returns>
        string Send(string companyType, int days);

        #endregion
    }
}
