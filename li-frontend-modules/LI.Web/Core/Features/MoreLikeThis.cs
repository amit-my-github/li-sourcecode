using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// This is feature class of more like this.
    /// </summary>
    /// <seealso cref="FeatureBase" />
    /// <seealso cref="IFeature" />
    public class MoreLikeThis : FeatureBase, IFeature
    {
        #region Methods

        /// <summary>
        /// Determines whether more like this feature is enable or not.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if more like this instance is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsEnableMoreLikeThis.HasValue)
            {
                return SessionManager.IsEnableMoreLikeThis.Value;
            }
            SessionManager.IsEnableMoreLikeThis = IsEnable(FeatureCode.MoreLikeThis);
            return SessionManager.IsEnableMoreLikeThis.Value;
        }

        #endregion
    }
}