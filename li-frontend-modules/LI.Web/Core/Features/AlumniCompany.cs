using LI.Core.Common.Constants;
using LI.Web.Core.General;

namespace LI.Web.Core.Features
{
    /// <summary>
    /// Alumni company class
    /// </summary>
    /// <seealso cref="FeatureBase" />
    /// <seealso cref="IFeature" />
    public class AlumniCompany : FeatureBase, IFeature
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
            if (SessionManager.IsAlumniCompanyFeatureEnabled.HasValue)
            {
                return SessionManager.IsAlumniCompanyFeatureEnabled.Value;
            }
            SessionManager.IsAlumniCompanyFeatureEnabled = IsEnable(FeatureCode.AlumniCompany);
            return SessionManager.IsAlumniCompanyFeatureEnabled.Value;
        }

        #endregion
    }
}