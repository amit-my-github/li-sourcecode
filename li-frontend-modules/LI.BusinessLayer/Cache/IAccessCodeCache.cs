using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Source;
using System.Data;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the access code cache.
    /// </summary>
    public interface IAccessCodeCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the company access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code cache
        /// </returns>
        AccessCache GetCompanyAccessCode(int companyId, string subSiteCode);

        /// <summary>
        /// Gets the user access code.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code cache
        /// </returns>
        AccessCache GetUserAccessCode(int userId, string subSiteCode);

        /// <summary>
        /// Gets the user deviation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Deviation cache
        /// </returns>
        DeviationCache GetUserDeviation(int userId);

        /// <summary>
        /// Sets the company access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCacheData">The access code cache data.</param>
        void SetCompanyAccessCodeCache(int companyId, string subSiteCode, AccessCache accessCodeCacheData);

        /// <summary>
        /// Sets the user access code cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCacheData">The access code cache data.</param>
        void SetUserAccessCodeCache(int userId, string subSiteCode, AccessCache accessCodeCacheData);

        /// <summary>
        /// Sets the user deviation cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="deviationCache">The deviation cache.</param>
        void SetUserDeviationCache(int userId, DeviationCache deviationCache);

        /// <summary>
        /// Gets the company free access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        FreeAccessCodeCache GetCompanyFreeAccessCodeCache(int companyId);

        /// <summary>
        /// Sets the company free access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="cacheData">The cache data.</param>
        void SetCompanyFreeAccessCodeCache(int companyId, FreeAccessCodeCache cacheData);

        /// <summary>
        /// Gets the access code public source mapping cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns access code public source mapping
        /// </returns>
        AccessCodePublicSourceMappingCache GetAccessCodePublicSourceMappingCache(int companyId, string subSiteCode);

        /// <summary>
        /// Sets the access code public source mapping cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mapping">The mapping.</param>
        void SetAccessCodePublicSourceMappingCache(int companyId, string subSiteCode, AccessCodePublicSourceMappingCache mapping);

        /// <summary>
        /// Gets the company access code solr filter.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter cache
        /// </returns>
        AccessCodeSolrFilterCache GetCompanyAccessCodeSolrFilter(int companyId, string subSiteCode);

        /// <summary>
        /// Gets the user access code solr filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter cache
        /// </returns>
        AccessCodeSolrFilterCache GetUserAccessCodeSolrFilter(int userId, string subSiteCode);

        /// <summary>
        /// Sets the company access code solr filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="cacheData">The cache data.</param>
        void SetCompanyAccessCodeSolrFilterCache(int companyId, string subSiteCode, AccessCodeSolrFilterCache cacheData);

        /// <summary>
        /// Sets the user access code solr filter cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="cacheData">The cache data.</param>
        void SetUserAccessCodeSolrFilterCache(int userId, string subSiteCode, AccessCodeSolrFilterCache cacheData);

        /// <summary>
        /// Gets all access code.
        /// </summary>
        /// <returns>
        /// Returns all access code
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetAllAccessCode();

        /// <summary>
        /// Gets the company excluded access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Excluded access code cache
        /// </returns>
        ExcludedAccessCodeCache GetCompanyExcludedAccessCodeCache(int companyId, string subSiteCode);

        /// <summary>
        /// Sets the company excluded access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="cacheData">The cache data.</param>
        void SetCompanyExcludedAccessCodeCache(int companyId, string subSiteCode, ExcludedAccessCodeCache cacheData);

        /// <summary>
        /// Gets the excluded sources solr filter.
        /// </summary>
        /// <returns>
        /// Returns Excluded sources solr filter cache
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ExcludedSourcesSolrFilterCache GetExcludedSourcesSolrFilter();

        /// <summary>
        /// Sets the excluded sources solr filter.
        /// </summary>
        /// <param name="cacheData">The cache data.</param>
        void SetExcludedSourcesSolrFilter(ExcludedSourcesSolrFilterCache cacheData);

        /// <summary>
        /// Expires the company access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireCompanyAccessCodeCache(int companyId);

        /// <summary>
        /// Expires the user access code cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void ExpireUserAccessCodeCache(int userId);

        /// <summary>
        /// Expires the user deviation cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void ExpireUserDeviationCache(int userId);

        /// <summary>
        /// Expires all access code caches.
        /// </summary>
        void ExpireAllAccessCodeCaches();

        /// <summary>
        /// Expires the company free access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireCompanyFreeAccessCodeCache(int companyId);

        /// <summary>
        /// Expires all free access code caches.
        /// </summary>
        void ExpireAllFreeAccessCodeCaches();

        /// <summary>
        /// Expires the access code public source mapping cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireAccessCodePublicSourceMappingCache(int companyId);

        /// <summary>
        /// Expires all access code public source mapping caches.
        /// </summary>
        void ExpireAllAccessCodePublicSourceMappingCaches();

        /// <summary>
        /// Expires the company access code solr filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireCompanyAccessCodeSolrFilterCache(int companyId);

        /// <summary>
        /// Expires the user access code solr filter cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void ExpireUserAccessCodeSolrFilterCache(int userId);

        /// <summary>
        /// Expires all access code solr filter caches.
        /// </summary>
        void ExpireAllAccessCodeSolrFilterCaches();

        /// <summary>
        /// Expires all access code cache.
        /// </summary>
        void ExpireAllAccessCodeCache();

        /// <summary>
        /// Expires the company excluded access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireCompanyExcludedAccessCodeCache(int companyId);

        /// <summary>
        /// Expires all excluded access code caches.
        /// </summary>
        void ExpireAllExcludedAccessCodeCaches();

        /// <summary>
        /// Expires the excluded sources solr filter cache.
        /// </summary>
        void ExpireExcludedSourcesSolrFilterCache();

        /// <summary>
        /// Expires all caches.
        /// </summary>
        void ExpireAllCaches();

        /// <summary>
        /// Gets the company excluded public source cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Excluded public source cache
        /// </returns>
        ExcludedPublicSourceCache GetCompanyExcludedPublicSourceCache(int companyId);

        /// <summary>
        /// Sets the company excluded public source cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="cacheData">The cache data.</param>
        void SetCompanyExcludedPublicSourceCache(int companyId, ExcludedPublicSourceCache cacheData);

        /// <summary>
        /// Expires all excluded public source caches.
        /// </summary>
        void ExpireAllExcludedPublicSourceCaches();

        /// <summary>
        /// Expires the company excluded public source cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireCompanyExcludedPublicSourceCache(int companyId);

        #endregion
    }
}
