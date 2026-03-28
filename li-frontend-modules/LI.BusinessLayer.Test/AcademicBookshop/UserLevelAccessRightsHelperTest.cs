using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{

    /// <summary>
    /// User level access rights helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class UserLevelAccessRightsHelperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserLevelAccessRightsHelper _target;

        /// <summary>
        /// The mock user level access right management
        /// </summary>
        private Mock<IUserLevelAccessRightManagement> _mockUserLevelAccessRightManagement;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockUserLevelAccessRightManagement = new Mock<IUserLevelAccessRightManagement>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _target = new UserLevelAccessRightsHelper(SubSiteCode.LegalIntelligence, _mockUserLevelAccessRightManagement.Object, _mockAppUserRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object)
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
        /// Scenario: Test "AddAccessOfBooks" method when user's company data not available
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddAccessOfBooksWhenCompanyDataNotAvailableTest()
        {
            //Arrange
            const int academicStudentUserId = 114907;
            var productIds = new List<string> { "9789027131423", "9789027131843", "9789027131546" };
            _mockAppUserRepository.Setup(x => x.GetCompanyDetails(academicStudentUserId)).Returns((AppUserDTO)null);

            //Act
            _target.AddAccessOfBooks(academicStudentUserId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);

            //Assert
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>()), Times.Never);
            _mockUserLevelAccessRightManagement.Verify(x => x.AddAccessCodesForUser(It.IsAny<SaveUserLevelAccessRightRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "AddAccessOfBooks" method when requested access codes not available.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void AddAccessOfBooksWhenAccessCodesNotAvailableTest()
        {
            //Arrange
            const int academicStudentUserId = 114907;
            var productIds = new List<string> { "9789027131423" };
            _mockAppUserRepository.Setup(x => x.GetCompanyDetails(academicStudentUserId)).Returns(CompanyDetails);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>())).Returns((DataSet)null);

            //Act
            _target.AddAccessOfBooks(academicStudentUserId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);

            //Assert
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>()), Times.Once);
            _mockUserLevelAccessRightManagement.Verify(x => x.AddAccessCodesForUser(It.IsAny<SaveUserLevelAccessRightRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "AddAccessOfBooks" method
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddAccessOfBooksTest()
        {
            //Arrange
            const int academicStudentUserId = 114907;
            var productIds = new List<string> { "9789027131423", "9789027131843", "9789027131546" };
            SaveUserLevelAccessRightRequest actualSaveUserLevelAccessRightRequest = null;
            const string expectedAccessCode = "DIGIBIEB_9789027131423";
            _mockAppUserRepository.Setup(x => x.GetCompanyDetails(academicStudentUserId)).Returns(CompanyDetails);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>())).Returns(AccessCodeDetailsDataSet);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSiteAccess);
            _mockUserLevelAccessRightManagement.Setup(x => x.AddAccessCodesForUser(It.IsAny<SaveUserLevelAccessRightRequest>())).Callback((SaveUserLevelAccessRightRequest request) => { actualSaveUserLevelAccessRightRequest = request; }).Returns(AccessRightResponseStatus.Success);

            //Act
            _target.AddAccessOfBooks(academicStudentUserId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);

            //Assert
            Assert.IsNotNull(actualSaveUserLevelAccessRightRequest);
            Assert.AreEqual(UserLevelAccessAddedFrom.AcademicBookshop, actualSaveUserLevelAccessRightRequest.RequestedFrom);
            Assert.AreEqual(3, actualSaveUserLevelAccessRightRequest.UserAccessCodes.Count);
            Assert.IsTrue(actualSaveUserLevelAccessRightRequest.UserAccessCodes.Count(x => x.HasAccess) == 3);
            var firstAccessCode = actualSaveUserLevelAccessRightRequest.UserAccessCodes.ElementAt(0);
            Assert.IsNotNull(firstAccessCode);
            Assert.AreEqual(expectedAccessCode, firstAccessCode.AccessCode);
            Assert.IsNotNull(firstAccessCode.SubSites);
            Assert.IsTrue(firstAccessCode.SubSites.Count == 3);
            _mockCompanySiteAccessRepository.Verify(x => x.GetSubSiteAccessByCompany(It.IsAny<int>()), Times.Once);
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>()), Times.Once);
            _mockUserLevelAccessRightManagement.Verify(x => x.AddAccessCodesForUser(It.IsAny<SaveUserLevelAccessRightRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "AddAccessOfBooks" method
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddAccessOfBookWhenAccessRightsNotAddedTest()
        {
            //Arrange
            const int academicStudentUserId = 114907;
            var productIds = new List<string> { "9789027131423", "9789027131843", "9789027131546" };
            SaveUserLevelAccessRightRequest actualSaveUserLevelAccessRightRequest = null;
            const string expectedAccessCode = "DIGIBIEB_9789027131423";
            _mockAppUserRepository.Setup(x => x.GetCompanyDetails(academicStudentUserId)).Returns(CompanyDetails);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>())).Returns(AccessCodeDetailsDataSet);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSiteAccess);
            _mockUserLevelAccessRightManagement.Setup(x => x.AddAccessCodesForUser(It.IsAny<SaveUserLevelAccessRightRequest>())).Callback((SaveUserLevelAccessRightRequest request) => { actualSaveUserLevelAccessRightRequest = request; }).Returns(AccessRightResponseStatus.UnSuccess);


            //Act
            _target.AddAccessOfBooks(academicStudentUserId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);

            //Assert
            Assert.IsNotNull(actualSaveUserLevelAccessRightRequest);
            Assert.AreEqual(UserLevelAccessAddedFrom.AcademicBookshop, actualSaveUserLevelAccessRightRequest.RequestedFrom);
            Assert.AreEqual(3, actualSaveUserLevelAccessRightRequest.UserAccessCodes.Count);
            Assert.IsTrue(actualSaveUserLevelAccessRightRequest.UserAccessCodes.Count(x => x.HasAccess) == 3);
            var firstAccessCode = actualSaveUserLevelAccessRightRequest.UserAccessCodes.ElementAt(0);
            Assert.IsNotNull(firstAccessCode);
            Assert.AreEqual(expectedAccessCode, firstAccessCode.AccessCode);
            Assert.IsNotNull(firstAccessCode.SubSites);
            Assert.IsTrue(firstAccessCode.SubSites.Count == 3);
            _mockCompanySiteAccessRepository.Verify(x => x.GetSubSiteAccessByCompany(It.IsAny<int>()), Times.Once);
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>()), Times.Once);
            _mockUserLevelAccessRightManagement.Verify(x => x.AddAccessCodesForUser(It.IsAny<SaveUserLevelAccessRightRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "DeleteAccessOfBooks" method
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteAccessOfBooksTest()
        {
            //Arrange
            const int academicStudentUserId = 114907;
            var productIds = new List<string> { "9789027131423", "9789027131843", "9789027131546" };
            SaveUserLevelAccessRightRequest actualSaveUserLevelAccessRightRequest = null;
            const string expectedAccessCode = "DIGIBIEB_9789027131423";
            _mockAppUserRepository.Setup(x => x.GetCompanyDetails(academicStudentUserId)).Returns(CompanyDetails);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>())).Returns(AccessCodeDetailsDataSet);
            _mockUserLevelAccessRightManagement.Setup(x => x.DeleteUserAccessCodes(It.IsAny<SaveUserLevelAccessRightRequest>())).Callback((SaveUserLevelAccessRightRequest request) => { actualSaveUserLevelAccessRightRequest = request; }).Returns(AccessRightResponseStatus.Success);

            //Act
            _target.DeleteAccessOfBooks(academicStudentUserId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);

            //Assert
            Assert.IsNotNull(actualSaveUserLevelAccessRightRequest);
            Assert.AreEqual(UserLevelAccessAddedFrom.AcademicBookshop, actualSaveUserLevelAccessRightRequest.RequestedFrom);
            Assert.AreEqual(3, actualSaveUserLevelAccessRightRequest.UserAccessCodes.Count);
            Assert.IsFalse(actualSaveUserLevelAccessRightRequest.UserAccessCodes.Count(x => x.HasAccess) == 3);
            var firstAccessCode = actualSaveUserLevelAccessRightRequest.UserAccessCodes.ElementAt(0);
            Assert.IsNotNull(firstAccessCode);
            Assert.AreEqual(expectedAccessCode, firstAccessCode.AccessCode);
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>()), Times.Once);
            _mockUserLevelAccessRightManagement.Verify(x => x.DeleteUserAccessCodes(It.IsAny<SaveUserLevelAccessRightRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "DeleteAccessOfBooks" method
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteAccessOfBooksWhenOperationNotSuccessfullyExecutedTest()
        {
            //Arrange
            const int academicStudentUserId = 114907;
            var productIds = new List<string> { "9789027131423", "9789027131843", "9789027131546" };
            _mockAppUserRepository.Setup(x => x.GetCompanyDetails(academicStudentUserId)).Returns(CompanyDetails);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>())).Returns(AccessCodeDetailsDataSet);
            _mockUserLevelAccessRightManagement.Setup(x => x.DeleteUserAccessCodes(It.IsAny<SaveUserLevelAccessRightRequest>())).Returns(AccessRightResponseStatus.UnSuccess);

            //Act
            _target.DeleteAccessOfBooks(academicStudentUserId, productIds, UserLevelAccessAddedFrom.AcademicBookshop);

            //Assert
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodesDetails(It.IsAny<ICollection<string>>()), Times.Once);
            _mockUserLevelAccessRightManagement.Verify(x => x.DeleteUserAccessCodes(It.IsAny<SaveUserLevelAccessRightRequest>()), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <value>
        /// The company details.
        /// </value>
        private static AppUserDTO CompanyDetails => new AppUserDTO
        {
            CompID = 729,
            CompanyName = "MS-Company"
        };

        /// <summary>
        /// Gets the access code details data set.
        /// </summary>
        /// <value>
        /// The access code details data set.
        /// </value>
        private static DataSet AccessCodeDetailsDataSet
        {
            get
            {
                var response = new DataSet("AccessCodeDetails")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var accessCodeDetailsDetailTable = AccessCodeDetailsDataTable;
                response.Tables.Add(accessCodeDetailsDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the access code details data table.
        /// </summary>
        /// <value>
        /// The access code details data table.
        /// </value>
        private static DataTable AccessCodeDetailsDataTable
        {
            get
            {
                var selectedData = new DataTable("BookshopSources")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                selectedData.Clear();
                selectedData.Columns.Add("AccessCode", typeof(string));
                selectedData.Columns.Add("Title", typeof(string));
                selectedData.Columns.Add("PublisherName", typeof(string));
                selectedData.Columns.Add("AccessCodeId", typeof(int));

                var dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "DIGIBIEB_9789027131423";
                dataRow["Title"] = "Tuchtrechtspraak voor advocaten - druk: 1 - 1990";
                dataRow["PublisherName"] = "Wolters Kluwer";
                dataRow["AccessCodeId"] = 1;
                selectedData.Rows.Add(dataRow);

                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "DIGIBIEB_9789027131843";
                dataRow["Title"] = "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990";
                dataRow["PublisherName"] = "Wolters Kluwer";
                dataRow["AccessCodeId"] = 2;
                selectedData.Rows.Add(dataRow);

                dataRow = selectedData.NewRow();
                dataRow["AccessCode"] = "DIGIBIEB_9789027131546";
                dataRow["Title"] = "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990";
                dataRow["PublisherName"] = "Wolters Kluwer";
                dataRow["AccessCodeId"] = 3;
                selectedData.Rows.Add(dataRow);

                return selectedData;
            }
        }

        /// <summary>
        /// Gets the company sub site access.
        /// </summary>
        /// <value>
        /// The company sub site access.
        /// </value>
        private static DataSet CompanySubSiteAccess
        {
            get
            {
                var subSiteInformation = new DataSet("SubSiteInformation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subSite = new DataTable("SubSite")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subSite.Clear();
                subSite.Columns.Add("Code", typeof(string));
                subSite.Columns.Add("SiteID", typeof(int));
                var subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "LI";
                subSiteDataRow["SiteID"] = 1;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "PI";
                subSiteDataRow["SiteID"] = 3;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "TI";
                subSiteDataRow["SiteID"] = 2;
                subSite.Rows.Add(subSiteDataRow);
                subSiteInformation.Tables.Add(subSite);
                return subSiteInformation;
            }
        }

        #endregion

    }
}
