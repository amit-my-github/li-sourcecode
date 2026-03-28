using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Reports.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier report provider test class
    /// </summary>
    [TestClass]
    public class DossierReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierReportProvider _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock export dossier report provider
        /// </summary>
        private Mock<IExportDossierReportProvider> _mockExportDossierReportProvider;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockExportDossierReportProvider = new Mock<IExportDossierReportProvider>();
            _target = new DossierReportProvider(SubSiteCode.LegalIntelligence, _mockDossierRepository.Object, _mockExportDossierReportProvider.Object)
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
        /// Scenario: Request to get dossiers with ReportRequest model.
        /// Expectation: The GetDossiers function should call GetDossierOverviewReportData from repository and return dossiers data with total count.
        /// </summary>
        [TestMethod]
        public void GetDossiersTest()
        {
            //Arrange
            ReportRequest.ShowDossierId = false;
            _mockDossierRepository.Setup(x => x.GetDossierOverviewReportData(It.IsAny<DossierOverviewReportCriteria>())).Returns(DossierData);

            //Act
            var actual = _target.GetDossiers(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ReportResponse.TotalResult, actual.TotalResult);
            Assert.AreEqual(ReportResponse.Dossiers.Count, actual.Dossiers.Count);
            Assert.AreEqual(null, ReportResponse.Dossiers[0].Id);
            Assert.AreEqual(ReportResponse.Dossiers[0].Name, actual.Dossiers[0].Name);
            Assert.AreEqual(ReportResponse.Dossiers[0].Owner, actual.Dossiers[0].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[0].SharingType, actual.Dossiers[0].SharingType);
            Assert.AreEqual(ReportResponse.Dossiers[0].TotalDocuments, actual.Dossiers[0].TotalDocuments);
            Assert.AreEqual(ReportResponse.Dossiers[0].SharedUserCount, actual.Dossiers[0].SharedUserCount);
            Assert.AreEqual(ReportResponse.Dossiers[1].Name, actual.Dossiers[1].Name);
            Assert.AreEqual(ReportResponse.Dossiers[1].Owner, actual.Dossiers[1].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[1].SharingType, actual.Dossiers[1].SharingType);
            Assert.AreEqual(ReportResponse.Dossiers[1].TotalDocuments, actual.Dossiers[1].TotalDocuments);
            Assert.AreEqual(ReportResponse.Dossiers[1].SharedUserCount, actual.Dossiers[1].SharedUserCount);
        }

        /// <summary>
        /// Scenario: Request to export with ReportRequest model.
        /// Expectation: The Export function should call GetDossierOverviewReportData from repository and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.GetDossierOverviewReportData(DossierOverviewReportCriteria)).Returns(DossierData);

            //Act
            var actual = _target.Export(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to export with ReportRequest model.
        /// Expectation: The Export function should call GetDossierOverviewReportData from repository.
        /// </summary>
        [TestMethod]
        public void ExportWithNoDataTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.GetDossierOverviewReportData(DossierOverviewReportCriteria)).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });

            //Act
            var actual = _target.Export(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(0, actual.Length, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to get dossiers with null request.
        /// Expectation: The GetDossiers function should return null.
        /// </summary>
        [TestMethod]
        public void GetDossiersForNullRequestTest()
        {
            //Act
            var actual = _target.GetDossiers(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalResult);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        private static DataSet DossierData
        {
            get
            {
                var dossierData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("DossiersData") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("Id");
                dataTable.Columns.Add("Name");
                dataTable.Columns.Add("FullName");
                dataTable.Columns.Add("Type");
                dataTable.Columns.Add("TotalDocs");
                dataTable.Columns.Add("TotalSharedDoc");
                dataTable.Columns.Add("LastChangeddate");
                dataTable.Columns.Add("ParentNewsletterId");
                var dataRow = dataTable.NewRow();
                dataRow["Id"] = 101;
                dataRow["Name"] = "test dossier 1";
                dataRow["FullName"] = "test owner 1";
                dataRow["Type"] = 2501;
                dataRow["TotalDocs"] = 5;
                dataRow["TotalSharedDoc"] = 3;
                dataRow["LastChangeddate"] = DateTime.Now.AddDays(-5);
                dataRow["ParentNewsletterId"] = 0;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Id"] = 102;
                dataRow["Name"] = "test dossier 2";
                dataRow["FullName"] = "test owner 2";
                dataRow["Type"] = 2501;
                dataRow["TotalDocs"] = 3;
                dataRow["TotalSharedDoc"] = 0;
                dataRow["LastChangeddate"] = DateTime.Now.AddDays(-2);
                dataRow["ParentNewsletterId"] = 1234;
                dataTable.Rows.Add(dataRow);
                dossierData.Tables.Add(dataTable);
                dataTable = new DataTable("DossiersTotal") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataRow = dataTable.NewRow();
                dataTable.Columns.Add("Count");
                dataRow["Count"] = 2;
                dataTable.Rows.Add(dataRow);
                dossierData.Tables.Add(dataTable);
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the report request.
        /// </summary>
        /// <value>
        /// The report request.
        /// </value>
        private static ReportRequest ReportRequest
        {
            get
            {
                return new ReportRequest
                {
                    Department = "Department 1",
                    CompanyId = 1,
                    SearchText = null,
                    StartOffset = 0,
                    Sort = DossierReportSortOptions.Name,
                    ShowDossierId = false
                };
            }
        }

        /// <summary>
        /// Gets the dossier overview report criteria.
        /// </summary>
        /// <value>
        /// The dossier overview report criteria.
        /// </value>
        private static DossierOverviewReportCriteria DossierOverviewReportCriteria
        {
            get
            {
                return new DossierOverviewReportCriteria
                {
                    CompanyId = 1,
                    Department = "department 1",
                    PageSize = 2,
                    SearchText = "a",
                    SortOrder = DossierReportSortOptions.Name,
                    StartOffset = 0,
                };
            }
        }

        /// <summary>
        /// Gets the report response.
        /// </summary>
        /// <value>
        /// The report response.
        /// </value>
        private static ReportResponse ReportResponse
        {
            get
            {
                return new ReportResponse
                {
                    Dossiers = DossierReportList,
                    TotalResult = DossierReportList.Count
                };
            }
        }

        /// <summary>
        /// Gets the dossier report list.
        /// </summary>
        /// <value>
        /// The dossier report list.
        /// </value>
        private static List<DossierReport> DossierReportList
        {
            get
            {
                var dossierReportList = new List<DossierReport>();
                var dossierReport = new DossierReport { Name = "test dossier 1", Owner = "test owner 1", TotalDocuments = 5, SharedUserCount = 3, LastChangedDate = DateTime.Now.AddDays(-5), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture) };
                dossierReportList.Add(dossierReport);
                dossierReport = new DossierReport { Name = "test dossier 2", Owner = "test owner 2", TotalDocuments = 3, SharedUserCount = 0, LastChangedDate = DateTime.Now.AddDays(-2), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture) };
                dossierReportList.Add(dossierReport);
                return dossierReportList;
            }
        }

        #endregion
    }
}
