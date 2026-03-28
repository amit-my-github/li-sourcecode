using LI.BusinessLayer.AccessCode.Data;
using LI.Core.Caching.DistributedCache;
using LI.Data.Repository.Company;
using LI.Logging.Log4NetLogger;
using System;
using System.Globalization;
using static System.FormattableString;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Internal knowhow access configuration cache class
    /// </summary>
    public class InternalKnowhowAccessConfigCache : BusinessBase, IInternalKnowhowAccessConfigCache
    {
        #region Member variables

        /// <summary>
        /// The distributed cache client
        /// </summary>
        private readonly IDistributedCacheClient _distributedCacheClient;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The cache key
        /// </summary>
        private const string CacheKey = "InternalAccessCodeConfig_{0}";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalKnowhowAccessConfigCache" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="distributedCacheClient">The distributed cache client.</param>
        /// <param name="companyRepository">The company repository.</param>
        public InternalKnowhowAccessConfigCache(string subSiteCode, IDistributedCacheClient distributedCacheClient, ICompanyRepository companyRepository)
        {
            _distributedCacheClient = distributedCacheClient;
            _companyRepository = companyRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Internal knowhow access data
        /// </returns>
        public InternalKnowhowAccessCache GetCache(int companyId)
        {
            return _distributedCacheClient.GetItem<InternalKnowhowAccessCache>(string.Format(CultureInfo.InvariantCulture, CacheKey, companyId));
        }

        /// <summary>
        /// Puts the cache.
        /// </summary>
        /// <param name="internalKnowhowAccessData">The internal knowhow access data.</param>
        /// <param name="companyId">The company identifier.</param>
        public void PutCache(InternalKnowhowAccessCache internalKnowhowAccessData, int companyId)
        {
            _distributedCacheClient.Store(string.Format(CultureInfo.InvariantCulture, CacheKey, companyId), internalKnowhowAccessData, DateTime.Now.AddMinutes(2880));
        }

        /// <summary>
        /// Expires all cache.
        /// </summary>
        public void ExpireAllCache()
        {
            var companyIds = _companyRepository.GetEnhancedInternalKnowhowAccessEnabledCompanyIds();
            if (companyIds == null || companyIds.Count <= 0) return;
            foreach (var companyId in companyIds)
            {
                ExpireCache(companyId);
            }
        }

        /// <summary>
        /// Expires the cache.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireCache(int companyId)
        {
            var result = _distributedCacheClient.Remove(string.Format(CultureInfo.InvariantCulture, CacheKey, companyId));
            ApplicationLogManager.Logger.Info(Invariant($"InternalAccessCodeConfig cache is expired for CompanyId: {companyId} Result: {result}"));
        }

        #endregion
    }
}
