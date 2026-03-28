using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.SourceUsage;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Usage log publisher and publication cache class
    /// </summary>
    public class UsageLogPublisherAndPublicationCache : BusinessBase, IUsageLogPublisherAndPublicationCache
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
        /// The publisher and publication list provider
        /// </summary>
        private readonly IPublisherAndPublicationListProvider _publisherAndPublicationListProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageLogPublisherAndPublicationCache"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="publisherAndPublicationListProvider">The publisher and publication list provider.</param>
        public UsageLogPublisherAndPublicationCache(string subSiteCode, ICustomCacheClient customCacheClient, IPublisherAndPublicationListProvider publisherAndPublicationListProvider)
        {
            _customCacheClient = customCacheClient;
            _publisherAndPublicationListProvider = publisherAndPublicationListProvider;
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
            _publisherAndPublicationListProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _publisherAndPublicationListProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the publisher with title cache.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns the publication list
        /// </returns>
        public ICollection<PublicationData> GetPublisherWithTitleCache(ICollection<string> publishers)
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var publisherWithTitleData = _customCacheClient.GetItem<ICollection<PublicationData>>(CustomCacheKeys.UsageLogPublisherDataCache);
                if (publisherWithTitleData == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        publisherWithTitleData = _publisherAndPublicationListProvider.GetPublisherWithTitle();
                        _customCacheClient.Put(CustomCacheKeys.UsageLogPublisherDataCache, publisherWithTitleData, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return publisherWithTitleData.HasItem() && publishers.HasItem() ? publisherWithTitleData.Where(x => publishers.Contains(x.PublisherName, StringComparer.OrdinalIgnoreCase)).Select(x => x).ToList() : publisherWithTitleData;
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
                _customCacheClient.SetExpired(CustomCacheKeys.UsageLogPublisherDataCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        #endregion
    }
}
