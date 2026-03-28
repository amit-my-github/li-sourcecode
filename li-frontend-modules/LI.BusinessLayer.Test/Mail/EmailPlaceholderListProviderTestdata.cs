using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// suggestions test data class
    /// </summary>
    public static class EmailPlaceholderListProviderTestData
    {
        #region Properties

        /// <summary>
        /// Get the email placeholder data
        /// </summary>
        /// <value>
        /// The email placeholder data.
        /// </value>
        public static List<EmailPlaceholderDTO> EmailPlaceholderData
        {
            get
            {
                return new List<EmailPlaceholderDTO>
                    {
                        new EmailPlaceholderDTO {ID = 1, Name = "SIGNATURE", Value = "Test Data", Description = "Check Test", SiteID = 1, CultureCode = CultureCode.DutchNetherlands},
                        new EmailPlaceholderDTO {ID = 2, Name = "Email_ADVERTISE", Value = "Check", Description = "Check Test1", SiteID = 2, CultureCode = CultureCode.DutchNetherlands},
                        new EmailPlaceholderDTO {ID = 4, Name = "LOGO", Value = "Test Data All", Description = "Check Test3", SiteID = 4, CultureCode = CultureCode.DutchNetherlands}
                    };
            }
        }

        /// <summary>
        /// Gets the empty email placeholder data.
        /// </summary>
        /// <value>
        /// The empty email placeholder data.
        /// </value>
        public static List<EmailPlaceholderDTO> EmptyEmailPlaceholder
        {
            get { return null; }
        }
        #endregion
    }
}
