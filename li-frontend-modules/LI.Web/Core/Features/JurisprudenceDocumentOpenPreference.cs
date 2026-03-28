using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Jurisprudence document open preference class
    /// </summary>
    /// <seealso cref="FeatureBase" />
    /// <seealso cref="IFeature" />
    public class JurisprudenceDocumentOpenPreference : FeatureBase, IFeature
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
            if (SessionManager.IsJurisprudenceDocumentOpenPreferenceEnabled.HasValue)
            {
                return SessionManager.IsJurisprudenceDocumentOpenPreferenceEnabled.Value;
            }
            SessionManager.IsJurisprudenceDocumentOpenPreferenceEnabled = IsEnable(FeatureCode.JurisprudenceDocumentOpenPreference);
            return SessionManager.IsJurisprudenceDocumentOpenPreferenceEnabled.Value;
        }

        #endregion
    }
}