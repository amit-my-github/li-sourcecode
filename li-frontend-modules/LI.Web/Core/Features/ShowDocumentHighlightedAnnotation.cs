using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Show document highlight annotation class
    /// </summary>
    public class ShowDocumentHighlightedAnnotation : FeatureBase, IFeature
    {
        #region Method

        /// <summary>
        /// Determines whether this feature is enable or not.
        /// </summary>
        /// <returns>
        /// <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsShowDocumentHighlightedAnnotationFeatureEnabled.HasValue)
            {
                return SessionManager.IsShowDocumentHighlightedAnnotationFeatureEnabled.Value;
            }
            SessionManager.IsShowDocumentHighlightedAnnotationFeatureEnabled = IsEnable(FeatureCode.ShowDocumentHighlightedAnnotation);
            return SessionManager.IsShowDocumentHighlightedAnnotationFeatureEnabled.Value;
        }

        #endregion
    }
}