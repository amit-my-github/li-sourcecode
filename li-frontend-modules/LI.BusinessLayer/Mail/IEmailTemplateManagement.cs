using LI.Model.BusinessModel.Mail;
namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Inteface for email template management class.
    /// </summary>
    public interface IEmailTemplateManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns email template based on identifier.</returns>
        EmailTemplate GetEmailTemplate(int id);

        /// <summary>
        /// Processes the email template.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the email template process.</returns>
        string ProcessEmailTemplate(int id);

        #endregion
    }
}
