using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using System;
using System.Collections.Generic;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Publication title cache class
    /// </summary>
    public class PublicationTitleCache : BusinessBase, IPublicationTitleCache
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
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitleRepository _publicationTitleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationTitleCache" /> class.
        /// </summary>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="publicationTitleRepository">The publication title repository.</param>
        public PublicationTitleCache(ICustomCacheClient customCacheClient, IPublicationTitleRepository publicationTitleRepository)
        {
            _customCacheClient = customCacheClient;
            _publicationTitleRepository = publicationTitleRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the cache.
        /// </summary>
        /// <returns>
        /// Returns cache
        /// </returns>
        public ICollection<PublicationTitleDTO> GetCache()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var titles = _customCacheClient.GetItem<ICollection<PublicationTitleDTO>>(CustomCacheKeys.PublicationTitlePublisherMapCache);
                if (titles == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        titles = _publicationTitleRepository.GetPublicationTitlesWithPublisher();
                        _customCacheClient.Put(CustomCacheKeys.PublicationTitlePublisherMapCache, titles, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return titles;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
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
                _customCacheClient.SetExpired(CustomCacheKeys.PublicationTitlePublisherMapCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        #endregion
    }
}
