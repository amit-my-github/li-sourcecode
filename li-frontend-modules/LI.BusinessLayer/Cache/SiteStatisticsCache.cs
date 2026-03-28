using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Site statistics cache class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISiteStatisticsCache" />
    public class SiteStatisticsCache : BusinessBase, ISiteStatisticsCache
    {
        #region Member variables

        /// <summary>
        /// The cache locker
        /// </summary>
        private static readonly ReaderWriterLockSlim CacheLocker = new ReaderWriterLockSlim();

        /// <summary>
        /// The custom cache client
        /// </summary>
        private readonly ICustomCacheClient _customCacheClient;

        /// <summary>
        /// The site statistics repository
        /// </summary>
        private readonly ISiteStatisticsRepository _siteStatisticsRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SiteStatisticsCache" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="siteStatisticsRepository">The site statistics repository.</param>
        public SiteStatisticsCache(string subSiteCode, ICustomCacheClient customCacheClient, ISiteStatisticsRepository siteStatisticsRepository)
        {
            _customCacheClient = customCacheClient;
            _siteStatisticsRepository = siteStatisticsRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the site statistics by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns site statistics script
        /// </returns>
        public string GetSiteStatisticsByName(string name)
        {
            return GetSiteStatistics().Where(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)).Select(s => s.Text).FirstOrDefault();
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.SiteStatisticsCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the site statistics.
        /// </summary>
        /// <returns>
        /// Returns site statistics
        /// </returns>
        private ICollection<SiteStatisticDTO> GetSiteStatistics()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var siteStatistics = _customCacheClient.GetItem<ICollection<SiteStatisticDTO>>(CustomCacheKeys.SiteStatisticsCache);
                if (siteStatistics == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        siteStatistics = _siteStatisticsRepository.GetSiteStatistics();
                        _customCacheClient.Put(CustomCacheKeys.SiteStatisticsCache, siteStatistics, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return siteStatistics;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}
