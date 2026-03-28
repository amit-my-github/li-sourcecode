using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company detail class
    /// </summary>
    public class CompanyDetail : BusinessBase, ICompanyDetail
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The customer sso details repository
        /// </summary>
        private readonly ICustomerSsoDetailsRepository _customerSsoDetailsRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyDetail"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="customerSsoDetailsRepository">The customer sso details repository.</param>
        public CompanyDetail(string subSiteCode, ICompanyRepository companyRepository, ICustomerSsoDetailsRepository customerSsoDetailsRepository)
        {
            _companyRepository = companyRepository;
            _customerSsoDetailsRepository = customerSsoDetailsRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the color code for company theme.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Theme color code</returns>
        public string GetCompanyThemeColor(int companyId)
        {
            return _companyRepository.GetCompanyThemeColor(companyId, SubSiteCode);
        }

        /// <summary>
        /// Checks whether the company's sso is enabled.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoStatus">The sso status.</param>
        /// <returns>
        /// Returns true if users has sso as status
        /// </returns>
        public bool IsCustomerSsoEnabled(int companyId, string ssoStatus)
        {
            var customerSsoDetails = _customerSsoDetailsRepository.GetCustomerSsoDetails(companyId);
            return customerSsoDetails != null && !string.IsNullOrWhiteSpace(customerSsoDetails.SubscriptionType) && customerSsoDetails.SubscriptionType == SubscriptionTypeCode.Sso && customerSsoDetails.SSOStatus && !string.IsNullOrWhiteSpace(ssoStatus) && (ssoStatus == CompanySsoStatusCode.MigratedSso || ssoStatus == CompanySsoStatusCode.AutomaticSso);
        }

        /// <summary>
        /// Determines whether mail to company admins is enabled.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        public bool IsMailToCompanyAdminsRequired(int companyId)
        {
            return _companyRepository.IsMailToCompanyAdminsEnabled(companyId);
        }

        /// <summary>
        /// Gets the name of the comapny.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        public string GetCompanyName(int companyId)
        {
            return _companyRepository.GetCompanyNameById(companyId);
        }

        /// <summary>
        /// Gets the company contract details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company contract data
        /// </returns>
        public CompanyContractData GetCompanyContractDetails(int companyId)
        {
            var companyDetail = _companyRepository.GetCompanyContractDetail(companyId);
            var contractData = new CompanyContractData { StartDate = companyDetail.Contract_Start, EndDate = companyDetail.Contract_End };
            return contractData;
        }

        /// <summary>
        /// Gets the billing information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns billing information
        /// </returns>
        public BillingInformation GetBillingInformation(int companyId)
        {
            var billingInformation = new BillingInformation();
            var companyBillingInfo = _companyRepository.GetBillingInformation(companyId);
            if (companyBillingInfo != null)
            {
                billingInformation.Address = companyBillingInfo.InvoiceAddress;
                billingInformation.Postcode = companyBillingInfo.InvoicePostCode;
                billingInformation.City = companyBillingInfo.InvoiceCity;
                billingInformation.EmailAddress = companyBillingInfo.InvoiceEmailAddress;
            }
            return billingInformation;
        }

        /// <summary>
        /// Determines whether allow publisher to include book in academic bookshop for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if allow publisher to include book in academic bookshop; otherwise, false.
        /// </returns>
        public bool IsAllowPublisherToIncludeBookInAcademicBookshop(int companyId)
        {
            return _companyRepository.IsAllowPublisherToIncludeBookInAcademicBookshop(companyId);
        }

        #endregion
    }
}
