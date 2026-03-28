using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Test class for dossier share
    /// </summary>
    [TestClass]
    public class ShareTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IShare _target;

        /// <summary>
        /// The _mock dossier permalink
        /// </summary>
        private Mock<IDossierPermalink> _mockdossierPermalink;

        /// <summary>
        /// The _mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;


        /// <summary>
        /// The _mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The _mock notification sender
        /// </summary>
        private Mock<INotificationSender> _mockNotificationSender;

        /// <summary>
        /// The _mock external dossier email domain whitelist repository
        /// </summary>
        private Mock<IExternalDossierEmailDomainWhitelistRepository> _mockExternalDossierEmailDomainWhitelistRepository;

        /// <summary>
        /// The _mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The share unit of work
        /// </summary>
        private IShareUnitOfWork _shareUnitOfWork;

        /// <summary>
        /// The mock dossier home page repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockdossierPermalink = new Mock<IDossierPermalink>();
            _mockdossierPermalink.SetupAllProperties();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockNotificationSender = new Mock<INotificationSender>();
            _mockExternalDossierEmailDomainWhitelistRepository = new Mock<IExternalDossierEmailDomainWhitelistRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _shareUnitOfWork = new ShareUnitOfWork(_mockDossierRepository.Object, _mockSharedDossierRepository.Object, _mockExternalDossierEmailDomainWhitelistRepository.Object, _mockAppUserRepository.Object, _mockHomepageDossierRepository.Object, _mockUserPreferencesRepository.Object);
            _target = new Share("LI", _mockdossierPermalink.Object, _mockNotificationSender.Object, _shareUnitOfWork)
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
        /// Scenario: User clicks on share link dossier. Dossier already shared with group sharing option with IT as write department and one individual user as read access option. User add NINTEC as write access option and change IT department from write to read option.
        /// Expectation: Dossier should be shared with group sharing option. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingTypeTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroup;
            SaveSharedDossierCommonArrange();
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Change dossier sharing from group to company level option with send email as true flag.
        /// Expectation: Dossier should be shared with company sharing option. Sharing option should be changed to company and mail will be sent to company users with read access
        /// </summary>
        [TestMethod]
        public void SaveSharedDossierWithCompanySharingReadAccessTypeTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestWithReadAccessAsCompany;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = Common.TestData.SharedDossierWithReadAccessList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Change dossier sharing from company level read access option to write access with send email as true flag.
        /// Expectation: Dossier should be shared with company sharing option. Sharing option should be changed to company and mail will be sent to company users with write access
        /// </summary>
        [TestMethod]
        public void SaveSharedDossierWithCompanySharingWriteAccessTypeTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestWithWriteAccessAsCompany;
            var dossierInfo = Common.TestData.DossierInfoWithReadAccessAsCompanySharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoList = Common.TestData.SharedDossiers;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoList);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Change dossier sharing from company level to private access with send email as true flag.
        /// Expectation: Dossier should be shared with private sharing option. Sharing option should be changed to private and mail will be sent to company users with removed access
        /// </summary>
        [TestMethod]
        public void SaveSharedDossierWithPrivateSharingTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestWithNoAccess;
            var dossierInfo = Common.TestData.DossierInfoWithWriteAccessAsCompanySharing;
            var sharedDossierDtoList = Common.TestData.SharedDossiers;
            var userEmailList = Common.TestData.CompanySharingWithUserList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoList);
            _mockDossierRepository.Setup(x => x.GetUserEmailList(It.IsAny<List<int>>())).Returns(userEmailList);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Change dossier sharing from group level to private access with send email as true flag. Group user has created note in this dossier
        /// Expectation: Dossier should be shared with group sharing option. Sharing option should be remain as group and sharing msg should be display
        /// </summary>
        [TestMethod]
        public void SaveSharedDossierWithPrivateSharingNoteMessageTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestWithNoAccess;
            var dossierInfo = Common.TestData.DossierInfoWithGroupSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var dsSharedDepartmentData = Common.TestData.SharedDepartmentData;
            var userIdWithPrivateNoteList = Common.TestData.UserIdWithPrivateNoteList;
            var userEmailList = Common.TestData.CompanySharingWithUserList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(dsSharedDepartmentData);
            _mockDossierRepository.Setup(x => x.GetUsersWithPrivateNoteOnRemoveShare(It.IsAny<long>(), It.IsAny<List<int>>())).Returns(userIdWithPrivateNoteList);
            _mockDossierRepository.Setup(x => x.GetUserEmailList(It.IsAny<List<int>>())).Returns(userEmailList);
            _mockSharedDossierRepository.Setup(x => x.GetSharedDossierUserEmailIdList(It.IsAny<long>())).Returns(new List<int> { 1 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(true, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with group sharing option with IT as write department and user1 as individual user with read access option. Now User add NINTEC department as write access option and add user2 as individual with read access and remove IT department and user1.
        /// Expectation: Dossier should be shared with group sharing option. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingAndIndividualTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroupAndIndividual;
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialIndividualUsers;
            var dsUpdatedIndividualUserEmail = Common.TestData.UpdatedIndividualUserEmail;
            var dsRemovedIndividualUserEmail = Common.TestData.RemovedIndividualUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;
            var dsRemovedUserWithPrivateNote = Common.TestData.RemovedUserWithPrivateNote;
            var dsInitialDepartmentUsers = Common.TestData.InitialDepartmentUsers;
            var dsRemoveSharedUserEmailDept = Common.TestData.RemoveSharedUserEmailDepartment;
            var userIdForSend = new List<int> { 2001 };
            var userIdForRemove = new List<int> { 1001 };
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForSend)).Returns(dsUpdatedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForRemove)).Returns(dsRemovedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetRemovedUserIdWithPrivateNote(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<int>>())).Returns(dsRemovedUserWithPrivateNote);
            _mockDossierRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsInitialDepartmentUsers);
            _mockDossierRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsRemoveSharedUserEmailDept);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 2001 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Shared dossier individual user with private note. 
        /// Expectation: Dossier should be shared with individual user without private note.
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithPrivateNoteAndIndividualTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroupAndIndividual;
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialIndividualUsers;
            var dsUpdatedIndividualUserEmail = Common.TestData.UpdatedIndividualUserEmail;
            var dsRemovedIndividualUserEmail = Common.TestData.RemovedIndividualUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;
            var dsRemovedUserWithPrivateNote = Common.TestData.RemovedUserWithPrivateNote;
            var dsInitialDepartmentUsers = Common.TestData.InitialDepartmentUsers;
            var dsRemoveSharedUserEmailDept = Common.TestData.RemoveSharedUserEmailDepartment;
            var privateShareDepartment = Common.TestData.PrivateNoteDepartment;
            var userIdForSend = new List<int> { 2001 };
            var userIdForRemove = new List<int> { 1001 };
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForSend)).Returns(dsUpdatedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForRemove)).Returns(dsRemovedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetRemovedUserIdWithPrivateNote(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<int>>())).Returns(dsRemovedUserWithPrivateNote);
            _mockDossierRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsInitialDepartmentUsers);
            _mockDossierRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsRemoveSharedUserEmailDept);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 2001 });
            _mockDossierRepository.Setup(x => x.CheckUserWithPrivateNoteFromDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(privateShareDepartment);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
            Assert.AreEqual(false, actual.IsExternalCompanySharing);
        }

        /// <summary>
        /// Scenario: Shared dossier individual user with document. 
        /// Expectation: Dossier should be shared with individual user with document.
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithIndividualTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroupAndIndividual;
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialIndividualUsers;
            var dsUpdatedIndividualUserEmail = Common.TestData.UpdatedIndividualUserEmail;
            var dsRemovedIndividualUserEmail = Common.TestData.RemovedIndividualUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;
            var dsRemovedUserWithPrivateNote = Common.TestData.RemovedUserWithPrivateNote;
            var dsInitialDepartmentUsers = Common.TestData.InitialDepartmentUser;
            var dsRemoveSharedUserEmailDept = Common.TestData.RemoveSharedUserEmailDepartments;
            var userIdForSend = new List<int> { 2001 };
            var userIdForRemove = new List<int> { 1001 };
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForSend)).Returns(dsUpdatedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForRemove)).Returns(dsRemovedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetRemovedUserIdWithPrivateNote(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<int>>())).Returns(dsRemovedUserWithPrivateNote);
            _mockDossierRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsInitialDepartmentUsers);
            _mockDossierRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsRemoveSharedUserEmailDept);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 2001 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Removed sharing department level.
        /// Expectation: Dossier removed sharing department level. 
        ///</summary>
        [TestMethod]
        public void RemoveSharingDepartmentLevelTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroupAndIndividual;
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialIndividualUsers;
            var dsUpdatedIndividualUserEmail = Common.TestData.UpdatedIndividualUserEmail;
            var dsRemovedIndividualUserEmail = Common.TestData.RemovedIndividualUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;
            var dsRemovedUserWithPrivNote = Common.TestData.RemovedUserWithPrivateNote;
            var dsInitialDepartmentUsers = Common.TestData.InitialDepartmentUser;
            var userIdForSend = new List<int> { 2001 };
            var userIdForRemove = new List<int> { 1001 };
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForSend)).Returns(dsUpdatedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForRemove)).Returns(dsRemovedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetRemovedUserIdWithPrivateNote(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<int>>())).Returns(dsRemovedUserWithPrivNote);
            _mockDossierRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsInitialDepartmentUsers);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 2001 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Dossier shared with group sharing option with IT as write department.
        /// Expectation: Dossier should be shared with group sharing option. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierDepartmentLevelTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroupAndIndividual;
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialIndividualUsers;
            var dsUpdatedIndividualUserEmail = Common.TestData.UpdatedIndividualUserEmail;
            var dsRemovedIndividualUserEmail = Common.TestData.RemovedIndividualUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;
            var dsRemovedUserWithPrivateNote = Common.TestData.RemovedUserWithPrivateNote;
            var dsInitialDepartmentUsers = Common.TestData.RemoveDepartmentUser;
            var userIdForSend = new List<int> { 2001 };
            var userIdForRemove = new List<int> { 1001 };
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForSend)).Returns(dsUpdatedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForRemove)).Returns(dsRemovedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetRemovedUserIdWithPrivateNote(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<int>>())).Returns(dsRemovedUserWithPrivateNote);
            _mockDossierRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsInitialDepartmentUsers);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 2001 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Share dossier with company level.
        /// Expectation: Dossier should be shared with company level and success message with changes sharing false. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingFromCompanySharingTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsDepartmentSharing;
            var dossierInfo = Common.TestData.DossierInfoForDepartmentSharing;
            var dsCompanySharingUsers = Common.TestData.CompanySharingUsers;
            var dsRemoveSharedUserEmailDept = Common.TestData.RemoveSharedUserEmailDepartment;
            var userIdWithPrivateNoteList = Common.TestData.UserIdWithPrivateNoteList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockDossierRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsRemoveSharedUserEmailDept);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(dsCompanySharingUsers);
            _mockDossierRepository.Setup(x => x.GetUsersWithPrivateNoteOnRemoveShare(It.IsAny<long>(), It.IsAny<List<int>>())).Returns(userIdWithPrivateNoteList);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsExternalCompanySharing);
            Assert.AreEqual(true, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Dossier already shared with company sharing option. Now User changes sharing option to group level.
        /// Expectation: Dossier should be shared with group sharing option and send remove access mail to company users. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingFromCompanySharingChangeTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsIndividualSharing;
            var dossierInfo = Common.TestData.DossierInfoForDepartmentSharing;
            var dsCompanySharingUsers = Common.TestData.CompanySharingUsers;
            var dsRemoveSharedUserEmailDept = Common.TestData.RemoveSharedUserEmailDepartment;
            var userIdWithPrivateNoteList = Common.TestData.UserIdWithPrivateNoteList;
            var dsInitialUsers = DsInitialOwnerUsers;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockDossierRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsRemoveSharedUserEmailDept);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(dsCompanySharingUsers);
            _mockDossierRepository.Setup(x => x.GetUsersWithPrivateNoteOnRemoveShare(It.IsAny<long>(), It.IsAny<List<int>>())).Returns(userIdWithPrivateNoteList);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 13026, 12458 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(true, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with no access sharing option. Now User changes sharing option to group level and add user with write access option.
        /// Expectation: Dossier should be shared with group sharing option and send assign access mail to user. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingForIndividualSharingTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsIndividualSharing;
            var dsIndividualSharedUserEmail = Common.TestData.IndividualSharedUserEmailDataSet;
            var dossierInfo = Common.TestData.DossierInfoForNoAccess;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<List<int>>())).Returns(dsIndividualSharedUserEmail);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 12458 });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with no access sharing option with add homepage option and max limit reached that dossier.
        /// Expectation: Dossier should be shared with group sharing option and send assign access mail to user. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingWithHomepageMaxLimitReachedTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsIndividualSharing;
            var dsIndividualSharedUserEmail = Common.TestData.IndividualSharedUserEmailDataSet;
            var dossierInfo = Common.TestData.DossierInfoForNoAccess;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<List<int>>())).Returns(dsIndividualSharedUserEmail);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 12458 });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            ArrangeAddingOfUnpinnedMaxDossierLimit();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier which is already exists on homepage. 
        /// Expectation: Dossier should be shared with group sharing option and return success status. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierExistsTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsIndividualSharing;
            var dsIndividualSharedUserEmail = Common.TestData.IndividualSharedUserEmailDataSet;
            var dossierInfo = Common.TestData.DossierInfoForNoAccess;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<List<int>>())).Returns(dsIndividualSharedUserEmail);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 12458 });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            ArrangeAddingOfUnpinnedDossierWhenDossierAlreadyExist();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. But user does not have proper access to update sharing dossier access.
        /// Expectation: Dossier should not be saved and display message with no access. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithInvalidAccessTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestWithDifferentDepartmentSharing;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(false);

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier is shared with company level with write access. One user had create private note. Now user changes it to individual level with write access.
        /// Expectation: Dossier is shared with newly added user and old user who created private note. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithIndividualSharingTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestWithIndividualSharing;
            var dossierInfo = Common.TestData.DossierInfoWithCompanySharing;
            var dsSharedIndividualUserEmail = Common.TestData.SharedIndividualUserEmail;
            var dsCompanySharingUsers = Common.TestData.CompanySharingUsers;
            var userIdWithPrivateNoteList = Common.TestData.UserIdWithPrivateNoteList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<List<int>>())).Returns(dsSharedIndividualUserEmail);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(dsCompanySharingUsers);
            _mockDossierRepository.Setup(x => x.GetUsersWithPrivateNoteOnRemoveShare(It.IsAny<long>(), It.IsAny<List<int>>())).Returns(userIdWithPrivateNoteList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1001 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(true, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Dossier should not be saved and display message with no access. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithNullRequestTest()
        {
            //Act
            var actual = _target.SaveSharedDossierRequest(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test ConfirmDossierShare for AlreadyConfirmed status 
        /// Expectation: Status will be AlreadyConfirmed
        /// </summary>
        [TestMethod]
        public void ConfirmDossierShareAlreadyConfirmStatusTest()
        {
            //Arrange 
            var confirmShareRequest = new ConfirmShareRequest { DossierId = 123, UserId = 456 };
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharingDetail(It.IsAny<long>(), It.IsAny<int>())).Returns(new SharedDossier { IsInvitationAccepted = true });

            //Act
            var actual = _target.ConfirmDossierShareRequest(confirmShareRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.AlreadyConfirmed, actual);
        }

        /// <summary>
        /// Scenario: Test ConfirmDossierShare for Unconfirmed status 
        /// Expectation: Status will be Success
        /// </summary>
        [TestMethod]
        public void ConfirmDossierShareUnconfirmedStatusTest()
        {
            //Arrange 
            var confirmShareRequest = new ConfirmShareRequest { DossierId = 123, UserId = 456 };
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharingDetail(It.IsAny<long>(), It.IsAny<int>())).Returns(new SharedDossier { IsInvitationAccepted = null });

            //Act
            var actual = _target.ConfirmDossierShareRequest(confirmShareRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test ConfirmDossierShare for NoAccess status 
        /// Expectation: Status will be NoAccess
        /// </summary>
        [TestMethod]
        public void ConfirmDossierShareNoAccessStatusTest()
        {
            //Arrange 
            var confirmShareRequest = new ConfirmShareRequest { DossierId = 123, UserId = 456 };
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharingDetail(It.IsAny<long>(), It.IsAny<int>()));

            //Act
            var actual = _target.ConfirmDossierShareRequest(confirmShareRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test ConfirmDossierShare for null request 
        /// Expectation: Status should be no access
        /// </summary>
        [TestMethod]
        public void ConfirmDossierShareRequestForNullRequestTest()
        {
            //Act
            var actual = _target.ConfirmDossierShareRequest(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: user only remove the external company dossier sharing access.
        /// Expectation:response status should be success and remove the external sharing information from db. 
        ///</summary>
        [TestMethod]
        public void RemoveExternalCompanySharingDossierTest()
        {

            //Arrange 
            var request = SharedDossierRequestWithExternalCompanySharing;
            var dossierInfo = DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = DsInitialOwnerUsers;
            var sharedDossierDtoWithReadAccessList = SharedDossierDtoWithReadAccessList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }


        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with IT department with write access sharing option. Now User removes IT department and share with NINTEC department with read access.
        /// Expectation: Dossier should be shared with group sharing option and send remove access mail to IT department users and read access mail to NINTEC department users.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierSharingTest()
        {
            //Arrange 
            var request = ExternalCompanySharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;
            var userIdWithPrivateNoteList = Common.TestData.UserIdWithPrivateNoteList;
            var dsCompanySharingUsers = Common.TestData.CompanySharingUsers;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            _mockSharedDossierRepository.Setup(x => x.GetExternalSharedUsers(It.IsAny<long>())).Returns(ExternalDossierSharedUser);
            _mockDossierRepository.Setup(x => x.GetUsersWithPrivateNoteOnRemoveShare(It.IsAny<long>(), It.IsAny<List<int>>())).Returns(userIdWithPrivateNoteList);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(dsCompanySharingUsers);
            _mockNotificationSender.Setup(x => x.SendExternalCompanyDossierSharingMail(It.IsAny<ExternalCompanyDossierSharing>())).Returns(ResponseStatus.InvitationEmailsSentSuccessfully);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsSharingChange);
            Assert.AreEqual(3, actual.SharingList.Count);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with IT department with write access sharing option. Now User removes IT department and share with NINTEC department with read access.
        /// Expectation: Dossier should be shared with group sharing option and send remove access mail to IT department users and read access mail to NINTEC department users.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierNoSharingTest()
        {
            //Arrange 
            var request = ExternalCompanyNoSharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with IT department with write access sharing option. Now User removes IT department and share with NINTEC department with read access.
        /// Expectation: Dossier should be shared with group sharing option and send remove access mail to IT department users and read access mail to NINTEC department users.
        /// </summary>
        [TestMethod]
        public void DeleteExternalCompanyDossierSharingTest()
        {
            //Arrange 
            var request = ExternalDeleteCompanySharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with IT department with write access sharing option. Now User removes IT department and share with NINTEC department with read access.
        /// Expectation: Dossier should be shared with group sharing option and send remove access mail to IT department users and read access mail to NINTEC department users.
        /// </summary>
        [TestMethod]
        public void ExternalDossierSharingEmailNotExistsTest()
        {
            //Arrange 
            var request = ExternalCompanySharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
            Assert.AreEqual(ResponseStatus.EmailNotExist, actual.Status);
        }

        /// <summary>
        /// Scenario: Dossier shared with external company user.
        /// Expectation: Dossier should not allow to share it external company.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierSharingWithCurrentUserTest()
        {
            //Arrange 
            var request = ExternalCompanySharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyLoginUserInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
            Assert.AreEqual(ResponseStatus.NotAllowed, actual.Status);
        }

        /// <summary>
        /// Scenario: Dossier shared with external company with white listed domain.
        /// Expectation: Dossier should allow to share it external company.
        /// </summary>
        [TestMethod]
        public void ExternalDossierSharingWhitelistedDomainsForCompanyTest()
        {
            //Arrange 
            var request = ExternalCompanySharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserWithoutDossier);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.GetWhitelistedDomainsForCompany(It.IsAny<int>())).Returns(new List<string> { "dsc.comx", "dsc" });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Dossier shared with external company with no white listed domain.
        /// Expectation: Dossier should not allow to share it external company.
        /// </summary>
        [TestMethod]
        public void SharedExternalDossierSharingWithoutWhitelistDomainsTest()
        {
            //Arrange 
            var request = ExternalCompanySharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserWithoutDossier);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            _mockAppUserRepository.Setup(x => x.GetCompanyAdminEmails(It.IsAny<int>())).Returns(GetCompanyAdminEmails);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Dossier shared with external company with added with new user.
        /// Expectation: Dossier should allow to share it external company and existing not change it.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierSharingNewUserWithTest()
        {
            //Arrange 
            var request = ExternalCompanySharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserWithoutDossier);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(ExternalDossierSharedUser);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Dossier shared with external company without any sharing existing user changes.
        /// Expectation: Dossier should allow to share it external company and existing not change it.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierSharingWithoutChangesTest()
        {
            //Arrange 
            var request = ExternalSharingWriteRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Dossier shared with external company not allowed without changes.
        /// Expectation: Dossier should allow to share it external company and existing not change it.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierNotAllowSharingWithoutChangesTest()
        {
            //Arrange 
            var request = ExternalNoSharingWriteRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
            Assert.AreEqual(ResponseStatus.NotAllowed, actual.Status);
        }

        /// <summary>
        /// Scenario: External company dossier remove sharing.
        /// Expectation: Sharing count changed after remove external company sharing.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierSharingWhitelistedDomainsForCompanyTest()
        {
            //Arrange 
            var request = ExternalSharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserForWhiteListDomainInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            _mockExternalDossierEmailDomainWhitelistRepository.Setup(x => x.GetWhitelistedDomainsForCompany(It.IsAny<int>())).Returns(new List<string> { "dsc.comx", "dsc" });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: External company dossier sharing with white listed domains for the company.
        /// Expectation: Dossier should be shared with external company with white listed domains and no change in sharing.
        /// </summary>
        [TestMethod]
        public void ExternalCompanyDossierSharingRemoveTest()
        {
            //Arrange 
            var request = ExternalSharingRequest;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserForWhiteListDomainInfo);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
            Assert.AreEqual(2, actual.SharingList.Count);
        }

        /// <summary>
        /// Scenario: Remove particular external company sharing user.
        /// Expectation: Particular user has been deleted and mail should be sent to that particular user.
        /// </summary>
        [TestMethod]
        public void RemoveExternalCompanySharingDossierForParticularUserTest()
        {
            //Arrange 
            var request = ExternalCompanySharingRequestForRemove;
            var dossierInfo = Common.TestData.DossierInfoAsGroupLevelSharing;
            var dsInitialUsers = DsInitialOwnerUsers;
            var sharedDossierDtoWithReadAccessList = DocCompanyUserList;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockSharedDossierRepository.Setup(x => x.GetCompanyUsers(It.IsAny<long>())).Returns(sharedDossierDtoWithReadAccessList);
            _mockSharedDossierRepository.Setup(x => x.GetExternalCompanyUserInfo(It.IsAny<List<string>>(), It.IsAny<long>())).Returns(DsExternalCompanyUserInfoForRemove);
            _mockSharedDossierRepository.Setup(x => x.GetDossierSharedUser(It.IsAny<int>(), It.IsAny<long>())).Returns(DsDossierSharedUserInfo);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(string.Empty);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Test grant dossier share for successful attempt
        /// Expectation: Status should be success
        /// </summary>
        [TestMethod]
        public void GrantDossierShareRequestTest()
        {
            //Arrange 
            var request = new GrantDossierShareRequest { DossierId = 123, UserId = 456, CompanyId = 1, LoggedInUserId = 1, ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted };
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharingDetailForGrantAccess(It.IsAny<long>(), It.IsAny<int>())).Returns(new SharedDossierDTO { ApprovalStatus = ExternalDossierSharingApprovalStatus.Awaited });
            _mockSharedDossierRepository.Setup(x => x.IsDossierBelongsToCompany(It.IsAny<long>(), It.IsAny<int>())).Returns(true);
            _mockSharedDossierRepository.Setup(x => x.SetExternalDossierApproveStatus(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Test" });

            //Act
            var actual = _target.GrantDossierShareRequest(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test grant dossier share when already approved
        /// Expectation: Status should be already approved
        /// </summary>
        [TestMethod]
        public void GrantDossierShareRequestForAlreadyApprovedTest()
        {
            //Arrange 
            var request = new GrantDossierShareRequest { DossierId = 1231, UserId = 456, CompanyId = 1, LoggedInUserId = 1 };
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharingDetailForGrantAccess(It.IsAny<long>(), It.IsAny<int>())).Returns(new SharedDossierDTO { ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted });
            _mockSharedDossierRepository.Setup(x => x.IsDossierBelongsToCompany(It.IsAny<long>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GrantDossierShareRequest(request);

            //Assert
            Assert.AreEqual(ResponseStatus.AlreadyApproved, actual);
        }

        /// <summary>
        /// Scenario: Test grant dossier share when already rejected
        /// Expectation: Status should be already approved
        /// </summary>
        [TestMethod]
        public void GrantDossierShareRequestForAlreadyRejectedTest()
        {
            //Arrange 
            var request = new GrantDossierShareRequest { DossierId = 1231, UserId = 456, CompanyId = 1, LoggedInUserId = 1 };
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharingDetailForGrantAccess(It.IsAny<long>(), It.IsAny<int>())).Returns(new SharedDossierDTO { ApprovalStatus = ExternalDossierSharingApprovalStatus.Rejected });
            _mockSharedDossierRepository.Setup(x => x.IsDossierBelongsToCompany(It.IsAny<long>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GrantDossierShareRequest(request);

            //Assert
            Assert.AreEqual(ResponseStatus.AlreadyRejected, actual);
        }

        /// <summary>
        /// Scenario: Test grant dossier share when logged in user is not the owner of dossier's company
        /// Expectation: Status should be no access
        /// </summary>
        [TestMethod]
        public void GrantDossierShareRequestForDifferentCompanyOwnerTest()
        {
            //Arrange 
            var request = new GrantDossierShareRequest { DossierId = 1231, UserId = 456, CompanyId = 1, LoggedInUserId = 1 };
            _mockSharedDossierRepository.Setup(x => x.IsDossierBelongsToCompany(It.IsAny<long>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GrantDossierShareRequest(request);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test grant dossier share when data is not valid or not accessible 
        /// Expectation: Status should be no access
        /// </summary>
        [TestMethod]
        public void GrantDossierShareRequestForInvalidDataTest()
        {
            //Arrange 
            var request = new GrantDossierShareRequest { DossierId = 1231, UserId = 456, CompanyId = 1, LoggedInUserId = 1 };
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharingDetailForGrantAccess(It.IsAny<long>(), It.IsAny<int>()));
            _mockSharedDossierRepository.Setup(x => x.IsDossierBelongsToCompany(It.IsAny<long>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GrantDossierShareRequest(request);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test grant dossier share for null request 
        /// Expectation: Status should be no access
        /// </summary>
        [TestMethod]
        public void GrantDossierShareRequestForNullRequestTest()
        {
            //Act
            var actual = _target.GrantDossierShareRequest(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with group sharing option with IT as write department and one individual user as read access option. User add NINTEC as write access option and change IT department from write to read option. And also when dossier already exist
        /// Expectation: Dossier should be shared with group sharing option. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingTypeAndUnpinnedDossierAlreadyExistTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroup;
            SaveSharedDossierCommonArrange();
            ArrangeAddingOfUnpinnedDossierWhenDossierAlreadyExist();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with group sharing option with IT as write department and one individual user as read access option. User add NINTEC as write access option and change IT department from write to read option. And also when maximum unpinned dossier added
        /// Expectation: Dossier should be shared with group sharing option. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingTypeAndMaximumUnpinnedDossierLimitReachedTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroup;
            SaveSharedDossierCommonArrange();
            ArrangeAddingOfUnpinnedDossierWhenMaximumUnpinnedDossierAdded();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Test SaveSharedDossierRequest with show suggestion on Php option set to false
        /// Expectation: Shared dossier should not be added to php
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingTypeAndShowSuggestionOffTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroup;
            SaveSharedDossierCommonArrange();
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockHomepageDossierRepository.Setup(x => x.IsUnpinnedDossierDeleted(It.IsAny<HomepageDossier>())).Verifiable();
            ArrangeAddingOfUnpinnedDossierWhenMaximumUnpinnedDossierAdded();

            //Act
            _target.SaveSharedDossierRequest(request);

            //Assert
            _mockHomepageDossierRepository.Verify(x => x.IsUnpinnedDossierDeleted(It.IsAny<HomepageDossier>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test SaveSharedDossierRequest for check deleted unpinned dossier.
        /// Expectation: Shared dossier should not be added to php
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierForCheckUnpinnedDossierDeletedTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroup;
            SaveSharedDossierCommonArrange();
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockHomepageDossierRepository.Setup(x => x.IsUnpinnedDossierDeleted(It.IsAny<HomepageDossier>())).Returns(true).Verifiable();

            //Act
            _target.SaveSharedDossierRequest(request);

            //Assert
            _mockHomepageDossierRepository.Verify();
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with no access sharing option. Now User changes sharing option to group level and add user with write access option.
        /// Expectation: Dossier should be shared with group sharing option and send assign access mail to user. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingForIndividualWithoutUserEmailTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsIndividualSharing;
            var dsIndividualSharedUserEmail = Common.TestData.IndividualSharedUserEmailData;
            var dossierInfo = Common.TestData.DossierInfoForNoAccess;
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<List<int>>())).Returns(dsIndividualSharedUserEmail);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 12458 });
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: User clicks on share link dossier. Dossier already shared with group sharing option with IT as write department and user1 as individual user with read access option. Now User add NINTEC department as write access option and add user2 as individual with read access and remove IT department and user1.
        /// Expectation: Dossier should be shared with group sharing option. 
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithGroupSharingAndIndividualWithEmptyDepartmentTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroupAndIndividualWithEmptyDepartment;
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialIndividualUsers;
            var dsUpdatedIndividualUserEmail = Common.TestData.UpdatedIndividualUserEmail;
            var dsRemovedIndividualUserEmail = Common.TestData.RemovedIndividualUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;
            var dsRemovedUserWithPrivateNote = Common.TestData.RemovedUserWithPrivateNote;
            var dsInitialDepartmentUsers = Common.TestData.InitialDepartmentUsers;
            var dsRemoveSharedUserEmailDept = Common.TestData.RemoveSharedUserEmailDepartment;
            var userIdForSend = new List<int> { 2001 };
            var userIdForRemove = new List<int> { 1001 };
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForSend)).Returns(dsUpdatedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForRemove)).Returns(dsRemovedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetRemovedUserIdWithPrivateNote(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<int>>())).Returns(dsRemovedUserWithPrivateNote);
            _mockDossierRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsInitialDepartmentUsers);
            _mockDossierRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsRemoveSharedUserEmailDept);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 2001 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Scenario: Shared dossier individual user with document. 
        /// Expectation: Dossier should be shared with individual user with document.
        ///</summary>
        [TestMethod]
        public void SaveSharedDossierWithIndividualWithNoDepartmentUserTest()
        {
            //Arrange 
            var request = Common.TestData.SharedDossierRequestAsGroupAndIndividual;
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialIndividualUsers;
            var dsUpdatedIndividualUserEmail = Common.TestData.UpdatedIndividualUserEmail;
            var dsRemovedIndividualUserEmail = Common.TestData.RemovedIndividualUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;
            var dsRemovedUserWithPrivateNote = Common.TestData.RemovedUserWithPrivateNote;
            var dsRemoveSharedUserEmailDept = Common.TestData.RemoveSharedUserEmailDepartments;
            var userIdForSend = new List<int> { 2001 };
            var userIdForRemove = new List<int> { 1001 };
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForSend)).Returns(dsUpdatedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(userIdForRemove)).Returns(dsRemovedIndividualUserEmail);
            _mockDossierRepository.Setup(x => x.GetRemovedUserIdWithPrivateNote(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<List<int>>())).Returns(dsRemovedUserWithPrivateNote);
            _mockDossierRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsRemoveSharedUserEmailDept);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 2001 });
            ArrangeAddingOfUnpinnedDossier();

            //Act
            var actual = _target.SaveSharedDossierRequest(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsSharingChange);
        }

        /// <summary>
        /// Arranges the adding of unpinned maximum dossier limit.
        /// </summary>
        private void ArrangeAddingOfUnpinnedMaxDossierLimit()
        {
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>()));
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(5);
            _mockHomepageDossierRepository.Setup(x => x.IsDossierExistOnHomepage(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(false);
        }

        /// <summary>
        /// Arranges the adding of unpinned dossier.
        /// </summary>
        private void ArrangeAddingOfUnpinnedDossier()
        {
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>()));
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageDossierRepository.Setup(x => x.IsDossierExistOnHomepage(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(false);
        }

        /// <summary>
        /// Arranges the adding of unpinned dossier when dossier already exist.
        /// </summary>
        private void ArrangeAddingOfUnpinnedDossierWhenDossierAlreadyExist()
        {
            _mockHomepageDossierRepository.Setup(x => x.UpdateDossierOnHomepage(It.IsAny<HomepageDossier>()));
            _mockHomepageDossierRepository.Setup(x => x.IsDossierExistOnHomepage(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(true);
        }

        /// <summary>
        /// Arranges the adding of unpinned dossier when maximum unpinned dossier added
        /// </summary>
        private void ArrangeAddingOfUnpinnedDossierWhenMaximumUnpinnedDossierAdded()
        {
            _mockHomepageDossierRepository.Setup(x => x.UpdateUnpinnedItem(It.IsAny<HomepageDossier>()));
            _mockHomepageDossierRepository.Setup(x => x.AddDossierOnHomepage(It.IsAny<HomepageDossier>()));
            _mockHomepageDossierRepository.Setup(x => x.GetAddedUnpinnedDossierOnHomepageCount(It.IsAny<int>())).Returns(5);
            _mockHomepageDossierRepository.Setup(x => x.IsDossierExistOnHomepage(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<int>())).Returns(false);
        }

        /// <summary>
        /// Saves the shared dossier common arrange.
        /// </summary>
        private void SaveSharedDossierCommonArrange()
        {
            var dossierInfo = Common.TestData.DossierInfo;
            var dsInitialUsers = Common.TestData.InitialUsers;
            var dsSharedUserEmail = Common.TestData.SharedUserEmail;
            var sharedDepartmentData = Common.TestData.SharedDepartmentData;

            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Owner)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierInfo);
            _mockSharedDossierRepository.Setup(x => x.GetSharedUsers(It.IsAny<long>())).Returns(dsInitialUsers);
            _mockDossierRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<List<int>>())).Returns(dsSharedUserEmail);
            _mockDossierRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<List<string>>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(dsSharedUserEmail);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(sharedDepartmentData);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the ds external company user without dossier.
        /// </summary>
        /// <value>
        /// The ds external company user without dossier.
        /// </value>
        private static DataSet DsExternalCompanyUserWithoutDossier
        {

            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("CompID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("UserID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("DossierID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("IsInvitationAccepted") { DataType = Type.GetType("System.Boolean") });
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("AccessRights") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatus") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatusChangedBy") { DataType = Type.GetType("System.Int32") });
                selectedData.Rows.Add(529, 113738, null, null, "DSC-User-3@dsc.comx", "L", null, null);
                selectedData.Rows.Add(529, 113738, null, null, "DSC-User-3@dsc.comx", "", ExternalDossierSharingApprovalStatus.Accepted, null);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the ds external company user information.
        /// </summary>
        /// <value>
        /// The ds external company user information.
        /// </value>
        private static DataSet DsExternalCompanyUserInfo
        {

            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("CompID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("UserID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("DossierID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("IsInvitationAccepted") { DataType = Type.GetType("System.Boolean") });
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("AccessRights") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatus") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatusChangedBy") { DataType = Type.GetType("System.Int32") });
                selectedData.Rows.Add(529, 113736, 2190, null, "DSC-User-1@dsc.comx", "W", ExternalDossierSharingApprovalStatus.Accepted, null);
                selectedData.Rows.Add(529, 113737, 2190, null, "DSC-User-2@dsc.comx", "L", ExternalDossierSharingApprovalStatus.Accepted, 11622);
                selectedData.Rows.Add(529, 113738, null, null, "DSC-User-3@dsc.comx", "L", null, null);
                selectedData.Rows.Add(529, 113738, null, null, "DSC-User-3@dsc.comx", "", ExternalDossierSharingApprovalStatus.Accepted, null);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the ds external company login user information.
        /// </summary>
        /// <value>
        /// The ds external company login user information.
        /// </value>
        private static DataSet DsExternalCompanyLoginUserInfo
        {

            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("CompID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("UserID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("DossierID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("IsInvitationAccepted") { DataType = Type.GetType("System.Boolean") });
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("AccessRights") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatus") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatusChangedBy") { DataType = Type.GetType("System.Int32") });
                selectedData.Rows.Add(528, 113738, null, null, "DSC-User-3@dsc.comx", "L", null, null);
                selectedData.Rows.Add(528, 113738, null, null, "DSC-User-3@dsc.comx", "", ExternalDossierSharingApprovalStatus.Accepted, null);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the ds external company user for white list domain information.
        /// </summary>
        /// <value>
        /// The ds external company user for white list domain information.
        /// </value>
        private static DataSet DsExternalCompanyUserForWhiteListDomainInfo
        {

            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("CompID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("UserID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("DossierID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("IsInvitationAccepted") { DataType = Type.GetType("System.Boolean") });
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("AccessRights") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatus") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatusChangedBy") { DataType = Type.GetType("System.Int32") });
                selectedData.Rows.Add(529, 113736, 2190, null, "DSC-User-1@dsc.comx", "W", ExternalDossierSharingApprovalStatus.Accepted, null);
                selectedData.Rows.Add(529, 113737, 2190, null, "DSC-User-3@dsc.comx", "L", ExternalDossierSharingApprovalStatus.Accepted, 11622);
                selectedData.Rows.Add(529, 113738, null, null, "DSC-User-2@dsc.comx", "L", null, null);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the ds dossier shared user information.
        /// </summary>
        /// <value>
        /// The ds dossier shared user information.
        /// </value>
        private static DataSet DsDossierSharedUserInfo
        {

            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("UserId") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("AccessRights") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("OriginalName") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("AddedFrom") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("IsInvitationAccepted") { DataType = Type.GetType("System.Boolean") });
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatus") { DataType = Type.GetType("System.String") });
                selectedData.Rows.Add(113736, "W", "DSC-User-1", DossierSharingAddedFromType.External, false, "DSC-User-1@dsc.comx", ExternalDossierSharingApprovalStatus.Accepted);
                selectedData.Rows.Add(113737, "L", "DSC-User-2", DossierSharingAddedFromType.Individual, false, "DSC-User-2@dsc.comx", ExternalDossierSharingApprovalStatus.Accepted);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the ds dossier shared user information.
        /// </summary>
        /// <value>
        /// The ds dossier shared user information.
        /// </value>
        private static DataSet ExternalDossierSharedUser
        {

            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("UserId") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("AccessRights") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("OriginalName") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("AddedFrom") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("IsInvitationAccepted") { DataType = Type.GetType("System.Boolean") });
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatus") { DataType = Type.GetType("System.String") });
                selectedData.Rows.Add(113736, "W", "DSC-User-1", DossierSharingAddedFromType.External, false, "DSC-User-1@dsc.comx", ExternalDossierSharingApprovalStatus.Accepted);
                selectedData.Rows.Add(113737, "L", "DSC-User-2", DossierSharingAddedFromType.External, false, "DSC-User-2@dsc.comx", ExternalDossierSharingApprovalStatus.Accepted);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the get company admin emails.
        /// </summary>
        /// <value>
        /// The get company admin emails.
        /// </value>
        private static DataSet GetCompanyAdminEmails
        {

            get
            {
                var response = new DataSet("AdminEmails") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("AdminEmails") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Rows.Add("admin@test.com");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared dossier request with external company sharing.
        /// </summary>
        /// <value>
        /// The shared dossier request with external company sharing.
        /// </value>
        private static SharedDossierRequest SharedDossierRequestWithExternalCompanySharing
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = false,
                    DossierId = 2191,
                    CompanyId = 529,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    IsShowOnPublicDossier = false,
                    CompanyAccessType = SharingAccessType.Read,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-1@dsc.comx",
                            UserId = 113736
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-2@dsc.comx",
                            UserId = 113737
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the external company sharing request.
        /// </summary>
        /// <value>
        /// The external company sharing request.
        /// </value>
        private static SharedDossierRequest ExternalSharingWriteRequest
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = true,
                    DossierId = 2191,
                    CompanyId = 528,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    IsShowOnPublicDossier = false,
                    CompanyAccessType = SharingAccessType.Read,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-1@dsc.comx",
                            UserId = 113736
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-2@dsc.comx",
                            UserId = 113737
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 0,
                            Email = "DSC-User-3@dsc.comx",
                            UserId = 0
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the external company sharing request.
        /// </summary>
        /// <value>
        /// The external company sharing request.
        /// </value>
        private static SharedDossierRequest ExternalNoSharingWriteRequest
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = true,
                    DossierId = 2191,
                    CompanyId = 528,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    IsShowOnPublicDossier = false,
                    CompanyAccessType = SharingAccessType.Read,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 528,
                            Email = "DSC-User-11@dsc.comx",
                            UserId = 113736
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 528,
                            Email = "DSC-User-21@dsc.comx",
                            UserId = 113737
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 528,
                            Email = "DSC-User-33@dsc.comx",
                            UserId = 0
                        }
                    }

                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the external company sharing request.
        /// </summary>
        /// <value>
        /// The external company sharing request.
        /// </value>
        private static SharedDossierRequest ExternalCompanySharingRequest
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = true,
                    DossierId = 2191,
                    CompanyId = 528,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    Email = "DSC-User-1@dsc.comx",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    IsShowOnPublicDossier = false,
                    DossierType = DossierType.Dossier,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-1@dsc.comx",
                            UserId = 113736,
                            IsInvitationAccepted = true
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-2@dsc.comx",
                            UserId = 113737,
                            IsInvitationAccepted = false
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 0,
                            Email = "DSC-User-3@dsc.comx",
                            UserId = 0,
                            IsInvitationAccepted = true
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = "IT Department",
                            ItemType = SharingTypeFilter.Department,
                            CompanyId = 2,
                            UserId = 115946
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the external company sharing request.
        /// </summary>
        /// <value>
        /// The external company sharing request.
        /// </value>
        private static SharedDossierRequest ExternalSharingRequest
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = true,
                    CompanyId = 528,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    IsShowOnPublicDossier = false,
                    CompanyAccessType = SharingAccessType.Read,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 528,
                            Email = "DSC-User-222@dsc.comx",
                            UserId = 1
                        },
                        new UserSharingData
                        {
                        AccessType = SharingAccessType.Write,
                        Department = string.Empty,
                        ItemType = SharingTypeFilter.Email,
                        CompanyId = 528,
                        Email = "DSC-User-2@dsc.comx",
                        UserId = 1,
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-2@dsc.comx",
                            UserId = 12
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the document company user list.
        /// </summary>
        /// <value>
        /// The document company user list.
        /// </value>
        private static List<SharedDossierDTO> DocCompanyUserList
        {
            get
            {
                var response = new List<SharedDossierDTO>
                {
                    new SharedDossierDTO
                    {
                        EmailAddress = "DOC-User-1@doc.comx",
                        AccessRights = SharingAccessType.Read,
                        UserID = 113727
                    },
                    new SharedDossierDTO
                    {
                        EmailAddress = "DOC-User-2@doc.comx",
                        AccessRights = SharingAccessType.Read,
                        UserID = 113728
                    },
                    new SharedDossierDTO
                    {
                        EmailAddress = "DOC-User-3@doc.comx",
                        AccessRights = SharingAccessType.Read,
                        UserID = 113729
                    },
                    new SharedDossierDTO
                    {
                        EmailAddress = "DOC-User-3@doc.comx",
                        AccessRights = SharingAccessType.Read,
                        UserID = 113739
                    }

                };
                return response;
            }
        }

        /// <summary>
        /// Gets the external delete company sharing request.
        /// </summary>
        /// <value>
        /// The external delete company sharing request.
        /// </value>
        private static SharedDossierRequest ExternalDeleteCompanySharingRequest
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = true,
                    DossierId = 2191,
                    CompanyId = 528,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    IsShowOnPublicDossier = false,
                    CompanyAccessType = SharingAccessType.Read,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            CompanyId = 529,
                            Email = "DSC-User-1@dsc.comx",
                            UserId = 113736
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            CompanyId = 529,
                            Email = "DSC-User-2@dsc.comx",
                            UserId = 113737
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            CompanyId = 0,
                            Email = "DSC-User-3@dsc.comx",
                            UserId = 0
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the external company no sharing request.
        /// </summary>
        /// <value>
        /// The external company no sharing request.
        /// </value>
        private static SharedDossierRequest ExternalCompanyNoSharingRequest
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = true,
                    DossierId = 2191,
                    CompanyId = 528,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                    IsShowOnPublicDossier = false,
                    CompanyAccessType = SharingAccessType.Read
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the initial users data set.
        /// </summary>
        /// <value>
        /// The initial users data set.
        /// </value>
        private static DataSet DsInitialOwnerUsers
        {
            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserId");
                selectedData.Columns.Add("AccessRights");
                selectedData.Columns.Add("OriginalName");
                selectedData.Rows.Add(13026, SharingAccessType.Read, "DOC-User-1");
                selectedData.Rows.Add(113727, SharingAccessType.Read, "DOC-User-1");
                response.Tables.Add(selectedData);
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier information as group level sharing.
        /// </summary>
        /// <value>
        /// The dossier information as group level sharing.
        /// </value>
        private static DossierDTO DossierInfoAsGroupLevelSharing
        {
            get
            {
                var responseData = new DossierDTO
                {
                    Type = SharingTypes.Company,
                    Name = "Pub-Dos-1",
                    IsPublic = false,
                    CompanyAccessRights = SharingAccessType.Read
                };
                return responseData;
            }
        }

        private static List<SharedDossierDTO> SharedDossierDtoWithReadAccessList
        {
            get
            {
                var response = new List<SharedDossierDTO>
                {
                    new SharedDossierDTO
                    {
                        EmailAddress = "DOC-User-2@doc.comx",
                        AccessRights = SharingAccessType.Read,
                        UserID = 113728
                    },
                    new SharedDossierDTO
                    {
                        EmailAddress = "DOC-User-3@doc.comx",
                        AccessRights = SharingAccessType.Read,
                        UserID = 113729
                    },
                    new SharedDossierDTO
                    {
                        EmailAddress = "DOC-User-4@doc.comx",
                        AccessRights = SharingAccessType.Read,
                        UserID = 113739
                    },
                };
                return response;
            }
        }



        /// <summary>
        /// Gets the external company sharing request for remove.
        /// </summary>
        /// <value>
        /// The external company sharing request for remove.
        /// </value>
        private static SharedDossierRequest ExternalCompanySharingRequestForRemove
        {
            get
            {
                var requestData = new SharedDossierRequest
                {
                    IsExternalCompanySharing = true,
                    DossierId = 2191,
                    CompanyId = 528,
                    UserId = 113736,
                    UserName = "DSC-User-1",
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsShowOnPublicDossier = true,
                    CompanyAccessType = SharingAccessType.Read,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-1@dsc.comx",
                            UserId = 113736
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Email,
                            CompanyId = 529,
                            Email = "DSC-User-2@dsc.comx",
                            UserId = 113737
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the ds external company user information for remove.
        /// </summary>
        /// <value>
        /// The ds external company user information for remove.
        /// </value>
        private static DataSet DsExternalCompanyUserInfoForRemove
        {

            get
            {
                var response = new DataSet("Dossier") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("Dossier") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("CompID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("UserID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("DossierID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("IsInvitationAccepted") { DataType = Type.GetType("System.Boolean") });
                selectedData.Columns.Add(new DataColumn("Email") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("AccessRights") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatus") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ApprovalStatusChangedBy") { DataType = Type.GetType("System.Int32") });
                selectedData.Rows.Add(529, 113736, 2190, null, "DSC-User-1@dsc.comx", "W", ExternalDossierSharingApprovalStatus.Accepted, null);
                selectedData.Rows.Add(529, 113737, 2190, null, "DSC-User-2@dsc.comx", "L", ExternalDossierSharingApprovalStatus.Accepted, 11622);
                selectedData.Rows.Add(529, 113738, 2190, null, "DSC-User-3@dsc.comx", "L", ExternalDossierSharingApprovalStatus.Accepted, null);
                response.Tables.Add(selectedData);
                return response;
            }
        }

        #endregion

    }
}