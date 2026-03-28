namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for the application setting provider.
    /// </summary>
    public interface IApplicationSettingProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the application setting.
        /// </summary>
        /// <param name="key">Name of the key.</param>
        /// <returns>
        /// Returns value after passing the key
        /// </returns>
        string GetApplicationSetting(string key);
    }
}
