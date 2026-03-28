using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher code mapping provider test class
    /// </summary>
    [TestClass]
    public class PublisherCodeMappingProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherCodeMappingProvider _target;

        /// <summary>
        /// The mock publication title code repository
        /// </summary>
        private Mock<IPublicationTitleCodeRepository> _mockPublicationTitleCodeRepository;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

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
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockPublicationTitleCodeRepository = new Mock<IPublicationTitleCodeRepository>();
            _target = new PublisherCodeMappingProvider(SubSiteCode.LegalIntelligence, _mockPublicationTitleCodeRepository.Object, _mockCustomCacheClient.Object)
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
        /// Scenario: Test to retrieve code from custom cache.
        /// Expectation:Expected result count for publication code should be same.
        /// </summary>
        [TestMethod]
        public void GetPublisherCodeFromCachingTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<IDictionary<string, ICollection<PublicationTitleDTO>>>(It.IsAny<string>())).Returns(PublicationTitleCodesData);
            
            //Act
            var actual = _target.GetAllPublisherCodeMapping();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count, "Count should be same");
        }

        /// <summary>
        /// Scenario: Test to put publication code into custom cache.
        /// Expectation: Custom cache put method should be called once.
        /// </summary>
        [TestMethod]
        public void CustomCachePutTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<IDictionary<string, ICollection<PublicationTitleDTO>>>(It.IsAny<string>())).Returns((IDictionary<string, ICollection<PublicationTitleDTO>>)null);
            _mockPublicationTitleCodeRepository.Setup(x => x.GetPublisherCodeMapping()).Returns(PublicationCodes);
            _mockCustomCacheClient.Setup(x => x.Put(It.IsAny<string>(), It.IsAny<IDictionary<string, ICollection<PublicationTitleDTO>>>())).Verifiable();
            
            //Act
            var actual = _target.GetAllPublisherCodeMapping();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count, "Count should be same");
            _mockCustomCacheClient.Verify(x => x.Put(It.IsAny<string>(), It.IsAny<IDictionary<string, ICollection<PublicationTitleDTO>>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying Expire publisher code mapping cache.
        /// Expectation: Expected response should be expire publisher code mapping cache.
        /// </summary>
        [TestMethod]
        public void ExpirePublisherCodeMappingCacheTest()
        {
            //Arrange 
            _mockCustomCacheClient.Setup(x => x.SetExpired(It.IsAny<string>())).Verifiable();

            //Act 
            _target.ExpirePublisherCodeMappingCache();

            //Assert
            _mockCustomCacheClient.Verify(x => x.SetExpired(It.IsAny<string>()), Times.Exactly(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publication title codes data.
        /// </summary>
        /// <value>
        /// The publication title codes data.
        /// </value>
        private static Dictionary<string, ICollection<PublicationTitleDTO>> PublicationTitleCodesData
        {
            get
            {
                return new Dictionary<string, ICollection<PublicationTitleDTO>>
                {
                    {
                        "PRD-96062610", new List<PublicationTitleDTO>
                        {
                            new PublicationTitleDTO
                            {
                                AccessCodeID = 278,ID = 1270,Name = "Groene Serie Privaatrecht - Vermogensrecht",Displaycode = "Groene Serie Privaatrecht - Vermogensrecht"
                            },
                            new PublicationTitleDTO
                            {
                                AccessCodeID = 276,ID = 1271,Name = "Juridische Rekenmodellen Advocatuur",Displaycode = "Juridische Rekenmodellen Advocatuur"
                            }
                        }
                    },
                    {
                        "MPP-10083050", null
                    },
                    {
                        "PRD-10069497", new List<PublicationTitleDTO>
                        {
                            new PublicationTitleDTO
                            {
                                AccessCodeID = 823,ID = 1017,Name = "Monografieën Privaatrecht - Erfrecht",Displaycode = "Monografieën Privaatrecht - Erfrecht"
                            }
                        }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the publication codes.
        /// </summary>
        /// <value>
        /// The publication codes.
        /// </value>
        public static ICollection<PublicationTitleDTO> PublicationCodes => new List<PublicationTitleDTO>
        {
            new PublicationTitleDTO
            {
                ExternalCode = "PRD-10069497", AccessCodeID = 823, ID = 1017, Name = "Monografieën Privaatrecht - Erfrecht", Displaycode = "Monografieën Privaatrecht - Erfrecht"
            },
            new PublicationTitleDTO
            {
                ExternalCode = "PRD-96062610", AccessCodeID = 278, ID = 1270, Name = "Groene Serie Privaatrecht - Vermogensrecht", Displaycode = "Groene Serie Privaatrecht - Vermogensrecht"
            },
            new PublicationTitleDTO
            {
                ExternalCode = "PRD-96062610", AccessCodeID = 276, ID = 1271, Name = "Juridische Rekenmodellen Advocatuur", Displaycode = "Juridische Rekenmodellen Advocatuur"
            }
        };

        #endregion
    }
}
