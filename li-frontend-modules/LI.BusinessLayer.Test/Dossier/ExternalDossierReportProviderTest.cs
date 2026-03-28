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
    /// External dossier report provider test class
    /// </summary>
    [TestClass]
    public class ExternalDossierReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExternalDossierReportProvider _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock external dossier notification sender
        /// </summary>
        private Mock<IExternalDossierNotificationSender> _mockExternalDossierNotificationSender;

        /// <summary>
        /// The mock export external dossier report provider
        /// </summary>
        private Mock<IExportExternalDossierReportProvider> _mockExportExternalDossierReportProvider;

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
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockExternalDossierNotificationSender = new Mock<IExternalDossierNotificationSender>();
            _mockExportExternalDossierReportProvider = new Mock<IExportExternalDossierReportProvider>();
            _target = new ExternalDossierReportProvider(SubSiteCode.LegalIntelligence, _mockDossierRepository.Object, _mockExportExternalDossierReportProvider.Object, _mockSharedDossierRepository.Object, _mockExternalDossierNotificationSender.Object)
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
        /// Scenario: Request to get dossiers with ExternalDossierReportRequest model.
        /// Expectation: The GetExternalDossiers function should call GetExternalDossierData from repository and return dossiers data with total count.
        /// </summary>
        [TestMethod]
        public void GetExternalDossiersTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.GetExternalDossierData(It.IsAny<ExternalDossierReportCriteria>())).Returns(DossierData);

            //Act
            var actual = _target.GetExternalDossiers(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ReportResponse.TotalResult, actual.TotalResult);
            Assert.AreEqual(ReportResponse.Dossiers.Count, actual.Dossiers.Count);
            Assert.AreEqual(ReportResponse.Dossiers[0].CompanyName, actual.Dossiers[0].CompanyName);
            Assert.AreEqual(ReportResponse.Dossiers[0].Owner, actual.Dossiers[0].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[0].DossierName, actual.Dossiers[0].DossierName);
            Assert.AreEqual(ReportResponse.Dossiers[0].ApprovalStatus, actual.Dossiers[0].ApprovalStatus);
            Assert.AreEqual(ReportResponse.Dossiers[0].SharedUserEmail, actual.Dossiers[0].SharedUserEmail);
            Assert.AreEqual(ReportResponse.Dossiers[1].CompanyName, actual.Dossiers[1].CompanyName);
            Assert.AreEqual(ReportResponse.Dossiers[1].Owner, actual.Dossiers[1].Owner);
            Assert.AreEqual(ReportResponse.Dossiers[1].DossierName, actual.Dossiers[1].DossierName);
            Assert.AreEqual(ReportResponse.Dossiers[1].ApprovalStatus, actual.Dossiers[1].ApprovalStatus);
            Assert.AreEqual(ReportResponse.Dossiers[1].SharedUserEmail, actual.Dossiers[1].SharedUserEmail);
        }


        /// <summary>
        /// Scenario: Request to get external dossiers with null request.
        /// Expectation: The GetExternalDossiers function should return null.
        /// </summary>
        [TestMethod]
        public void GetExternalDossiersForNullRequestTest()
        {
            //Act
            var actual = _target.GetExternalDossiers(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalResult);
        }

        /// <summary>
        /// Scenario: Request to export with ExternalDossierReportRequest model.
        /// Expectation: The Export function should call GetDossierOverviewReportData from repository and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            _mockDossierRepository.Setup(x => x.GetExternalDossierData(DossierOverviewReportCriteria)).Returns(DossierData);

            //Act
            var actual = _target.Export(ReportRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null.");
        }

        /// <summary>
        /// Scenario: Request to export with  null request.
        /// Expectation: The Export function should return Empty.
        /// </summary>
        [TestMethod]
        public void ExportForEmptyRequestTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Request to export with ExternalDossierReportRequest model.
        /// Expectation: The Export function should call GetDossierOverviewReportData from repository and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void UpdateApprovalStatusTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.UpdateApprovalStatus(It.IsAny<ExternalDossierReportCriteria>())).Returns(1);
            _mockExternalDossierNotificationSender.Setup(x => x.SendStatusChangeNotificationToUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>())).Returns(true);
            //Act
            var actual = _target.UpdateApprovalStatus(ReportRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test for Update approvalstatus.
        /// Expectation: returns message as failure when update approval request is invalid.
        /// </summary>
        [TestMethod]
        public void UpdateApprovalStatusFailureTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.UpdateApprovalStatus(It.IsAny<ExternalDossierReportCriteria>())).Returns(0);

            //Act
            var actual = _target.UpdateApprovalStatus(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test for update approval status for company admin.
        /// Expectation: Result should not null and status is failure
        /// </summary>
        [TestMethod]
        public void UpdateApprovalStatusForCompanyAdminTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.UpdateApprovalStatus(It.IsAny<ExternalDossierReportCriteria>())).Returns(1);
            _mockExternalDossierNotificationSender.Setup(x => x.SendStatusChangeNotificationToUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetExternalDossierData(It.IsAny<ExternalDossierReportCriteria>())).Returns(DossierData);

            //Act
            var actual = _target.UpdateApprovalStatus(ReportRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test for update incorrect approval status for company admin.
        /// Expectation: Result should not null and status is failure
        /// </summary>
        [TestMethod]
        public void UpdateIncorrectApprovalStatusForCompanyAdminTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.UpdateApprovalStatus(It.IsAny<ExternalDossierReportCriteria>())).Returns(1);
            _mockExternalDossierNotificationSender.Setup(x => x.SendStatusChangeNotificationToUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetExternalDossierData(It.IsAny<ExternalDossierReportCriteria>())).Returns((DataSet)null);

            //Act
            var actual = _target.UpdateApprovalStatus(ReportIncorrectApprovalStatusRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test for update approval status for company admin with dossier data null.
        /// Expectation: Result should not null and status is successful
        /// </summary>
        [TestMethod]
        public void UpdateApprovalStatusForCompanyAdminDossierDataNullTest()
        {
            //Arrange
            _mockSharedDossierRepository.Setup(x => x.UpdateApprovalStatus(It.IsAny<ExternalDossierReportCriteria>())).Returns(1);
            _mockExternalDossierNotificationSender.Setup(x => x.SendStatusChangeNotificationToUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetExternalDossierData(It.IsAny<ExternalDossierReportCriteria>())).Returns((DataSet)null);

            //Act
            var actual = _target.UpdateApprovalStatus(ReportRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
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
                {
                    var dataTable = new DataTable("DossiersData") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("ID");
                    dataTable.Columns.Add("COMPANYNAME");
                    dataTable.Columns.Add("OWNERNAME");
                    dataTable.Columns.Add("DOSSIERNAME");
                    dataTable.Columns.Add("APPROVALSTATUS");
                    dataTable.Columns.Add("SHAREDUSEREMAIL");
                    var dataRow = dataTable.NewRow();
                    dataRow["ID"] = 101;
                    dataRow["COMPANYNAME"] = "Terranova";
                    dataRow["OWNERNAME"] = "Test owner";
                    dataRow["DOSSIERNAME"] = "External-Company-Sharing-Dossier-2";
                    dataRow["APPROVALSTATUS"] = "ACCEPTED";
                    dataRow["SHAREDUSEREMAIL"] = "contentadmin@li.comx";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["ID"] = 102;
                    dataRow["COMPANYNAME"] = "Gladiators";
                    dataRow["OWNERNAME"] = "Test owner";
                    dataRow["DOSSIERNAME"] = "Plug-Pending-Note-In-LastPage-Withoutheader";
                    dataRow["APPROVALSTATUS"] = "ACCEPTED";
                    dataRow["SHAREDUSEREMAIL"] = "contentadmin@li.comx";
                    dataTable.Rows.Add(dataRow);
                    dossierData.Tables.Add(dataTable);
                    dataTable = new DataTable("DossiersTotal") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataRow = dataTable.NewRow();
                    dataTable.Columns.Add("Count");
                    dataRow["Count"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dossierData.Tables.Add(dataTable);
                }
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the report request.
        /// </summary>
        /// <value>
        /// The report request.
        /// </value>
        private static ExternalDossierReportRequest ReportRequest
        {
            get
            {
                return new ExternalDossierReportRequest
                {

                    CompanyId = 1,
                    StartOffset = 0,
                    IsCompanyAdmin = true,
                    Sort = ExternalDossierReportSortOptions.Name,
                    ApprovalStatus = ExternalDossierSharingApprovalStatus.Rejected
                };
            }
        }

        /// <summary>
        /// Gets the report incorrect approval status request.
        /// </summary>
        /// <value>
        /// The report incorrect approval status request.
        /// </value>
        private static ExternalDossierReportRequest ReportIncorrectApprovalStatusRequest
        {
            get
            {
                return new ExternalDossierReportRequest
                {

                    CompanyId = 1,
                    StartOffset = 0,
                    IsCompanyAdmin = true,
                    Sort = ExternalDossierReportSortOptions.Name,
                    ApprovalStatus = ExternalDossierSharingApprovalStatus.Awaited
                };
            }
        }

        /// <summary>
        /// Gets the dossier overview report criteria.
        /// </summary>
        /// <value>
        /// The dossier overview report criteria.
        /// </value>
        private static ExternalDossierReportCriteria DossierOverviewReportCriteria
        {
            get
            {
                return new ExternalDossierReportCriteria
                {
                    CompanyId = 1,
                    PageSize = 2,
                    ApprovalStatus = "ACCEPTED",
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
        private static ExternalDossierReportResponse ReportResponse
        {
            get
            {
                return new ExternalDossierReportResponse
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
        private static List<ExternalDossierReport> DossierReportList
        {
            get
            {
                var dossierReportList = new List<ExternalDossierReport>();
                {
                    var externalReport = new ExternalDossierReport { Id = 101, CompanyName = "Terranova", Owner = "Test owner", DossierName = "External-Company-Sharing-Dossier-2", ApprovalStatus = "ACCEPTED", SharedUserEmail = "contentadmin@li.comx" };
                    dossierReportList.Add(externalReport);
                    externalReport = new ExternalDossierReport { Id = 102, CompanyName = "Gladiators", Owner = "Test owner", DossierName = "Plug-Pending-Note-In-LastPage-Withoutheader", ApprovalStatus = "ACCEPTED", SharedUserEmail = "contentadmin@li.comx" };
                    dossierReportList.Add(externalReport);
                }
                return dossierReportList;
            }
        }

        #endregion
    }
}
