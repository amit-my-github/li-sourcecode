using LI.Model.BusinessModel.Mail;
namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Interface of email placeholder management
    /// </summary>
    public interface IEmailPlaceholderManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the fixed email placeholder.
        /// </summary>
        /// <param name="placeholder">The email placeholder.</param>
        /// <returns>Returns the status of operation.</returns>
        string SaveFixedEmailPlaceholder(EmailPlaceholder placeholder);

        /// <summary>
        /// Gets the email placeholder data based on identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the email placeholder data.</returns>
        EmailPlaceholder GetEmailPlaceholder(int id);

        #endregion
    }
}
