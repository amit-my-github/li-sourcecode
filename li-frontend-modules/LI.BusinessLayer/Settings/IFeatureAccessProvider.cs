namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for the feature access provider.
    /// </summary>
    public interface IFeatureAccessProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified feature is enable for specified user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// <c>true</c> if the specified feature is enable for specified user; otherwise, <c>false</c>.
        /// </returns>
        bool IsEnable(int userId, string featureCode);

        /// <summary>
        /// Determines whether feature is enable for all users.
        /// </summary>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        ///   <c>true</c> if feature is enable for all users; otherwise, <c>false</c>.
        /// </returns>
        bool IsFeatureEnableForAllUsers(string featureCode);

        #endregion
    }
}