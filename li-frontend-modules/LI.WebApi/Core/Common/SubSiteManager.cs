using LI.Core.Caching.MemoryCache;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.General;
using LI.WebApi.Core.Constants;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.WebApi.Core.Common
{
    /// <summary>
    /// Sub site manager class
    /// </summary>
    public static class SubSiteManager
    {
        #region Member variables

        /// <summary>
        /// The locker
        /// </summary>
        private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();

        #endregion
        
        #region Properties

        /// <summary>
        /// Gets the default sub site.
        /// </summary>
        /// <value>
        /// The default sub site.
        /// </value>
        public static SubSiteInformation DefaultSubSite
        {
            get
            {
                SubSiteInformation defaultSite = null;
                var subSites = GetSubSitesInformation();
                if (subSites != null)
                {
                    defaultSite = subSites.Where(s => s.IsDefault).Select(s => s).FirstOrDefault();
                }
                return defaultSite;
            }
        }
        
        #endregion

        #region Methods

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <param name="subSiteCode">The site code.</param>
        /// <returns>
        /// Returns Sub site information
        /// </returns>
        public static SubSiteInformation GetSubSiteInformation(string subSiteCode)
        {
            SubSiteInformation siteInfo = null;
            if (!string.IsNullOrWhiteSpace(subSiteCode))
            {
                siteInfo = GetSubSiteInformationFromCache(subSiteCode);
            }
            return siteInfo ?? DefaultSubSite;
        }

        /// <summary>
        /// Gets the sub site identifier.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns sub site identifier
        /// </returns>
        public static int GetSubSiteId(string subSiteCode)
        {
            var siteInfo = GetSubSiteInformation(subSiteCode);
            return siteInfo.Id;
        }

        /// <summary>
        /// Gets the sub site code.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns sub site code
        /// </returns>
        public static string GetSubSiteCode(string subSiteCode)
        {
            var siteInfo = GetSubSiteInformation(subSiteCode);
            return siteInfo.Code;
        }

        /// <summary>
        /// Gets the name of the sub site.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>Returns sub site name</returns>
        public static string GetSubSiteName(string subSiteCode)
        {
            var siteInfo = GetSubSiteInformation(subSiteCode);
            return siteInfo.Name;
        }

        /// <summary>
        /// Gets the sub sites information.
        /// </summary>
        /// <returns>
        /// Returns the sub sites information.
        /// </returns>
        private static ICollection<SubSiteInformation> GetSubSitesInformation()
        {
            ICollection<SubSiteInformation> subSites;
            Locker.EnterUpgradeableReadLock();
            try
            {
                subSites = MemoryCacheClient.GetItem<ICollection<SubSiteInformation>>(CacheKeys.SubSiteInformation);
                if (subSites == null)
                {
                    Locker.EnterWriteLock();
                    try
                    {
                        var subSiteService = ObjectFactory.Container.GetInstance<ISubSiteServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = CultureCode.DutchNetherlands });
                        subSites = subSiteService.GetAllSubSites();
                        if (subSites != null)
                        {
                            MemoryCacheClient.Put(CacheKeys.SubSiteInformation, subSites);
                        }
                    }
                    finally
                    {
                        Locker.ExitWriteLock();
                    }
                }
            }
            finally
            {
                Locker.ExitUpgradeableReadLock();
            }
            return subSites;
        }

        /// <summary>
        /// Gets the sub site information from cache.
        /// </summary>
        /// <param name="subSiteCode">The site code.</param>
        /// <returns>
        /// Returns Sub site information
        /// </returns>
        private static SubSiteInformation GetSubSiteInformationFromCache(string subSiteCode)
        {
            SubSiteInformation siteInfo = null;
            var subSites = GetSubSitesInformation();
            if (subSites != null)
            {
                siteInfo = subSites.FirstOrDefault(s => string.Equals(s.Code, subSiteCode, StringComparison.OrdinalIgnoreCase));
            }
            return siteInfo;
        }

        #endregion
    }
}