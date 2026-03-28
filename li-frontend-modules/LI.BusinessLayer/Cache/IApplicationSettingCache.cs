namespace LI.BusinessLayer.Cache
{
    /// <summary>
    /// Interface for the application setting cache.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IApplicationSettingCache : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the application setting.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns application setting
        /// </returns>
        string GetApplicationSetting(string key);

        /// <summary>
        /// Expires cache.
        /// </summary>
        void Expire();

        #endregion
    }
}
