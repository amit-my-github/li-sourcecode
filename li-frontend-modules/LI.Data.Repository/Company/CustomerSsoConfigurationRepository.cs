using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer SSO configuration repository class.
    /// </summary>
    public class CustomerSsoConfigurationRepository : RepositoryBase, ICustomerSsoConfigurationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the customer sso configuration data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return customer SSO configuration data.
        /// </returns>
        /// <value>
        /// The customer sso configuration data.
        /// </value>
        public CustomerSSOConfigurationDTO GetCustomerSsoConfigurations(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return  ctx.CustomerSSOConfigurations.Where(data => data.CompanyId.Equals(companyId))
                     .Select(x => new CustomerSSOConfigurationDTO
                     {
                        Id = x.Id,
                        FunctionalPersonName = x.FunctionalPersonName,
                        FunctionalPersonEmail = x.FunctionalPersonEmail,
                        FunctionalPersonTelephone = x.FunctionalPersonTelephone,
                        TechnicalPersonName = x.TechnicalPersonName,
                        TechnicalPersonEmail = x.TechnicalPersonEmail,
                        TechnicalPersonTelephone = x.TechnicalPersonTelephone,
                        Remarks = x.Remarks,
                        SetupId = x.SetupId,
                         CompanyId = x.CompanyId,
                     }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Edits the specified customer sso configuration.
        /// </summary>
        /// <param name="customerSsoConfiguration">The customer sso configuration.</param>
        public void Edit(CustomerSSOConfiguration customerSsoConfiguration)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (customerSsoConfiguration.CompanyId <= 0) return;
                var sso = ctx.CustomerSSOConfigurations.FirstOrDefault(s => s.CompanyId == customerSsoConfiguration.CompanyId);
                if (sso == null) return;
                sso.FunctionalPersonName = customerSsoConfiguration.FunctionalPersonName;
                sso.FunctionalPersonEmail = customerSsoConfiguration.FunctionalPersonEmail;
                sso.FunctionalPersonTelephone = customerSsoConfiguration.FunctionalPersonTelephone;
                sso.TechnicalPersonName = customerSsoConfiguration.TechnicalPersonName;
                sso.TechnicalPersonEmail = customerSsoConfiguration.TechnicalPersonEmail;
                sso.TechnicalPersonTelephone = customerSsoConfiguration.TechnicalPersonTelephone;
                sso.Remarks = customerSsoConfiguration.Remarks;
                sso.SetupId  = customerSsoConfiguration.SetupId;
                sso.DateModified = DateTime.Now;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the specified customer sso configuration.
        /// </summary>
        /// <param name="customerSsoConfiguration">The customer sso configuration.</param>
        public void Add(CustomerSSOConfiguration customerSsoConfiguration)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                customerSsoConfiguration.DateCreated = DateTime.Now;
                ctx.CustomerSSOConfigurations.Add(customerSsoConfiguration);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCustomerSsoSetupByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryCustomerSsoSetup = "DELETE FROM CustomerSSOSetup where id in (select SetupId from CustomerSSOConfiguration where companyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryCustomerSsoSetup, param));
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM CustomerSSOConfiguration WHERE CompanyId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
