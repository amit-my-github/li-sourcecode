using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{

    /// <summary>
    /// Enhanced jurisprudence viewer class
    /// </summary>
    /// <seealso cref="FeatureBase" />
    /// <seealso cref="IFeature" />
    public class EnhancedJurisprudenceViewer : FeatureBase, IFeature
    {
        #region Methods   

        /// <summary>
        /// Determines whether enhanced jurisprudence viewer feature is enable or not.
        /// </summary>
        /// <returns>
        /// <c>true</c> if enhanced jurisprudence viewer feature is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsEnhancedJurisprudenceViewerEnabled.HasValue)
            {
                return SessionManager.IsEnhancedJurisprudenceViewerEnabled.Value;
            }
            SessionManager.IsEnhancedJurisprudenceViewerEnabled = IsEnable(FeatureCode.EnhancedJurisprudenceViewer);
            return SessionManager.IsEnhancedJurisprudenceViewerEnabled.Value;
        }

        #endregion
    }
}