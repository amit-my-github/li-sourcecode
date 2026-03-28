using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Bank provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BankProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBankProvider _target;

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
            _target = new BankProvider(SubSiteCode.LegalIntelligence, _mockIntershopServiceClient.Object)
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
        /// Scenario: Test "GetBanks" method to get bank list.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBanksTest()
        {
            //Arrange
            const int userId = 115603;
            _mockIntershopServiceClient.Setup(x => x.GetBanks()).Returns(Banks);

            //Act
            var actual = _target.GetBanks(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("RABONL2U", actual.ElementAt(0).Code);
            Assert.AreEqual("Rabobank", actual.ElementAt(0).Name);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the banks.
        /// </summary>
        /// <value>
        /// The banks.
        /// </value>
        private static ICollection<Bank> Banks => new List<Bank>
        {
            new Bank {Code = "RABONL2U", Name = "Rabobank"},
            new Bank {Code = "SNSBNL2A", Name = "SNS Bank"},
            new Bank {Code = "TRIONL2U", Name = "Triodos Bank"}
        };

        #endregion
    }
}