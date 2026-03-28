using LI.Core.Caching.MemoryCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.General;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web.Routing;

namespace LI.Web.Core.General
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

        /// <summary>
        /// The user setting service
        /// </summary>
        private static IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The log manager
        /// </summary>
        private static ILoggingManager _logManager;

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

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public static ICollection<SubSiteInformation> SubSites
        {
            get
            {
                return GetSubSitesInformation();
            }
        }
        
        /// <summary>
        /// Gets or sets the user setting service.
        /// </summary>
        /// <value>
        /// The user setting service.
        /// </value>
        public static IUserSettingServiceProxy UserSettingService
        {
            get { return _userSettingService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(GetSubSiteCode()).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()}); }
            set { _userSettingService = value; }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public static ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <returns>
        /// Returns Sub site information
        /// </returns>
        public static SubSiteInformation GetSubSiteInformation()
        {
            return GetSubSiteInformation(null, SessionManager.UserId.HasValue);
        }

        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <param name="subSiteCode">The site code.</param>
        /// <returns>
        /// Returns Sub site information
        /// </returns>
        public static SubSiteInformation GetSubSiteInformation(string subSiteCode)
        {
            return GetSubSiteInformation(subSiteCode, false);
        }

        /// <summary>
        /// Gets the sub site identifier.
        /// </summary>
        /// <returns>
        /// Returns sub site identifier
        /// </returns>
        public static int GetSubSiteId()
        {
            var siteInfo = GetSubSiteInformation();
            return siteInfo.Id;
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
        /// <returns>
        /// Returns sub site code
        /// </returns>
        public static string GetSubSiteCode()
        {
            var siteInfo = GetSubSiteInformation();
            return siteInfo.Code;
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
        /// Gets the sub site code.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns sub site code
        /// </returns>
        public static string GetSubSiteCode(int subSiteId)
        {
            var siteInfo = GetSubSiteDetail(subSiteId);
            return siteInfo.Code;
        }

        /// <summary>
        /// Gets the name of the sub site.
        /// </summary>
        /// <returns>Returns sub site name</returns>
        public static string GetSubSiteName()
        {
            var siteInfo = GetSubSiteInformation();
            return siteInfo.Name;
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
        /// Updates the sub site selection.
        /// </summary>
        /// <param name="subSiteCode">The site code.</param>
        public static void UpdateSubSiteSelection(string subSiteCode)
        {
            var siteInfo = GetSubSiteInformationFromCache(subSiteCode);
            if (siteInfo != null)
            {
                SessionManager.CurrentSubSite = siteInfo.Code;
            }
        }              

        /// <summary>
        /// Gets the sub site detail.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Sub site information
        /// </returns>
        public static SubSiteInformation GetSubSiteDetail(int subSiteId)
        {
            return subSiteId > 0 ? GetSubSiteDetailFromCache(subSiteId) : null;
        }

        /// <summary>
        /// Changes the sub site by segment data.
        /// </summary>
        /// <param name="routingData">The routing data.</param>
        /// <param name="routeKey">The route key.</param>
        public static void ChangeSubSiteBySegmentData(RouteData routingData, string routeKey)
        {
            var segmentSubSiteCode = CommonFunction.GetRouteDataValue(routingData, routeKey);
            if (!string.IsNullOrWhiteSpace(segmentSubSiteCode) && !string.Equals(segmentSubSiteCode, GetSubSiteCode(), StringComparison.OrdinalIgnoreCase))
            {
                var accessibleSubSites = UserSettingService.GetAccessibleSubSites(SessionManager.UserId ?? 0);
                if (accessibleSubSites.HasItem() && accessibleSubSites.Exists(s => string.Equals(s.Code, segmentSubSiteCode, StringComparison.OrdinalIgnoreCase)))
                {
                    UpdateSubSiteSelection(segmentSubSiteCode);
                    CommonFunction.SetSessionAfterSiteSelection();
                }
            }
        }

        /// <summary>
        /// Gets the sub sites information.
        /// </summary>
        /// <returns>
        /// Returns the sub sites information.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To prevent infinite recursive loop of error page.")]
        private static ICollection<SubSiteInformation> GetSubSitesInformation()
        {
            ICollection<SubSiteInformation> subSiteInformation;
            Locker.EnterUpgradeableReadLock();
            try
            {
                subSiteInformation = MemoryCacheClient.GetItem<ICollection<SubSiteInformation>>(CacheKeys.SubSiteInformation);
                if (subSiteInformation == null)
                {
                    Locker.EnterWriteLock();
                    try
                    {
                        var subSiteService = ObjectFactory.Container.GetInstance<ISubSiteServiceProxy>();
                        subSiteInformation = subSiteService.GetAllSubSites();
                        if (subSiteInformation != null)
                        {
                            MemoryCacheClient.Put(CacheKeys.SubSiteInformation, subSiteInformation);
                        }
                    }
                    catch (Exception exception)
                    {
                        LogManager.LogException(exception, null);
                        subSiteInformation = new List<SubSiteInformation>{new SubSiteInformation
                        {
                            Code = SubSiteCode.LegalIntelligence,
                            Name = "Legal Intelligence",
                            DefaultTheme = "Red",
                            IsDefault = true
                        }};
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
            return subSiteInformation;
        }
        
        /// <summary>
        /// Gets the sub site information.
        /// </summary>
        /// <param name="subSiteCode">The site code.</param>
        /// <param name="useSession">if set to <c>true</c> [use session].</param>
        /// <returns>
        /// Returns Sub site information
        /// </returns>
        private static SubSiteInformation GetSubSiteInformation(string subSiteCode, bool useSession)
        {
            SubSiteInformation siteInfo = null;
            if (!string.IsNullOrWhiteSpace(subSiteCode))
            {
                siteInfo = GetSubSiteInformationFromCache(subSiteCode);
            }
            else if (useSession)
            {
                var currentSiteCode = SessionManager.CurrentSubSite;
                if (!string.IsNullOrWhiteSpace(currentSiteCode))
                {
                    siteInfo = GetSubSiteInformationFromCache(currentSiteCode);
                }
            }

            if (siteInfo == null)
            {
                siteInfo = DefaultSubSite;
                if (siteInfo != null && useSession)
                {
                    SessionManager.CurrentSubSite = siteInfo.Code;
                }
            }
            return siteInfo;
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

        /// <summary>
        /// Gets the sub site detail from cache.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Sub site information
        /// </returns>
        private static SubSiteInformation GetSubSiteDetailFromCache(int subSiteId)
        {
            SubSiteInformation siteInfo = null;
            var subSites = GetSubSitesInformation();
            if (subSites != null)
            {
                siteInfo = subSites.FirstOrDefault(s => s.Id == subSiteId);
            }
            return siteInfo;
        }

        #endregion
    }
}