using LI.BusinessLayer.Report.WoltersKluwerCollections;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.BusinessLayer.Test.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report excel generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class WoltersKluwerCollectionsReportExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private WoltersKluwerCollectionsReportExcelGenerator _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new WoltersKluwerCollectionsReportExcelGenerator("LI")
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Scenario: Request to export with report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to export with report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetReportDataTest()
        {
            //Act
            var actual = _target.Generate(GetWoltersKluwerCollectionsReportData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the wolters kluwer collections report data.
        /// </summary>
        /// <returns>
        /// Returns Wolters kluwer collections report data
        /// </returns>
        private static WoltersKluwerCollectionsReportResponse GetWoltersKluwerCollectionsReportData()
        {
            var woltersKluwerCollectionsReportResponse = new WoltersKluwerCollectionsReportResponse
            {
                TotalRows = 5
            };
            var response = new WoltersKluwerCollectionsReportData
            {
                SourceType = "BLOG",
                LawArea = "Arbeids/Sociaal Recht",
                Publication = "Blog - Dirkzwager Pensioen",
                CollectionName = "NJ"
            };
            woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Add(response);
            var data = new WoltersKluwerCollectionsReportData
            {
                SourceType = "BLOG",
                LawArea = "Arbeids/Sociaal Recht",
                Publication = "Blog - Dirkzwager Pensioen",
                CollectionName = "NJ"
            };
            woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Add(data);
            var reportData = new WoltersKluwerCollectionsReportData
            {
                SourceType = "BLOG",
                LawArea = "Arbeids/Sociaal Recht",
                Publication = "Blog - Dirkzwager Pensioen",
                CollectionName = "Kluwer - Collectie Banking & Finance Compleet *"
            };
            woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Add(reportData);
            var details = new WoltersKluwerCollectionsReportData
            {
                SourceType = "BLOG",
                LawArea = "Arbeids/Sociaal Recht",
                Publication = "Blog - Dirkzwager Pensioen",
                CollectionName = "Kluwer - Collectie Banking & Finance Expert"
            };
            woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Add(details);
            return woltersKluwerCollectionsReportResponse;
        }

        #endregion

    }
}
