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
    /// Content cache class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IContentCache" />
    public class ContentCache : BusinessBase, IContentCache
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
        /// The content repository
        /// </summary>
        private readonly IContentRepository _contentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentCache"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="contentRepository">The content repository.</param>
        public ContentCache(string subSiteCode, ICustomCacheClient customCacheClient, IContentRepository contentRepository)
        {
            _customCacheClient = customCacheClient;
            _contentRepository = contentRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        public string GetContentByName(string name, int? subSiteId)
        {
            var contents = GetContents().Where(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase) && string.Equals(c.CultureCode, UiCultureCode, StringComparison.OrdinalIgnoreCase)).ToList();
            ContentDTO content = null;
            if (subSiteId.HasValue && subSiteId.Value > 0)
            {
                content = contents.Find(a => a.SiteID == subSiteId.Value);
            }
            if (content == null)
            {
                content = contents.Find(a => a.SiteID.Equals(null));
            }
            return content?.Content1;
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.ContentCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <returns>
        /// Returns contents
        /// </returns>
        private ICollection<ContentDTO> GetContents()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var contents = _customCacheClient.GetItem<ICollection<ContentDTO>>(CustomCacheKeys.ContentCache);
                if (contents == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        contents = _contentRepository.GetContents();
                        _customCacheClient.Put(CustomCacheKeys.ContentCache, contents, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return contents;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}
