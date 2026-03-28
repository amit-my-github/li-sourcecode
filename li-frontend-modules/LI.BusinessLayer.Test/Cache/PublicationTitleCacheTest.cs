using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Repository.Source;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Publication title cache test class
    /// </summary>
    [TestClass]
    public class PublicationTitleCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublicationTitleCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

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
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _target = new PublicationTitleCache(_mockCustomCacheClient.Object, _mockPublicationTitleRepository.Object)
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
        /// Scenario: Test "GetCache" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetCacheTest()
        {
            //Arrange
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(new List<PublicationTitleDTO>
                {
                    new PublicationTitleDTO
                        {
                            Displaycode = "Compare Wet Bestuur en Toezicht",
                            PublisherName = "Berghauser Pont"
                        }
                });
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<PublicationTitleDTO>>(It.IsAny<string>())).Returns((ICollection<PublicationTitleDTO>)null);
            _mockCustomCacheClient.Setup(x => x.Put(It.IsAny<string>(), It.IsAny<ICollection<PublicationTitleDTO>>(), It.IsAny<DateTime>()));
            
            //Act
            var actual = _target.GetCache();

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "Expire" method
        /// Expectation: Result should be match with expected result. 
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
    }
}
