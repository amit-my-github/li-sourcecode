using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Content cache test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ContentCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IContentCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock content repository
        /// </summary>
        private Mock<IContentRepository> _mockContentRepository;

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
            _mockContentRepository = new Mock<IContentRepository>();
            _target = new ContentCache(SubSiteCode.DefaultSubSiteCode, _mockCustomCacheClient.Object, _mockContentRepository.Object)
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
        /// Scenario: Test "GetContentByName" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [TestMethod]
        public void GetContentByNameTest()
        {
            //Arrange
            const string name = "key1";
            int? siteId = 3;
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<ContentDTO>>(It.IsAny<string>())).Returns((ICollection<ContentDTO>)null);
            _mockContentRepository.Setup(x => x.GetContents()).Returns(new List<ContentDTO>
            {
                new ContentDTO
                {
                    ID = 1,
                    Name = "key1",
                    Content1 = "value1",
                    CultureCode =  CultureCode.DutchNetherlands
                }
            });
            const string expected = "value1";

            //Act
            var actual = _target.GetContentByName(name, siteId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetContentByName" method with Culture code
        /// Expectation: Result should be same as expected result. 
        /// </summary>
        [TestMethod]
        public void GetContentByNameWithCultureCodeTest()
        {
            //Arrange
            const string name = "key1";
            int? siteId = 3;
            _target.UiCultureCode = CultureCode.EnglishUnitedStates;
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<ContentDTO>>(It.IsAny<string>())).Returns((ICollection<ContentDTO>)null);
            _mockContentRepository.Setup(x => x.GetContents()).Returns(new List<ContentDTO>
            {
                new ContentDTO
                {
                    ID = 1,
                    Name = "key1",
                    Content1 = "value1",
                    CultureCode =  CultureCode.EnglishUnitedStates
                }
            });
            const string expected = "value1";

            //Act
            var actual = _target.GetContentByName(name, siteId);

            //Assert
            Assert.AreEqual(expected, actual);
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
    }
}