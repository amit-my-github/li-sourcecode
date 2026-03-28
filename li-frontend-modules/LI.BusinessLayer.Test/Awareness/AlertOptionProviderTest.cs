using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert option provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertOptionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertOptionProvider _target;

        /// <summary>
        /// The alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAlertAuthorization.SetupAllProperties();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _target = new AlertOptionProvider(SubSiteCode.LegalIntelligence, _mockAlertAuthorization.Object, _mockAlertRepository.Object, _mockSubSiteInformation.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test GetAlertOptionNullTest action when user pass alert object as null options not found.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetAlertOptionNullTest()
        {
            //Act
            var actual = _target.GetAlertOption(null);

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionForUnauthorizedUserTest action for  get alert option method for unauthorized user. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAlertOptionForUnauthorizedUserTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetAlertOption(AlertOptionRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionNoAlertOptionTest action for get alert method when alert not found. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAlertOptionNoAlertOptionTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertsInformationForPreview(It.IsAny<List<int>>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetAlertOption(AlertOptionRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionForShowSharingLinkTest action when user alert options found with ShowSharingLink.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetAlertOptionForShowSharingLinkTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertSharedUsersWithWriteAccess(It.IsAny<int>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertsInformationForPreview(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(GetAlertsInformationForPreviewDatasetResult());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO {ID = 1, Name = "Legal Intelligence", Code = "LI", DefaultTheme = "Red", IsDefault = true});

            //Act
            var actual = _target.GetAlertOption(AlertOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(1, actual.AlertOptionResponseMetadata.Count);
            Assert.AreEqual(true, actual.AlertOptionResponseMetadata.ElementAt(0).ShowSharingLink);
            Assert.AreEqual(true, actual.AlertOptionResponseMetadata.ElementAt(0).IsAlertSharedWithOtherUser);
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionForIsShowChangeSearchLinkTest action when user alert options found with IsShowChangeSearchLink.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetAlertOptionForIsShowChangeSearchLinkTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertSharedUsersWithWriteAccess(It.IsAny<int>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertsInformationForPreview(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(GetAlertsInformationForIsShowChangeSearchLinkDatasetResult());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO {ID = 1, Name = "Legal Intelligence", Code = "LI", DefaultTheme = "Red", IsDefault = true});

            //Act
            var actual = _target.GetAlertOption(AlertOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(1, actual.AlertOptionResponseMetadata.Count);
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionTest action when user alert options found.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetAlertOptionTest()
        {
            //Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertSharedUsersWithWriteAccess(It.IsAny<int>())).Returns(1);
            _mockAlertRepository.Setup(x => x.GetAlertsInformationForPreview(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(GetAlertsInformationForPreviewDataset());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO {ID = 1, Name = "Legal Intelligence", Code = "LI", DefaultTheme = "Red", IsDefault = true});
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(CompanyType.Alumni);

            //Act
            var actual = _target.GetAlertOption(AlertOptionRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(1, actual.AlertOptionResponseMetadata.Count);
            Assert.IsFalse(actual.AlertOptionResponseMetadata.ElementAt(0).ShowSharingLink);
            Assert.IsFalse(actual.AlertOptionResponseMetadata.ElementAt(0).ShowChangeOwner);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the alert option request.
        /// </summary>
        /// <value>
        /// The alert option request.
        /// </value>
        private static AlertOptionRequest AlertOptionRequest
        {
            get
            {
                var alertOptionRequest = new AlertOptionRequest
                {
                    UserId = 114734
                };
                alertOptionRequest.AlertIds.AddRange( new List<int>{ 9556 });
                return alertOptionRequest;
            }
        }

        /// <summary>
        /// Gets the alerts information for preview dataset.
        /// </summary>
        /// <returns>
        /// Returns data set
        /// </returns>
        private static DataSet GetAlertsInformationForPreviewDataset()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertsInformationForPreviewStructure();
            table.TableName = "Table1";
            var row = table.NewRow();
            row["Name"] = "00000_cmp_test";
            row["UserID"] = 1;
            row["SendAlertEmail"] = true;
            row["SearchType"] = "comprehensive search";
            row["Owner"] = "Monika Patel";
            row["ToMeSharedAsUser"] = "W";
            row["ToMeSharedAsDept"] = "W";
            row["AlertId"] = 9556;
            table.Rows.Add(row);
            data.Tables.Add(table);

            var sharedAlertsTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            sharedAlertsTable.Columns.Add("UserID", typeof(int));
            sharedAlertsTable.Columns.Add("AlertID", typeof(int));
            sharedAlertsTable.Columns.Add("AlertsSent", typeof(int));
            sharedAlertsTable.Columns.Add("IsSubscribedForEmail", typeof(bool));
            sharedAlertsTable.Locale = CultureInfo.InvariantCulture;
            sharedAlertsTable.TableName = "SharedAlertsTable";
            var secondRow = sharedAlertsTable.NewRow();
            secondRow["UserID"] = 1;
            secondRow["AlertID"] = 9556;
            secondRow["AlertsSent"] = 0;
            secondRow["IsSubscribedForEmail"] = true;
            sharedAlertsTable.Rows.Add(secondRow);
            data.Tables.Add(sharedAlertsTable);
            return data;
        }

        /// <summary>
        /// Gets the alerts information for preview dataset.
        /// </summary>
        /// <returns>
        /// Returns data set
        /// </returns>
        private static DataSet GetAlertsInformationForPreviewDatasetResult()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertsInformationForPreviewStructure();
            table.TableName = "Table1";
            var row = table.NewRow();
            row["Name"] = "00000_cmp_test";
            row["UserID"] = 114734;
            row["SendAlertEmail"] = true;
            row["SearchType"] = "comprehensive search";
            row["Owner"] = "Monika Patel";
            row["ToMeSharedAsUser"] = "W";
            row["ToMeSharedAsDept"] = "W";
            row["AlertId"] = 9556;
            row["TotalUserShared"] = 2;
            table.Rows.Add(row);
            data.Tables.Add(table);

            var sharedAlertsTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            sharedAlertsTable.Columns.Add("UserID", typeof(int));
            sharedAlertsTable.Columns.Add("AlertID", typeof(int));
            sharedAlertsTable.Columns.Add("AlertsSent", typeof(int));
            sharedAlertsTable.Columns.Add("IsSubscribedForEmail", typeof(bool));
            sharedAlertsTable.Locale = CultureInfo.InvariantCulture;
            sharedAlertsTable.TableName = "SharedAlertsTable";
            var secondRow = sharedAlertsTable.NewRow();
            secondRow["UserID"] = 114734;
            secondRow["AlertID"] = 9556;
            secondRow["AlertsSent"] = 0;
            secondRow["IsSubscribedForEmail"] = true;
            sharedAlertsTable.Rows.Add(secondRow);
            data.Tables.Add(sharedAlertsTable);
            return data;
        }
        
        /// <summary>
        /// Gets the alerts information for is show change search link dataset result.
        /// </summary>
        /// <returns>
        /// Returns data set
        /// </returns>
        private static DataSet GetAlertsInformationForIsShowChangeSearchLinkDatasetResult()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = GetAlertsInformationForPreviewStructure();
            table.TableName = "Table1";
            var row = table.NewRow();
            row["Name"] = "00000_cmp_test";
            row["UserID"] = 1;
            row["SendAlertEmail"] = true;
            row["SearchType"] = "Dossiers";
            row["Owner"] = "Monika Patel";
            row["ToMeSharedAsUser"] = null;
            row["ToMeSharedAsDept"] = null;
            row["AlertId"] = 9556;
            table.Rows.Add(row);
            data.Tables.Add(table);

            var sharedAlertsTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            sharedAlertsTable.Columns.Add("UserID", typeof(int));
            sharedAlertsTable.Columns.Add("AlertID", typeof(int));
            sharedAlertsTable.Columns.Add("AlertsSent", typeof(int));
            sharedAlertsTable.Columns.Add("IsSubscribedForEmail", typeof(bool));
            sharedAlertsTable.Locale = CultureInfo.InvariantCulture;
            sharedAlertsTable.TableName = "SharedAlertsTable";
            var secondRow = sharedAlertsTable.NewRow();
            secondRow["UserID"] = 114734;
            secondRow["AlertID"] = 9556;
            secondRow["AlertsSent"] = 0;
            secondRow["IsSubscribedForEmail"] = true;
            sharedAlertsTable.Rows.Add(secondRow);
            data.Tables.Add(sharedAlertsTable);
            return data;
        }

        /// <summary>
        /// Gets the alerts information for preview structure.
        /// </summary>
        /// <returns>
        /// Returns data set
        /// </returns>
        private static DataTable GetAlertsInformationForPreviewStructure()
        {
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("DateCreated", typeof(DateTime));
            table.Columns.Add("DateModified", typeof(DateTime));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Frequency", typeof(string));
            table.Columns.Add("SendAlertEmail", typeof(bool));
            table.Columns.Add("AlertsSent", typeof(int));
            table.Columns.Add("SearchType", typeof(string));
            table.Columns.Add("isSeparateCC", typeof(bool));
            table.Columns.Add("SearchInfo", typeof(string));
            table.Columns.Add("NoAlertToOwner", typeof(bool));
            table.Columns.Add("TypeID", typeof(int));
            table.Columns.Add("CompanyAccessRights", typeof(string));
            table.Columns.Add("Owner", typeof(string));
            table.Columns.Add("TotalUserShared", typeof(int));
            table.Columns.Add("TotalDeptShared", typeof(int));
            table.Columns.Add("EmailText", typeof(string));
            table.Columns.Add("ToMeSharedAsUser", typeof(string));
            table.Columns.Add("ToMeSharedAsDept", typeof(string));
            table.Columns.Add("SiteCode", typeof(string));
            table.Columns.Add("SiteName", typeof(string));
            table.Columns.Add("AlertId", typeof(int));
            table.Locale = CultureInfo.InvariantCulture;
            return table;
        }

        #endregion
    }
}
