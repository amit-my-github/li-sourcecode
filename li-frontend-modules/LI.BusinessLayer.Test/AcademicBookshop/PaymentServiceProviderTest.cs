using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Payment service provider test class
    /// </summary>
    [TestClass]
    public class PaymentServiceProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPaymentServiceProvider _target;

        /// <summary>
        /// The mock intershop service client
        /// </summary>
        private Mock<IIntershopServiceClient> _mockIntershopServiceClient;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockIntershopServiceClient = new Mock<IIntershopServiceClient>();
            _target = new PaymentServiceProvider(SubSiteCode.LegalIntelligence, _mockIntershopServiceClient.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "Provide " to get banks when user identifier is not valid.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ProvideWithInvalidUserIdentifierTest()
        {
            //Act
            var actual = _target.Provide(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockIntershopServiceClient.Verify(x => x.GetBanks(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Provide " to get banks
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ProvideTest()
        {
            //Arrange
            _mockIntershopServiceClient.Setup(x => x.GetBanks()).Returns(Banks);

            //Act
            var actual = _target.Provide(114907);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <value>
        /// The banks.
        /// </value>
        private static ICollection<Bank> Banks => new List<Bank>
        {
            new Bank{Code = "ADC", Name = "ADC Bank"},
            new Bank{Code = "HDFC", Name = "HDFC Bank"},
            new Bank{Code = "ICICI", Name = "ICICI Bank"}
        };

        #endregion

    }
}
