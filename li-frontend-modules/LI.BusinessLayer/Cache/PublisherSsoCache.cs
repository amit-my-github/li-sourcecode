using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using System;
using System.Collections.Generic;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Publisher sso cache class
    /// </summary>
    public class PublisherSsoCache : BusinessBase, IPublisherSsoCache
    {
        #region Member variables

        /// <summary>
        /// The cache locker
        /// </summary>
        private static readonly ReaderWriterLockSlim CacheLocker = new ReaderWriterLockSlim();

        /// <summary>
        /// The distributed cache client
        /// </summary>
        private readonly IDistributedCacheClient _distributedCacheClient;

        /// <summary>
        /// The sso detail repository
        /// </summary>
        private readonly ISsoDetailRepository _ssoDetailRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoCache" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="distributedCacheClient">The distributed cache client.</param>
        /// <param name="ssoDetailRepository">The sso detail repository.</param>
        public PublisherSsoCache(string subSiteCode, IDistributedCacheClient distributedCacheClient, ISsoDetailRepository ssoDetailRepository)
        {
            _distributedCacheClient = distributedCacheClient;
            _ssoDetailRepository = ssoDetailRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _distributedCacheClient.Remove(DistributedCacheKeys.PublisherSsoCache);
                ApplicationLogManager.Logger.Info("Publisher Sso cache is expired.");
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the publisher sso information cache.
        /// </summary>
        /// <returns>Return sso details</returns>
        public ICollection<SsoDetailDTO> GetPublisherSsoInformationCache()
        {
            CacheLocker.EnterUpgradeableReadLock();
            var ssoDetails = _distributedCacheClient.GetItem<ICollection<SsoDetailDTO>>(DistributedCacheKeys.PublisherSsoCache);
            try
            {
                if (ssoDetails == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        ssoDetails = _distributedCacheClient.GetItem<ICollection<SsoDetailDTO>>(DistributedCacheKeys.PublisherSsoCache);
                        if (ssoDetails == null)
                        {
                            ssoDetails = _ssoDetailRepository.GetPublisherSsoInformation();
                            _distributedCacheClient.Store(DistributedCacheKeys.PublisherSsoCache, ssoDetails, DateTime.Now.AddHours(2));
                        }
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
            return ssoDetails;
        }

        #endregion
    }
}