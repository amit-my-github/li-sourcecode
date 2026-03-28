using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;
using System.Threading;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Fallback cache class
    /// </summary>
    public class FallbackCache : BusinessBase, IFallbackCache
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FallbackCache"/> class.
        /// </summary>
        /// <param name="customCacheClient">The custom cache client.</param>
        public FallbackCache(ICustomCacheClient customCacheClient)
        {
            _customCacheClient = customCacheClient;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <returns>
        /// Returns fallback source list
        /// </returns>
        public ICollection<FallbackCacheItem> GetData()
        {
            CacheLocker.EnterReadLock();
            try
            {
                return _customCacheClient.GetItem<ICollection<FallbackCacheItem>>(CustomCacheKeys.FallbackCache);
            }
            finally
            {
                CacheLocker.ExitReadLock();
            }
        }

        /// <summary>
        /// Puts the data.
        /// </summary>
        /// <param name="data">The data.</param>
        public void PutData(ICollection<FallbackCacheItem> data)
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.Put(CustomCacheKeys.FallbackCache, data, DateTime.Now.AddDays(1).Date);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.FallbackCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        #endregion

    }
}
