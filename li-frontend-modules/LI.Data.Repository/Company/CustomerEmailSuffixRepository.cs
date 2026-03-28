using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer email suffix repository class.
    /// </summary>
    public class CustomerEmailSuffixRepository : RepositoryBase, ICustomerEmailSuffixRepository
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
                var customerEmailSuffixes = ctx.CustomerEmailSuffixes.Where(x => companyIds.Contains(x.CompID));
                foreach (var customerEmailSuffix in customerEmailSuffixes)
                {
                    ctx.CustomerEmailSuffixes.Remove(customerEmailSuffix);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var emailSuffix = ctx.CustomerEmailSuffixes.Where(item => item.CompID == companyId).ToList();
                if (emailSuffix.Count <= 0) return;
                foreach (var suffix in emailSuffix)
                {
                    ctx.CustomerEmailSuffixes.Remove(suffix);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the customer email.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns customer email suffix ids 
        /// </returns>
        public ICollection<CustomerEmailSuffix> GetCustomerEmailSuffixes(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerEmailSuffixes.Where(x => x.CompID == companyId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified customer email suffixes.
        /// </summary>
        /// <param name="customerEmailSuffixes">The customer email suffixes.</param>
        public void Add(ICollection<CustomerEmailSuffix> customerEmailSuffixes)
        {
            if (customerEmailSuffixes != null && customerEmailSuffixes.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var ssoData in from customerEmailSuffix in customerEmailSuffixes let ssoData = customerEmailSuffix where customerEmailSuffix.CompID > 0 select ssoData)
                    {
                        ctx.CustomerEmailSuffixes.Add(ssoData);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <returns>
        /// Returns maximum email suffix Id
        /// </returns>
        public int? GetMaximumId()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerEmailSuffixes.Select(x => x.ID).OrderByDescending(x => x).FirstOrDefault();
            }
        }

        /// <summary>
        /// Emails the suffix count.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns count of email suffix
        /// </returns>
        public int EmailSuffixCount(string emailSuffix, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerEmailSuffixes.Join(ctx.Companies, e => e.CompID, c => c.CompID, (e, c) => new { Email = e, Company = c }).Where(data => data.Email.EmailSuffix.Equals(emailSuffix) && !(data.Email.CompID.Equals(companyId)) && data.Company.MarkDeleted.Equals("N")).Select(a => a.Email.ID).Count();
            }
        }

        #endregion
    }
}
