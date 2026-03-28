using AutoMapper;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company email provider class
    /// </summary>
    public class CompanyEmailSuffixProvider : BusinessBase, ICompanyEmailSuffixProvider
    {
        #region Member variables

        /// <summary>
        /// The customer email suffix repository
        /// </summary>
        private readonly ICustomerEmailSuffixRepository _customerEmailSuffixRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyEmailSuffixProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="customerEmailSuffixRepository">The customer email suffix repository.</param>
        public CompanyEmailSuffixProvider(string subSiteCode, ICustomerEmailSuffixRepository customerEmailSuffixRepository)
        {
            _customerEmailSuffixRepository = customerEmailSuffixRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the company email suffixes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company email suffixes.
        /// </returns>
        public ICollection<CompanyEmailSuffix> GetCompanyEmailSuffixes(int companyId)
        {
            ICollection<CompanyEmailSuffix> customerEmailSuffix = new List<CompanyEmailSuffix>();
            if (companyId > 0)
            {
                var customerEmailSuffixes = _customerEmailSuffixRepository.GetCustomerEmailSuffixes(companyId);
                if (customerEmailSuffixes != null)
                {
                    customerEmailSuffix = Mapper.Map<ICollection<Data.Entity.CustomerEmailSuffix>, ICollection<CompanyEmailSuffix>>(customerEmailSuffixes);
                }
            }
            return customerEmailSuffix;
        }

        #endregion
    }
}
