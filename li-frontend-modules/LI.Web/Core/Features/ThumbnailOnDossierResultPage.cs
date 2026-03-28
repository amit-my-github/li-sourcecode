using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Thumbnail On Dossier Result Page Class
    /// </summary>
    public class ThumbnailOnDossierResultPage : FeatureBase, IFeature
    {

        #region Methods   

        /// <summary>
        /// Determines whether this feature is enable or not.
        /// </summary>
        /// <returns>
        /// <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsEnableThumbnailOnDossierResultPage.HasValue)
            {
                return SessionManager.IsEnableThumbnailOnDossierResultPage.Value;
            }
            SessionManager.IsEnableThumbnailOnDossierResultPage = IsEnable(FeatureCode.ThumbnailOnDossierResultPage);
            return SessionManager.IsEnableThumbnailOnDossierResultPage.Value;
        }

        #endregion

    }
}