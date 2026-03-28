using LI.Model.BusinessModel.Mail;

namespace LI.ServiceProxy.Mail
{
    /// <summary>
    /// The email template management service proxy interface.
    /// </summary>
    public interface IEmailTemplateManagementServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the email template list response.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email template list response.
        /// </returns>
        EmailTemplateListResponse GetEmailTemplates(int startOffset, string cultureCode, string searchText);

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the email template data based on identifier.
        /// </returns>
        EmailTemplate GetEmailTemplate(int id);


        /// <summary>
        /// Processes the email template.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the email template process.</returns>
        string ProcessEmailTemplate(int id);
    }
}
