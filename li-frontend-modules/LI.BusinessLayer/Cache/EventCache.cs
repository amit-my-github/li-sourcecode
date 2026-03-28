using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Logging;
using System;
using System.Collections.Generic;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Event cache class
    /// </summary>
    public class EventCache : BusinessBase, IEventCache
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
        /// The event repository
        /// </summary>
        private readonly IEventRepository _eventRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EventCache" /> class.
        /// </summary>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="eventRepository">The event repository.</param>
        public EventCache(ICustomCacheClient customCacheClient, IEventRepository eventRepository)
        {
            _customCacheClient = customCacheClient;
            _eventRepository = eventRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the cache.
        /// </summary>
        /// <returns>
        /// Returns cache
        /// </returns>
        public ICollection<EventDTO> GetCache()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var events = _customCacheClient.GetItem<ICollection<EventDTO>>(CustomCacheKeys.EventDataCache);
                if (events == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        events = _eventRepository.GetEvents();
                        _customCacheClient.Put(CustomCacheKeys.EventDataCache, events, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return events;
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
                _customCacheClient.SetExpired(CustomCacheKeys.EventDataCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        #endregion

    }
}
