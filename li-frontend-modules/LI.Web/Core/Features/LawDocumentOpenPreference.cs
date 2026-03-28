using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Law document open preference class
    /// </summary>
    public class LawDocumentOpenPreference : FeatureBase, IFeature
    {
        #region Methods   

        /// <summary>
        /// Determines whether this feature is enable or not.
        /// </summary>
        /// <returns>
        /// true if this instance is enable; otherwise, false.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsLawDocumentOpenPreferenceEnabled.HasValue)
            {
                return SessionManager.IsLawDocumentOpenPreferenceEnabled.Value;
            }
            SessionManager.IsLawDocumentOpenPreferenceEnabled = IsEnable(FeatureCode.LawDocumentOpenPreference);
            return SessionManager.IsLawDocumentOpenPreferenceEnabled.Value;
        }

        #endregion
    }
}