using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company email suffix provider test class
    /// </summary>
    [TestClass]
    public class CompanyEmailSuffixProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CompanyEmailSuffixProvider _target;

        /// <summary>
        /// The mock customer email suffix repository
        /// </summary>
        private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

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
            _mockCustomerEmailSuffixRepository = new Mock<ICustomerEmailSuffixRepository>();
            _mockCustomerEmailSuffixRepository.SetupAllProperties();
            _target = new CompanyEmailSuffixProvider(SubSiteCode.LegalIntelligence, _mockCustomerEmailSuffixRepository.Object)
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
        /// Scenario: tests company sso email suffixes display.
        /// Expectation: returns company sso email suffixes.
        /// </summary>
        [TestMethod]
        public void GetCompanyEmailSuffixesTest()
        {
            //Arrange
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(CustomerEmailSuffixes);

            //Act
            var actual = _target.GetCompanyEmailSuffixes(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.Count, CustomerEmailSuffixes.Count);
        }

        /// <summary>
        /// Scenario: tests company sso email suffixes display.
        /// Expectation: returns count if company sso company id is 0.
        /// </summary>
        [TestMethod]
        public void GetCompanyEmailSuffixesEmptyTest()
        {
            //Arrange
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>()));

            //Act
            var actual = _target.GetCompanyEmailSuffixes(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the customer email suffixes.
        /// </summary>
        /// <value>
        /// The customer email suffixes.
        /// </value>
        public static List<CustomerEmailSuffix> CustomerEmailSuffixes
        {
            get
            {
                return new List<CustomerEmailSuffix>
                {
                    new CustomerEmailSuffix {ID = 1 ,EmailSuffix = "www.li.com",CompID = 1},
                    new CustomerEmailSuffix {ID = 2 ,EmailSuffix = "www.test.com",CompID = 1},
                };
            }
        }

        #endregion

    }
}
