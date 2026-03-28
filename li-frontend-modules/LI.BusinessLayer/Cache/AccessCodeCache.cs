using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.SubSite;
using LI.Core.Caching.CustomCache;
using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Data.Repository.AccessCode;
using LI.Logging.Log4NetLogger;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using static System.FormattableString;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Access code cache class
    /// </summary>
    public class AccessCodeCache : BusinessBase, IAccessCodeCache
    {
        #region Member variables

        /// <summary>
        /// The company cache key
        /// </summary>
        private const string CompanyCacheKey = "AccessCodes_Company_{0}_{1}";

        /// <summary>
        /// The user cache key
        /// </summary>
        private const string UserCacheKey = "AccessCodes_User_{0}_{1}";

        /// <summary>
        /// The user deviation cache key
        /// </summary>
        private const string UserDeviationCacheKey = "Deviation_User_{0}";

        /// <summary>
        /// The global timestamp key
        /// </summary>
        private const string GlobalTimestampKey = "AccessCodes_GlobalTimestamp";

        /// <summary>
        /// The free access code company cache key
        /// </summary>
        private const string FreeAccessCodeCompanyCacheKey = "FreeAccessCodes_Company_{0}";

        /// <summary>
        /// The free access code global timestamp key
        /// </summary>
        private const string FreeAccessCodeGlobalTimestampKey = "FreeAccessCodes_GlobalTimestamp";

        /// <summary>
        /// The access code public source mapping company cache key
        /// </summary>
        private const string AccessCodePublicSourceMappingCompanyCacheKey = "AccessCodesPublicSourceMapping_Company_{0}_{1}";

        /// <summary>
        /// The access code public source mapping global timestamp key
        /// </summary>
        private const string AccessCodePublicSourceMappingGlobalTimestampKey = "AccessCodePublicSourceMapping_GlobalTimestamp";

        /// <summary>
        /// The company solr filter cache key
        /// </summary>
        private const string CompanySolrFilterCacheKey = "AccessCodeSolrFilter_Company_{0}_{1}";

        /// <summary>
        /// The user solr filter cache key
        /// </summary>
        private const string UserSolrFilterCacheKey = "AccessCodeSolrFilter_User_{0}_{1}";

        /// <summary>
        /// The global solr filter timestamp key
        /// </summary>
        private const string GlobalSolrFilterTimestampKey = "AccessCodeSolrFilter_GlobalTimestamp";

        /// <summary>
        /// All access code cache key
        /// </summary>
        private const string AllAccessCodeCacheKey = "AllAccessCode";

        /// <summary>
        /// The excluded access code cache key
        /// </summary>
        private const string ExcludedAccessCodeCacheKey = "ExcludedAccessCode_Company_{0}_{1}";

        /// <summary>
        /// The global excluded access code timestamp key
        /// </summary>
        private const string GlobalExcludedAccessCodeTimestampKey = "ExcludedAccessCode_GlobalTimestamp";

        /// <summary>
        /// The excluded sources solr filter cache key
        /// </summary>
        private const string ExcludedSourcesSolrFilterCacheKey = "ExcludedSourcesSolrFilter";

        /// <summary>
        /// The excluded public source cache key
        /// </summary>
        private const string ExcludedPublicSourceCacheKey = "ExcludedPublicSource_Company_{0}_{1}";

        /// <summary>
        /// The global excluded public source timestamp key
        /// </summary>
        private const string GlobalExcludedPublicSourceTimestampKey = "ExcludedPublicSource_GlobalTimestamp";

        /// <summary>
        /// The global timestamp last check on
        /// </summary>
        private static DateTime? _globalTimestampLastCheckOn;

        /// <summary>
        /// The free access code global timestamp last check on
        /// </summary>
        private static DateTime? _freeAccessCodeGlobalTimestampLastCheckOn;

        /// <summary>
        /// The last access code public source mapping global timestamp last check on
        /// </summary>
        private static DateTime? _accessCodePublicSourceMappingGlobalTimestampLastCheckOn;

        /// <summary>
        /// The access code solr filter global timestamp last check on
        /// </summary>
        private static DateTime? _accessCodeSolrFilterGlobalTimestampLastCheckOn;

        /// <summary>
        /// The excluded access code global timestamp last check on
        /// </summary>
        private static DateTime? _excludedAccessCodeGlobalTimestampLastCheckOn;

        /// <summary>
        /// The global timestamp
        /// </summary>
        private static DateTime? _globalTimestamp;

        /// <summary>
        /// The free access code global timestamp
        /// </summary>
        private static DateTime? _freeAccessCodeGlobalTimestamp;

        /// <summary>
        /// The access code public source mapping global timestamp
        /// </summary>
        private static DateTime? _accessCodePublicSourceMappingGlobalTimestamp;

        /// <summary>
        /// The access code solr filter global timestamp
        /// </summary>
        private static DateTime? _accessCodeSolrFilterGlobalTimestamp;

        /// <summary>
        /// The excluded access code global timestamp
        /// </summary>
        private static DateTime? _excludedAccessCodeGlobalTimestamp;

        /// <summary>
        /// The excluded public source global timestamp
        /// </summary>
        private static DateTime? _excludedPublicSourceGlobalTimestamp;

        /// <summary>
        /// The excluded public source global timestamp last check on
        /// </summary>
        private static DateTime? _excludedPublicSourceGlobalTimestampLastCheckOn;

        /// <summary>
        /// The global timestamp check minutes
        /// </summary>
        private const int GlobalTimestampCheckMinutes = 15;

        /// <summary>
        /// The sub site codes
        /// </summary>
        private List<string> _subSiteCodes;

        /// <summary>
        /// The distributed cache client
        /// </summary>
        private readonly IDistributedCacheClient _distributedCacheClient;

        /// <summary>
        /// The custom cache client
        /// </summary>
        private readonly ICustomCacheClient _customCacheClient;

        /// <summary>
        /// The access code repository
        /// </summary>
        private readonly IAccessCodeRepository _accessCodeRepository;

        /// <summary>
        /// The _sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeCache" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="distributedCacheClient">The distributed cache client.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="accessCodeRepository">The access code repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public AccessCodeCache(string subSiteCode, IDistributedCacheClient distributedCacheClient, ICustomCacheClient customCacheClient, IAccessCodeRepository accessCodeRepository, ISubSiteInformation subSiteInformation)
        {
            _customCacheClient = customCacheClient;
            _distributedCacheClient = distributedCacheClient;
            _accessCodeRepository = accessCodeRepository;
            _subSiteInformation = subSiteInformation;
            _subSiteCodes = new List<string>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the company access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code cache
        /// </returns>
        public AccessCache GetCompanyAccessCode(int companyId, string subSiteCode)
        {
            var cache = _distributedCacheClient.GetItem<AccessCache>(GetCompanyAccessCodeCacheKey(companyId, subSiteCode));
            return cache != null && IsValidCache(cache) ? cache : null;
        }

        /// <summary>
        /// Gets the user access code.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code cache
        /// </returns>
        public AccessCache GetUserAccessCode(int userId, string subSiteCode)
        {
            var cache = _distributedCacheClient.GetItem<AccessCache>(GetUserAccessCodeCacheKey(userId, subSiteCode));
            return cache != null && IsValidCache(cache) ? cache : null;
        }

        /// <summary>
        /// Gets the user deviation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Deviation cache
        /// </returns>
        public DeviationCache GetUserDeviation(int userId)
        {
            var cache = _distributedCacheClient.GetItem<DeviationCache>(GetUserDeviationCacheKey(userId));
            return cache != null && IsValidCache(cache) ? cache : null;
        }

        /// <summary>
        /// Sets the company access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCacheData">The access code cache data.</param>
        public void SetCompanyAccessCodeCache(int companyId, string subSiteCode, AccessCache accessCodeCacheData)
        {
            _distributedCacheClient.Store(GetCompanyAccessCodeCacheKey(companyId, subSiteCode), accessCodeCacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - CompanyAccessCode cache is set for companyId: {companyId} sub site: {(string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode)}"));
        }

        /// <summary>
        /// Sets the user access code cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessCodeCacheData">The access code cache data.</param>
        public void SetUserAccessCodeCache(int userId, string subSiteCode, AccessCache accessCodeCacheData)
        {
            _distributedCacheClient.Store(GetUserAccessCodeCacheKey(userId, subSiteCode), accessCodeCacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - UserAccessCode cache is set for UserId: {userId} sub site: {(string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode)}"));
        }

        /// <summary>
        /// Sets the user deviation cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="deviationCache">The deviation cache.</param>
        public void SetUserDeviationCache(int userId, DeviationCache deviationCache)
        {
            _distributedCacheClient.Store(GetUserDeviationCacheKey(userId), deviationCache, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - UserDeviation cache is set for UserId: {userId}"));
        }

        /// <summary>
        /// Gets the company free access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        public FreeAccessCodeCache GetCompanyFreeAccessCodeCache(int companyId)
        {
            var cache = _distributedCacheClient.GetItem<FreeAccessCodeCache>(string.Format(CultureInfo.InvariantCulture, FreeAccessCodeCompanyCacheKey, companyId));
            return cache != null && IsValidFreeAccessCodeCache(cache) ? cache : null;
        }

        /// <summary>
        /// Sets the company free access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="cacheData">The cache data.</param>
        public void SetCompanyFreeAccessCodeCache(int companyId, FreeAccessCodeCache cacheData)
        {
            _distributedCacheClient.Store(string.Format(CultureInfo.InvariantCulture, FreeAccessCodeCompanyCacheKey, companyId), cacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - CompanyFreeAccessCode cache is set for CompanyId: {companyId}"));
        }

        /// <summary>
        /// Gets the access code public source mapping cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns access code public source mapping
        /// </returns>
        public AccessCodePublicSourceMappingCache GetAccessCodePublicSourceMappingCache(int companyId, string subSiteCode)
        {
            var cache = _distributedCacheClient.GetItem<AccessCodePublicSourceMappingCache>(GetAccessCodePublicSourceMappingCacheKey(companyId, subSiteCode));
            return cache != null && IsValidAccessCodePublicSourceMappingCache(cache) ? cache : null;
        }

        /// <summary>
        /// Sets the access code public source mapping cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mapping">The mapping.</param>
        public void SetAccessCodePublicSourceMappingCache(int companyId, string subSiteCode, AccessCodePublicSourceMappingCache mapping)
        {
            _distributedCacheClient.Store(GetAccessCodePublicSourceMappingCacheKey(companyId, subSiteCode), mapping, DateTime.Now.AddDays(1).Date);
        }

        /// <summary>
        /// Gets the company access code solr filter.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter cache
        /// </returns>
        public AccessCodeSolrFilterCache GetCompanyAccessCodeSolrFilter(int companyId, string subSiteCode)
        {
            var cache = _distributedCacheClient.GetItem<AccessCodeSolrFilterCache>(GetCompanyAccessCodeSolrFilterCacheKey(companyId, subSiteCode));
            return cache != null && IsValidAccessCodeSolrFilterCache(cache) ? cache : null;
        }

        /// <summary>
        /// Gets the user access code solr filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Access code solr filter cache
        /// </returns>
        public AccessCodeSolrFilterCache GetUserAccessCodeSolrFilter(int userId, string subSiteCode)
        {
            var cache = _distributedCacheClient.GetItem<AccessCodeSolrFilterCache>(GetUserAccessCodeSolrFilterCacheKey(userId, subSiteCode));
            return cache != null && IsValidAccessCodeSolrFilterCache(cache) ? cache : null;
        }

        /// <summary>
        /// Sets the company access code solr filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="cacheData">The cache data.</param>
        public void SetCompanyAccessCodeSolrFilterCache(int companyId, string subSiteCode, AccessCodeSolrFilterCache cacheData)
        {
            var result = _distributedCacheClient.Store(GetCompanyAccessCodeSolrFilterCacheKey(companyId, subSiteCode), cacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - AccessCodeSolrFilter cache is set for companyId: {companyId} sub site: {(string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode)} Result: {result}"));
        }

        /// <summary>
        /// Sets the user access code solr filter cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="cacheData">The cache data.</param>
        public void SetUserAccessCodeSolrFilterCache(int userId, string subSiteCode, AccessCodeSolrFilterCache cacheData)
        {
            var result = _distributedCacheClient.Store(GetUserAccessCodeSolrFilterCacheKey(userId, subSiteCode), cacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - AccessCodeSolrFilter cache is set for userId: {userId} sub site: {(string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode)} Result: {result}"));
        }

        /// <summary>
        /// Gets all access code.
        /// </summary>
        /// <returns>
        /// Returns all access code
        /// </returns>
        public DataSet GetAllAccessCode()
        {
            var data = _customCacheClient.GetItem<DataSet>(AllAccessCodeCacheKey);
            if (data == null)
            {
                _accessCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                data = _accessCodeRepository.GetAllAccessCode();
                _customCacheClient.Put(AllAccessCodeCacheKey, data);
            }
            return data.Copy(); //Use copy to prevent modification in cache
        }

        /// <summary>
        /// Gets the company excluded access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Excluded access code cache
        /// </returns>
        public ExcludedAccessCodeCache GetCompanyExcludedAccessCodeCache(int companyId, string subSiteCode)
        {
            var cache = _distributedCacheClient.GetItem<ExcludedAccessCodeCache>(GetExcludedAccessCodeCacheKey(companyId, subSiteCode));
            return cache != null && IsValidExcludedAccessCodeCache(cache) ? cache : null;
        }

        /// <summary>
        /// Sets the company excluded access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="cacheData">The cache data.</param>
        public void SetCompanyExcludedAccessCodeCache(int companyId, string subSiteCode, ExcludedAccessCodeCache cacheData)
        {
            var result = _distributedCacheClient.Store(GetExcludedAccessCodeCacheKey(companyId, subSiteCode), cacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - CompanyExcludedAccessCode cache is set for CompanyId: {companyId} sub site: {(string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode)} Result: {result}"));
        }

        /// <summary>
        /// Gets the excluded sources solr filter.
        /// </summary>
        /// <returns>
        /// Returns Excluded sources solr filter cache
        /// </returns>
        public ExcludedSourcesSolrFilterCache GetExcludedSourcesSolrFilter()
        {
            var cache = _distributedCacheClient.GetItem<ExcludedSourcesSolrFilterCache>(ExcludedSourcesSolrFilterCacheKey);
            return cache;
        }

        /// <summary>
        /// Sets the excluded sources solr filter.
        /// </summary>
        /// <param name="cacheData">The cache data.</param>
        public void SetExcludedSourcesSolrFilter(ExcludedSourcesSolrFilterCache cacheData)
        {
            var result = _distributedCacheClient.Store(ExcludedSourcesSolrFilterCacheKey, cacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - ExcludedSourcesSolrFilter cache is set. Result: {result}"));
        }

        /// <summary>
        /// Expires the company access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireCompanyAccessCodeCache(int companyId)
        {
            var subSiteCodes = GetSubSiteCodes();
            foreach (var subSiteCode in subSiteCodes)
            {
                _distributedCacheClient.Remove(GetCompanyAccessCodeCacheKey(companyId, subSiteCode));
            }
            var result = _distributedCacheClient.Remove(GetCompanyAccessCodeCacheKey(companyId, null));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - CompanyAccessCode cache is expired for CompanyId: {companyId} Result: {result}"));
        }

        /// <summary>
        /// Expires the user access code cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void ExpireUserAccessCodeCache(int userId)
        {
            var subSiteCodes = GetSubSiteCodes();
            foreach (var subSiteCode in subSiteCodes)
            {
                _distributedCacheClient.Remove(GetUserAccessCodeCacheKey(userId, subSiteCode));
            }
            var result = _distributedCacheClient.Remove(GetUserAccessCodeCacheKey(userId, null));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - UserAccessCode cache is expired for UserId: {userId} Result: {result}"));
        }

        /// <summary>
        /// Expires the user deviation cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void ExpireUserDeviationCache(int userId)
        {
            var result = _distributedCacheClient.Remove(GetUserDeviationCacheKey(userId));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - UserDeviation cache is expired for UserId: {userId} Result: {result}"));
        }

        /// <summary>
        /// Expires all access code caches.
        /// </summary>
        public void ExpireAllAccessCodeCaches()
        {
            _distributedCacheClient.Store<DateTime?>(GlobalTimestampKey, DateTime.Now);
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - AllAccessCode caches are expired.");
        }

        /// <summary>
        /// Expires the company free access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireCompanyFreeAccessCodeCache(int companyId)
        {
            _distributedCacheClient.Remove(string.Format(CultureInfo.InvariantCulture, FreeAccessCodeCompanyCacheKey, companyId));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - CompanyFreeAccessCode cache is expired for CompanyId: {companyId}"));
        }

        /// <summary>
        /// Expires all free access code caches.
        /// </summary>
        public void ExpireAllFreeAccessCodeCaches()
        {
            _distributedCacheClient.Store<DateTime?>(FreeAccessCodeGlobalTimestampKey, DateTime.Now);
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - AllFreeAccessCode cache is expired.");
        }

        /// <summary>
        /// Expires the access code public source mapping cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireAccessCodePublicSourceMappingCache(int companyId)
        {
            var subSiteCodes = GetSubSiteCodes();
            foreach (var subSiteCode in subSiteCodes)
            {
                _distributedCacheClient.Remove(GetAccessCodePublicSourceMappingCacheKey(companyId, subSiteCode));
            }
            var result = _distributedCacheClient.Remove(GetAccessCodePublicSourceMappingCacheKey(companyId, null));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - AccessCodePublicSourceMapping cache is expired. Result: {result}"));
        }

        /// <summary>
        /// Expires all access code public source mapping caches.
        /// </summary>
        public void ExpireAllAccessCodePublicSourceMappingCaches()
        {
            _distributedCacheClient.Store<DateTime?>(AccessCodePublicSourceMappingGlobalTimestampKey, DateTime.Now);
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - AllAccessCodePublicSourceMapping cache is expired.");
        }

        /// <summary>
        /// Expires the company access code solr filter cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireCompanyAccessCodeSolrFilterCache(int companyId)
        {
            var subSiteCodes = GetSubSiteCodes();
            foreach (var subSiteCode in subSiteCodes)
            {
                _distributedCacheClient.Remove(GetCompanyAccessCodeSolrFilterCacheKey(companyId, subSiteCode));
            }
            var result = _distributedCacheClient.Remove(GetCompanyAccessCodeSolrFilterCacheKey(companyId, null));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - CompanyAccessCodeSolrFilter cache is expired for CompanyId: {companyId} Result: {result}"));
        }

        /// <summary>
        /// Expires the user access code solr filter cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void ExpireUserAccessCodeSolrFilterCache(int userId)
        {
            var subSiteCodes = GetSubSiteCodes();
            foreach (var subSiteCode in subSiteCodes)
            {
                _distributedCacheClient.Remove(GetUserAccessCodeSolrFilterCacheKey(userId, subSiteCode));
            }
            var result = _distributedCacheClient.Remove(GetUserAccessCodeSolrFilterCacheKey(userId, null));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - UserAccessCodeSolrFilter cache is expired for UserId: {userId} Result: {result}"));
        }

        /// <summary>
        /// Expires all access code solr filter caches.
        /// </summary>
        public void ExpireAllAccessCodeSolrFilterCaches()
        {
            _distributedCacheClient.Store<DateTime?>(GlobalSolrFilterTimestampKey, DateTime.Now);
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - AllAccessCodeSolrFilter cache is expired.");
        }

        /// <summary>
        /// Expires all access code cache.
        /// </summary>
        public void ExpireAllAccessCodeCache()
        {
            _customCacheClient.SetExpired(AllAccessCodeCacheKey);
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - AllAccessCode cache is expired.");
        }

        /// <summary>
        /// Expires the company excluded access code cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireCompanyExcludedAccessCodeCache(int companyId)
        {
            var subSiteCodes = GetSubSiteCodes();
            foreach (var subSiteCode in subSiteCodes)
            {
                _distributedCacheClient.Remove(GetExcludedAccessCodeCacheKey(companyId, subSiteCode));
            }
            var result = _distributedCacheClient.Remove(GetExcludedAccessCodeCacheKey(companyId, null));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - CompanyExcludedAccessCode cache is expired for CompanyId: {companyId} Result: {result}"));
        }

        /// <summary>
        /// Expires all excluded access code caches.
        /// </summary>
        public void ExpireAllExcludedAccessCodeCaches()
        {
            _distributedCacheClient.Store<DateTime?>(GlobalExcludedAccessCodeTimestampKey, DateTime.Now);
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - AllExcludedAccessCode cache is expired.");
        }

        /// <summary>
        /// Expires the excluded sources solr filter cache.
        /// </summary>
        public void ExpireExcludedSourcesSolrFilterCache()
        {
            _distributedCacheClient.Remove(ExcludedSourcesSolrFilterCacheKey);
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - ExcludedSourcesSolrFilter cache is expired"));
        }

        /// <summary>
        /// Expires all caches.
        /// </summary>
        public void ExpireAllCaches()
        {
            ExpireAllAccessCodeCaches();
            ExpireAllFreeAccessCodeCaches();
            ExpireAllAccessCodePublicSourceMappingCaches();
            ExpireAllAccessCodeSolrFilterCaches();
            ExpireAllAccessCodeCache();
            ExpireAllExcludedAccessCodeCaches();
            ExpireExcludedSourcesSolrFilterCache();
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - All caches are expired.");
        }

        /// <summary>
        /// Gets the company excluded public source cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Excluded public source cache
        /// </returns>
        public ExcludedPublicSourceCache GetCompanyExcludedPublicSourceCache(int companyId)
        {
            var cache = _distributedCacheClient.GetItem<ExcludedPublicSourceCache>(GetExcludedPublicSourceCacheKey(companyId));
            return cache != null && IsValidExcludedPublicSourceCache(cache) ? cache : null;
        }

        /// <summary>
        /// Sets the company excluded public source cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="cacheData">The cache data.</param>
        public void SetCompanyExcludedPublicSourceCache(int companyId, ExcludedPublicSourceCache cacheData)
        {
            var result = _distributedCacheClient.Store(GetExcludedPublicSourceCacheKey(companyId), cacheData, DateTime.Now.AddDays(1).Date);
            ApplicationLogManager.Logger.Debug(Invariant($"ACCESS_CODE_CACHE - CompanyExcludedPublicSource cache is set for CompanyId: {companyId} sub site: {"ALL"} Result: {result}"));
        }

        /// <summary>
        /// Expires all excluded public source caches.
        /// </summary>
        public void ExpireAllExcludedPublicSourceCaches()
        {
            _distributedCacheClient.Store<DateTime?>(GlobalExcludedPublicSourceTimestampKey, DateTime.Now);
            ApplicationLogManager.Logger.Info("ACCESS_CODE_CACHE - CompanyExcludedPublicSource cache is expired for all companies.");
        }

        /// <summary>
        /// Expires the company excluded public source cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireCompanyExcludedPublicSourceCache(int companyId)
        {
            var result = _distributedCacheClient.Remove(GetExcludedPublicSourceCacheKey(companyId));
            ApplicationLogManager.Logger.Info(Invariant($"ACCESS_CODE_CACHE - CompanyExcludedPublicSource cache is expired for CompanyId: {companyId} Result: {result}"));
        }

        /// <summary>
        /// Gets the company access code cache key.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns company access code cache key
        /// </returns>
        private static string GetCompanyAccessCodeCacheKey(int companyId, string subSiteCode)
        {
            return string.Format(CultureInfo.InvariantCulture, CompanyCacheKey, companyId, string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode);
        }

        /// <summary>
        /// Gets the access code public source mapping cache key.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns access code public source mapping cache key
        /// </returns>
        private static string GetAccessCodePublicSourceMappingCacheKey(int companyId, string subSiteCode)
        {
            return string.Format(CultureInfo.InvariantCulture, AccessCodePublicSourceMappingCompanyCacheKey, companyId, string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode);
        }

        /// <summary>
        /// Gets the company access code solr filter cache key.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns company access code solr filter cache key.
        /// </returns>
        private static string GetCompanyAccessCodeSolrFilterCacheKey(int companyId, string subSiteCode)
        {
            return string.Format(CultureInfo.InvariantCulture, CompanySolrFilterCacheKey, companyId, string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode);
        }

        /// <summary>
        /// Gets the user access code cache key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns user access code cache key
        /// </returns>
        private static string GetUserAccessCodeCacheKey(int userId, string subSiteCode)
        {
            return string.Format(CultureInfo.InvariantCulture, UserCacheKey, userId, string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode);
        }

        /// <summary>
        /// Gets the user deviation cache key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user deviation cache key
        /// </returns>
        private static string GetUserDeviationCacheKey(int userId)
        {
            return string.Format(CultureInfo.InvariantCulture, UserDeviationCacheKey, userId);
        }

        /// <summary>
        /// Gets the user access code solr filter cache key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns user access code solr filter cache key.
        /// </returns>
        private static string GetUserAccessCodeSolrFilterCacheKey(int userId, string subSiteCode)
        {
            return string.Format(CultureInfo.InvariantCulture, UserSolrFilterCacheKey, userId, string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode);
        }

        /// <summary>
        /// Gets the excluded access code cache key.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns excluded access code cache key
        /// </returns>
        private static string GetExcludedAccessCodeCacheKey(int companyId, string subSiteCode)
        {
            return string.Format(CultureInfo.InvariantCulture, ExcludedAccessCodeCacheKey, companyId, string.IsNullOrWhiteSpace(subSiteCode) ? "ALL" : subSiteCode);
        }

        /// <summary>
        /// Determines whether the specified cache is valid cache.
        /// </summary>
        /// <param name="cache">The cache.</param>
        /// <returns>Returns true if valid; otherwise false;</returns>
        private bool IsValidCache(AccessCache cache)
        {
            var globalExpiry = GetGlobalExpiry();
            return !globalExpiry.HasValue || globalExpiry.Value <= cache.Timestamp;
        }

        /// <summary>
        /// Determines whether the specified cache is valid cache.
        /// </summary>
        /// <param name="cache">The cache.</param>
        /// <returns>Returns true if valid; otherwise false;</returns>
        private bool IsValidCache(DeviationCache cache)
        {
            var globalExpiry = GetGlobalExpiry();
            return !globalExpiry.HasValue || globalExpiry.Value <= cache.Timestamp;
        }

        /// <summary>
        /// Determines whether the specified cache is valid cache.
        /// </summary>
        /// <param name="cache">The cache.</param>
        /// <returns>Returns true if valid; otherwise false;</returns>
        private bool IsValidFreeAccessCodeCache(FreeAccessCodeCache cache)
        {
            var globalExpiry = GetFreeAccessCodeGlobalExpiry();
            return !globalExpiry.HasValue || globalExpiry.Value <= cache.Timestamp;
        }

        /// <summary>
        /// Determines whether the specified cache is valid cache.
        /// </summary>
        /// <param name="cache">The cache.</param>
        /// <returns>Returns true if valid; otherwise false;</returns>
        private bool IsValidAccessCodePublicSourceMappingCache(AccessCodePublicSourceMappingCache cache)
        {
            var globalExpiry = GetAccessCodePublicSourceMappingGlobalExpiry();
            return !globalExpiry.HasValue || globalExpiry.Value <= cache.Timestamp;
        }

        /// <summary>
        /// Determines whether the specified cache is valid cache.
        /// </summary>
        /// <param name="cache">The cache.</param>
        /// <returns>Returns true if valid; otherwise false;</returns>
        private bool IsValidAccessCodeSolrFilterCache(AccessCodeSolrFilterCache cache)
        {
            var globalExpiry = GetAccessCodeSolrFilterGlobalExpiry();
            return !globalExpiry.HasValue || globalExpiry.Value <= cache.Timestamp;
        }

        /// <summary>
        /// Determines whether the specified cache is valid cache.
        /// </summary>
        /// <param name="cache">The cache.</param>
        /// <returns>Returns true if valid; otherwise false;</returns>
        private bool IsValidExcludedAccessCodeCache(ExcludedAccessCodeCache cache)
        {
            var globalExpiry = GetExcludedAccessCodeGlobalExpiry();
            return !globalExpiry.HasValue || globalExpiry.Value <= cache.Timestamp;
        }

        /// <summary>
        /// Gets the global expiry time.
        /// </summary>
        /// <returns>
        /// Returns global expiry time
        /// </returns>
        private DateTime? GetGlobalExpiry()
        {
            if (!_globalTimestampLastCheckOn.HasValue || DateTime.Now.Subtract(_globalTimestampLastCheckOn.Value).Minutes > GlobalTimestampCheckMinutes)
            {
                _globalTimestamp = _distributedCacheClient.GetItem<DateTime?>(GlobalTimestampKey);
                _globalTimestampLastCheckOn = DateTime.Now;
            }
            return _globalTimestamp;
        }

        /// <summary>
        /// Gets the free access code global expiry time.
        /// </summary>
        /// <returns>
        /// Returns free access code global expiry time
        /// </returns>
        private DateTime? GetFreeAccessCodeGlobalExpiry()
        {
            if (!_freeAccessCodeGlobalTimestampLastCheckOn.HasValue || DateTime.Now.Subtract(_freeAccessCodeGlobalTimestampLastCheckOn.Value).Minutes > GlobalTimestampCheckMinutes)
            {
                _freeAccessCodeGlobalTimestamp = _distributedCacheClient.GetItem<DateTime?>(FreeAccessCodeGlobalTimestampKey);
                _freeAccessCodeGlobalTimestampLastCheckOn = DateTime.Now;
            }
            return _freeAccessCodeGlobalTimestamp;
        }

        /// <summary>
        /// Gets the access code public source mapping global expiry.
        /// </summary>
        /// <returns>
        /// Returns public source mapping global expiry time
        /// </returns>
        private DateTime? GetAccessCodePublicSourceMappingGlobalExpiry()
        {
            if (!_accessCodePublicSourceMappingGlobalTimestampLastCheckOn.HasValue || DateTime.Now.Subtract(_accessCodePublicSourceMappingGlobalTimestampLastCheckOn.Value).Minutes > GlobalTimestampCheckMinutes)
            {
                _accessCodePublicSourceMappingGlobalTimestamp = _distributedCacheClient.GetItem<DateTime?>(AccessCodePublicSourceMappingGlobalTimestampKey);
                _accessCodePublicSourceMappingGlobalTimestampLastCheckOn = DateTime.Now;
            }
            return _accessCodePublicSourceMappingGlobalTimestamp;
        }

        /// <summary>
        /// Gets the access code solr filter global expiry.
        /// </summary>
        /// <returns>
        /// Returns access code solr filter global expiry time
        /// </returns>
        private DateTime? GetAccessCodeSolrFilterGlobalExpiry()
        {
            if (!_accessCodeSolrFilterGlobalTimestampLastCheckOn.HasValue || DateTime.Now.Subtract(_accessCodeSolrFilterGlobalTimestampLastCheckOn.Value).Minutes > GlobalTimestampCheckMinutes)
            {
                _accessCodeSolrFilterGlobalTimestamp = _distributedCacheClient.GetItem<DateTime?>(GlobalSolrFilterTimestampKey);
                _accessCodeSolrFilterGlobalTimestampLastCheckOn = DateTime.Now;
            }
            return _accessCodeSolrFilterGlobalTimestamp;
        }

        /// <summary>
        /// Gets the excluded access code global expiry.
        /// </summary>
        /// <returns>
        /// Returns excluded access code global expiry time.
        /// </returns>
        private DateTime? GetExcludedAccessCodeGlobalExpiry()
        {
            if (!_excludedAccessCodeGlobalTimestampLastCheckOn.HasValue || DateTime.Now.Subtract(_excludedAccessCodeGlobalTimestampLastCheckOn.Value).Minutes > GlobalTimestampCheckMinutes)
            {
                _excludedAccessCodeGlobalTimestamp = _distributedCacheClient.GetItem<DateTime?>(GlobalExcludedAccessCodeTimestampKey);
                _excludedAccessCodeGlobalTimestampLastCheckOn = DateTime.Now;
            }
            return _excludedAccessCodeGlobalTimestamp;
        }

        /// <summary>
        /// Gets the excluded public source cache key.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns excluded public source cache key
        /// </returns>
        private static string GetExcludedPublicSourceCacheKey(int companyId)
        {
            return string.Format(CultureInfo.InvariantCulture, ExcludedPublicSourceCacheKey, companyId, "ALL");
        }

        /// <summary>
        /// Determines whether is valid excluded public source cache.
        /// </summary>
        /// <param name="cache">The cache.</param>
        /// <returns>Returns true if valid; otherwise false;</returns>
        private bool IsValidExcludedPublicSourceCache(ExcludedPublicSourceCache cache)
        {
            var globalExpiry = GetExcludedPublicSourceExpiry();
            return !globalExpiry.HasValue || globalExpiry.Value <= cache.Timestamp;
        }

        /// <summary>
        /// Gets the excluded public source global expiry.
        /// </summary>
        /// <returns>
        /// Returns excluded public source global expiry time.
        /// </returns>
        private DateTime? GetExcludedPublicSourceExpiry()
        {
            if (!_excludedPublicSourceGlobalTimestampLastCheckOn.HasValue || DateTime.Now.Subtract(_excludedPublicSourceGlobalTimestampLastCheckOn.Value).Minutes > GlobalTimestampCheckMinutes)
            {
                _excludedPublicSourceGlobalTimestamp = _distributedCacheClient.GetItem<DateTime?>(GlobalExcludedPublicSourceTimestampKey);
                _excludedPublicSourceGlobalTimestampLastCheckOn = DateTime.Now;
            }
            return _excludedPublicSourceGlobalTimestamp;
        }

        /// <summary>
        /// Gets the sub site codes.
        /// </summary>
        /// <returns>
        /// Returns sub site codes
        /// </returns>
        private IEnumerable<string> GetSubSiteCodes()
        {
            if (_subSiteCodes.Count == 0)
            {
                var subSites = _subSiteInformation.GetAllSubSites();
                if (subSites != null)
                {
                    _subSiteCodes = subSites.Select(s => s.Code).ToList();
                }
            }
            return _subSiteCodes;
        }

        #endregion
    }
}
