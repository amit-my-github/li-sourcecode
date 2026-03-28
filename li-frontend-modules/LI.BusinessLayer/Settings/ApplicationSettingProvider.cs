using LI.BusinessLayer.Cache;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Application setting provider class
    /// </summary>
    public class ApplicationSettingProvider : BusinessBase, IApplicationSettingProvider
    {
        #region Member variables

        /// <summary>
        /// The application setting cache
        /// </summary>
        private readonly IApplicationSettingCache _applicationSettingCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationSettingProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="applicationSettingCache">The application setting cache.</param>
        public ApplicationSettingProvider(string subSiteCode, IApplicationSettingCache applicationSettingCache)
        {
            _applicationSettingCache = applicationSettingCache;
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
            _applicationSettingCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _applicationSettingCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the application setting.
        /// </summary>
        /// <param name="key">Name of the key.</param>
        /// <returns>
        /// Returns value after passing the key
        /// </returns>
        public string GetApplicationSetting(string key)
        {
            var applicationSettingValue = _applicationSettingCache.GetApplicationSetting(key);
            return !string.IsNullOrWhiteSpace(applicationSettingValue) ? applicationSettingValue : string.Empty;
        }

        #endregion
    }
}
