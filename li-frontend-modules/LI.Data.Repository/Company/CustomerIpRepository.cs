using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer IP repository class.
    /// </summary>
    public class CustomerIpRepository : RepositoryBase, ICustomerIpRepository
    {

        #region Methods

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var customerIps = ctx.CustomerIPs.Where(x => companyIds.Contains(x.CompID));
                    foreach (var customerIp in customerIps)
                    {
                        ctx.CustomerIPs.Remove(customerIp);
                    }
                    ctx.SaveChanges();
                }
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
                var customerIp = ctx.CustomerIPs.Where(item => item.CompID == companyId).ToList();
                if (customerIp.Count <= 0) return;
                foreach (var suffix in customerIp)
                {
                    ctx.CustomerIPs.Remove(suffix);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the customer ip.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Customer ip
        /// </returns>
        public ICollection<CustomerIP> GetCustomerIp(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerIPs.Where(x => x.CompID == companyId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified customer ips.
        /// </summary>
        /// <param name="customerIps">The customer ips.</param>
        public void Add(ICollection<CustomerIP> customerIps)
        {
            if (customerIps != null && customerIps.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var ipAddressData in from customerIp in customerIps let ipAddressData = customerIp where customerIp.CompID > 0 select ipAddressData)
                    {
                        ctx.CustomerIPs.Add(ipAddressData);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Customers the ip count.
        /// </summary>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns count of existing ip address
        /// </returns>
        public int CustomerIpCount(string ipAddress, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerIPs.Join(ctx.Companies, i => i.CompID, c => c.CompID, (i, c) => new { Ip = i, Company = c }).Where(data => data.Ip.IPAddress.Equals(ipAddress) && !data.Ip.CompID.Equals(companyId) && data.Company.MarkDeleted.Equals("N")).Select(a => a.Ip.ID).Count();
            }
        }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <returns>
        /// Returns maximum ip address Id 
        /// </returns>
        public int? GetMaximumId()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.CustomerIPs.Select(x => x.ID).OrderByDescending(x => x).FirstOrDefault();
            }
        }

        #endregion

    }
}
