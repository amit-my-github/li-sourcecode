using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Application setting cache class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IApplicationSettingCache" />
    public class ApplicationSettingCache : BusinessBase, IApplicationSettingCache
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
        private readonly IApplicationSettingsRepository _applicationSettingsRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationSettingCache" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="applicationSettingsRepository">The application settings repository.</param>
        public ApplicationSettingCache(string subSiteCode, ICustomCacheClient customCacheClient, IApplicationSettingsRepository applicationSettingsRepository)
        {
            _customCacheClient = customCacheClient;
            _applicationSettingsRepository = applicationSettingsRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the application setting.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns application setting
        /// </returns>
        public string GetApplicationSetting(string key)
        {
            return GetApplicationSettings().Where(c => string.Equals(c.Keyword, key, StringComparison.OrdinalIgnoreCase)).Select(c => c.Value).FirstOrDefault() ?? string.Empty;
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.ApplicationSettingCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        /// <summary>
        /// Gets the application settings.
        /// </summary>
        /// <returns>
        /// Returns application settings
        /// </returns>
        private ICollection<ApplicationSettingDTO> GetApplicationSettings()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var applicationSettings = _customCacheClient.GetItem<ICollection<ApplicationSettingDTO>>(CustomCacheKeys.ApplicationSettingCache);
                if (applicationSettings == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        applicationSettings = _applicationSettingsRepository.GetApplicationSettings();
                        _customCacheClient.Put(CustomCacheKeys.ApplicationSettingCache, applicationSettings, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return applicationSettings;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
        }

        #endregion

    }
}
