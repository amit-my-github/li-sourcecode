using LI.BusinessLayer.Report.PublicationAccess;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.PublicationAccess
{
    /// <summary>
    /// Excel generator test class
    /// </summary>
    [TestClass]
    public class ExcelGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExcelGenerator _target;

        /// <summary>
        /// The not yet active
        /// </summary>
        private const string NotYetActive = "Not yet active";

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ExcelGenerator("LI")
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Act
            var actual = _target.Export(GetExportReportData(false));

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method when publisher admin request for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void PublisherAdminExportRequestTest()
        {
            //Arrange
            var request = GetExportReportData(true);

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <param name="isPublisherAdminRequest">if set to <c>true</c> [is publisher admin request].</param>
        /// <returns>
        /// Returns Export report data
        /// </returns>
        public static ExportReportData GetExportReportData(bool isPublisherAdminRequest)
        {
            var exportReportData = new ExportReportData {IsPublisherAdminRequest = isPublisherAdminRequest};
            exportReportData.PaidPublicationAccessDetail.AddRange(new List<PublicationAccessDetail>
            {
                new PublicationAccessDetail {PublisherName = "Publisher1", CompanyName = "abc", PublicationTitleName = "Nederlandse Jurisprudentie", DisplayCode = "NJ", PublisherContract = "All-In", Contract = CompanyType.Pilot},
                new PublicationAccessDetail {PublisherName = "Publisher1", CompanyName = "def", PublicationTitleName = "Asser", DisplayCode = "", PublisherContract = string.Empty, Contract = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", CompanyType.Publisher, "(", NotYetActive, ")")}
            });
            exportReportData.FreePublicationAccessDetail.AddRange(new List<PublicationAccessDetail>
            {
                new PublicationAccessDetail {PublisherName = "Publisher1", CompanyName = "abc", PublicationTitleName = "Nederlandse Jurisprudentie", DisplayCode = "NJ", Access = "Geen", Contract = CompanyType.Pilot},
                new PublicationAccessDetail {PublisherName = "Publisher1", CompanyName = "def", PublicationTitleName = "Asser", DisplayCode = "", Access = "Geen", Contract = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", CompanyType.Publisher, "(", NotYetActive, ")")}
            });
            return exportReportData;
        }

        #endregion
    }
}
