using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.SubSite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Site information cache class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISiteInformationCache" />
    public class SiteInformationCache : BusinessBase, ISiteInformationCache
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
        /// The site information repository
        /// </summary>
        private readonly ISiteInformationRepository _siteInformationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SiteInformationCache"/> class.
        /// </summary>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="siteInformationRepository">The site information repository.</param>
        public SiteInformationCache(ICustomCacheClient customCacheClient, ISiteInformationRepository siteInformationRepository)
        {
            _customCacheClient = customCacheClient;
            _siteInformationRepository = siteInformationRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets all sites.
        /// </summary>
        /// <returns>
        /// Returns sites
        /// </returns>
        public ICollection<SiteInformationDTO> GetAllSites()
        {
            CacheLocker.EnterUpgradeableReadLock();
            try
            {
                var sites = _customCacheClient.GetItem<ICollection<SiteInformationDTO>>(CustomCacheKeys.SiteInformationCache);
                if (sites == null)
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        sites = _siteInformationRepository.GetSubSites();
                        _customCacheClient.Put(CustomCacheKeys.SiteInformationCache, sites, DateTime.Now.AddDays(1).Date);
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();
                    }
                }
                return sites;
            }
            finally
            {
                CacheLocker.ExitUpgradeableReadLock();
            }
        }

        /// <summary>
        /// Gets the default site.
        /// </summary>
        /// <returns>
        /// Returns Site information
        /// </returns>
        public SiteInformationDTO GetDefaultSite()
        {
            return GetAllSites().OrderBy(x => x.ID).FirstOrDefault(x => x.IsDefault);
        }

        /// <summary>
        /// Gets the site by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns Site information
        /// </returns>
        public SiteInformationDTO GetSiteByCode(string code)
        {
            return GetAllSites().FirstOrDefault(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets the site by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Site information
        /// </returns>
        public SiteInformationDTO GetSiteById(int id)
        {
            return GetAllSites().FirstOrDefault(x => x.ID == id);
        }

        /// <summary>
        /// Gets the site name by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns site name
        /// </returns>
        public string GetSiteNameByCode(string code)
        {
            return GetAllSites().Where(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase)).Select(x => x.Name).FirstOrDefault();
        }

        /// <summary>
        /// Determines whether the specified code is default site.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        ///   <c>true</c> if the specified code is default site; otherwise, <c>false</c>.
        /// </returns>
        public bool IsDefaultSite(string code)
        {
            return GetAllSites().Any(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase) && x.IsDefault);
        }

        /// <summary>
        /// Expires cache.
        /// </summary>
        public void Expire()
        {
            CacheLocker.EnterWriteLock();
            try
            {
                _customCacheClient.SetExpired(CustomCacheKeys.SiteInformationCache);
            }
            finally
            {
                CacheLocker.ExitWriteLock();
            }
        }

        #endregion
    }
}
