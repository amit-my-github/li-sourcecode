namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company cleanup management.
    /// </summary>
    public interface ICleanupCompanies : IBusinessBase
    {
        /// <summary>
        /// Deletes the companies.
        /// </summary>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        string CleanupCompany(string mode);
    }
}
