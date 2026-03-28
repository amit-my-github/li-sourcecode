using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessCode
{
    /// <summary>
    /// Access code filter generator test class
    /// </summary>
    [TestClass]
    public class AccessCodeFilterGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessCodeFilterGenerator _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock access code provider
        /// </summary>
        private Mock<IAccessCodeProvider> _mockAccessCodeProvider;

        /// <summary>
        /// The mock access code public source mapping provider
        /// </summary>
        private Mock<IAccessCodePublicSourceMappingProvider> _mockAccessCodePublicSourceMappingProvider;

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
            _mockAccessCodeProvider = new Mock<IAccessCodeProvider>();
            _mockAccessCodePublicSourceMappingProvider = new Mock<IAccessCodePublicSourceMappingProvider>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _target = new AccessCodeFilterGenerator(subSiteCode, _mockAccessCodeProvider.Object, _mockAccessCodePublicSourceMappingProvider.Object, new AccessCodeOptimizer(subSiteCode, _mockAccessCodeCache.Object), new DefaultQuerySerializer(new DefaultFieldSerializer()))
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
        /// Scenario: Test "GenerateCompanyAccessCodeSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateCompanyAccessCodeSolrFilterTest()
        {
            //Arrange
            const int companyId = 2;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(new AccessCodeDetail { AccessCodes = new List<string> { "Internal_2_NW", "EUR_FUTD", "EUR_JUTD", "EUR_BALANS_NW", "EUR_BB_NW", "EUR_DUDA_NW", "EUR_FUTD_NW", "BJU_DAR_NW", "BJU_TERRA", "KLU_AFBREKENONDER_NW", "KLU_Ass_6IVs_NW", "KLU_BEWIJS_VERHOUDINGEN_VERZ_NW", "SDU_Advocatenblad_Archief", "KLU_ESV_aaw", "KLU_ESV_ade", "KLU_ESV_akw", "KLU_ESV_aow", "KLU_ESV_awbe", "KLU_ESV_awbz", "KLU_Ass_5IIIC_2007_NW", "KLU_Ass_5IIIC_NW", "KLU_Ass_5I_NW", "KLU_Ass_5IIA_NW", "KLU_T&C_TELCO_NW", "KLU_T&C_RV_NW", "_DUMMY_", "TEST1", "TEST2", "KLU_PG_BW_INV_BOEK_1_NW", "KLU_PG_BW_INV_BOEK_2_NW", "KLU_PG_BW_INV_BOEK_3_NW" } });
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns(new List<string> {"_FREE_", "_FREE_NW_", "BJU_ARBAC_NW"});
            _mockAccessCodePublicSourceMappingProvider.Setup(x => x.GetAccessCodePublicSourceMapping(It.IsAny<int>())).Returns(GetMapping());
            _mockAccessCodeProvider.Setup(x => x.GetExcludedAccessCodesByCompany(It.IsAny<int>())).Returns(new List<string> {"AB_BC_CD_DE_1", "AB_BC_CD_DE_2"});
            _mockAccessCodeCache.Setup(x => x.GetAllAccessCode()).Returns(AccessCodeOptimizerTest.GetAllAccessCodes());
            const string expected = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_* OR \"SDU_Advocatenblad_Archief\")) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))";

            //Act
            var actual = _target.GenerateCompanyAccessCodeSolrFilter(companyId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(expected, actual.Filter);
        }

        /// <summary>
        /// Scenario: Test "GenerateUserAccessCodeSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateUserAccessCodeSolrFilterTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 11109;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(new AccessCodeDetail { AccessCodes = new List<string> { "Internal_2_NW", "EUR_FUTD", "EUR_JUTD", "EUR_BALANS_NW", "EUR_BB_NW", "EUR_DUDA_NW", "EUR_FUTD_NW", "BJU_DAR_NW", "BJU_TERRA", "KLU_AFBREKENONDER_NW", "KLU_Ass_6IVs_NW", "KLU_BEWIJS_VERHOUDINGEN_VERZ_NW", "SDU_Advocatenblad_Archief", "KLU_ESV_aaw", "KLU_ESV_ade", "KLU_ESV_akw", "KLU_ESV_aow", "KLU_ESV_awbe", "KLU_ESV_awbz", "KLU_Ass_5IIIC_2007_NW", "KLU_Ass_5IIIC_NW", "KLU_Ass_5I_NW", "KLU_Ass_5IIA_NW", "KLU_T&C_TELCO_NW", "KLU_T&C_RV_NW", "_DUMMY_", "TEST1", "TEST2", "KLU_PG_BW_INV_BOEK_1_NW", "KLU_PG_BW_INV_BOEK_2_NW", "KLU_PG_BW_INV_BOEK_3_NW" } });
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns(new List<string> { "_FREE_", "_FREE_NW_", "BJU_ARBAC_NW" });
            _mockAccessCodePublicSourceMappingProvider.Setup(x => x.GetAccessCodePublicSourceMapping(It.IsAny<int>())).Returns(GetMapping());
            _mockAccessCodeProvider.Setup(x => x.GetExcludedAccessCodesByCompany(It.IsAny<int>())).Returns(new List<string> { "AB_BC_CD_DE_1", "AB_BC_CD_DE_2" });
            _mockAccessCodeCache.Setup(x => x.GetAllAccessCode()).Returns(AccessCodeOptimizerTest.GetAllAccessCodes());
            const string expected = "(((AccessCode:(\"_FREE_\") AND Source:(\"Rechtspraak.nl\" OR \"www.domjur.nl\" OR \"Europese Unie\")) OR (AccessCode:(\"_FREE_NW_\") AND Source:(\"ProtectedContent\")) OR (AccessCode:(\"BJU_ARBAC_NW\") AND Source:(\"ARBAC\")) OR AccessCode:(\"Internal_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_* OR \"SDU_Advocatenblad_Archief\")) AND NOT AccessCode:(\"AB_BC_CD_DE_1\" OR \"AB_BC_CD_DE_2\"))";

            //Act
            var actual = _target.GenerateUserAccessCodeSolrFilter(companyId, userId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(expected, actual.Filter);
        }

        /// <summary>
        /// Scenario: Test "GenerateUserAccessCodeSolrFilter" method when no deviation
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateUserAccessCodeSolrFilterWhenNoDeviationTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 11109;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(new AccessCodeDetail());
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns(new List<string>());
            _mockAccessCodeProvider.Setup(x => x.GetExcludedAccessCodesByCompany(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GenerateUserAccessCodeSolrFilter(companyId, userId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual("AccessCode:(\"_NO_ACCESS_\")", actual.Filter);
        }

        /// <summary>
        /// Scenario: Test "GenerateCompanyAccessCodeSolrFilter" method when no access to any access code
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateCompanyAccessCodeSolrFilterWhenNoAccessTest()
        {
            //Arrange
            const int companyId = 2;
            const bool fetchAllSubSiteCode = false;
            _mockAccessCodeProvider.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(new AccessCodeDetail());
            _mockAccessCodeProvider.Setup(x => x.GetFreeAccessCodes(It.IsAny<int>())).Returns<List<string>>(null);
            _mockAccessCodeProvider.Setup(x => x.GetExcludedAccessCodesByCompany(It.IsAny<int>())).Returns<List<string>>(null);
            const string expected = "AccessCode:(\"_NO_ACCESS_\")";

            //Act
            var actual = _target.GenerateCompanyAccessCodeSolrFilter(companyId, fetchAllSubSiteCode);

            //Assert
            Assert.AreEqual(expected, actual.Filter);
        }

        /// <summary>
        /// Scenario: Test "GenerateExcludedSourcesSolrFilter" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateExcludedSourcesSolrFilterTest()
        {
            //Arrange
            _mockAccessCodeProvider.Setup(x => x.GetExcludedSourcesId()).Returns(new List<int> { 1422});
            const string expected = "NOT SourceID:(\"1422\")";

            //Act
            var actual = _target.GenerateExcludedSourcesSolrFilter();

            //Assert
            Assert.AreEqual(expected, actual.Filter);
        }

        /// <summary>
        /// Scenario: Test "GenerateAccessCodeSolrFilterForDossier" method
        /// Expectation: Result should be same expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateAccessCodeSolrFilterForDossierTest()
        {
            //Arrange
            const long dossierId = 538;
            const int userId = 11109;
            const string filter = "AccessCode:(\"SDU_COM_ARBEID\")";
            const string expected = "(AccessCode:(\"SDU_COM_ARBEID\") OR AccessCode:(\"DOSSIER_NOTE_538_PUBLIC\" OR \"DOSSIER_NOTE_538_11109\"))";
            _mockAccessCodeProvider.Setup(x => x.GetDossierNoteAccessCodes(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<string> {"DOSSIER_NOTE_538_PUBLIC", "DOSSIER_NOTE_538_11109"});

            //Act
            var actual = _target.GenerateAccessCodeSolrFilterForDossier(dossierId, userId, filter);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Gets the mapping.
        /// </summary>
        /// <returns>
        /// Returns mapping
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Dictionary<string, List<string>> GetMapping()
        {
            var mapping = new Dictionary<string, List<string>>
                {
                    {"_FREE_", new List<string> {"Rechtspraak.nl", "www.domjur.nl", "Europese Unie"}}, 
                    {"_FREE_NW_", new List<string> {"ProtectedContent"}}, 
                    {"BJU_ARBAC_NW", new List<string> {"ARBAC"}}
                };
            return mapping;
        }

        #endregion
    }
}
