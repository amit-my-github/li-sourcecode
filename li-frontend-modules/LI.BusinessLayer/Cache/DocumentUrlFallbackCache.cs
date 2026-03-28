using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Document URL fallback cache class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentUrlFallbackCache" />
    public class DocumentUrlFallbackCache : BusinessBase, IDocumentUrlFallbackCache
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
        /// The document URL fallback repository
        /// </summary>
        private readonly IDocumentUrlFallbackRepository _documentUrlFallbackRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUrlFallbackCache"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="documentUrlFallbackRepository">The document URL fallback repository.</param>
        public DocumentUrlFallbackCache(string subSiteCode, ICustomCacheClient customCacheClient, IDocumentUrlFallbackRepository documentUrlFallbackRepository)
        {
            _customCacheClient = customCacheClient;
            _documentUrlFallbackRepository = documentUrlFallbackRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the URL prefix exist or not.
        /// </summary>
        /// <param name="urlPrefix">The URL prefix.</param>
        /// <returns>
        ///   <c>true</c> if the URL prefix exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsUrlPrefixExist(string urlPrefix)
        {
            return GetDocumentUrlPrefixes().Any(x => string.Equals(x, urlPrefix, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.DocumentUrlFallbackCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the document URL prefixes.
        /// </summary>
        /// <returns>
        /// Returns the document URL prefixes.
        /// </returns>
        private ICollection<string> GetDocumentUrlPrefixes()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var urlPrefixes = _customCacheClient.GetItem<ICollection<string>>(CustomCacheKeys.DocumentUrlFallbackCache);
                if (!urlPrefixes.HasItem())
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        urlPrefixes = _documentUrlFallbackRepository.GetDocumentUrlPrefixes();
                        _customCacheClient.Put(CustomCacheKeys.DocumentUrlFallbackCache, urlPrefixes, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return urlPrefixes;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}
