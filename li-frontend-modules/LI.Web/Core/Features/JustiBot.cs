using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Justi bot class
    /// </summary>
    /// <seealso cref="FeatureBase" />
    /// <seealso cref="IFeature" />
    public class JustiBot : FeatureBase, IFeature
    {
        #region Methods

        /// <summary>
        /// Determines whether justi bot feature is enable or not.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if justi bot feature is enable; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable()
        {
            if (SessionManager.IsEnableJustiBot.HasValue)
            {
                return SessionManager.IsEnableJustiBot.Value;
            }
            SessionManager.IsEnableJustiBot = IsEnable(FeatureCode.JustiBot);
            return SessionManager.IsEnableJustiBot.Value;
        }

        #endregion
    }
}