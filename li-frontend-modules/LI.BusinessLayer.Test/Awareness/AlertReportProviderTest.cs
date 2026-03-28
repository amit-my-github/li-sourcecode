using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Reports.Alert;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert report provider test class
    /// </summary>
    [TestClass]
    public class AlertReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertReportProvider _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock export alert report provider
        /// </summary>
        private Mock<IExportAlertReportProvider> _mockExportAlertReportProvider;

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
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockExportAlertReportProvider = new Mock<IExportAlertReportProvider>();
            _target = new AlertReportProvider(SubSiteCode.LegalIntelligence, _mockAlertRepository.Object, _mockExportAlertReportProvider.Object)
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
        /// Scenario: Test get alerts method when null request. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAlertsNullRequestTest()
        {
            //Act
            var actual = _target.GetAlerts(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to get alerts with ReportRequest model.
        /// Expectation: The GetAlerts function should call GetAlertOverviewReportData from repository and return alerts data with total count.
        /// </summary>
        [TestMethod]
        public void GetAlertsTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAlertOverviewReportData(It.IsAny<AlertOverviewReportCriteria>())).Returns(AlertData);

            //Act
            var actual = _target.GetAlerts(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ReportResponse.TotalResult, actual.TotalResult);
            Assert.AreEqual(ReportResponse.Alerts.Count, actual.Alerts.Count);
            Assert.AreEqual(ReportResponse.Alerts[0].Id, actual.Alerts[0].Id);
            Assert.AreEqual(ReportResponse.Alerts[0].Name, actual.Alerts[0].Name);
            Assert.AreEqual(ReportResponse.Alerts[0].SharingType, actual.Alerts[0].SharingType);
            Assert.AreEqual(ReportResponse.Alerts[0].UserName, actual.Alerts[0].UserName);
            Assert.AreEqual(ReportResponse.Alerts[0].FullName, actual.Alerts[0].FullName);
            Assert.AreEqual(ReportResponse.Alerts[0].DateCreated, actual.Alerts[0].DateCreated);
            Assert.AreEqual(ReportResponse.Alerts[0].Status, actual.Alerts[0].Status);
            Assert.AreEqual(ReportResponse.Alerts[1].Id, actual.Alerts[1].Id);
            Assert.AreEqual(ReportResponse.Alerts[1].Name, actual.Alerts[1].Name);
            Assert.AreEqual(ReportResponse.Alerts[1].SharingType, actual.Alerts[1].SharingType);
            Assert.AreEqual(ReportResponse.Alerts[1].UserName, actual.Alerts[1].UserName);
            Assert.AreEqual(ReportResponse.Alerts[1].FullName, actual.Alerts[1].FullName);
            Assert.AreEqual(ReportResponse.Alerts[1].DateCreated, actual.Alerts[1].DateCreated);
            Assert.AreEqual(ReportResponse.Alerts[1].Status, actual.Alerts[1].Status);
        }

        /// <summary>
        /// Scenario: Request to export with ReportRequest model.
        /// Expectation: The Export function should call GetAlertOverviewReportData from repository and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAlertOverviewReportData(AlertOverviewReportCriteria)).Returns(AlertData);

            //Act
            var actual = _target.Export(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to export with ReportRequest model.
        /// Expectation: The Export function should call GetAlertOverviewReportData from repository.
        /// </summary>
        [TestMethod]
        public void ExportWithNoDataTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.GetAlertOverviewReportData(AlertOverviewReportCriteria)).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });

            //Act
            var actual = _target.Export(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(0, actual.Length, "Result should not be null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// The alert data.
        /// </value>
        private static DataSet AlertData
        {
            get
            {
                var alertData = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable("AlertData") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();

                dataTable.Columns.Add("Id", typeof(int));
                dataTable.Columns.Add("UserId", typeof(int));
                dataTable.Columns.Add("Department", typeof(string));
                dataTable.Columns.Add("UserName", typeof(string));
                dataTable.Columns.Add("FullName", typeof(string));
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("TotalSharedDocuments", typeof(int));
                dataTable.Columns.Add("Type", typeof(int));
                dataTable.Columns.Add("CriteriaModifiedOn", typeof(DateTime));
                dataTable.Columns.Add("DateCreated", typeof(DateTime));
                dataTable.Columns.Add("Active", typeof(bool));
                dataTable.Columns.Add("SendAlertEmail", typeof(bool));
                dataTable.Columns.Add("Code", typeof(string));
                dataTable.Columns.Add("SearchType", typeof(string));

                var dataRow = dataTable.NewRow();

                dataRow["Id"] = 101;
                dataRow["UserId"] = 23;
                dataRow["Name"] = "test alert 1";
                dataRow["SearchType"] = SearchType.Basic;
                dataRow["UserName"] = "test user 1";
                dataRow["FullName"] = "test owner 1";
                dataRow["Type"] = SharingTypes.Private;
                dataRow["TotalSharedDocuments"] = 2;
                dataRow["DateCreated"] = new DateTime(2016, 1, 15, 1, 30, 0);
                dataRow["Active"] = true;
                dataRow["SendAlertEmail"] = false;

                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();

                dataRow["Id"] = 103;
                dataRow["UserId"] = 34;
                dataRow["Name"] = "test alert 2";
                dataRow["SearchType"] = SearchType.Library;
                dataRow["UserName"] = "test user 2";
                dataRow["FullName"] = "test owner 2";
                dataRow["Type"] = SharingTypes.Group;
                dataRow["TotalSharedDocuments"] = 3;
                dataRow["DateCreated"] = new DateTime(2015, 12, 20, 5, 0, 0);
                dataRow["Active"] = false;
                dataRow["SendAlertEmail"] = true;

                dataTable.Rows.Add(dataRow);

                alertData.Tables.Add(dataTable);

                dataTable = new DataTable("AlertTotal") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();

                dataRow = dataTable.NewRow();
                dataTable.Columns.Add("Count");
                dataRow["Count"] = 2;

                dataTable.Rows.Add(dataRow);

                alertData.Tables.Add(dataTable);
                return alertData;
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
                    StartOffset = 0,
                    Sort = AlertReportSortOptions.Name
                };
            }
        }

        /// <summary>
        /// Gets the alert overview report criteria.
        /// </summary>
        /// <value>
        /// The alert overview report criteria.
        /// </value>
        private static AlertOverviewReportCriteria AlertOverviewReportCriteria
        {
            get
            {
                return new AlertOverviewReportCriteria
                {
                    CompanyId = 1,
                    Department = "department 1",
                    PageSize = 2,
                    SortOrder = AlertReportSortOptions.Name,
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
                    Alerts = AlertReportList,
                    TotalResult = AlertReportList.Count
                };
            }
        }

        /// <summary>
        /// Gets the alert report list.
        /// </summary>
        /// <value>
        /// The alert report list.
        /// </value>
        private static List<AlertReport> AlertReportList
        {
            get
            {
                var alertReportList = new List<AlertReport>();
                var alertReport = new AlertReport { Id = 101, UserId = 23, Name = "test alert 1", UserName = "test user 1", FullName = "test owner 1", DateCreated = new DateTime(2016, 1, 15, 1, 30, 0), SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture), TotalSharedDocuments = 2, Status = "No e-mails" };
                alertReportList.Add(alertReport);
                alertReport = new AlertReport { Id = 103, UserId = 34, Name = "test alert 2", UserName = "test user 2", FullName = "test owner 2", DateCreated = new DateTime(2015, 12, 20, 5, 0, 0), SharingType = SharingTypes.Group.ToString(CultureInfo.InvariantCulture), TotalSharedDocuments = 3, Status = string.Empty };
                alertReportList.Add(alertReport);
                return alertReportList;
            }
        }

        #endregion
    }
}
