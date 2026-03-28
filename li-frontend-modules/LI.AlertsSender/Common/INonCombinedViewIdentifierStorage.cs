namespace LI.AlertsSender.Common
{
    /// <summary>
    /// Interface for the non combined view identifier storage.
    /// </summary>
    public interface INonCombinedViewIdentifierStorage
    {
        #region Methods

        /// <summary>
        /// Stores the view identifier.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        void StoreViewId(string key, string value);

        /// <summary>
        /// Retrives the view identifier.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        string GetViewId(string key);

        #endregion
    }
}