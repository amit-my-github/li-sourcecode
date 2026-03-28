using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer SSO setup repository class.
    /// </summary>
    public class CustomerSsoSetupRepository : RepositoryBase, ICustomerSsoSetupRepository
    {
        #region Methods

        /// <summary>
        /// Gets the customer sso setups.
        /// </summary>
        /// <returns>
        /// Returns key value pair of id and customer sso setup name
        /// </returns>
        public IDictionary<long, string> GetCustomerSsoSetups()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerSSOSetups.OrderBy(p => p.Name).ToDictionary(key => key.Id, value => value.Name);
            }
        }

        #endregion
    }
}
