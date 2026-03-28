using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Email placeholder cache test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class EmailPlaceholderCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEmailPlaceholderCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock email placeholder repository
        /// </summary>
        private Mock<IEmailPlaceholderRepository> _mockEmailPlaceholderRepository;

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
            _mockEmailPlaceholderRepository = new Mock<IEmailPlaceholderRepository>();
            _target = new EmailPlaceholderCache(SubSiteCode.DefaultSubSiteCode, _mockCustomCacheClient.Object, _mockEmailPlaceholderRepository.Object)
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
        /// Scenario: Test "GetFixedPlaceholders" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [TestMethod]
        public void GetFixedPlaceholdersTest()
        {
            //Arrange
            const int siteId = 1;
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<EmailPlaceholderDTO>>(It.IsAny<string>())).Returns((ICollection<EmailPlaceholderDTO>)null);
            _mockEmailPlaceholderRepository.Setup(x => x.GetPlaceholders()).Returns(new List<EmailPlaceholderDTO>
            {
                new EmailPlaceholderDTO
                {
                    ID = 1,
                    Name = "p1",
                    Value = "v1",
                    SiteID = 1,
                    Type = EmailPlaceholderType.Fixed,
                    CultureCode = CultureCode.DutchNetherlands
                },
                new EmailPlaceholderDTO
                {
                    ID = 2,
                    Name = "p1",
                    Value = "v1",
                    Type = EmailPlaceholderType.Fixed,
                    CultureCode = CultureCode.DutchNetherlands
                },
                new EmailPlaceholderDTO
                {
                    ID = 3,
                    Name = "p2",
                    Value = "v2",
                    SiteID = 2,
                    Type = EmailPlaceholderType.Fixed,
                    CultureCode = CultureCode.DutchNetherlands
                },
                new EmailPlaceholderDTO
                {
                    ID = 4,
                    Name = "p3",
                    Value = "v4",
                    Type = EmailPlaceholderType.Fixed,
                    CultureCode = CultureCode.DutchNetherlands
                }
            });
            
            //Act
            var actual = _target.GetFixedPlaceholders(siteId, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetFixedPlaceholders" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [TestMethod]
        public void GetFixedPlaceholdersNoMatchTest()
        {
            //Arrange
            const int siteId = 3;
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<EmailPlaceholderDTO>>(It.IsAny<string>())).Returns((ICollection<EmailPlaceholderDTO>)null);
            _mockEmailPlaceholderRepository.Setup(x => x.GetPlaceholders()).Returns(new List<EmailPlaceholderDTO>
            {
                new EmailPlaceholderDTO
                {
                    ID = 1,
                    Name = "p1",
                    Value = "v1",
                    SiteID = 1,
                    Type = EmailPlaceholderType.Fixed
                },
                new EmailPlaceholderDTO
                {
                    ID = 2,
                    Name = "p1",
                    Value = "v1",
                    SiteID = 2,
                    Type = EmailPlaceholderType.Fixed
                }
            });

            //Act
            var actual = _target.GetFixedPlaceholders(siteId, CultureCode.DutchNetherlands);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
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