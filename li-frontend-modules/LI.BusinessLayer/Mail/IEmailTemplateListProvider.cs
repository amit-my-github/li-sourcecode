using LI.Model.BusinessModel.Mail;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Interface for the email template list provider.
    /// </summary>
    public interface IEmailTemplateListProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the email templates.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email templates list response.
        /// </returns>
        EmailTemplateListResponse GetEmailTemplates(int startOffset, string cultureCode, string searchText);

        #endregion

    }
}
