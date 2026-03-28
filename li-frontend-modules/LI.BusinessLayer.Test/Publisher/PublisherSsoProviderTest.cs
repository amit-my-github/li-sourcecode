using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher sso provider test class
    /// </summary>
    [TestClass]
    public class PublisherSsoProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private PublisherSsoProvider _target;

        /// <summary>
        /// The mock sso detail repository
        /// </summary>
        private Mock<ISsoDetailRepository> _mockSsoDetailRepository;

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
            _mockSsoDetailRepository = new Mock<ISsoDetailRepository>();
            _mockSsoDetailRepository.SetupAllProperties();
            _target = new PublisherSsoProvider(SubSiteCode.LegalIntelligence, _mockSsoDetailRepository.Object)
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
        /// Scenario: Test method to get publisher sso URL details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetPublisherSsoUrlDetailsTest()
        {
            //Arrange
            _mockSsoDetailRepository.Setup(x => x.GetPublisherSsoUrlDetails(It.IsAny<long>())).Returns(SsoUrlDetails);
            
            //Act
            var actual = _target.GetPublisherSsoUrlDetails();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("idp=LegalIntelligence", actual.UrlParameters);
            Assert.AreEqual(2, actual.UrlPrefixes.Count);
            Assert.AreEqual("http://www.test.comx", actual.UrlPrefixes.ElementAt(0).UrlPrefix);
        }

        /// <summary>
        /// Scenario: Test method to get publisher sso URL details when id is invalid.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetPublisherSsoUrlDetailsWhenInvalidIdTest()
        {
            //Arrange
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<long>(It.IsAny<string>(), ConfigKeys.KluwerSsoDetailsId, It.IsAny<string>())).Returns(0);

            //Act
            var actual = _target.GetPublisherSsoUrlDetails();

            //Assert
            Assert.IsNotNull(actual);
            _mockSsoDetailRepository.Verify(x => x.GetPublisherSsoUrlDetails(It.IsAny<long>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Test method to get publisher sso URL details when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetPublisherSsoUrlDetailsWhenNoDataFoundTest()
        {
            //Arrange
            _mockSsoDetailRepository.Setup(x => x.GetPublisherSsoUrlDetails(It.IsAny<long>())).Returns((ICollection<Data.Entity.DTO.SsoDetailDTO>)null);

            //Act
            var actual = _target.GetPublisherSsoUrlDetails();

            //Assert
            Assert.IsNotNull(actual);
            _mockSsoDetailRepository.Verify(x => x.GetPublisherSsoUrlDetails(It.IsAny<long>()), Times.Once());
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the sso URL details.
        /// </summary>
        /// <value>
        /// The sso URL details.
        /// </value>
        private static ICollection<Data.Entity.DTO.SsoDetailDTO> SsoUrlDetails
        {
            get
            {
                return new List<Data.Entity.DTO.SsoDetailDTO>
                {
                    new Data.Entity.DTO.SsoDetailDTO {URLParameters = "idp=LegalIntelligence", DocumentUrlPrefix = "http://www.test.comx"},
                    new Data.Entity.DTO.SsoDetailDTO {URLParameters = "idp=LegalIntelligence", DocumentUrlPrefix = "http://www.test1.comx"}
                };
            }

        }

        #endregion
    }
}
