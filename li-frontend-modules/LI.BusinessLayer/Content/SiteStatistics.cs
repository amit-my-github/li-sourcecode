using LI.BusinessLayer.Cache;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Site Statistics class 
    /// </summary>
    public class SiteStatistics : BusinessBase, ISiteStatistics
    {
        #region Member variables

        /// <summary>
        /// The site statistics cache
        /// </summary>
        private readonly ISiteStatisticsCache _siteStatisticsCache;

        #endregion

        #region Constructors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SiteStatistics" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="siteStatisticsCache">The site statistics cache.</param>
        public SiteStatistics(string subSiteCode, ISiteStatisticsCache siteStatisticsCache)
        {
            _siteStatisticsCache = siteStatisticsCache;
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
            _siteStatisticsCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _siteStatisticsCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the name of the site stat by.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns site statistics
        /// </returns>
        public string GetSiteStatByName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                return _siteStatisticsCache.GetSiteStatisticsByName(name);
            }
            return string.Empty;
        }

        #endregion
    }
}