using LI.BusinessLayer.Awareness;
using LI.Core.Extensions;
using StructureMap;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace LI.AlertsSender
{
    /// <summary>
    /// Company site access class
    /// </summary>
    public class CompanySiteAccess : ICompanySiteAccess
    {
        #region Member variables

        /// <summary>
        /// The company site access cache 
        /// </summary>
        private static readonly Dictionary<int, string> CacheCompanySiteAccess = new Dictionary<int, string>();

        /// <summary>
        /// Lock for company site access data
        /// </summary>
        private static readonly ReaderWriterLockSlim CompanySiteAccessLock = new ReaderWriterLockSlim();

        /// <summary>
        /// The alert sender company provider
        /// </summary>
        private IAlertSenderCompanyProvider _alertSenderCompanyProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert sender company provider.
        /// </summary>
        /// <value>
        /// The alert sender company provider.
        /// </value>
        public IAlertSenderCompanyProvider AlertSenderCompanyProvider
        {
            get { return _alertSenderCompanyProvider ?? (_alertSenderCompanyProvider = ObjectFactory.GetInstance<IAlertSenderCompanyProvider>()); }
            set { _alertSenderCompanyProvider = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Fills the sub site code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="defaultSiteCode">The default site code.</param>
        /// <returns>
        /// Returns sub site code
        /// </returns>
        public string GetSiteAccess(int companyId, string defaultSiteCode)
        {
            CompanySiteAccessLock.EnterUpgradeableReadLock();
            try
            {
                if (CacheCompanySiteAccess.ContainsKey(companyId))
                {
                    return CacheCompanySiteAccess[companyId];
                }
                else
                {
                    CompanySiteAccessLock.EnterWriteLock();
                    try
                    {
                        AlertSenderCompanyProvider.SubSiteCode = defaultSiteCode;
                        var sites = AlertSenderCompanyProvider.GetCompanySiteAccessByCompanyId(companyId);
                        var siteCode = defaultSiteCode;
                        if (sites.HasItem())
                        {
                            var defaultSite = sites.Where(s => s.IsDefault).Select(s => s.Code).FirstOrDefault();
                            siteCode = !string.IsNullOrWhiteSpace(defaultSite) ? defaultSite : sites.First().Code;
                            CacheCompanySiteAccess.Add(companyId, siteCode);
                        }
                        else
                        {
                            CacheCompanySiteAccess.Add(companyId, siteCode);
                        }
                        return siteCode;
                    }
                    finally
                    {
                        CompanySiteAccessLock.ExitWriteLock();
                    }
                }
            }
            finally
            {
                CompanySiteAccessLock.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}