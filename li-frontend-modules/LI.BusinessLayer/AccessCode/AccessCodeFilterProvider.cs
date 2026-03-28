using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Access code filter provider class
    /// </summary>
    public class AccessCodeFilterProvider : BusinessBase, IAccessCodeFilterProvider
    {
        #region Member variables

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The access code filter generator
        /// </summary>
        private readonly IAccessCodeFilterGenerator _accessCodeFilterGenerator;

        /// <summary>
        /// The access code provider
        /// </summary>
        private readonly IAccessCodeProvider _accessCodeProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeFilterProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="accessCodeFilterGenerator">The access code filter generator.</param>
        /// <param name="accessCodeProvider">The access code provider.</param>
        public AccessCodeFilterProvider(string subSiteCode, IAccessCodeCache accessCodeCache, IAccessCodeFilterGenerator accessCodeFilterGenerator, IAccessCodeProvider accessCodeProvider)
        {
            _accessCodeCache = accessCodeCache;
            _accessCodeFilterGenerator = accessCodeFilterGenerator;
            _accessCodeProvider = accessCodeProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _accessCodeCache.SubSiteCode = subSiteCode;
            _accessCodeFilterGenerator.SubSiteCode = subSiteCode;
            _accessCodeProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeCache.UiCultureCode = uiCultureCode;
            _accessCodeFilterGenerator.UiCultureCode = uiCultureCode;
            _accessCodeProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the filter by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        public string GetFilterByUser(int userId, int companyId)
        {
            return GetFilter(companyId, userId, false);
        }

        /// <summary>
        /// Gets the filter by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        public string GetFilterByCompany(int companyId)
        {
            return GetFilter(companyId, null, false);
        }

        /// <summary>
        /// Gets all sub site filter by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        public string GetAllSubSiteFilterByUser(int userId, int companyId)
        {
            return GetFilter(companyId, userId, true);
        }

        /// <summary>
        /// Gets all sub site filter for dossier by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        public string GetAllSubSiteFilterForDossierByUser(int userId, int companyId, long dossierId)
        {
            var filter = GetAllSubSiteFilterByUser(userId, companyId);
            return _accessCodeFilterGenerator.GenerateAccessCodeSolrFilterForDossier(dossierId, userId, filter);
        }

        /// <summary>
        /// Gets all sub site filter by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        public string GetAllSubSiteFilterByCompany(int companyId)
        {
            return GetFilter(companyId, null, true);
        }

        /// <summary>
        /// Gets the excluded sources solr filter.
        /// </summary>
        /// <returns>
        /// Returns filter
        /// </returns>
        public string GetExcludedSourcesSolrFilter()
        {
            var cache = _accessCodeCache.GetExcludedSourcesSolrFilter();
            if (cache == null)
            {
                cache = _accessCodeFilterGenerator.GenerateExcludedSourcesSolrFilter();
                _accessCodeCache.SetExcludedSourcesSolrFilter(cache);
            }
            return cache.Filter;
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns filter
        /// </returns>
        private string GetFilter(int companyId, int? userId, bool fetchAllSubSiteCode)
        {
            var subSiteCodeForCache = fetchAllSubSiteCode ? null : SubSiteCode;
            var companyCache = _accessCodeCache.GetCompanyAccessCodeSolrFilter(companyId, subSiteCodeForCache) ?? FillCompanyAccessCodeSolrFilterCache(companyId, fetchAllSubSiteCode);
            if (userId.HasValue && userId.Value > 0)
            {
                var deviationCache = _accessCodeProvider.GetUserDeviation(userId.Value, companyId, null);
                var hasDeviation = deviationCache != null && deviationCache.HasDeviation;
                if (hasDeviation)
                {
                    var userCache = _accessCodeCache.GetUserAccessCodeSolrFilter(userId.Value, subSiteCodeForCache);
                    if (userCache == null || userCache.Timestamp < companyCache.Timestamp)
                    {
                        userCache = FillUserAccessCodeSolrFilterCache(companyId, userId.Value, fetchAllSubSiteCode);
                    }
                    return userCache != null ? userCache.Filter : companyCache.Filter;
                }
            }
            return companyCache.Filter;
        }

        /// <summary>
        /// Fills the company access code solr filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter
        /// </returns>
        private AccessCodeSolrFilterCache FillCompanyAccessCodeSolrFilterCache(int companyId, bool fetchAllSubSiteCode)
        {
            var data = _accessCodeFilterGenerator.GenerateCompanyAccessCodeSolrFilter(companyId, fetchAllSubSiteCode);
            _accessCodeCache.SetCompanyAccessCodeSolrFilterCache(companyId, fetchAllSubSiteCode ? null : SubSiteCode, data);
            return data;
        }

        /// <summary>
        /// Fills the user access code solr filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fetchAllSubSiteCode">if set to <c>true</c> then fetch all sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter
        /// </returns>
        private AccessCodeSolrFilterCache FillUserAccessCodeSolrFilterCache(int companyId, int userId, bool fetchAllSubSiteCode)
        {
            var data = _accessCodeFilterGenerator.GenerateUserAccessCodeSolrFilter(companyId, userId, fetchAllSubSiteCode);
            _accessCodeCache.SetUserAccessCodeSolrFilterCache(userId, fetchAllSubSiteCode ? null : SubSiteCode, data);
            return data;
        }

        #endregion
    }
}
