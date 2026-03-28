using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Validators;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace LI.Web.Test.Core.Validators
{
    /// <summary>
    /// Company sso validation test class
    /// </summary>
    [TestClass]
    public class CompanySsoValidatorTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: check the entered ip address and email suffix are valid for customer sso.
        /// Expectation: returns true if the data are valid.
        ///</summary>
        [TestMethod]
        public void IsValidIpAddressWithValidDataTest()
        {
            //Act
            var actual = CompanySsoValidator.IsValidIpAddress(SaveCustomerSsoViewModel.CompanyIps);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered ip address is valid for customer sso.
        /// Expectation: returns true if the data are valid for given ip address.
        ///</summary>
        [TestMethod]
        public void IsValidIpAddressWithValidSubnetIpAddressTest()
        {
            //Act
            var saveCustomerSsoViewModel = SaveCustomerSsoViewModel;
            var ipAddresses = saveCustomerSsoViewModel.CompanyIps;
            foreach (var customerIp in ipAddresses)
            {
                customerIp.IpAddress = "12.5.7.8/99.7.34.6";
            }
            saveCustomerSsoViewModel.CompanyIps = ipAddresses;
            var actual = CompanySsoValidator.IsValidIpAddress(saveCustomerSsoViewModel.CompanyIps);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: check the entered subnet ip address is valid for customer sso.
        /// Expectation: returns false if the data are invalid for given subnet ip address.
        ///</summary>
        [TestMethod]
        public void IsValidIpAddressWithInvalidSubnetIpAddressTest()
        {
            //Act
            var saveCustomerSsoViewModel = SaveCustomerSsoViewModel;
            var ipAddresses = saveCustomerSsoViewModel.CompanyIps;
            foreach (var customerIp in ipAddresses)
            {
                customerIp.IpAddress = "12.5.8/99.7.34.6";
            }
            saveCustomerSsoViewModel.CompanyIps = ipAddresses;
            var actual = CompanySsoValidator.IsValidIpAddress(saveCustomerSsoViewModel.CompanyIps);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: check the entered ip address is valid for customer sso.
        /// Expectation: returns false if the data are invalid for given ip address.
        ///</summary>
        [TestMethod]
        public void IsValidIpAddressWithInvalidDataTest()
        {
            //Act
            var saveCustomerSsoViewModel = SaveCustomerSsoViewModel;
            var ipAddresses = saveCustomerSsoViewModel.CompanyIps;
            foreach (var customerIp in ipAddresses)
            {
                customerIp.IpAddress = "li.566";
            }
            saveCustomerSsoViewModel.CompanyIps = ipAddresses;
            var actual = CompanySsoValidator.IsValidIpAddress(saveCustomerSsoViewModel.CompanyIps);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: check the entered email suffix is valid for customer sso.
        /// Expectation: returns false if the data are invalid for given email suffix.
        ///</summary>
        [TestMethod]
        public void IsValidEmailSuffixWithInvalidDataTest()
        {
            //Act
            var saveCustomerSsoViewModel = SaveCustomerSsoViewModel;
            var emailSuffixes = saveCustomerSsoViewModel.CompanyEmailSuffixes;
            foreach (var emailSuffix in emailSuffixes)
            {
                emailSuffix.EmailSuffix = "566767";
            }
            saveCustomerSsoViewModel.CompanyEmailSuffixes = emailSuffixes;
            var actual = CompanySsoValidator.IsValidEmailSuffix(saveCustomerSsoViewModel.CompanyEmailSuffixes);

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the save customer sso view model.
        /// </summary>
        /// <value>
        /// The save customer sso view model.
        /// </value>
        public static SaveCompanySsoViewModel SaveCustomerSsoViewModel
        {
            get
            {
                return new SaveCompanySsoViewModel
                {
                    Code = "LI",
                    CompanyId = 1,
                    CompanyEmailSuffixes = (List<CompanyEmailSuffix>) CustomerEmailSuffixes,
                    AllowAutoAccountCreation = true,
                    CheckUserLimit = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    UseAlternativeUserIdentification = false,
                    SsoStatus = false,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    PartnerIdPId = "nintec-pf",
                    ValidateEmailDomain = null,
                    CompanyIps = (List<CompanyIp>) CustomerIpAddress,
                    FullSsoUrl = null,
                };
            }
        }

        /// <summary>
        /// Gets the customer ip address.
        /// </summary>
        /// <value>
        /// The customer ip address.
        /// </value>
        public static ICollection<CompanyIp> CustomerIpAddress
        {
            get
            {
                return new List<CompanyIp>
                {
                    new CompanyIp {Id = 1 ,IpAddress = "1.8.4.4",CompanyId = 1},
                    new CompanyIp {Id = 2 ,IpAddress = "7.99.4.5",CompanyId = 1},
                };
            }
        }

        /// <summary>
        /// Gets the customer email suffixes.
        /// </summary>
        /// <value>
        /// The customer email suffixes.
        /// </value>
        public static ICollection<CompanyEmailSuffix> CustomerEmailSuffixes
        {
            get
            {
                return new List<CompanyEmailSuffix>
                {
                    new CompanyEmailSuffix {Id = 1 ,EmailSuffix = "www.li.com",CompanyId = 1},
                    new CompanyEmailSuffix {Id = 2 ,EmailSuffix = "www.test.com",CompanyId = 1},
                };
            }
        }

        #endregion

    }
}
