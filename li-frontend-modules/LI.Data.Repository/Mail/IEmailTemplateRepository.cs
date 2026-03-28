using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Mail
{
    /// <summary>
    /// Interface for the email template repository.
    /// </summary>
    public interface IEmailTemplateRepository
    {
        #region Methods

        /// <summary>
        /// Gets the templates.
        /// </summary>
        /// <returns>
        /// Returns templates
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<EmailTemplateDTO> GetTemplates();

        /// <summary>
        /// Gets the email templates.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email templates.
        /// </returns>
        List<EmailTemplateDTO> GetEmailTemplates(int startOffset, int pageSize, string cultureCode, string searchText);

        /// <summary>
        /// Gets the email templates total count.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email templates total count.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetEmailTemplateCount(string cultureCode, string searchText);

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the email template data based on identifier.
        /// </returns>
        EmailTemplateDTO GetEmailTemplate(int id);


        /// <summary>
        /// Determines whether the specified email template is exist.
        /// </summary>
        /// <param name="emailTemplate">The email template.</param>
        /// <returns>Returns true if exist; otherwise false.</returns>
        bool IsEmailTemplateExist(Entity.EmailTemplate emailTemplate);

        #endregion
    }
}