using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// In view label change class
    /// </summary>
    /// <seealso cref="FeatureBase" />
    /// <seealso cref="IFeature" />
    public class InViewLabelChange : FeatureBase, IFeature
    {
        #region Methods   

        /// <summary>
        /// Determines whether to apply InView label changes feature is enable or not.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if apply InView label changes feature is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsInViewLabelChangeFeatureEnabled.HasValue)
            {
                return SessionManager.IsInViewLabelChangeFeatureEnabled.Value;
            }
            SessionManager.IsInViewLabelChangeFeatureEnabled = IsEnable(FeatureCode.ApplyInViewLabelChanges);
            return SessionManager.IsInViewLabelChangeFeatureEnabled.Value;
        }

        #endregion
    }
}