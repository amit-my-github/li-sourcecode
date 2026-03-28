using LI.BusinessLayer.AccessCode.Data;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Interface for the access code filter generator.
    /// </summary>
    public interface IAccessCodeFilterGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the company access code solr filter.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter
        /// </returns>
        AccessCodeSolrFilterCache GenerateCompanyAccessCodeSolrFilter(int companyId, bool fetchAllSubSiteCode);

        /// <summary>
        /// Generates the user access code solr filter.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter
        /// </returns>
        AccessCodeSolrFilterCache GenerateUserAccessCodeSolrFilter(int companyId, int userId, bool fetchAllSubSiteCode);

        /// <summary>
        /// Generates the excluded sources solr filter.
        /// </summary>
        /// <returns>
        /// Returns Excluded sources solr filter cache
        /// </returns>
        ExcludedSourcesSolrFilterCache GenerateExcludedSourcesSolrFilter();

        /// <summary>
        /// Generates the access code solr filter for dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filter">The filter.</param>
        /// <returns>Returns access code solr filter for dossier.</returns>
        string GenerateAccessCodeSolrFilterForDossier(long dossierId, int userId, string filter);

        #endregion

    }
}
