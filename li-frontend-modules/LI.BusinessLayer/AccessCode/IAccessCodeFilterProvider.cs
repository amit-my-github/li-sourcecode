namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Interface for the access code filter provider.
    /// </summary>
    public interface IAccessCodeFilterProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the filter by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        string GetFilterByUser(int userId, int companyId);

        /// <summary>
        /// Gets the filter by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        string GetFilterByCompany(int companyId);

        /// <summary>
        /// Gets all sub site filter by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        string GetAllSubSiteFilterByUser(int userId, int companyId);

        /// <summary>
        /// Gets all sub site filter for dossier by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns filter</returns>
        string GetAllSubSiteFilterForDossierByUser(int userId, int companyId, long dossierId);

        /// <summary>
        /// Gets all sub site filter by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        string GetAllSubSiteFilterByCompany(int companyId);

        /// <summary>
        /// Gets the excluded sources solr filter.
        /// </summary>
        /// <returns>
        /// Returns filter
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetExcludedSourcesSolrFilter();

        #endregion
    }
}
