using LI.Core.Common.Constants;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Annotation access code provider class
    /// </summary>
    public static class AnnotationAccessCodeProvider
    {
        #region Methods

        /// <summary>
        /// get annotation access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns annotation access code.
        /// </returns>
        public static string GetAccessCode(int companyId, int userId, string subSiteCode)
        {
            var accessCode = Configuration.ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AccessCodeTemplateAnnotation, subSiteCode);
            if (!string.IsNullOrWhiteSpace(accessCode))
            {
                accessCode = Regex.Replace(accessCode, @"\{0\}", companyId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                accessCode = Regex.Replace(accessCode, @"\{1\}", userId.ToString(CultureInfo.InvariantCulture), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            return accessCode;
        }

        #endregion
    }
}
