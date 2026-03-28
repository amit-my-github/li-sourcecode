using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Display in app message feature
    /// </summary>
    /// <seealso cref="FeatureBase" />
    /// <seealso cref="IFeature" />
    public class DisplayInAppMessage : FeatureBase, IFeature
    {
        #region Methods

        /// <summary>
        /// Determines whether new function menu design feature is enable or not.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if new function menu design feature is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsEnableDisplayInAppMessage.HasValue)
            {
                return SessionManager.IsEnableDisplayInAppMessage.Value;
            }
            SessionManager.IsEnableDisplayInAppMessage = IsEnable(FeatureCode.DisplayInAppMessage);
            return SessionManager.IsEnableDisplayInAppMessage.Value;
        }

        #endregion
    }
}