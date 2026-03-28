using LI.Data.Repository.Company;
using LI.Data.Entity;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Knowhow customer management class
    /// </summary>
    public class KnowhowCustomerManagement : BusinessBase, IKnowhowCustomerManagement
    {
        #region Member variables

        /// <summary>
        /// The knowhow customer repository
        /// </summary>
        private readonly IKnowhowCustomerRepository _knowhowCustomerRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowCustomerManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="knowhowCustomerRepository">The knowhow customer repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public KnowhowCustomerManagement(string subSiteCode, IKnowhowCustomerRepository knowhowCustomerRepository, ICompanyRepository companyRepository)
        {
            _knowhowCustomerRepository = knowhowCustomerRepository;
            _companyRepository = companyRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void Delete(int companyId)
        {
            _knowhowCustomerRepository.DeleteByCompanyId(companyId);
        }

        /// <summary>
        /// Parses the knowhow customer data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow customer data
        /// </returns>
        public KnowhowCustomerData GetKnowhowCustomerByCompanyId(int companyId)
        {
            var customerDetails = _knowhowCustomerRepository.GetDataByCompanyId(companyId);
            var isNewKnowhowCustomer = false;
            if (customerDetails == null)
            {
                customerDetails = _companyRepository.GetCompanyContactInformation(companyId);
                isNewKnowhowCustomer = true;
            }
            if (customerDetails != null)
            {
                return new KnowhowCustomerData
                {
                    Id = customerDetails.Id,
                    ContactPersonName = customerDetails.ContactPersonName,
                    ContactPersonTelephone = customerDetails.ContactPersonTelephone,
                    ContactPersonEmail = customerDetails.ContactPersonEmail,
                    TechnicalPersonEmail = customerDetails.TechnicalPersonEmail,
                    TechnicalPersonName = customerDetails.TechnicalPersonName,
                    TechnicalPersonTelephone = customerDetails.TechnicalPersonTelephone,
                    SyncProgramDownloadPath = customerDetails.SyncProgramDownloadPath,
                    IsNewKnowhowCustomer = isNewKnowhowCustomer
                };
            }
            return null;
        }

        /// <summary>
        /// Saves the knowhow customer.
        /// </summary>
        /// <param name="customerData">The customer data.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the knowhow customer id of saved customer
        /// </returns>
        public int Save(KnowhowCustomerData customerData, int companyId)
        {
            if (customerData != null)
            {
                var data = new KnowhowCustomer
                {
                    CompanyId = companyId,
                    ContactPersonName = customerData.ContactPersonName,
                    ContactPersonEmail = customerData.ContactPersonEmail,
                    ContactPersonTelephone = customerData.ContactPersonTelephone,
                    TechnicalPersonEmail = customerData.TechnicalPersonEmail,
                    TechnicalPersonName = customerData.TechnicalPersonName,
                    TechnicalPersonTelephone = customerData.TechnicalPersonTelephone,
                    SyncProgramDownloadPath = customerData.SyncProgramDownloadPath,
                    DateCreated = System.DateTime.Now
                };
                var knowhowCustomerId = _knowhowCustomerRepository.GetIdByCompanyId(companyId);
                knowhowCustomerId = knowhowCustomerId > 0 ? _knowhowCustomerRepository.Update(data) : _knowhowCustomerRepository.Add(data);
                return knowhowCustomerId;
            }
            return 0;
        }

        /// <summary>
        /// Check whether company exists or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if company exists otherwise false
        /// </returns>
        public bool IsCompanyExist(int companyId)
        {
            return _companyRepository.IsCompanyExist(companyId);
        }

        #endregion

    }
}