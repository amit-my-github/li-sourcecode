using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Source;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AccessCode
{
    /// <summary>
    /// Access code public source mapping provider test class
    /// </summary>
    [TestClass]
    public class AccessCodePublicSourceMappingProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessCodePublicSourceMappingProvider _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new AccessCodePublicSourceMappingProvider(Core.Common.Constants.SubSiteCode.LegalIntelligence, _mockAccessCodeCache.Object, _mockSubSiteInformation.Object, new AccessCodeUnitOfWork(null, null, null, null, null, null, _mockPublicationTitleRepository.Object, null, null))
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
        /// Scenario: Test "GetAccessCodePublicSourceMapping" method when cache not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodePublicSourceMappingWhenCacheNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetAccessCodePublicSourceMappingCache(It.IsAny<int>(), It.IsAny<string>())).Returns<AccessCodePublicSourceMappingCache>(null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitleRepository.Setup(x => x.GetAccessCodePublicSourceMapping(It.IsAny<int>(), It.IsAny<int?>())).Returns(GetMapping());
            _mockAccessCodeCache.Setup(x => x.SetAccessCodePublicSourceMappingCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCodePublicSourceMappingCache>()));
            
            //Act
            var actual = _target.GetAccessCodePublicSourceMapping(companyId);

            //Assert
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteAccessCodePublicSourceMapping" method when cache not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteAccessCodePublicSourceMappingWhenCacheNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetAccessCodePublicSourceMappingCache(It.IsAny<int>(), It.IsAny<string>())).Returns<AccessCodePublicSourceMappingCache>(null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockPublicationTitleRepository.Setup(x => x.GetAccessCodePublicSourceMapping(It.IsAny<int>(), It.IsAny<int?>())).Returns(GetMapping());
            _mockAccessCodeCache.Setup(x => x.SetAccessCodePublicSourceMappingCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCodePublicSourceMappingCache>()));

            //Act
            var actual = _target.GetAllSubSiteAccessCodePublicSourceMapping(companyId);

            //Assert
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Gets the mapping.
        /// </summary>
        /// <returns>
        /// Returns mapping
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetMapping()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("DisplayCode", typeof(string));
            table.Columns.Add("AccessCode", typeof(string));
            var row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["DisplayCode"] = "Rechtspraak.nl";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["DisplayCode"] = "www.domjur.nl";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["DisplayCode"] = "Europese Unie";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_NW_";
            row["DisplayCode"] = "ProtectedContent";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "BJU_ARBAC_NW";
            row["DisplayCode"] = "ARBAC";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        #endregion
    }
}
