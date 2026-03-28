using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Mail
{
    /// <summary>
    /// Interface for the email placeholder repository.
    /// </summary>
    public interface IEmailPlaceholderRepository
    {
        #region Methods

        /// <summary>
        /// Gets the placeholders.
        /// </summary>
        /// <returns>
        /// Returns placeholders
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<EmailPlaceholderDTO> GetPlaceholders();

        /// <summary>
        /// Gets the fixed placeholder.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns list of fixed placeholder
        /// </returns>
        List<EmailPlaceholderDTO> GetFixedPlaceholder(int siteId, string cultureCode);

        /// <summary>
        /// Gets the fixed email placeholder.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns list of fixed email placeholder.
        /// </returns>
        List<EmailPlaceholderDTO> GetFixedEmailPlaceholders(int startOffset, int pageSize, int? subSiteId, string cultureCode);

        /// <summary>
        /// Gets the fix email placeholder count.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed email placeholder count.
        /// </returns>
        int GetFixedEmailPlaceholderCount(int? subSiteId, string cultureCode);

        /// <summary>
        /// Determines whether the specified email placeholder is exist.
        /// </summary>
        /// <param name="placeholder">The email placeholder data.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        bool IsPlaceholderExist(Entity.EmailPlaceholder placeholder);

        /// <summary>
        /// Gets the email placeholder data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns email placeholder data based on identifier.
        /// </returns>
        EmailPlaceholderDTO GetEmailPlaceholder(int id);

        /// <summary>
        /// Saves the fixed email placeholder.
        /// </summary>
        /// <param name="placeholder">The email placeholder data.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        bool SaveFixedEmailPlaceholder(Entity.EmailPlaceholder placeholder);

        #endregion
    }
}