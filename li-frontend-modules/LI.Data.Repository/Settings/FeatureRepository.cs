using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Features setting repository class
    /// </summary>
    public class FeatureRepository : RepositoryBase, IFeatureRepository
    {
        #region Methods

        /// <summary>
        /// List of Features.
        /// </summary>
        /// <returns>Returns the list of Features</returns>
        public ICollection<Feature> GetFeatures()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Features.OrderBy(x => x.Name).ToList();
            }
        }

        /// <summary>
        /// Saves the specified feature access.
        /// </summary>
        /// <param name="feature">The feature.</param>
        public void SaveFeatureAccess(Feature feature)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var ctxData = ctx.Features.FirstOrDefault(m => m.Id == feature.Id);
                if (ctxData != null)
                {
                    ctxData.Name = feature.Name;
                    ctxData.IsEnabled = feature.IsEnabled;
                    ctxData.Remarks = feature.Remarks;
                    ctxData.DateModified = feature.DateModified;
                    ctxData.ModifiedBy = feature.ModifiedBy;
                    ctxData.ActivateForAllUsers = feature.ActivateForAllUsers;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the feature by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns Feature details
        /// </returns>
        public Feature GetFeatureByCode(string code)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Features.FirstOrDefault(feature => feature.Code == code && feature.IsEnabled);
            }
        }

        /// <summary>
        /// Determines whether feature is enable for all users.
        /// </summary>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        ///   <c>true</c> if feature is enable for all users; otherwise, <c>false</c>.
        /// </returns>
        public bool IsFeatureEnableForAllUsers(string featureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Features.Where(feature => feature.Code == featureCode && feature.IsEnabled).Select(feature => feature.ActivateForAllUsers).FirstOrDefault();
            }
        }

        #endregion
    }
}