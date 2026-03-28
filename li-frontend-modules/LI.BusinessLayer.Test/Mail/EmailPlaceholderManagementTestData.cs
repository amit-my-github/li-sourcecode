using LI.Data.Entity.DTO;

namespace LI.BusinessLayer.Test.Mail
{
    /// <summary>
    /// Suggestions test data class.
    /// </summary>
    public static class EmailPlaceholderManagementTestData
    {
        #region Properties

        /// <summary>
        /// Gets the email placeholder data
        /// </summary>
        /// <value>
        /// The email placeholder data
        /// </value>
        public static EmailPlaceholderDTO Placeholder
        {
            get
            {
                var response = new EmailPlaceholderDTO
                    {
                        ID = 1,
                        Name = "New name",
                        Value = "<check>Test",
                        Description = "New Text"
                    };
                return response;
            }

        }
        #endregion
    }
}
