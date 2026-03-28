using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Citation Extraction class
    /// </summary>
    public class CitationExtraction : FeatureBase, IFeature
    {

        #region Methods   

        /// <summary>
        /// Determines whether this feature is enable or not.
        /// </summary>
        /// <returns>
        /// true instance indicate citation extractor is enable, otherwise not. 
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsEnableCitationExtraction.HasValue)
            {
                return SessionManager.IsEnableCitationExtraction.Value;
            }
            SessionManager.IsEnableCitationExtraction = IsEnable(FeatureCode.CitationExtraction);
            return SessionManager.IsEnableCitationExtraction.Value;
        }

        #endregion

    }
}