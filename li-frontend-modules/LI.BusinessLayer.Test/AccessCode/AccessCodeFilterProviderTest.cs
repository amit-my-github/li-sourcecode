using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.AccessCode
{
    /// <summary>
    /// Access code filter provider test class
    /// </summary>
    [TestClass]
    public class AccessCodeFilterProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessCodeFilterProvider _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock access code filter generator
        /// </summary>
        private Mock<IAccessCodeFilterGenerator> _mockAccessCodeFilterGenerator;

        /// <summary>
        /// The mock access code provider
        /// </summary>
        private Mock<IAccessCodeProvider> _mockAccessCodeProvider;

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
            _mockAccessCodeFilterGenerator = new Mock<IAccessCodeFilterGenerator>();
            _mockAccessCodeProvider = new Mock<IAccessCodeProvider>();
            _target = new AccessCodeFilterProvider(Core.Common.Constants.SubSiteCode.LegalIntelligence, _mockAccessCodeCache.Object, _mockAccessCodeFilterGenerator.Object, _mockAccessCodeProvider.Object)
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
        /// Scenario: Test "GetFilterByUser" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterByUserTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            const string expected = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_* OR \"SDU_Advocatenblad_Archief\")) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))";
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<string>())).Returns<AccessCodeSolrFilterCache>(null);
            _mockAccessCodeFilterGenerator.Setup(x => x.GenerateCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<bool>())).Returns(new AccessCodeSolrFilterCache { Timestamp = DateTime.Now, Filter = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_*)) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))" });
            _mockAccessCodeCache.Setup(x => x.GetUserAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<string>())).Returns<AccessCodeSolrFilterCache>(null);
            _mockAccessCodeFilterGenerator.Setup(x => x.GenerateUserAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(new AccessCodeSolrFilterCache { Timestamp = DateTime.Now, Filter = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_* OR \"SDU_Advocatenblad_Archief\")) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))" });
            _mockAccessCodeProvider.Setup(x => x.GetUserDeviation(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool?>())).Returns(new DeviationCache { HasDeviation = true, Timestamp = DateTime.Now.AddMinutes(-30) });

            //Act
            var actual = _target.GetFilterByUser(userId, companyId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetFilterByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterByCompanyTest()
        {
            //Arrange
            const int companyId = 2;
            const string expected = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_*)) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))";
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<string>())).Returns<AccessCodeSolrFilterCache>(null);
            _mockAccessCodeFilterGenerator.Setup(x => x.GenerateCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<bool>())).Returns(new AccessCodeSolrFilterCache { Timestamp = DateTime.Now, Filter = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_*)) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))" });

            //Act
            var actual = _target.GetFilterByCompany(companyId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteFilterByUser" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteFilterByUserTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            const string expected = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_*)) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))";
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<string>())).Returns<AccessCodeSolrFilterCache>(null);
            _mockAccessCodeFilterGenerator.Setup(x => x.GenerateCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<bool>())).Returns(new AccessCodeSolrFilterCache { Timestamp = DateTime.Now, Filter = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_*)) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))" });
            _mockAccessCodeProvider.Setup(x => x.GetUserDeviation(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool?>())).Returns(new DeviationCache { HasDeviation = false, Timestamp = DateTime.Now.AddMinutes(-30) });

            //Act
            var actual = _target.GetAllSubSiteFilterByUser(userId, companyId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteFilterForDossierByUser" method
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteFilterForDossierByUserTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            const long dossierId = 538;
            const string expected = "(AccessCode:(\"SDU_COM_ARBEID\") OR AccessCode:(\"DOSSIER_NOTE_538_PUBLIC\" OR \"DOSSIER_NOTE_538_11109\"))";
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<string>())).Returns<AccessCodeSolrFilterCache>(null);
            _mockAccessCodeFilterGenerator.Setup(x => x.GenerateCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<bool>())).Returns(new AccessCodeSolrFilterCache { Timestamp = DateTime.Now, Filter = "AccessCode:(\"SDU_COM_ARBEID\")" });
            _mockAccessCodeFilterGenerator.Setup(x => x.GenerateAccessCodeSolrFilterForDossier(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>())).Returns(expected);
            _mockAccessCodeProvider.Setup(x => x.GetUserDeviation(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool?>())).Returns(new DeviationCache { HasDeviation = false, Timestamp = DateTime.Now.AddMinutes(-30) });

            //Act
            var actual = _target.GetAllSubSiteFilterForDossierByUser(userId, companyId, dossierId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteFilterByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteFilterByCompanyTest()
        {
            //Arrange
            const int companyId = 2;
            const string expected = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_*)) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))";
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCodeSolrFilter(It.IsAny<int>(), It.IsAny<string>())).Returns(new AccessCodeSolrFilterCache { Timestamp = DateTime.Now, Filter = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_*)) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))" });

            //Act
            var actual = _target.GetAllSubSiteFilterByCompany(companyId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetExcludedSourcesSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetExcludedSourcesSolrFilterTest()
        {
            //Arrange
            const string expected = "NOT SourceId:(\"1422\")";
            _mockAccessCodeCache.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns<ExcludedSourcesSolrFilterCache>(null);
            _mockAccessCodeFilterGenerator.Setup(x => x.GenerateExcludedSourcesSolrFilter()).Returns(new ExcludedSourcesSolrFilterCache { Timestamp = DateTime.Now, Filter = "NOT SourceId:(\"1422\")" });

            //Act
            var actual = _target.GetExcludedSourcesSolrFilter();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
