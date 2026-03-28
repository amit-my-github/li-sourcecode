namespace LI.Web.Core.Features
{
    /// <summary>
    /// Interface for the feature.
    /// </summary>
    public interface IFeature
    {
        #region Methods

        /// <summary>
        /// Determines whether this feature is enable or not.
        /// </summary>
        /// <returns>
        /// <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </returns>
        bool IsEnable();

        #endregion
    }
}