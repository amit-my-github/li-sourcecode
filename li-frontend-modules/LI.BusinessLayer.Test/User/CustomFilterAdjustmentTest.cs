using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Custom filter adjustment test class.
    /// </summary>
    [TestClass]
    public class CustomFilterAdjustmentTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterAdjustment _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock share preselection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfilesRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The mock share preselection profile department repository
        /// </summary>
        private Mock<ISharePreSelectionProfileDepartmentRepository> _mockSharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The custom filter adjustment unit of work
        /// </summary>
        private ICustomFilterAdjustmentUnitOfWork _customFilterAdjustmentUnitOfWork;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertRepository.SetupAllProperties();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfilesRepository>();
            _mockSharePreSelectionProfilesRepository.SetupAllProperties();
            _mockSharePreSelectionProfileDepartmentRepository = new Mock<ISharePreSelectionProfileDepartmentRepository>();
            _mockSharePreSelectionProfileDepartmentRepository.SetupAllProperties();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _customFilterAdjustmentUnitOfWork = new CustomFilterAdjustmentUnitOfWork(_mockAlertRepository.Object, _mockSharePreSelectionProfilesRepository.Object, _mockSharePreSelectionProfileDepartmentRepository.Object, _mockPreSelectionProfilesRepository.Object);

            _target = new CustomFilterAdjustment("LI", _customFilterAdjustmentUnitOfWork)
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

        #region Methods

        /// <summary>
        /// Scenario: Adjusts the sharing profile ownership for remove user.
        /// Expectation:  The adjust sharing profile ownership function should call methods from repositories.
        /// </summary>
        [TestMethod]
        public void AdjustCustomFilterOwnershipTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.ChangeAlertOwnerOnDelete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();
            _mockSharePreSelectionProfilesRepository.Setup(x => x.ChangeAlertOwnerOnDelete(It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();

            //Act
            _target.AdjustCustomFilterOwnership(13515, RemoveUserRequest);

            //Assert
            _mockPreSelectionProfilesRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be retrun.
        /// </summary>
        [TestMethod]
        public void AdjustCustomFilterOwnershipForNullRequestTest()
        {
            //Act
            _target.AdjustCustomFilterOwnership(13515, null);

            //Assert
            _mockPreSelectionProfilesRepository.Verify(x => x.ChangeAlertOwnerOnDelete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>()), Times.Never);
            _mockSharePreSelectionProfilesRepository.Verify(x => x.ChangeAlertOwnerOnDelete(It.IsAny<int>(), It.IsAny<List<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Resets the preselection profile sharing test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void ResetCustomFilterSharingTest()
        {
            ResetCustomFilterSharingCommonTest(Alerts);
        }

        /// <summary>
        /// Scenario: Resets the preselection profile sharing external alert test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void ResetCustomFilterSharingExternalAlertTest()
        {
            ResetCustomFilterSharingCommonTest(ExternalAlertsCompany);
        }

        /// <summary>
        /// Scenario: Resets the preselection profile sharing text filter test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void ResetCustomFilterSharingTextFilterTest()
        {
            ResetCustomFilterSharingCommonTest(TextFilterAlerts);
        }

        /// <summary>
        /// Scenario: Resets the preselection profile sharing external preselection profile test.
        /// Expectation: Result should not be null and return success status. 
        /// </summary>
        [TestMethod]
        public void ResetCustomFilterSharingExternalPreSelectionProfileTest()
        {
            ResetCustomFilterSharingCommonTest(ExternalPreSelectionProfileAlerts);
        }

        /// <summary>
        /// Scenario: Resets the preselection profile sharing profile data test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void ResetCustomFilterSharingProfileDataTest()
        {
            ResetCustomFilterSharingCommonTest(ProfileAlerts);
        }

        /// <summary>
        /// Scenario: Resets the preselection profile sharing test.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void ResetCustomFilterSharingExternalPreSelectionProfileUsedAlertsTest()
        {
            ResetCustomFilterSharingCommonTest(ExternalPreSelectionProfileUsedAlerts);
        }


        /// <summary>
        /// Resets the custom filter sharing common test.
        /// </summary>
        /// <param name="externalPreSelectionProfile">The external pre selection profile.</param>
        private void ResetCustomFilterSharingCommonTest(DataSet externalPreSelectionProfile)
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAlertRepository.Setup(x => x.GetUsedProfileData(It.IsAny<int>(), It.IsAny<int>())).Returns(externalPreSelectionProfile);
            _mockAlertRepository.Setup(x => x.UpdateAlertData(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlertPreSelectionProfileMapping(It.IsAny<int>(), It.IsAny<int>()));
            _mockSharePreSelectionProfilesRepository.Setup(x => x.Delete(It.IsAny<int>())).Verifiable();
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.Delete(It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.Update(It.IsAny<int>())).Verifiable();


            //Act
            var actualStatus = _target.ResetCustomFilterSharing(113939, 1);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockAlertRepository.Verify();
            _mockSharePreSelectionProfilesRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockPreSelectionProfilesRepository.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the remove user request.
        /// </summary>
        /// <value>
        /// The remove user request.
        /// </value>
        private static RemoveUserRequest RemoveUserRequest
        {
            get
            {
                return new RemoveUserRequest
                {
                    CompanyId = 1,
                    NewOwnerUserId = 11195,
                    CurrentLoggedInUserId = 113720,
                    ShareProfileIds = ShareProfileIds,
                    UserIds = new List<int>(new[] { 13515 })
                };
            }
        }

        /// <summary>
        /// Gets the alert data.
        /// </summary>
        /// <value>
        /// The alert data.
        /// </value>
        private static DataTable AlertData
        {
            get
            {
                var selectedData = new DataTable("Alerts") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("ID");
                selectedData.Columns.Add("CompID");
                selectedData.Columns.Add("ProfileData");
                selectedData.Columns.Add("TextFilterData");
                selectedData.Columns.Add("PastPreselectionProfileData");
                selectedData.Columns.Add("IsExternalPreSelectionProfileUsed");
                selectedData.Columns.Add("PreselectionProfileID");
                selectedData.Rows.Add(8581, 1, "test", null, null, false, 661);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        private static DataSet Alerts
        {
            get
            {
                var response = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                var alertTable = AlertData;
                response.Tables.Add(alertTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the external company alert data.
        /// </summary>
        /// <value>
        /// The external company alert data.
        /// </value>
        private static DataTable ExternalCompanyAlertData
        {
            get
            {
                var selectedData = new DataTable("Alerts") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("ID");
                selectedData.Columns.Add("CompID");
                selectedData.Columns.Add("ProfileData");
                selectedData.Columns.Add("TextFilterData");
                selectedData.Columns.Add("PastPreselectionProfileData");
                selectedData.Columns.Add("IsExternalPreSelectionProfileUsed");
                selectedData.Columns.Add("PreselectionProfileID");
                selectedData.Rows.Add(8581, 2, "test", null, null, false, 661);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the external alerts company.
        /// </summary>
        /// <value>
        /// The external alerts company.
        /// </value>
        private static DataSet ExternalAlertsCompany
        {
            get
            {
                var response = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                var alertTable = ExternalCompanyAlertData;
                response.Tables.Add(alertTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the external company alert data.
        /// </summary>
        /// <value>
        /// The external company alert data.
        /// </value>
        private static DataTable TextFilterAlertData
        {
            get
            {
                var selectedData = new DataTable("Alerts") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("ID");
                selectedData.Columns.Add("CompID");
                selectedData.Columns.Add("ProfileData");
                selectedData.Columns.Add("TextFilterData");
                selectedData.Columns.Add("PastPreselectionProfileData");
                selectedData.Columns.Add("IsExternalPreSelectionProfileUsed");
                selectedData.Columns.Add("PreselectionProfileID");
                selectedData.Rows.Add(8581, 1, "test", "text", null, false, 661);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the external alerts company.
        /// </summary>
        /// <value>
        /// The external alerts company.
        /// </value>
        private static DataSet TextFilterAlerts
        {
            get
            {
                var response = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                var alertTable = TextFilterAlertData;
                response.Tables.Add(alertTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the external pre selection profile alert data.
        /// </summary>
        /// <value>
        /// The external pre selection profile alert data.
        /// </value>
        private static DataTable ExternalPreSelectionProfileAlertData
        {
            get
            {
                var selectedData = new DataTable("Alerts") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("ID");
                selectedData.Columns.Add("CompID");
                selectedData.Columns.Add("ProfileData");
                selectedData.Columns.Add("TextFilterData");
                selectedData.Columns.Add("PastPreselectionProfileData");
                selectedData.Columns.Add("IsExternalPreSelectionProfileUsed");
                selectedData.Columns.Add("PreselectionProfileID");
                selectedData.Rows.Add(8581, 1, "test", "text", null, true, 661);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the external pre selection profile alerts.
        /// </summary>
        /// <value>
        /// The external pre selection profile alerts.
        /// </value>
        private static DataSet ExternalPreSelectionProfileAlerts
        {
            get
            {
                var response = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                var alertTable = ExternalPreSelectionProfileAlertData;
                response.Tables.Add(alertTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the external pre selection profile alert data.
        /// </summary>
        /// <value>
        /// The external pre selection profile alert data.
        /// </value>
        private static DataTable ProfileAlertData
        {
            get
            {
                var selectedData = AlertDataTable;
                selectedData.Rows.Add(8581, 1, "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]", "text", null, false, 661);
                selectedData.Rows.Add(8581, 1, "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]", "text", null, false, 661);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the share profile ids.
        /// </summary>
        /// <value>
        /// The share profile ids.
        /// </value>
        private static Dictionary<int, ICollection<int>> ShareProfileIds
        {
            get
            {
                var shareProfileIdist = new Dictionary<int, ICollection<int>>();
                {
                    shareProfileIdist.Add(13515, new Collection<int> { 8625, 8626 });
                }
                return shareProfileIdist;
            }
        }

        /// <summary>
        /// Gets the external pre selection profile alerts.
        /// </summary>
        /// <value>
        /// The external pre selection profile alerts.
        /// </value>
        private static DataSet ProfileAlerts
        {
            get
            {
                var response = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                var alertTable = ProfileAlertData;
                response.Tables.Add(alertTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the external pre selection profile used alert data.
        /// </summary>
        /// <value>
        /// The external pre selection profile used alert data.
        /// </value>
        private static DataTable ExternalPreSelectionProfileUsedAlertData
        {
            get
            {
                var selectedData = AlertDataTable;
                selectedData.Rows.Add(8581, 1, "test", null, null, true, 661);
                selectedData.Rows.Add(8581, 1, "test", null, null, false, 661);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the alert data table.
        /// </summary>
        /// <value>
        /// The alert data table.
        /// </value>
        private static DataTable AlertDataTable
        {
            get
            {
                var selectedData = new DataTable("Alerts") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("ID");
                selectedData.Columns.Add("CompID");
                selectedData.Columns.Add("ProfileData");
                selectedData.Columns.Add("TextFilterData");
                selectedData.Columns.Add("PastPreselectionProfileData");
                selectedData.Columns.Add("IsExternalPreSelectionProfileUsed");
                selectedData.Columns.Add("PreselectionProfileID");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the external pre selection profile used alerts.
        /// </summary>
        /// <value>
        /// The external pre selection profile used alerts.
        /// </value>
        private static DataSet ExternalPreSelectionProfileUsedAlerts
        {
            get
            {
                var response = new DataSet("Alerts") { Locale = CultureInfo.InvariantCulture };
                var alertTable = ExternalPreSelectionProfileUsedAlertData;
                response.Tables.Add(alertTable);
                return response;
            }
        }
        #endregion

    }
}
