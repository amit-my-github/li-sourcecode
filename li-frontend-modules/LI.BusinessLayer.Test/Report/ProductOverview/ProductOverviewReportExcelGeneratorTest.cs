using LI.BusinessLayer.Report.ProductOverview;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.ProductOverview;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.BusinessLayer.Test.Report.ProductOverview
{
    /// <summary>
    /// Product overview report excel generator test.
    /// </summary>
    [TestClass]
    public class ProductOverviewReportExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ProductOverviewReportExcelGenerator _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ProductOverviewReportExcelGenerator("LI")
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
            var actual = _target.Generate(GetProductOverviewReportData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the product overview report data.
        /// </summary>
        /// <returns>
        /// Returns product overview data
        /// </returns>
        private static ProductOverviewReportResponse GetProductOverviewReportData()
        {
            var productOverviewReportResponse = new ProductOverviewReportResponse
            {
                TotalRows = 1
            };
            var response = new ProductOverviewReportData
            {
                AccessType = "Public",
                SourceType = "BLOG",
                LawArea = "Arbeids/Sociaal Recht",
                PublicationName = "Blog - Dirkzwager Pensioen",
                PublisherName = "Diversen",
                SecondaryTitle = "Blogs - Diversen",
                Id = "source-3241",
                SourceId = 3241,
                PublicationDate = "8/27/2014 11:40:18 AM",
                IssueYear = "2014"
            };
            productOverviewReportResponse.ProductOverviewReportData.Add(response);
            return productOverviewReportResponse;
        }

        #endregion
    }
}
