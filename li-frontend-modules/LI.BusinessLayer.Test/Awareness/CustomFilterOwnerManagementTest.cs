using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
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
    /// Custom filter owner management test class
    /// </summary>
    [TestClass]
    public class CustomFilterOwnerManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterOwnerManagement _target;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock share pre selection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfileRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockawarenessWidgetManager;

        /// <summary>
        /// The mock custom filter mail sender
        /// </summary>
        private Mock<ICustomFilterMailSender> _mockcustomFilterMailSender;

        /// <summary>
        /// The change owner unit of work
        /// </summary>
        private IChangeOwnerUnitOfWork _changeOwnerUnitOfWork;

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
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfileRepository>();
            _mockSharePreSelectionProfilesRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockawarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockawarenessWidgetManager.SetupAllProperties();
            _mockcustomFilterMailSender = new Mock<ICustomFilterMailSender>();
            _mockcustomFilterMailSender.SetupAllProperties();
            _changeOwnerUnitOfWork = new ChangeOwnerUnitOfWork(_mockPreSelectionProfilesRepository.Object, _mockSharePreSelectionProfilesRepository.Object);
            _target = new CustomFilterOwnerManagement("LI", _changeOwnerUnitOfWork, _mockSubSiteInformation.Object, _mockawarenessWidgetManager.Object, _mockcustomFilterMailSender.Object)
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
        /// Scenario: Test method get custom filter owner information when request is null.
        /// Expectation: Response status should be no access.
        /// </summary>
        [TestMethod]
        public void GetOwnerInformationNullTest()
        {
            //Act
            var actual = _target.GetOwnerInformation(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method get custom filter owner information with unauthorized data.
        /// Expectation: Response status should be no access.
        /// </summary>
        [TestMethod]
        public void GetOwnerInformationUnauthorizedTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());

            //Act
            var actual = _target.GetOwnerInformation(new CustomFilterOwnerRequest { CustomFilterIds = new List<int> { 1, 2 } });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method get custom filter owner information.
        /// Expectation: Response status should be success.
        /// </summary>
        [TestMethod]
        public void GetOwnerInformationTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForIndividual(It.IsAny<int>())).Returns(new Dictionary<int, string> { { 1, "test" }, { 2, "test1" } });
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(DepartmentUserData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForCompany(It.IsAny<int>())).Returns(CompanyUserData);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilters(It.IsAny<List<int>>())).Returns(CustomFilters);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());

            //Act
            var actual = _target.GetOwnerInformation(new CustomFilterOwnerRequest { CustomFilterIds = new List<int> { 1, 2, 3, 4 }, CompanyId = 1, UserId = 1 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsNotNull(actual.CustomFilterOwnerDetails);
            Assert.AreEqual(6, actual.CustomFilterOwnerDetails.ElementAt(0).Owners.Count);
        }

        /// <summary>
        /// Scenario: Test method change owner with null.
        /// Expectation: Response status should be no access.
        /// </summary>
        [TestMethod]
        public void ChangeOwnerWithNullTest()
        {
            //Act
            var actual = _target.ChangeOwner(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test change owner method with unauthorized access.
        /// Expectation: Response status should be no access.
        /// </summary>
        [TestMethod]
        public void ChangeOwnerForUnauthorizedAccessTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());

            //Act
            var actual = _target.ChangeOwner(ChangeOwnerRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test change owner method when customfilter authorization data is null.
        /// Expectation: Response status should be no access.
        /// </summary>
        [TestMethod]
        public void ChangeOwnerCustomFilterAuthorizationDataNullTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());

            //Act
            var request = ChangeOwnerRequest();
            var actual = _target.ChangeOwner(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test change owner method.
        /// Expectation: Response status should be success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeOwnerTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilters(It.IsAny<ICollection<int>>())).Returns(CustomFiltersChangeOwner);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()));
            _mockawarenessWidgetManager.Setup(x => x.AddUnpinnedAwarenessOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForIndividual(It.IsAny<int>())).Returns(new Dictionary<int, string> { { 3, "test3" }, { 4, "test4" } });
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(DepartmentUserData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForCompany(It.IsAny<int>())).Returns(CompanyUserData);

            //Act
            var request = ChangeOwnerRequest();
            request.Owners.Add(new CustomFilterOwner { CustomFilterId = 3, NewOwnerId = 3 });
            request.Owners.Add(new CustomFilterOwner { CustomFilterId = 4, NewOwnerId = 4 });
            var actual = _target.ChangeOwner(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify(x => x.UpdateOwner(It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(2));
            _mockSharePreSelectionProfilesRepository.Verify(x => x.Add(It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(2));
            _mockcustomFilterMailSender.Verify(x => x.Send(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test change owner method when new owner is not valid.
        /// Expectation: Response status should be no access.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeOwnerWhenNewOwnerIsNotValidTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilters(It.IsAny<ICollection<int>>())).Returns(CustomFiltersChangeOwner);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()));
            _mockawarenessWidgetManager.Setup(x => x.AddUnpinnedAwarenessOnHomepage(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForIndividual(It.IsAny<int>())).Returns(new Dictionary<int, string> { { 30, "test30" } });
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(DepartmentUserData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForCompany(It.IsAny<int>())).Returns(CompanyUserData);


            //Act
            var request = ChangeOwnerRequest();
            request.Owners.Add(new CustomFilterOwner { CustomFilterId = 3, NewOwnerId = 3 });
            request.Owners.Add(new CustomFilterOwner { CustomFilterId = 4, NewOwnerId = 4 });
            var actual = _target.ChangeOwner(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockPreSelectionProfilesRepository.Verify(x => x.UpdateOwner(It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(0));
            _mockSharePreSelectionProfilesRepository.Verify(x => x.Add(It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(0));
            _mockcustomFilterMailSender.Verify(x => x.Send(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Exactly(0));
        }

        /// <summary>
        /// Scenario: Test method get custom filter owner information for company.
        /// Expectation: Response status should be success.
        /// </summary>
        [TestMethod]
        public void GetOwnerInformationForCompanyTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForIndividual(It.IsAny<int>())).Returns(new Dictionary<int, string>());
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(DepartmentUserData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForCompany(It.IsAny<int>())).Returns(CompanyUserData);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilters(It.IsAny<List<int>>())).Returns(CustomFilters);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());

            //Act
            var actual = _target.GetOwnerInformation(new CustomFilterOwnerRequest { CustomFilterIds = new List<int> { 1, 2, 3, 4 }, CompanyId = 1, UserId = 1 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsNotNull(actual.CustomFilterOwnerDetails);
        }

        /// <summary>
        /// Scenario: Test method get custom filter owner information for department.
        /// Expectation: Response status should be success.
        /// </summary>
        [TestMethod]
        public void GetOwnerInformationForDepartmentTest()
        {
            //Arrange
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForIndividual(It.IsAny<int>())).Returns(new Dictionary<int, string>());
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(DepartmentUserData);
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetSharedUsersWithWriteAccessForCompany(It.IsAny<int>())).Returns(CompanyUserData);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilters(It.IsAny<List<int>>())).Returns(CustomFilters);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO());

            //Act
            var actual = _target.GetOwnerInformation(new CustomFilterOwnerRequest { CustomFilterIds = new List<int> { 1, 2, 3, 4 }, CompanyId = 1, UserId = 1 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsNotNull(actual.CustomFilterOwnerDetails);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Customs the filter data.
        /// </summary>
        /// <returns>
        /// Returns custom filter data
        /// </returns>
        private static DataSet CustomFilterData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dt = new DataTable { Locale = CultureInfo.InvariantCulture };
            dt.Columns.Add("CustomFilterId", typeof(int));
            data.Tables.Add(dt);

            var dr = dt.NewRow();
            dr["CustomFilterId"] = 1;
            dt.Rows.Add(dr);

            dr = dt.NewRow();
            dr["CustomFilterId"] = 2;
            dt.Rows.Add(dr);

            dr = dt.NewRow();
            dr["CustomFilterId"] = 3;
            dt.Rows.Add(dr);

            dr = dt.NewRow();
            dr["CustomFilterId"] = 4;
            dt.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Customs the filters.
        /// </summary>
        /// <returns>
        /// Returns list of custom filters
        /// </returns>
        private static List<PreSelectionProfile> CustomFilters()
        {
            var data = new List<PreSelectionProfile>
                {
                    new PreSelectionProfile
                        {
                            ID = 1,
                            Name = "test",
                            UserID = 1
                        },
                    new PreSelectionProfile
                        {
                            ID = 2,
                            Name = "test1",
                            UserID = 2
                        },
                    new PreSelectionProfile
                        {
                            ID = 3,
                            Name = "test2",
                            UserID = 3
                        },
                    new PreSelectionProfile
                        {
                            ID = 4,
                            Name = "test3",
                            UserID = 4
                        }
                };

            return data;
        }

        /// <summary>
        /// Gets the change owner request.
        /// </summary>
        /// <value>
        /// The change owner request.
        /// </value>
        private static CustomFilterChangeOwnerRequest ChangeOwnerRequest()
        {
            return new CustomFilterChangeOwnerRequest
            {
                CompanyId = 1,
                UserId = 10,
                Owners = new List<CustomFilterOwner>
                            {
                                new CustomFilterOwner{CustomFilterId = 1, NewOwnerId = 1},
                                new CustomFilterOwner{CustomFilterId = 2, NewOwnerId = 2}
                            }
            };
        }

        /// <summary>
        /// Customs the filters change owner.
        /// </summary>
        /// <returns>
        /// Returns custom filters
        /// </returns>
        private static List<PreSelectionProfile> CustomFiltersChangeOwner()
        {
            var data = new List<PreSelectionProfile>
                {
                    new PreSelectionProfile
                        {
                            ID = 1,
                            Name = "test",
                            UserID = 1
                        },
                    new PreSelectionProfile
                        {
                            ID = 2,
                            Name = "test1",
                            UserID = 1
                        },
                };

            return data;
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static DataSet CompanyUserData
        {
            get
            {
                var userTable = new DataSet("ChangeOwnerData")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var appuser = new DataTable("appUser")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                appuser.Clear();
                appuser.Columns.Add("UserID", typeof(int));
                appuser.Columns.Add("FullName", typeof(string));
                var userDataRow = appuser.NewRow();
                userDataRow["UserID"] = 5;
                userDataRow["FullName"] = "user test 5";
                appuser.Rows.Add(userDataRow);
                userDataRow = appuser.NewRow();
                userDataRow["UserID"] = 6;
                userDataRow["FullName"] = "user test 6";
                appuser.Rows.Add(userDataRow);
                userTable.Tables.Add(appuser);
                return userTable;
            }
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static DataSet DepartmentUserData
        {
            get
            {
                var userTable = new DataSet("ChangeOwnerData")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var appuser = new DataTable("appUser")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                appuser.Clear();
                appuser.Columns.Add("UserID", typeof(int));
                appuser.Columns.Add("FullName", typeof(string));
                var userDataRow = appuser.NewRow();
                userDataRow["UserID"] = 7;
                userDataRow["FullName"] = "user test 7";
                appuser.Rows.Add(userDataRow);
                userDataRow = appuser.NewRow();
                userDataRow["UserID"] = 8;
                userDataRow["FullName"] = "user test 8";
                appuser.Rows.Add(userDataRow);
                userTable.Tables.Add(appuser);
                return userTable;
            }
        }

        #endregion
    }
}