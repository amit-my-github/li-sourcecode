using LI.BusinessLayer.Company;
using LI.BusinessLayer.Dossier;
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
    /// External dossier email domain whitelist test class.
    /// </summary>
    [TestClass]
    public class ExternalDossierEmailDomainWhitelistTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExternalDossierEmailDomainWhitelistManagement _target;

        /// <summary>
        /// The mock external dossier email domain white list repository
        /// </summary>
        private Mock<IExternalDossierEmailDomainWhitelistRepository> _mockExternalDossierEmailDomainWhitelistRepository;

        /// <summary>
        /// The mock notification sender
        /// </summary>
        private Mock<INotificationSender> _mockNotificationSender;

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
            _mockNotificationSender = new Mock<INotificationSender>();
            _mockExternalDossierEmailDomainWhitelistRepository.SetupAllProperties();
            _target = new ExternalDossierEmailDomainWhitelistManagement("LI", _mockExternalDossierEmailDomainWhitelistRepository.Object, _mockNotificationSender.Object)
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
        /// Scenario: Test method save external dossier email domain whitelist.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.Save(It.IsAny<List<Data.Entity.ExternalDossierEmailDomainWhitelist>>())).Returns(true);

            //Act
            var actual = _target.Save(ExternalDossierEmailDomainWhitelistTestData.ExternalDossierCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method save external dossier email domain whitelist.
        /// Expectation: Result should not found.
        /// </summary>
        [TestMethod]
        public void SaveNotFoundTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.Save(It.IsAny<List<Data.Entity.ExternalDossierEmailDomainWhitelist>>())).Returns(false);

            //Act
            var actual = _target.Save(ExternalDossierEmailDomainWhitelistTestData.ExternalDossierCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method delete external dossier email domain whitelist.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.GetExternalSharedDossierData(It.IsAny<int>())).Returns(ExternalDossierEmailDomainWhitelistTestData.Dossiers);
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.DeleteExternalSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Returns("abc@test.com");
            _mockNotificationSender.Setup(x => x.SendRemoveWhitelistUserDomainMail(ExternalDossierEmailDomainWhitelistTestData.RemoveWhitelistSendMailData[0])).Returns(true);
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Delete(ExternalDossierEmailDomainWhitelistTestData.ExternalDossierCompany[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method delete external dossier email domain whitelist.
        /// Expectation: Result should not found.
        /// </summary>
        [TestMethod]
        public void DeleteNotFoundTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Delete(ExternalDossierEmailDomainWhitelistTestData.ExternalDossierCompany[0]);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method delete for null request.
        /// Expectation: Result should not found.
        /// </summary>
        [TestMethod]
        public void DeleteForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            
            //Act
            var actual = _target.Delete(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        #endregion
    }
}
