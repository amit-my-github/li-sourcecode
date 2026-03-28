using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.SubSite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Cache
{
    /// <summary>
    /// Site information cache test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SiteInformationCacheTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISiteInformationCache _target;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock site information repository
        /// </summary>
        private Mock<ISiteInformationRepository> _mockSiteInformationRepository;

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
            _mockSiteInformationRepository = new Mock<ISiteInformationRepository>();
            _target = new SiteInformationCache(_mockCustomCacheClient.Object, _mockSiteInformationRepository.Object)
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
        /// Scenario: Test "GetAllSites" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSitesTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<SiteInformationDTO>>(It.IsAny<string>())).Returns((ICollection<SiteInformationDTO>)null);
            _mockSiteInformationRepository.Setup(x => x.GetSubSites()).Returns(GetSubSites());
            
            //Act
            var actual = _target.GetAllSites();

            //Assert
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetDefaultSite" method
        /// Expectation: Result should be LI. 
        ///</summary>
        [TestMethod]
        public void GetDefaultSiteTest()
        {
            //Arrange
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<SiteInformationDTO>>(It.IsAny<string>())).Returns(GetSubSites());
            
            //Act
            var actual = _target.GetDefaultSite();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LI", actual.Code);
        }

        /// <summary>
        /// Scenario: Test "GetSiteByCode" method
        /// Expectation: Result should be TI object. 
        ///</summary>
        [TestMethod]
        public void GetSiteByCodeTest()
        {
            //Arrange
            const string code = "TI";
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<SiteInformationDTO>>(It.IsAny<string>())).Returns(GetSubSites());
            
            //Act
            var actual = _target.GetSiteByCode(code);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(code, actual.Code);
        }

        /// <summary>
        /// Scenario: Test "GetSiteById" method
        /// Expectation: Result should be PI object. 
        ///</summary>
        [TestMethod]
        public void GetSiteByIdTest()
        {
            //Arrange
            const int id = 2;
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<SiteInformationDTO>>(It.IsAny<string>())).Returns(GetSubSites());
            
            //Act
            var actual = _target.GetSiteById(id);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("PI", actual.Code);
        }

        /// <summary>
        /// Scenario: Test "GetSiteNameByCode" method
        /// Expectation: Result should be Public Intelligence. 
        ///</summary>
        [TestMethod]
        public void GetSiteNameByCodeTest()
        {
            //Arrange
            const string code = "PI";
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<SiteInformationDTO>>(It.IsAny<string>())).Returns(GetSubSites());
            
            //Act
            var actual = _target.GetSiteNameByCode(code);

            //Assert
            Assert.AreEqual("Public Intelligence", actual);
        }

        /// <summary>
        /// Scenario: Test "IsDefaultSite" method
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsDefaultSiteTest()
        {
            //Arrange
            const string code = "LI";
            _mockCustomCacheClient.Setup(x => x.GetItem<ICollection<SiteInformationDTO>>(It.IsAny<string>())).Returns(GetSubSites());
            
            //Act
            var actual = _target.IsDefaultSite(code);

            //Assert
            Assert.IsTrue(actual);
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

        #region Test Data

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <returns>
        /// Returns sub sites
        /// </returns>
        private static ICollection<SiteInformationDTO> GetSubSites()
        {
            return new List<SiteInformationDTO>
            {
                new SiteInformationDTO
                {
                    ID = 1,
                    Code = "LI",
                    IsDefault = true,
                    Name = "Legal Intelligence"
                },
                new SiteInformationDTO
                {
                    ID = 2,
                    Code = "PI",
                    Name = "Public Intelligence"
                },
                new SiteInformationDTO
                {
                    ID = 3,
                    Code = "TI",
                    Name = "Tax Intelligence"
                }
            };
        }

        #endregion
    }
}