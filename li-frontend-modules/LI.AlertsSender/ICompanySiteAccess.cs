namespace LI.AlertsSender
{
    /// <summary>
    /// Interface for the company site access.
    /// </summary>
    public interface ICompanySiteAccess
    {
        /// <summary>
        /// Gets the site access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="defaultSiteCode">The default site code.</param>
        /// <returns>
        /// Returns sub site code
        /// </returns>
        string GetSiteAccess(int companyId, string defaultSiteCode);
    }
}