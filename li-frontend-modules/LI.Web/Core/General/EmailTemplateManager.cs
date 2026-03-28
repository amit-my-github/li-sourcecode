using System.Collections.Generic;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Email template manager class
    /// </summary>
    public static class EmailTemplateManager
    {
      
        #region Properties

        /// <summary>
        /// Gets the global placeholder.
        /// </summary>
        /// <value>
        /// The global placeholder.
        /// </value>
        public static Dictionary<string, string> GlobalPlaceholder
        {
            get
            {
                var globalPlaceholder = new Dictionary<string, string>
                {
                    {
                        LI.Core.Common.Constants.Placeholder.GlobalBasicImagePath, WebsiteUrlManager.CommonImagePath
                    },
                    {
                        LI.Core.Common.Constants.Placeholder.GlobalLoggedInUserEmail,
                        SessionManager.UserEmailAddress ?? string.Empty
                    },
                    {
                        LI.Core.Common.Constants.Placeholder.GlobalLoggedInUserName,
                        SessionManager.UserFullName ?? string.Empty
                    },
                    {
                        LI.Core.Common.Constants.Placeholder.GlobalLoggedInUserCompanyName,
                        SessionManager.CompanyName ?? string.Empty
                    }
                };
                return globalPlaceholder;
            }
        }

        #endregion
    }
}