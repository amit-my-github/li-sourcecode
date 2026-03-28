using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher sso dependency remover test class
    /// </summary>
    [TestClass]
    public class PublisherSsoDependencyRemoverTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherSsoDependencyRemover _target;

        /// <summary>
        /// The mock sso smal data repository
        /// </summary>
        private Mock<ISsoSamlDataRepository> _mockSsoSmalDataRepository;

        /// <summary>
        /// The mock publisher sso URL prefix repository
        /// </summary>
        private Mock<IPublisherSsoUrlPrefixRepository> _mockPublisherSsoUrlPrefixRepository;

        /// <summary>
        /// The mock company sso repository
        /// </summary>
        private Mock<ICompanySsoRepository> _mockCompanySsoRepository;

        /// <summary>
        /// The mock company sso saml data repository
        /// </summary>
        private Mock<ICompanySsoSamlDataRepository> _mockCompanySsoSamlDataRepository;

        /// <summary>
        /// The mock publisher sso cache
        /// </summary>
        private Mock<IPublisherSsoCache> _mockPublisherSsoCache;

        /// <summary>
        /// The publisher sso dependency remover unit of work
        /// </summary>
        private IPublisherSsoDependencyRemoverUnitOfWork _publisherSsoDependencyRemoverUnitOfWork;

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
            _mockSsoSmalDataRepository = new Mock<ISsoSamlDataRepository>();
            _mockSsoSmalDataRepository.SetupAllProperties();
            _mockPublisherSsoUrlPrefixRepository = new Mock<IPublisherSsoUrlPrefixRepository>();
            _mockPublisherSsoUrlPrefixRepository.SetupAllProperties();
            _mockCompanySsoRepository = new Mock<ICompanySsoRepository>();
            _mockCompanySsoRepository.SetupAllProperties();
            _mockCompanySsoSamlDataRepository = new Mock<ICompanySsoSamlDataRepository>();
            _mockCompanySsoSamlDataRepository.SetupAllProperties();
            _mockPublisherSsoCache = new Mock<IPublisherSsoCache>();
            _mockPublisherSsoCache.SetupAllProperties();
            _publisherSsoDependencyRemoverUnitOfWork = new PublisherSsoDependencyRemoverUnitOfWork(_mockPublisherSsoUrlPrefixRepository.Object, _mockCompanySsoSamlDataRepository.Object, _mockSsoSmalDataRepository.Object,_mockCompanySsoRepository.Object);
            _target = new PublisherSsoDependencyRemover(SubSiteCode.LegalIntelligence, _publisherSsoDependencyRemoverUnitOfWork, _mockPublisherSsoCache.Object)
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
        /// Scenario: tests publisher sso dependent table data are removed from db with valid id entered.
        /// Expectation: succcessfully execute all methods.
        /// </summary>
        [TestMethod]
        public void RemovePublisherSsoByIdTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockCompanySsoSamlDataRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockSsoSmalDataRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockPublisherSsoCache.Setup(x => x.Expire()).Verifiable();

            //Act
            _target.RemovePublisherSsoById(1);

            //Assert
            _mockCompanySsoRepository.Verify();
            _mockPublisherSsoCache.Verify();
            _mockPublisherSsoUrlPrefixRepository.Verify();
            _mockSsoSmalDataRepository.Verify();
            _mockCompanySsoSamlDataRepository.Verify();
        }

        /// <summary>
        /// Scenario: tests publisher sso dependent table data are removed from db with in valid id entered.
        /// Expectation: does not execute methods.
        /// </summary>
        [TestMethod]
        public void RemovePublisherSsoWithInvalidIdTest()
        {
            //Arrange
            _mockCompanySsoRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockCompanySsoSamlDataRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockSsoSmalDataRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();
            _mockPublisherSsoUrlPrefixRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();

            //Act
            _target.RemovePublisherSsoById(0);

            // Assert
            _mockSsoSmalDataRepository.Verify(x => x.Delete(It.IsAny<long>()), Times.Never);
        }

        #endregion
    }
}
