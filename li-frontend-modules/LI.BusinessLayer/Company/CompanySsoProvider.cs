using AutoMapper;
using LI.Data.Repository.Company;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company sso provider class
    /// </summary>
    public class CompanySsoProvider : BusinessBase, ICompanySsoProvider
    {
        #region Member variables

        /// <summary>
        /// The company unit of work
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The company sso unit of work
        /// </summary>
        private readonly ICompanySsoUnitOfWork _companySsoUnitOfWork;

        /// <summary>
        /// The Company email suffix provider
        /// </summary>
        private readonly ICompanyEmailSuffixProvider _customerEmailSuffixProvider;

        /// <summary>
        /// The Company ip provider
        /// </summary>
        private readonly ICompanyIpProvider _customerIpProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanySsoProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company unit of work.</param>
        /// <param name="companySsoUnitOfWork">The company sso unit of work.</param>
        /// <param name="companyEmailSuffixProvider">The customer email suffix provider.</param>
        /// <param name="companyIpProvider">The customer ip provider.</param>
        public CompanySsoProvider(string subSiteCode, ICompanyRepository companyRepository, ICompanySsoUnitOfWork companySsoUnitOfWork, ICompanyEmailSuffixProvider companyEmailSuffixProvider, ICompanyIpProvider companyIpProvider)
        {
            _companyRepository = companyRepository;
            _companySsoUnitOfWork = companySsoUnitOfWork;
            _customerEmailSuffixProvider = companyEmailSuffixProvider;
            _customerIpProvider = companyIpProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _customerIpProvider.SubSiteCode = subSiteCode;
            _customerEmailSuffixProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customerIpProvider.UiCultureCode = uiCultureCode;
            _customerEmailSuffixProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the company sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company sso
        /// </returns>
        public CompanySso GetCompanySso(int companyId)
        {
            CompanySso customerSso = null;
            if (companyId > 0)
            {
                customerSso = new CompanySso();
                var customerSsoDetail = _companySsoUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyId);
                if (customerSsoDetail != null)
                {
                    customerSso = Mapper.Map<CustomerSSODetailDTO, CompanySso>(customerSsoDetail);
                    customerSso.CompanyEmailSuffixes = _customerEmailSuffixProvider.GetCompanyEmailSuffixes(companyId);
                    customerSso.CompanyIps = _customerIpProvider.GetCompanyIps(companyId);
                }
                var customerSsoConfiguration = _companySsoUnitOfWork.CustomerSsoConfigurationRepository.GetCustomerSsoConfigurations(companyId);
                if (customerSsoConfiguration != null)
                {
                    customerSso.CustomerSsoConfiguration = Mapper.Map<CustomerSSOConfigurationDTO, CustomerSsoConfiguration>(customerSsoConfiguration);
                }
                else
                {
                    var companyDetails = _companyRepository.GetCompanyData(companyId);
                    if (companyDetails != null)
                    {
                        customerSso.CustomerSsoConfiguration = new CustomerSsoConfiguration()
                        {
                            FunctionalPersonEmail = companyDetails.PriContPerEmailAdd,
                            FunctionalPersonName =  companyDetails.ConPerName,
                            FunctionalPersonTelephone = companyDetails.PhoneNo
                        };
                    }
                }
                if (customerSso.CustomerSsoConfiguration != null)
                    customerSso.CustomerSsoConfiguration.CustomerSsoSetups = _companySsoUnitOfWork.CustomerSsoSetupRepository.GetCustomerSsoSetups();
            }
            return customerSso;
        }

        #endregion
    }
}

