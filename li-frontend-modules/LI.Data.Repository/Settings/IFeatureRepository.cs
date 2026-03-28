using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Interface of Features setting repository
    /// </summary>
    public interface IFeatureRepository
    {
        #region Methods

        /// <summary>
        /// List of Features Access.
        /// </summary>
        /// <returns>Return the list of Features</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Feature> GetFeatures();

        /// <summary>
        /// Saves the specified feature access.
        /// </summary>
        /// <param name="feature">The feature.</param>
        void SaveFeatureAccess(Feature feature);

        /// <summary>
        /// Gets the feature by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns Feature details
        /// </returns>
        Feature GetFeatureByCode(string code);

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