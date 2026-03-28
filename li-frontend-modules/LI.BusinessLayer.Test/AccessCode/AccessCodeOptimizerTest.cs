using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AccessCode
{
    /// <summary>
    /// Access code optimizer test class
    /// </summary>
    [TestClass]
    public class AccessCodeOptimizerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessCodeOptimizer _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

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
            _target = new AccessCodeOptimizer(Core.Common.Constants.SubSiteCode.LegalIntelligence, _mockAccessCodeCache.Object)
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
        /// Scenario: Test "Optimize" method with null
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void OptimizeWithNullTest()
        {
            //Arrange
            const int companyId = 2;

            //Act
            var actual = _target.Optimize(companyId, null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test "Optimize" method when no optimization
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void OptimizeWhenNoOptimizationTest()
        {
            //Arrange
            const int companyId = 2;
            var accessCodes = new List<string> { "Internal_2_NW", "LICATALOG_2_NW", "EUR_FUTD", "EUR_JUTD", "EUR_BALANS_NW", "KLU_BEWIJS_VERHOUDINGEN_VERZ_NW" };
            _mockAccessCodeCache.Setup(x => x.GetAllAccessCode()).Returns(GetAllAccessCodes());
            const string expected = "AccessCode:(\"Internal_2_NW\" OR \"LICATALOG_2_NW\" OR \"EUR_FUTD\" OR \"EUR_JUTD\" OR \"EUR_BALANS_NW\" OR \"KLU_BEWIJS_VERHOUDINGEN_VERZ_NW\")";

            //Act
            var actual = _target.Optimize(companyId, accessCodes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test "Optimize" method scenario 1
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void OptimizeScenario1Test()
        {
            //Arrange
            const int companyId = 2;
            var accessCodes = new List<string> { "Internal_2_NW", "LICATALOG_2_NW", "EUR_FUTD", "EUR_JUTD", "EUR_BALANS_NW", "EUR_BB_NW", "EUR_DUDA_NW", "EUR_FUTD_NW", "BJU_DAR_NW", "KLU_T&C_RV_NW", "_DUMMY_", "TEST1", "TEST2", "KLU_PG_BW_INV_BOEK_1_NW", "KLU_PG_BW_INV_BOEK_2_NW", "KLU_PG_BW_INV_BOEK_3_NW" };
            _mockAccessCodeCache.Setup(x => x.GetAllAccessCode()).Returns(GetAllAccessCodes());
            const string expected = "AccessCode:(\"Internal_2_NW\" OR \"LICATALOG_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR KLU_PG_* OR \"BJU_DAR_NW\" OR \"KLU_T&C_RV_NW\")";

            //Act
            var actual = _target.Optimize(companyId, accessCodes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test "Optimize" method scenario 2
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void OptimizeScenario2Test()
        {
            //Arrange
            const int companyId = 2;
            var accessCodes = new List<string> { "Internal_2_NW", "LICATALOG_2_NW", "EUR_FUTD", "EUR_JUTD", "EUR_BALANS_NW", "EUR_BB_NW", "EUR_DUDA_NW", "EUR_FUTD_NW", "BJU_DAR_NW", "BJU_TERRA", "KLU_AFBREKENONDER_NW", "KLU_Ass_6IVs_NW", "KLU_BEWIJS_VERHOUDINGEN_VERZ_NW", "SDU_Advocatenblad_Archief", "KLU_ESV_aaw", "KLU_ESV_ade", "KLU_ESV_akw", "KLU_ESV_aow", "KLU_ESV_awbe", "KLU_ESV_awbz", "KLU_Ass_5IIIC_2007_NW", "KLU_Ass_5IIIC_NW", "KLU_Ass_5I_NW", "KLU_Ass_5IIA_NW", "KLU_T&C_TELCO_NW", "KLU_T&C_RV_NW", "_DUMMY_", "TEST1", "TEST2", "KLU_PG_BW_INV_BOEK_1_NW", "KLU_PG_BW_INV_BOEK_2_NW", "KLU_PG_BW_INV_BOEK_3_NW" };
            _mockAccessCodeCache.Setup(x => x.GetAllAccessCode()).Returns(GetAllAccessCodes());
            const string expected = "AccessCode:(\"Internal_2_NW\" OR \"LICATALOG_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_* OR \"SDU_Advocatenblad_Archief\")";

            //Act
            var actual = _target.Optimize(companyId, accessCodes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Scenario: Test "Optimize" method scenario 3
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void OptimizeScenario3Test()
        {
            //Arrange
            const int companyId = 2;
            var accessCodes = new List<string> { "Internal_2_NW", "LICATALOG_2_NW", "EUR_FUTD", "EUR_JUTD", "EUR_BALANS_NW", "EUR_BB_NW", "EUR_DUDA_NW", "EUR_FUTD_NW", "BJU_DAR_NW", "BJU_TERRA", "KLU_Ass_6IVs_NW", "KLU_BEWIJS_VERHOUDINGEN_VERZ_NW", "SDU_Advocatenblad_Archief", "KLU_ESV_aaw", "KLU_ESV_ade", "KLU_ESV_akw", "KLU_ESV_aow", "KLU_ESV_awbe", "KLU_ESV_awbz", "KLU_Ass_5IIIC_2007_NW", "KLU_Ass_5IIIC_NW", "KLU_Ass_5I_NW", "KLU_Ass_5IIA_NW", "KLU_T&C_TELCO_NW", "KLU_T&C_RV_NW", "_DUMMY_", "TEST1", "TEST2", "KLU_PG_BW_INV_BOEK_1_NW", "KLU_PG_BW_INV_BOEK_2_NW", "KLU_PG_BW_INV_BOEK_3_NW" };
            _mockAccessCodeCache.Setup(x => x.GetAllAccessCode()).Returns(GetAllAccessCodes());
            const string expected = "AccessCode:(\"Internal_2_NW\" OR \"LICATALOG_2_NW\" OR \"_DUMMY_\" OR \"TEST1\" OR \"TEST2\" OR EUR_* OR BJU_* OR KLU_Ass_* OR KLU_ESV_* OR KLU_T&C_* OR KLU_PG_* OR \"KLU_BEWIJS_VERHOUDINGEN_VERZ_NW\" OR \"SDU_Advocatenblad_Archief\")";

            //Act
            var actual = _target.Optimize(companyId, accessCodes);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, QuerySerializer.Serialize(actual));
        }

        /// <summary>
        /// Gets all access codes.
        /// </summary>
        /// <returns>
        /// Returns access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static DataSet GetAllAccessCodes()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AccessCode", typeof(string));
            var accessCodes = new List<string> { "Internal_2_NW", "LICATALOG_2_NW", "EUR_FUTD", "EUR_JUTD", "EUR_BALANS_NW", "EUR_BB_NW", "EUR_DUDA_NW", "EUR_FUTD_NW", "BJU_DAR_NW", "BJU_TERRA", "KLU_AFBREKENONDER_NW", "KLU_Ass_6IVs_NW", "KLU_BEWIJS_VERHOUDINGEN_VERZ_NW", "SDU_Advocatenblad_Archief", "KLU_ESV_aaw", "KLU_ESV_ade", "KLU_ESV_akw", "KLU_ESV_aow", "KLU_ESV_awbe", "KLU_ESV_awbz", "KLU_Ass_5IIIC_2007_NW", "KLU_Ass_5IIIC_NW", "KLU_Ass_5I_NW", "KLU_Ass_5IIA_NW", "KLU_T&C_TELCO_NW", "KLU_T&C_RV_NW", "_DUMMY_", "TEST1", "TEST2", "KLU_PG_BW_INV_BOEK_1_NW", "KLU_PG_BW_INV_BOEK_2_NW", "KLU_PG_BW_INV_BOEK_3_NW" };
            foreach (var accessCode in accessCodes)
            {
                var row = table.NewRow();
                row["AccessCode"] = accessCode;
                table.Rows.Add(row);
            }
            data.Tables.Add(table);
            return data;
        }

        #endregion
    }
}
