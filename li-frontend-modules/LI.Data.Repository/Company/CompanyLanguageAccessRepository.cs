using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Company language access repository class.
    /// </summary>
    public class CompanyLanguageAccessRepository : RepositoryBase, ICompanyLanguageAccessRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified company language accesses.
        /// </summary>
        /// <param name="companyLanguageAccesses">The company language accesses.</param>
        public void Add(ICollection<CompanyLanguageAccess> companyLanguageAccesses)
        {
            if (companyLanguageAccesses != null && companyLanguageAccesses.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var companyLanguageAccessItem in companyLanguageAccesses)
                    {
                        companyLanguageAccessItem.DateAdded = DateTime.Now;
                        ctx.CompanyLanguageAccesses.Add(companyLanguageAccessItem);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the company language accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company language accesses
        /// </returns>
        public ICollection<CompanyLanguageAccessDTO> GetCompanyLanguageAccesses(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyLanguageAccesses.Join(ctx.Languages, companyLanguageAccess => companyLanguageAccess.LanguageId, language => language.Id, (companyLanguageAccess, language) => new { CompanyLanguageAccess = companyLanguageAccess, Language = language })
                    .Where(x => x.CompanyLanguageAccess.CompanyId.Equals(companyId))
                    .Select(item => new CompanyLanguageAccessDTO { Id = item.CompanyLanguageAccess.Id, CompanyId = item.CompanyLanguageAccess.CompanyId, LanguageId = item.CompanyLanguageAccess.LanguageId, IsDefault = item.CompanyLanguageAccess.IsDefault, Name = item.Language.Name, CultureCode = item.Language.CultureCode}).ToList();
            }
        }

        /// <summary>
        /// Updates the specified company language accesses.
        /// </summary>
        /// <param name="companyLanguageAccesses">The company language accesses.</param>
        public void Update(ICollection<CompanyLanguageAccess> companyLanguageAccesses)
        {
            if (companyLanguageAccesses != null && companyLanguageAccesses.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var companyLanguageAccessItem in companyLanguageAccesses)
                    {
                        var data = ctx.CompanyLanguageAccesses.FirstOrDefault(item => item.CompanyId == companyLanguageAccessItem.CompanyId && item.LanguageId == companyLanguageAccessItem.LanguageId);
                        if (data != null)
                        {
                            data.IsDefault = companyLanguageAccessItem.IsDefault;
                            ctx.SaveChanges();
                        }
                        else
                        {
                            companyLanguageAccessItem.DateAdded = DateTime.Now;
                            ctx.CompanyLanguageAccesses.Add(companyLanguageAccessItem);
                            ctx.SaveChanges();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the specified company language accesses.
        /// </summary>
        /// <param name="companyLanguageAccesses">The company language accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        public void Delete(ICollection<CompanyLanguageAccess> companyLanguageAccesses, int companyId)
        {
            if (companyLanguageAccesses != null && companyLanguageAccesses.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var languageIds = companyLanguageAccesses.Select(item => item.LanguageId).ToList();
                    var companyLanguageAccess = ctx.CompanyLanguageAccesses.Where(item => item.CompanyId == companyId && !languageIds.Contains(item.LanguageId)).ToList();
                    if (companyLanguageAccess.Count > 0)
                    {
                        ctx.CompanyLanguageAccesses.RemoveRange(companyLanguageAccess);
                        ctx.SaveChanges();
                        UpdateUserPreferences(companyId, companyLanguageAccess);
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var companyLanguageAccesses = ctx.CompanyLanguageAccesses.Where(x => companyIds.Contains(x.CompanyId)).Select(x => x).ToList();
                    if (companyLanguageAccesses.Count > 0)
                    {
                        ctx.CompanyLanguageAccesses.RemoveRange(companyLanguageAccesses);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Updates the user preferences.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyLanguageAccess">The company language access.</param>
        private static void UpdateUserPreferences(int companyId, IEnumerable<CompanyLanguageAccess> companyLanguageAccess)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var removedLanguageIds = companyLanguageAccess.Select(x => x.LanguageId).ToList();
                var defaultLanguage = ctx.CompanyLanguageAccesses.Join(ctx.Languages, cla => cla.LanguageId, l => l.Id, (cla, l) => new {CompanyLanguageAccess = cla, Language = l})
                    .Where(x => x.CompanyLanguageAccess.CompanyId.Equals(companyId) && x.CompanyLanguageAccess.IsDefault).Select(y => y.Language.CultureCode).FirstOrDefault();
                var removedLanguageCodes = ctx.Languages.Where(item => removedLanguageIds.Contains(item.Id)).Select(y => y.CultureCode).ToList();
                var userPreferences = ctx.UserPreferences.Join(ctx.AppUsers, u => u.UserID, a => a.UserID, (u, a) => new {UserPreference = u, AppUser = a})
                    .Where(x => x.AppUser.CompID.Equals(companyId) && removedLanguageCodes.Contains(x.UserPreference.DefaultLanguage)).Select(y => y.UserPreference).ToList();
                if (userPreferences.Count > 0)
                {
                    foreach (var userPreference in userPreferences)
                    {
                        userPreference.DefaultLanguage = defaultLanguage;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the company default language.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company default language
        /// </returns>
        public string GetCompanyDefaultLanguage(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CompanyLanguageAccesses.Join(ctx.Languages, companyLanguageAccess => companyLanguageAccess.LanguageId, language => language.Id, (companyLanguageAccess, language) => new { CompanyLanguageAccess = companyLanguageAccess, Language = language })
                    .Where(x => x.CompanyLanguageAccess.CompanyId.Equals(companyId) && x.CompanyLanguageAccess.IsDefault)
                    .Select(item => item.Language.CultureCode).FirstOrDefault();
            }
        }

        #endregion
    }
}
