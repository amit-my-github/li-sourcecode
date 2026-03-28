using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Mail
{
    /// <summary>
    /// Email template repository class
    /// </summary>
    public class EmailTemplateRepository : RepositoryBase, IEmailTemplateRepository
    {
        #region Methods

        /// <summary>
        /// Gets the templates.
        /// </summary>
        /// <returns>
        /// Returns templates
        /// </returns>
        public ICollection<EmailTemplateDTO> GetTemplates()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.EmailTemplates.Select(t => new EmailTemplateDTO
                {
                    ID = t.ID,
                    Name = t.Name,
                    Value = t.Value,
                    Subject = t.Subject,
                    CultureCode = t.CultureCode
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the email templates
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">The page size.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email templates.
        /// </returns>
        public List<EmailTemplateDTO> GetEmailTemplates(int startOffset, int pageSize, string cultureCode, string searchText)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var emailTemplateListQuery = ctx.EmailTemplates.Where(item => item.CultureCode == cultureCode);
                if (searchText != null)
                {
                    emailTemplateListQuery = emailTemplateListQuery.Where(item => item.Name.Contains(searchText) || item.Description.Contains(searchText) || item.Subject.Contains(searchText));
                }
                var emailTemplateList = emailTemplateListQuery.Select(item => new EmailTemplateDTO { ID = item.ID, Name = item.Name, Description = item.Description, Subject = item.Subject, CultureCode = item.CultureCode }).OrderBy(m => m.Name).Skip(startOffset).Take(pageSize).ToList();
                return emailTemplateList;
            }
        }

        /// <summary>
        /// Gets the email templates total count.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the email templates total count.
        /// </returns>
        public int GetEmailTemplateCount(string cultureCode, string searchText)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return !string.IsNullOrWhiteSpace(searchText)
                    ? ctx.EmailTemplates.Count(item => item.CultureCode == cultureCode && (item.Name.Contains(searchText) || item.Subject.Contains(searchText) || item.Description.Contains(searchText)))
                    : ctx.EmailTemplates.Count(item => item.CultureCode == cultureCode);

            }
        }

        /// <summary>
        /// Gets the email template data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the email template data based on identifier.
        /// </returns>
        public EmailTemplateDTO GetEmailTemplate(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.EmailTemplates.Where(item => item.ID == id).Select(item => new EmailTemplateDTO { ID = item.ID, Name = item.Name, Value = item.Value, Description = item.Description, Subject = item.Subject, CultureCode = item.CultureCode }).FirstOrDefault();
            }
        }


        /// <summary>
        /// Determines whether the specified email template is exist.
        /// </summary>
        /// <param name="emailTemplate">The email template.</param>
        /// <returns>Returns true if exist; otherwise false.</returns>
        public bool IsEmailTemplateExist(Entity.EmailTemplate emailTemplate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.EmailTemplates.Any(e => e.ID != emailTemplate.ID && e.Name == emailTemplate.Name.Trim() && e.CultureCode == emailTemplate.CultureCode);
            }
        }

        #endregion
    }
}