using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Mail
{
    /// <summary>
    /// Email placeholder repository class
    /// </summary>
    public class EmailPlaceholderRepository : RepositoryBase, IEmailPlaceholderRepository
    {
        #region Methods

        /// <summary>
        /// Gets the placeholders.
        /// </summary>
        /// <returns>
        /// Returns placeholders
        /// </returns>
        public ICollection<EmailPlaceholderDTO> GetPlaceholders()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.EmailPlaceholders.Select(t => new EmailPlaceholderDTO
                {
                    ID = t.ID,
                    Name = t.Name,
                    Value = t.Value,
                    SiteID = t.SiteID,
                    Type = t.Type,
                    CultureCode = t.CultureCode
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the fixed placeholder.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns list of fixed placeholder
        /// </returns>
        public List<EmailPlaceholderDTO> GetFixedPlaceholder(int siteId, string cultureCode)
        {
            List<EmailPlaceholderDTO> placeHolder;
            List<EmailPlaceholderDTO> placeHolderFinal;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                placeHolder = (from t in ctx.EmailPlaceholders
                               where t.Type.Equals(Core.Common.Constants.EmailPlaceholderType.Fixed) && (t.SiteID.Equals(null) || t.SiteID == siteId) && t.CultureCode == cultureCode
                               select new EmailPlaceholderDTO
                               {
                                   Name = t.Name,
                                   Value = t.Value,
                                   SiteID = t.SiteID,
                                   CultureCode = t.CultureCode
                               }).ToList();
            }
            if (placeHolder.Count > 0)
            {
                var placeHolderKey = placeHolder.Where(c => !c.SiteID.Equals(null)).Select(c => c.Name).Distinct().ToList();
                placeHolderFinal = placeHolderKey.Count > 0 ? placeHolder.Where(c => !placeHolderKey.Contains(c.Name) || (placeHolderKey.Contains(c.Name) && c.SiteID.HasValue)).Select(c => c).ToList() : placeHolder;
            }
            else
            {
                placeHolderFinal = placeHolder;
            }
            return placeHolderFinal;
        }

        /// <summary>
        /// Gets the fixed email placeholder list.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed email placeholder list.
        /// </returns>
        public List<EmailPlaceholderDTO> GetFixedEmailPlaceholders(int startOffset, int pageSize, int? subSiteId, string cultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.EmailPlaceholders.Where(item => item.Type == Core.Common.Constants.EmailPlaceholderType.Fixed && item.CultureCode == cultureCode);
                query = subSiteId.HasValue ? query.Where(item => item.SiteID == subSiteId.Value) : query.Where(item => item.SiteID.Equals(null));
                return query.Select(item => new EmailPlaceholderDTO { ID = item.ID, Value = item.Value, Description = item.Description, Name = item.Name, SiteID = item.SiteID, CultureCode = item.CultureCode }).OrderBy(m => m.Name).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the fix email placeholder count.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns fixed email placeholder count.
        /// </returns>
        public int GetFixedEmailPlaceholderCount(int? subSiteId, string cultureCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.EmailPlaceholders.Where(item => item.Type == Core.Common.Constants.EmailPlaceholderType.Fixed && item.CultureCode == cultureCode);
                query = subSiteId.HasValue ? query.Where(item => item.SiteID == subSiteId.Value) : query.Where(item => item.SiteID.Equals(null));
                return query.Count();
            }
        }

        /// <summary>
        /// Determines whether the specified email placeholder is exist.
        /// </summary>
        /// <param name="placeholder">The email placeholder data.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        public bool IsPlaceholderExist(Entity.EmailPlaceholder placeholder)
        {
            var returnValue = false;
            if (placeholder != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var emailPlaceholder = ctx.EmailPlaceholders.Where(c => c.Name == placeholder.Name.Trim() && c.Type == Core.Common.Constants.EmailPlaceholderType.Fixed && c.CultureCode == placeholder.CultureCode);
                    if (placeholder.SiteID.HasValue)
                    {
                        emailPlaceholder = placeholder.SiteID > 0 ? emailPlaceholder.Where(a => a.SiteID == placeholder.SiteID) : emailPlaceholder.Where(a => a.Equals(null));
                    }
                    else
                    {
                        emailPlaceholder = emailPlaceholder.Where(a => a.SiteID == null);
                    }
                    if (placeholder.ID > 0)
                    {
                        emailPlaceholder = emailPlaceholder.Where(a => a.ID != placeholder.ID);
                    }
                    var count = emailPlaceholder.Select(a => a.ID).Count();
                    returnValue = count > 0;
                }
            }
            return returnValue;
        }

        /// <summary>
        /// Gets the email placeholder data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns email placeholder data based on identifier.
        /// </returns>
        public EmailPlaceholderDTO GetEmailPlaceholder(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.EmailPlaceholders.Where(item => item.ID == id).Select(item => new EmailPlaceholderDTO { ID = item.ID, Value = item.Value, Description = item.Description, Name = item.Name, SiteID = item.SiteID, CultureCode = item.CultureCode }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Saves the fixed email placeholder.
        /// </summary>
        /// <param name="placeholder">The email placeholder data.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        public bool SaveFixedEmailPlaceholder(Entity.EmailPlaceholder placeholder)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (placeholder.ID > 0)
                {
                    var placeholderRecord = ctx.EmailPlaceholders.FirstOrDefault(m => m.ID == placeholder.ID);
                    if (placeholderRecord != null)
                    {
                        placeholderRecord.Name = placeholder.Name;
                        placeholderRecord.Value = placeholder.Value;
                        placeholderRecord.Description = placeholder.Description;
                        placeholderRecord.SiteID = placeholder.SiteID;
                        placeholderRecord.CultureCode = placeholder.CultureCode;
                        ctx.SaveChanges();
                        return true;
                    }
                }
            }
            return false;
        }

        #endregion
    }
}