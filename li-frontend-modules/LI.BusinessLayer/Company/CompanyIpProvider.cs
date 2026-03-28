using AutoMapper;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company ip provider class
    /// </summary>
    public class CompanyIpProvider : BusinessBase, ICompanyIpProvider
    {
        #region Member variables

        /// <summary>
        /// The customer ip repository
        /// </summary>
        private readonly ICustomerIpRepository _customerIpRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyIpProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customerIpRepository">The customer ip repository.</param>
        public CompanyIpProvider(string subSiteCode, ICustomerIpRepository customerIpRepository)
        {
            _customerIpRepository = customerIpRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the company ips.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company ips
        /// </returns>
        public ICollection<CompanyIp> GetCompanyIps(int companyId)
        {
            ICollection<CompanyIp> customerIp = new List<CompanyIp>();
            if (companyId > 0)
            {
                var customerIps = _customerIpRepository.GetCustomerIp(companyId);
                if (customerIps != null)
                {
                    customerIp = Mapper.Map<ICollection<Data.Entity.CustomerIP>, ICollection<CompanyIp>>(customerIps);
                }
            }
            return customerIp;
        }
        #endregion
    }
}
