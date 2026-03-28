using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company ip provider test class
    /// </summary>
    [TestClass]
    public class CompanyIpProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CompanyIpProvider _target;

        /// <summary>
        /// The mock customer ip repository
        /// </summary>
        private Mock<ICustomerIpRepository> _mockCustomerIpRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCustomerIpRepository = new Mock<ICustomerIpRepository>();
            _mockCustomerIpRepository.SetupAllProperties();
            _target = new CompanyIpProvider(SubSiteCode.LegalIntelligence, _mockCustomerIpRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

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
        /// Scenario: tests customer sso ip addresses display.
        /// Expectation: returns customer sso ip addresses.
        /// </summary>
        [TestMethod]
        public void GetCompanyIpTest()
        {
            //Arrange
            _mockCustomerIpRepository.Setup(x => x.GetCustomerIp(It.IsAny<int>())).Returns(CustomerIpAddress);

            //Act
            var actual = _target.GetCompanyIps(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.Count, CustomerIpAddress.Count);
        }

        /// <summary>
        /// Scenario: tests customer sso ip addresses display.
        /// Expectation: returns empty if customer sso company id is 0.
        /// </summary>
        [TestMethod]
        public void GetCompanyIpEmptyTest()
        {
            //Arrange
            _mockCustomerIpRepository.Setup(x => x.GetCustomerIp(It.IsAny<int>()));

            //Act
            var actual = _target.GetCompanyIps(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the customer ip address.
        /// </summary>
        /// <value>
        /// The customer ip address.
        /// </value>
        public static List<Data.Entity.CustomerIP> CustomerIpAddress
        {
            get
            {
                return new List<Data.Entity.CustomerIP>
                {
                    new Data.Entity.CustomerIP {ID = 1 ,IPAddress = "1.8.4.4",CompID = 1},
                    new Data.Entity.CustomerIP {ID = 2 ,IPAddress = "7.99.4.5",CompID = 1},
                };
            }
        }

        #endregion
    }
}
