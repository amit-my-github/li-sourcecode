using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Usage log publisher and publication cache test class
    /// </summary>
    [TestClass]
    public class UsageLogPublisherAndPublicationCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUsageLogPublisherAndPublicationCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock publisher and publication list provider
        /// </summary>
        private Mock<IPublisherAndPublicationListProvider> _mockPublisherAndPublicationListProvider;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockPublisherAndPublicationListProvider = new Mock<IPublisherAndPublicationListProvider>();
            _target = new UsageLogPublisherAndPublicationCache(SubSiteCode.LegalIntelligence, _mockCustomCacheClient.Object, _mockPublisherAndPublicationListProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "GetPublisherWithTitleCache" method get publisher with title information while first time access
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPublisherWithTitleCacheTest()
        {
            //Arrange
            _mockPublisherAndPublicationListProvider.Setup(x => x.GetPublisherWithTitle()).Returns(PublisherData);

            //Act
            var actual = _target.GetPublisherWithTitleCache(new List<string> { "Wolters Kluwer" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual(PublisherData.ElementAt(0).PublicationTitle, actual.ElementAt(0).PublicationTitle);
            Assert.AreEqual(PublisherData.ElementAt(0).DisplayCode, actual.ElementAt(0).DisplayCode);
            Assert.AreEqual(PublisherData.ElementAt(0).PublisherName, actual.ElementAt(0).PublisherName);
            Assert.AreEqual(PublisherData.ElementAt(0).Isbn, actual.ElementAt(0).Isbn);
        }

        /// <summary>
        /// Scenario: Test method for get publisher with title information from cache
        /// Expectation: Result should return the publisher with title detail from cache. 
        ///</summary>
        [TestMethod]
        public void GetPublisherWithTitleCacheWithCacheTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<PublicationData>>(It.IsAny<string>())).Returns(PublisherData).Verifiable();

            //Act
            var actual = _target.GetPublisherWithTitleCache(new List<string> { "Wolters Kluwer" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.Count);
            Assert.AreEqual(PublisherData.ElementAt(0).PublicationTitle, actual.ElementAt(0).PublicationTitle);
            Assert.AreEqual(PublisherData.ElementAt(0).DisplayCode, actual.ElementAt(0).DisplayCode);
            Assert.AreEqual(PublisherData.ElementAt(0).PublisherName, actual.ElementAt(0).PublisherName);
            Assert.AreEqual(PublisherData.ElementAt(0).Isbn, actual.ElementAt(0).Isbn);
            _mockCustomCacheClient.Verify();
        }

        /// <summary>
        /// Scenario: Test "Expire" method
        /// Expectation: SetExpired method should be invoked. 
        ///</summary>
        [TestMethod]
        public void ExpireTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.SetExpired(It.IsAny<string>())).Verifiable();

            //Act
            _target.Expire();

            //Assert
            _mockCustomCacheClient.Verify();
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static ICollection<PublicationData> PublisherData => new List<PublicationData>
        {
            new PublicationData { PublicationTitle = "Nederlandse Jurisprudentie", PublisherName = "Wolters Kluwer", DisplayCode = "NJ" , SourceType = SourceType.Digibieb, Isbn = "9789013150991"},
            new PublicationData { PublicationTitle = "Tijdschrift Intellectueel Eigendom en Reclamerecht", PublisherName = "Wolters Kluwer", DisplayCode = "IER", SourceType = SourceType.Digibieb, Isbn = "9789013150991" },
            new PublicationData { PublicationTitle = "BNB", PublisherName = "Wolters Kluwer", DisplayCode = "BNB" , SourceType = SourceType.Digibieb, Isbn = "9789013150991"},
            new PublicationData { PublicationTitle = "FED Fiscaal Weekblad", PublisherName = "Wolters Kluwer", DisplayCode = "FED", SourceType = SourceType.Digibieb, Isbn = "9789013150991" },
            new PublicationData { PublicationTitle = "NJ Feitenrechtspraak", PublisherName = "Wolters Kluwer", DisplayCode = "NJF" , SourceType = SourceType.Digibieb, Isbn = "9789013150991"},
            new PublicationData { PublicationTitle = "Praktijkgids", PublisherName = "Wolters Kluwer", DisplayCode = "Prg.", SourceType = SourceType.Digibieb, Isbn = "9789013150991" }
        };

        #endregion
    }
}
