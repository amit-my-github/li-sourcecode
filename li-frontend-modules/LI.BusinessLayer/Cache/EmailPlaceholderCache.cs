using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Email placeholder cache class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IEmailPlaceholderCache" />
    public class EmailPlaceholderCache : BusinessBase, IEmailPlaceholderCache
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
        /// The email placeholder repository
        /// </summary>
        private readonly IEmailPlaceholderRepository _emailPlaceholderRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailPlaceholderCache" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="emailPlaceholderRepository">The email placeholder repository.</param>
        public EmailPlaceholderCache(string subSiteCode, ICustomCacheClient customCacheClient, IEmailPlaceholderRepository emailPlaceholderRepository)
        {
            _customCacheClient = customCacheClient;
            _emailPlaceholderRepository = emailPlaceholderRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the fixed placeholders.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed placeholders
        /// </returns>
        public ICollection<EmailPlaceholderDTO> GetFixedPlaceholders(int siteId, string cultureCode)
        {
            List<EmailPlaceholderDTO> placeholdersFinal;
            var placeholders = GetPlaceholders().Where(p => string.Equals(p.Type, EmailPlaceholderType.Fixed, StringComparison.OrdinalIgnoreCase) && (!p.SiteID.HasValue || p.SiteID == siteId) && string.Equals(p.CultureCode, cultureCode, StringComparison.OrdinalIgnoreCase)).ToList();
            if (placeholders.Count > 0)
            {
                var placeHolderKeys = placeholders.Where(c => !c.SiteID.Equals(null)).Select(c => c.Name).Distinct().ToList();
                placeholdersFinal = placeHolderKeys.Count > 0 ? placeholders.Where(c => !placeHolderKeys.Contains(c.Name) || (placeHolderKeys.Contains(c.Name) && c.SiteID.HasValue)).Select(c => c).ToList() : placeholders;
            }
            else
            {
                placeholdersFinal = placeholders;
            }
            return placeholdersFinal;
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.EmailPlaceholderCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the placeholders.
        /// </summary>
        /// <returns>
        /// Returns placeholders
        /// </returns>
        private ICollection<EmailPlaceholderDTO> GetPlaceholders()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var placeholders = _customCacheClient.GetItem<ICollection<EmailPlaceholderDTO>>(CustomCacheKeys.EmailPlaceholderCache);
                if (placeholders == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        placeholders = _emailPlaceholderRepository.GetPlaceholders();
                        _customCacheClient.Put(CustomCacheKeys.EmailPlaceholderCache, placeholders, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return placeholders;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}
