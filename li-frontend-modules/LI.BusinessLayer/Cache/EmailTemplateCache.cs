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
    /// Email template cache class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IEmailTemplateCache" />
    public class EmailTemplateCache : BusinessBase, IEmailTemplateCache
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
        /// The email template repository
        /// </summary>
        private readonly IEmailTemplateRepository _emailTemplateRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailTemplateCache"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="emailTemplateRepository">The email template repository.</param>
        public EmailTemplateCache(string subSiteCode, ICustomCacheClient customCacheClient, IEmailTemplateRepository emailTemplateRepository)
        {
            _customCacheClient = customCacheClient;
            _emailTemplateRepository = emailTemplateRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the template.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns Email template dto
        /// </returns>
        public EmailTemplateDTO GetTemplate(string name, string cultureCode)
        {
            return GetTemplates().FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase) && string.Equals(t.CultureCode, cultureCode, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.EmailTemplateCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the templates.
        /// </summary>
        /// <returns>
        /// Returns templates
        /// </returns>
        private ICollection<EmailTemplateDTO> GetTemplates()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var templates = _customCacheClient.GetItem<ICollection<EmailTemplateDTO>>(CustomCacheKeys.EmailTemplateCache);
                if (templates == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        templates = _emailTemplateRepository.GetTemplates();
                        _customCacheClient.Put(CustomCacheKeys.EmailTemplateCache, templates, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return templates;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}
