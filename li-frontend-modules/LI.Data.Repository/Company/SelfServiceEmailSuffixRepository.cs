using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Self service email suffix repository class.
    /// </summary>
    public class SelfServiceEmailSuffixRepository : RepositoryBase, ISelfServiceEmailSuffixRepository
    {
        #region Methods

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var selfServiceEmailSuffixes = ctx.SelfServiceEmailSuffixes.Where(x => companyIds.Contains(x.CompID));
                foreach (var selfServiceEmailSuffix in selfServiceEmailSuffixes)
                {
                    ctx.SelfServiceEmailSuffixes.Remove(selfServiceEmailSuffix);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the email suffixes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns self service emails suffix data.
        /// </returns>
        public List<string> GetEmailSuffixes(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SelfServiceEmailSuffixes.Where(c => c.CompID == companyId).Select(c => c.EmailSuffix).ToList();
            }
        }

        /// <summary>
        /// Gets the email suffixes detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns email suffixes detail.</returns>
        public List<SelfServiceEmailSuffixDTO> GetEmailSuffixesDetail(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SelfServiceEmailSuffixes.Where(c => c.CompID == companyId).Select(c => new SelfServiceEmailSuffixDTO
                {
                    EmailSuffix = c.EmailSuffix,
                    CompID = c.CompID,
                    ID = c.ID
                }).ToList();
            }
        }

        /// <summary>
        /// Adds the email suffix.
        /// </summary>
        /// <param name="selfServiceEmailSuffixes">The self service email suffixes.</param>
        public void AddEmailSuffix(List<Entity.SelfServiceEmailSuffix> selfServiceEmailSuffixes)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var selfServiceEmailSuffix in selfServiceEmailSuffixes)
                {
                    ctx.SelfServiceEmailSuffixes.Add(selfServiceEmailSuffix);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the email suffix by identifier.
        /// </summary>
        /// <param name="ids">The ids.</param>
        public void DeleteEmailSuffixById(List<int> ids)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var selfServiceEmailSuffixes = ctx.SelfServiceEmailSuffixes.Where(x => ids.Contains(x.ID));
                foreach (var selfServiceEmailSuffix in selfServiceEmailSuffixes)
                {
                    ctx.SelfServiceEmailSuffixes.Remove(selfServiceEmailSuffix);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether is exist email suffix exist the specified self service email suffixes.
        /// </summary>
        /// <param name="selfServiceEmailSuffixes">The self service email suffixes.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if email suffix exist else return false.
        /// </returns>
        public bool IsExistEmailSuffixExist(List<string> selfServiceEmailSuffixes, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SelfServiceEmailSuffixes.Count(c => c.CompID != companyId && selfServiceEmailSuffixes.Contains(c.EmailSuffix)) > 0;
            }
        }

        /// <summary>
        /// Domains the name exist.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <returns>
        /// Returns Company DTO
        /// </returns>
        public CompanyDTO DomainNameExist(string emailSuffix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SelfServiceEmailSuffixes.Join(ctx.Companies, company => company.CompID, selfService => selfService.CompID, (selfServie, company) => new { Company = company, SelfService = selfServie }).Where(p => p.SelfService.EmailSuffix == emailSuffix && p.Company.MarkDeleted != "Y" && p.Company.AllowSelfService.Value).Select(q => new CompanyDTO() {CompID = q.Company.CompID, Contract_Start = q.Company.Contract_Start, Contract_End = q.Company.Contract_End}).FirstOrDefault();
            }
        }

        #endregion
    }
}
