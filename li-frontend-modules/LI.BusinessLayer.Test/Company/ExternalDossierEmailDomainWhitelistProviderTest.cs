using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// External dossier email domain whitelist provider test class.
    /// </summary>
    [TestClass]
    public class ExternalDossierEmailDomainWhitelistProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExternalDossierEmailDomainWhitelistProvider _target;

        /// <summary>
        /// The mock external dossier email domain white list repository
        /// </summary>
        private Mock<IExternalDossierEmailDomainWhitelistRepository> _mockExternalDossierEmailDomainWhitelistRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockExternalDossierEmailDomainWhitelistRepository = new Mock<IExternalDossierEmailDomainWhitelistRepository>();
            _mockExternalDossierEmailDomainWhitelistRepository.SetupAllProperties();
            _target = new ExternalDossierEmailDomainWhitelistProvider("LI",_mockExternalDossierEmailDomainWhitelistRepository.Object)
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
        /// Scenario: Test method get external dossier email domain whitelist.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetExternalDossierEmailDomainWhitelistTest()
        {
            //Arrange
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.GetExternalDossierEmailDomainWhitelist(It.IsAny<int>())).Returns(ExternalDossierEmailDomainWhitelistTestData.ExternalDossierEmailDomainWhitelists);

            //Act
            var actual = _target.GetExternalDossierEmailDomainWhitelist(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ElementAt(0).Id);
            Assert.AreEqual(1, actual.ElementAt(0).CompanyId);
            Assert.AreEqual("abc.com", actual.ElementAt(0).EmailDomain);
            Assert.AreEqual(32, actual.ElementAt(0).CreatedBy);
        }

        /// <summary>
        /// Scenario: Test method get external dossier email domain whitelist.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetExternalDossierEmailDomainWhitelistNullTest()
        {
            //Arrange
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.GetExternalDossierEmailDomainWhitelist(It.IsAny<int>())).Returns(ExternalDossierEmailDomainWhitelistTestData.ExternalDossierEmailDomainWhitelistsNull);

            //Act
            var actual = _target.GetExternalDossierEmailDomainWhitelist(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion
    }
}
