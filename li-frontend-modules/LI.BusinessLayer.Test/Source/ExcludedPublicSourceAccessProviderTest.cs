using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Excluded public source access provider test class.
    /// </summary>
    [TestClass]
    public class ExcludedPublicSourceAccessProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExcludedPublicSourceAccessProvider _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock excluded public source repository
        /// </summary>
        private Mock<IExcludedPublicSourceRepository> _mockExcludedPublicSourceRepository;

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
            const string subSiteCode = Core.Common.Constants.SubSiteCode.LegalIntelligence;
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockExcludedPublicSourceRepository = new Mock<IExcludedPublicSourceRepository>();
            _target = new ExcludedPublicSourceAccessProvider(subSiteCode, _mockAccessCodeCache.Object, _mockExcludedPublicSourceRepository.Object)
            {
                UiCultureCode = Core.Common.Constants.CultureCode.DutchNetherlands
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
        /// Scenario: Test "GetExcludedPublicSourceByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetExcludedPublicSourceByCompanyCacheTest()
        {
            //Arrange
            const int companyId = 2;
            ICollection<string> expected = new List<string>
            {
                "Autoriteit Consument & Markt (ACM)",
                "Autoriteit Financiële Markten (AFM)"
            };
            _mockExcludedPublicSourceRepository.Setup(x => x.GetExcludedPublicSourceDetails(It.IsAny<int>())).Returns(ExcludedPublicSourceDetails);
            _mockAccessCodeCache.Setup(x => x.GetCompanyExcludedPublicSourceCache(It.IsAny<int>())).Returns(ExcludedPublicSourceCache);

            //Act
            var actual = _target.GetExcludedPublicSourceByCompany(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(expected.ElementAt(0), actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetExcludedPublicSourceByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetExcludedPublicSourceByCompanyTest()
        {
            //Arrange
            var companyId = 0;
            ExcludedPublicSourceCache excludedPublicSourceCache = null;
            ICollection<string> expected = new List<string>
            {
                "Autoriteit Consument & Markt (ACM)"
            };
            _mockExcludedPublicSourceRepository.Setup(x => x.GetExcludedPublicSourceDetails(It.IsAny<int>())).Returns(ExcludedPublicSourceDetails);
            _mockAccessCodeCache.Setup(x => x.GetCompanyExcludedPublicSourceCache(It.IsAny<int>())).Returns(null as ExcludedPublicSourceCache);
            _mockAccessCodeCache.Setup(x => x.SetCompanyExcludedPublicSourceCache(It.IsAny<int>(), It.IsAny<ExcludedPublicSourceCache>())).Callback((int id, ExcludedPublicSourceCache data) => { companyId= id; excludedPublicSourceCache = data; });

            //Act
            var actual = _target.GetExcludedPublicSourceByCompany(2);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, companyId);
            Assert.IsNotNull(excludedPublicSourceCache);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(expected.ElementAt(0), actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetExcludedPublicSourceByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetExcludedPublicSourceByCompanyNullTest()
        {
            //Arrange
            var companyId = 0;

            //Act
            var actual = _target.GetExcludedPublicSourceByCompany(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }


        #endregion

        #region Test Data

        /// <summary>
        /// Gets the excluded public source details.
        /// </summary>
        /// <value>
        /// The excluded public source details.
        /// </value>
        private static ICollection<ExcludedPublicSourceDTO> ExcludedPublicSourceDetails => 
        new List<ExcludedPublicSourceDTO>
        {
            new ExcludedPublicSourceDTO
            {
                DisplayCode = "ACM",
                PublicationTitleName = "Autoriteit Consument & Markt"
            }
        };

        /// <summary>
        /// Gets the excluded public source cache.
        /// </summary>
        /// <value>
        /// The excluded public source cache.
        /// </value>
        private static ExcludedPublicSourceCache ExcludedPublicSourceCache
        {
            get
            {
                var excludedPublicSourceCache = new ExcludedPublicSourceCache
                {
                    Timestamp = DateTime.Now
                };
                excludedPublicSourceCache.ExcludedPublicSources.AddRange( new List<string>
                    {
                        "Autoriteit Consument & Markt (ACM)",
                        "Autoriteit Financiële Markten (AFM)"
                    });
                return excludedPublicSourceCache;
            }
        }

        #endregion

    }
}