using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Publisher.Data;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Wolters kluwer access rights helper class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IWoltersKluwerAccessRightHelper" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
    public class WoltersKluwerAccessRightHelper : BusinessBase, IWoltersKluwerAccessRightHelper
    {
        #region Member variables

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;
        
        /// <summary>
        /// The wolters kluwer subscription detail provider
        /// </summary>
        private readonly ISubscriptionDetailProvider _woltersKluwerSubscriptionDetailProvider;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerAccessRightHelper" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="woltersKluwerSubscriptionDetailProvider">The wolters kluwer subscription detail provider.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="logger">The logger.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wolters")]
        public WoltersKluwerAccessRightHelper(string subSiteCode, IBatchJobProvider batchJobProvider, ISubscriptionDetailProvider woltersKluwerSubscriptionDetailProvider, IAccessCodeCache accessCodeCache, ILogger logger)
        {
            _batchJobProvider = batchJobProvider;
            _woltersKluwerSubscriptionDetailProvider = woltersKluwerSubscriptionDetailProvider;
            _accessCodeCache = accessCodeCache;
            _logger = logger;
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
            _batchJobProvider.SubSiteCode = subSiteCode;
            _woltersKluwerSubscriptionDetailProvider.SubSiteCode = subSiteCode;
            _accessCodeCache.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _woltersKluwerSubscriptionDetailProvider.UiCultureCode = uiCultureCode;
            _accessCodeCache.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Determines whether is bach job active.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if is bach job active; otherwise, <c>false</c>.
        /// </returns>
        public bool IsBachJobActive()
        {
            return _batchJobProvider.GetStatus(BatchJobCodes.KluwerAccessRightsDeviationReportService);
        }

        /// <summary>
        /// Gets the subscription.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customerId">The customer identifier.</param>
        /// <returns>
        /// return subscription information
        /// </returns>
        public SubscriptionInformation GetSubscription(int companyId, string customerId)
        {
            return companyId > 0 && !string.IsNullOrWhiteSpace(customerId) ? _woltersKluwerSubscriptionDetailProvider.Provide(companyId, customerId) : null;
        }

        /// <summary>
        /// Logs the access code rights change.
        /// </summary>
        /// <param name="applicationUsageLog">The application usage log.</param>
        public void LogAccessCodeRightsChange(ApplicationUsageLog applicationUsageLog)
        {
            if (applicationUsageLog != null)
            {
                _logger.LogApplicationUsage(applicationUsageLog);
            }
        }
        
        /// <summary>
        /// Expires the access code caches.
        /// </summary>
        public void ExpireAccessCodeCaches()
        {
            _accessCodeCache.ExpireAllAccessCodeCaches();
            _accessCodeCache.ExpireAllAccessCodeSolrFilterCaches();
            _accessCodeCache.ExpireAllExcludedAccessCodeCaches();
            _accessCodeCache.ExpireExcludedSourcesSolrFilterCache();
        }

        /// <summary>
        /// Accesses the code cache for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void ExpireAccessCodeByCompany(int companyId)
        {
            _accessCodeCache.ExpireCompanyAccessCodeCache(companyId);
            _accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(companyId);
            _accessCodeCache.ExpireCompanyExcludedAccessCodeCache(companyId);
        }

        #endregion

    }
}
