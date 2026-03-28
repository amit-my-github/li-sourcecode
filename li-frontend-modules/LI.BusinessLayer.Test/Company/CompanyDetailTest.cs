using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using CompanyDetail = LI.BusinessLayer.Company.CompanyDetail;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company detail test class
    /// </summary>
    [TestClass]
    public class CompanyDetailTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyDetail _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _target = new CompanyDetail("LI", _mockCompanyRepository.Object, _mockCustomerSsoDetailsRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test GetCompanyThemeColor with subsite
        /// Expectation: Returns company theme color for that subsite
        /// </summary>
        [TestMethod]
        public void GetCompanyThemeColorTest()
        {
            //Arrange 
            const string colorCode = "#000000";
            _mockCompanyRepository.Setup(x => x.GetCompanyThemeColor(It.IsAny<int>(), It.IsAny<string>())).Returns(colorCode);

            //Act
            var actual = _target.GetCompanyThemeColor(1);

            //Assert
            Assert.AreEqual(colorCode, actual);
        }

        /// <summary>
        /// Scenario: Request to check if sso is enabled for selected companyId
        /// Expectation: it should return true
        /// </summary>
        [TestMethod]
        public void IsCustomerSsoEnabledTest()
        {
            //Arrange 
            const int companyId = 1;
            const string ssoStatus = CompanySsoStatusCode.MigratedSso;
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetail);

            //Act
            var actual = _target.IsCustomerSsoEnabled(companyId, ssoStatus);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to check if sso is enabled for selected companyId
        /// Expectation: it should return false
        /// </summary>
        [TestMethod]
        public void IsCustomerSsoEnabledForFalseCaseTest()
        {
            //Arrange 
            const int companyId = 1;
            const string ssoStatus = CompanySsoStatusCode.Regular;
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetail);

            //Act
            var actual = _target.IsCustomerSsoEnabled(companyId, ssoStatus);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Request to check if mail to company admin is required for selected companyId
        /// Expectation: it should return true
        /// </summary>
        [TestMethod]
        public void IsMailtoCompanyAdminsRequiredTest()
        {
            //Arrange 
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsMailToCompanyAdminsRequired(companyId);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to check if mail to company admin is required for selected companyId
        /// Expectation: it should return false
        /// </summary>
        [TestMethod]
        public void IsMailtoCompanyAdminsRequiredForFalseCaseTest()
        {
            //Arrange 
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsMailToCompanyAdminsRequired(companyId);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Request to company name by company id
        /// Expectation: it should return company name of given company id
        /// </summary>
        [TestMethod]
        public void GetCompanyNameTest()
        {
            //Arrange 
            const int companyId = 1;
            const string companyName = "LI";
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(companyName);

            //Act
            var actual = _target.GetCompanyName(companyId);

            //Assert
            Assert.AreEqual(companyName, actual);
        }

        /// <summary>
        /// Scenario: Request to company name by company id
        /// Expectation: it should return company name of given company id
        /// </summary>
        [TestMethod]
        public void GetCompanyContractDetailsTest()
        {
            //Arrange 
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyContractDetail(It.IsAny<int>())).Returns(CompanyContractData);

            //Act
            var actual = _target.GetCompanyContractDetails(companyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method to test get billing information method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetBillingInformationTest()
        {
            //Arrange 
            _mockCompanyRepository.Setup(x => x.GetBillingInformation(It.IsAny<int>())).Returns(BillingInformation);

            //Act
            var actual = _target.GetBillingInformation(1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("test address", actual.Address);
            Assert.AreEqual("test city", actual.City);
            Assert.AreEqual("123", actual.Postcode);
            Assert.AreEqual("user@invoice.comx", actual.EmailAddress);
        }

        /// <summary>
        /// Scenario: Test method when publisher is allowed to include book in academic ebookshop.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAllowPublisherToIncludeBookInAcademicBookshopTest()
        {
            //Arrange 
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.IsAllowPublisherToIncludeBookInAcademicBookshop(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsAllowPublisherToIncludeBookInAcademicBookshop(companyId);

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Companies the contract data.
        /// </summary>
        /// <returns>
        /// Returns Company contract data
        /// </returns>
        public static CompanyDTO CompanyContractData()
        {
            return new CompanyDTO
            {
                Contract_End = new DateTime(2016, 03, 02),
                Contract_Start = new DateTime(2011, 03, 02)
            };
        }

        /// <summary>
        /// Gets the customer sso detail.
        /// </summary>
        /// <value>
        /// The customer sso detail.
        /// </value>
        private static CustomerSSODetailDTO CustomerSsoDetail
        {
            get
            {
                return new CustomerSSODetailDTO
                    {
                        SubscriptionType = SubscriptionTypeCode.Sso,
                        SSOStatus = true
                    };
            }
        }

        /// <summary>
        /// The billing information.
        /// </summary>
        /// <returns>
        /// Returns billing information
        /// </returns>
        public static CompanyDTO BillingInformation()
        {
            return new CompanyDTO
            {
                InvoiceAddress = "test address",
                InvoiceCity = "test city",
                InvoicePostCode = "123",
                InvoiceEmailAddress = "user@invoice.comx"
            };
        }

        #endregion
    }
}
