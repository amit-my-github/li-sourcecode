using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier provider class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DossierProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierProvider _target;

        /// <summary>
        /// The dossier option unit of work
        /// </summary>
        private DossierOptionUnitOfWork _dossierOptionUnitOfWork;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockUserRoleRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _dossierOptionUnitOfWork = new DossierOptionUnitOfWork(_mockDossierRepository.Object, _mockSharedDossierRepository.Object, _mockUserRoleRepository.Object, _mockHomepageDossierRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new DossierProvider(subSiteCode, _mockDossierAuthorization.Object, _dossierOptionUnitOfWork)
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
        /// Gets the dossier sharing information test.
        /// </summary>
        [TestMethod]
        public void GetSharingInformationTest()
        {
            //Arrange
            var requestData = new DeleteDossierRequest
            {
                UserId = 114789
            };
            requestData.SelectedDossiers.AddRange(DossierIdsList);
            _mockDossierRepository.Setup(x => x.GetSharingInformation(It.IsAny<long>())).Returns(DossierData);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(requestData.UserId, new List<long> { requestData.SelectedDossiers.FirstOrDefault().DossierId }, DossierAuthorizationMode.Access)).Returns(true);

            //Act
            var actual = _target.GetSharingInformation(4236, 114789);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2501, actual.SharingType);
            Assert.AreEqual(114789, actual.UserId);
        }

        /// <summary>
        /// Scenario: Test GetLastDossierIdByUserId action for last dossier id by logging user 
        /// Expectation: response should not be null and get dossier id.
        /// </summary>
        [TestMethod]
        public void GetLastDossierIdByUserIdTest()
        {
            // Arrange
            const int userId = 114978;
            _mockDossierRepository.Setup(x => x.GetLastDossierIdByUserId(It.IsAny<int>())).Returns(6110);
            const long expetedDossierId = 6110;

            //Act 
            var actual = _target.GetLastDossierIdByUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expetedDossierId, actual);
        }

        /// <summary>
        /// Scenario: Test GetDossierForUpdate action for edit dossier 
        /// Expectation: response should not be null and get dossier response.
        /// </summary>
        [TestMethod]
        public void GetDossierForUpdate()
        {
            // Arrange
            const int userId = 101;
            const long dossierId = 6806;
            var authorizeDossierIds = new List<long> { 6806 };
            _mockDossierRepository.Setup(x => x.GetDossierInfo(It.IsAny<long>())).Returns(ChangeDossierResponse);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(userId, authorizeDossierIds, DossierAuthorizationMode.Access)).Returns(true);
            const string expectedName = "dossier 1";
            const string expectedRemarks = "Test Remark";
            const int expectedOwnerId = 114789;

            //Act 
            var actual = _target.GetDossierForUpdate(userId, dossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedName, actual.Name);
            Assert.AreEqual(expectedRemarks, actual.Remarks);
            Assert.AreEqual(expectedOwnerId, actual.OwnerId);
        }

        /// <summary>
        /// Scenario: Test GetDossierForUpdate action for edit dossier 
        /// Expectation: response should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierWithNull()
        {
            // Arrange
            const int userId = 101;
            const long dossierId = 1234;
            var authorizeDossierIds = new List<long> { 6806 };
            _mockDossierRepository.Setup(x => x.GetDossierInfo(It.IsAny<long>())).Returns(ChangeDossierResponse);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(userId, authorizeDossierIds, DossierAuthorizationMode.Access)).Returns(true);

            //Act 
            var actual = _target.GetDossierForUpdate(userId, dossierId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetDossierForUpdate action for edit dossier 
        /// Expectation: response should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierNoAccessTest()
        {
            // Arrange
            const int userId = 101;
            const long dossierId = 1234;
            var authorizeDossierIds = new List<long> { 6806 };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(userId, authorizeDossierIds, DossierAuthorizationMode.Access)).Returns(false);

            //Act 
            var actual = _target.GetDossierForUpdate(userId, dossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Name);
            Assert.AreEqual(0, actual.OwnerId);
        }

        /// <summary>
        /// Scenario: Test GetDossiersForUser method to get dossier items with navigation items.
        /// Expectation: response should not be null and returns dossier items.
        /// </summary>
        [TestMethod]
        public void GetDossiersForUser()
        {
            // Arrange
            var dossierRequest = new DossierListRequest
            {
                CompanyId = 1,
                UserId = 113720,
                PageNo = 1,
                PageSize = 10,
                SortBy = DossierSortField.Name
            };
            _mockDossierRepository.Setup(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(Dossiers);

            //Act 
            var actual = _target.GetDossiersForUser(dossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(142, actual.Count);
            Assert.IsNotNull(actual.DossierItems);
            Assert.AreEqual(6, actual.DossierItems.Count);
            Assert.AreEqual(-1, actual.DossierItems.ElementAt(0).Id);
            Assert.AreEqual("Public", actual.DossierItems.ElementAt(0).Name);
            Assert.AreEqual("Public", actual.DossierItems.ElementAt(0).TypeName);
            Assert.IsNotNull(actual.DossierNavigation);
            Assert.AreEqual(5, actual.DossierNavigation.Count);
            Assert.AreEqual("Type", actual.DossierNavigation.ElementAt(0).Name);
            Assert.IsNotNull(actual.DossierNavigation.ElementAt(0).DossierNavigationItems);
            Assert.AreEqual(4, actual.DossierNavigation.ElementAt(0).DossierNavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test GetDossiersForUser method to get dossier items when clicked on navigation item.
        /// Expectation: response should not be null and returns dossier items.
        /// </summary>
        [TestMethod]
        public void GetDossiersForUserWhenClickedOnNavigation()
        {
            // Arrange
            var dossierRequest = new DossierListRequest
            {
                CompanyId = 1,
                UserId = 113720,
                PageNo = 1,
                PageSize = 10,
                SortBy = DossierSortField.LastChangedDate,
                DossierType = DossierType.Dossier,
                SearchText = "00",
                SharingType = "NOT_SHARED",
                TagId = 402,
                TypeId = 2502,
                OwnerId = 1
            };
            _mockDossierRepository.Setup(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(DossiersNavigation);

            //Act 
            var actual = _target.GetDossiersForUser(dossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.IsNotNull(actual.DossierItems);
            Assert.AreEqual(2, actual.DossierItems.Count);
            Assert.AreEqual(1, actual.DossierItems.ElementAt(0).Id);
            Assert.AreEqual("test", actual.DossierItems.ElementAt(0).Name);
            Assert.AreEqual(2, actual.DossierItems.ElementAt(1).Id);
            Assert.AreEqual("test1", actual.DossierItems.ElementAt(1).Name);
            Assert.IsNotNull(actual.DossierNavigation);
            Assert.AreEqual(0, actual.DossierNavigation.Count);
        }

        /// <summary>
        /// Scenario: Test GetDossiersForUser method to get dossier items when clicked on newsletter archive navigation item.
        /// Expectation: response should not be null and returns newsletter dossier items.
        /// </summary>
        [TestMethod]
        public void GetDossiersForUserForNewsletterArchive()
        {
            // Arrange
            var dossierRequest = new DossierListRequest
            {
                CompanyId = 1,
                UserId = 113720,
                PageNo = 1,
                PageSize = 10,
                SortBy = DossierSortField.Name,
                ParentNewsletterId = -2
            };
            _mockDossierRepository.Setup(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(DossiersNewsletterArchive);

            //Act 
            var actual = _target.GetDossiersForUser(dossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.IsNotNull(actual.DossierItems);
            Assert.AreEqual(2, actual.DossierItems.Count);
            Assert.AreEqual(1, actual.DossierItems.ElementAt(0).Id);
            Assert.AreEqual(ArchiveNewsletter.Archive, actual.DossierItems.ElementAt(0).DossierType);
            Assert.IsNotNull(actual.DossierNavigation);
            Assert.AreEqual(1, actual.DossierNavigation.Count);
            Assert.IsNotNull(actual.DossierNavigation.ElementAt(0).DossierNavigationItems);
            Assert.AreEqual("ParentNewsletter", actual.DossierNavigation.ElementAt(0).Name);
            Assert.AreEqual(2, actual.DossierNavigation.ElementAt(0).DossierNavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test GetDossiersForUser method to get dossier items when clicked on public dossier sharing type.
        /// Expectation: response should not be null and returns public dossier items.
        /// </summary>
        [TestMethod]
        public void GetDossiersForUserForPublicDossierSharingType()
        {
            // Arrange
            var dossierRequest = new DossierListRequest
            {
                CompanyId = 1,
                UserId = 113720,
                PageNo = 1,
                PageSize = 10,
                SortBy = DossierSortField.Name,
                SharingType = "PUBLIC_SHARED"
            };
            _mockDossierRepository.Setup(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(PublicTypeDossiers);

            //Act 
            var actual = _target.GetDossiersForUser(dossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.IsNotNull(actual.DossierItems);
            Assert.AreEqual(1, actual.DossierItems.Count);
            Assert.AreEqual(-1, actual.DossierItems.ElementAt(0).Id);
            Assert.AreEqual("Public", actual.DossierItems.ElementAt(0).Name);
            Assert.IsNotNull(actual.DossierNavigation);
            Assert.AreEqual(1, actual.DossierNavigation.Count);
            Assert.IsNotNull(actual.DossierNavigation.ElementAt(0).DossierNavigationItems);
            Assert.AreEqual("Type", actual.DossierNavigation.ElementAt(0).Name);
            Assert.AreEqual(1, actual.DossierNavigation.ElementAt(0).DossierNavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test GetDossiersForUser method to get dossier items when request is null.
        /// Expectation: response should not be null and returns empty dossier list.
        /// </summary>
        [TestMethod]
        public void GetDossiersForUserWithNullRequest()
        {
            // Arrange
            _mockDossierRepository.Setup(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Verifiable();

            //Act 
            var actual = _target.GetDossiersForUser(null);

            //Assert
            _mockDossierRepository.Verify(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>()), Times.Never);
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, actual.DossierItems.Count);
            Assert.AreEqual(0, actual.DossierNavigation.Count);
        }

        /// <summary>
        /// Scenario: Test GetDossiersForUser method to get dossier items when data from repository is null.
        /// Expectation: response should not be null and returns empty dossier list.
        /// </summary>
        [TestMethod]
        public void GetDossiersForUserWithNullDossiers()
        {
            // Arrange
            var dossierRequest = new DossierListRequest
            {
                CompanyId = 1,
                UserId = 113720,
                PageNo = 1,
                PageSize = 10,
                SortBy = DossierSortField.Name,
                SharingType = "PUBLIC_SHARED"
            };
            _mockDossierRepository.Setup(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns((DataSet)null);

            //Act 
            var actual = _target.GetDossiersForUser(dossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, actual.DossierItems.Count);
            Assert.AreEqual(0, actual.DossierNavigation.Count);
        }

        /// <summary>
        /// Scenario: Test GetDossiersForUserWithSorting method to get dossier items with sorting parameters.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDossiersForUserWithSortingTest()
        {
            // Arrange
            var dossierRequest = new DossierListRequest
            {
                CompanyId = 1,
                UserId = 113720,
                PageNo = 1,
                PageSize = 10,
                SortBy = "Test"
            };
            _mockDossierRepository.Setup(x => x.GetDossiersForUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(Dossiers);

            //Act 
            var actual = _target.GetDossiersForUser(dossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(142, actual.Count);
            Assert.IsNotNull(actual.DossierItems.ElementAt(0));
            Assert.AreEqual(6, actual.DossierItems.Count);
            Assert.IsNotNull(actual.DossierNavigation);
            Assert.AreEqual(5, actual.DossierNavigation.Count);
        }

        /// <summary>
        /// Scenario: Test method to get user's dossier list based on secondary search text. 
        /// Expectation: Result should not be null and return all dossier names as per user's input.
        /// </summary>
        [TestMethod]
        public void GetDossierNamesSuccessTest()
        {
            //Arrange
            const string searchText = "DTe";
            const int userId = 115586;
            const int companyId = 2;
            _mockDossierRepository.Setup(x => x.GetDossierNames(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(DossierNamesList);

            //Act
            var actual = _target.GetDossierNames(searchText, userId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying empty list response when no dossier found.
        /// Expectation: Result should be empty list as no dossier data found in database.
        /// </summary>
        [TestMethod]
        public void GetDossierNamesNotFoundTest()
        {
            //Arrange
            const string searchText = "NK";
            const int userId = 115586;
            const int companyId = 2;
            _mockDossierRepository.Setup(x => x.GetDossierNames(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetDossierNames(searchText, userId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying empty list response when search text is empty.  
        /// Expectation: Result should be empty list.
        /// </summary> 
        [TestMethod]
        public void GetDossierNamesWhenSearchTestAsNullTest()
        {
            //Arrange
            const string searchText = null;
            const int userId = 115586;
            const int companyId = 2;
            _mockDossierRepository.Setup(x => x.GetDossierNames(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.GetDossierNames(searchText, userId, companyId);

            //Assert
            _mockDossierRepository.Verify(x => x.GetDossierNames(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the shared dossier details method.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetSharedDossierDetailsTest()
        {
            //Arrange
            const long dossierId = 7845;
            const int companyId = 1;
            var companyDetail = new CompanyDTO
            {
                AllowInterCompanyDossierSharing = false,
                CompanyType = CompanyType.Government
            };
            var dossierDetails = Common.TestData.DossierInfoAsGroupLevelSharing;
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierDetails);
            _mockCompanyRepository.Setup(x => x.GetCompanyDetail(It.IsAny<int>())).Returns(companyDetail);
            _mockDossierRepository.Setup(x => x.GetDepartments(It.IsAny<int>(), It.IsAny<long>())).Returns(Departments);
            _mockSharedDossierRepository.Setup(x => x.GetSharedDossierUsers(It.IsAny<long>(), It.IsAny<int>())).Returns(SharedDossierListForDepartment);

            //Act
            var actual = _target.GetSharedDossierDetails(dossierId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Jurisprudentie Arbeidsrecht", actual.DossierName);
            Assert.AreEqual(false, actual.IsShowOnPublicDossier);
            Assert.AreEqual(true, actual.IsExternalCompanySharing);
            Assert.AreEqual(SharingTypes.Group, actual.SharingType);
            Assert.AreEqual(false, actual.AllowExternalSharing);
            Assert.AreEqual(true, actual.IsGovernmentCompany);
            Assert.AreEqual(false, actual.SendEmail);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the shared dossier details method for group sharing. 
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetSharedDossierDetailsForGroupSharingTest()
        {
            //Arrange
            const long dossierId = 7845;
            const int companyId = 1;
            var companyDetail = new CompanyDTO
            {
                AllowInterCompanyDossierSharing = true,
                CompanyType = CompanyType.Regular
            };
            var dossierDetails = Common.TestData.DossierInfoAsGroupLevelSharing;
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierDetails);
            _mockCompanyRepository.Setup(x => x.GetCompanyDetail(It.IsAny<int>())).Returns(companyDetail);
            _mockSharedDossierRepository.Setup(x => x.GetSharedDossierUsers(It.IsAny<long>(), It.IsAny<int>())).Returns(SharedDossierListForIndividual);

            //Act
            var actual = _target.GetSharedDossierDetails(dossierId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Jurisprudentie Arbeidsrecht", actual.DossierName);
            Assert.AreEqual(false, actual.IsShowOnPublicDossier);
            Assert.AreEqual(true, actual.IsExternalCompanySharing);
            Assert.AreEqual(SharingTypes.Group, actual.SharingType);
            Assert.AreEqual(true, actual.AllowExternalSharing);
            Assert.AreEqual(false, actual.SendEmail);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the shared dossier details method when dossier added externally. 
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetSharedDossierDetailsWhenAddedExternallyTest()
        {
            //Arrange
            const long dossierId = 7845;
            const int companyId = 1;
            var companyDetail = new CompanyDTO
            {
                AllowInterCompanyDossierSharing = true,
                CompanyType = CompanyType.Regular
            };
            var dossierDetails = Common.TestData.DossierInfoAsGroupLevelSharing;
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierDetails);
            _mockCompanyRepository.Setup(x => x.GetCompanyDetail(It.IsAny<int>())).Returns(companyDetail);
            _mockSharedDossierRepository.Setup(x => x.GetSharedDossierUsers(It.IsAny<long>(), It.IsAny<int>())).Returns(SharedDossierListExternallyAdded);

            //Act
            var actual = _target.GetSharedDossierDetails(dossierId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Jurisprudentie Arbeidsrecht", actual.DossierName);
            Assert.AreEqual(false, actual.IsShowOnPublicDossier);
            Assert.AreEqual(true, actual.IsExternalCompanySharing);
            Assert.AreEqual(SharingTypes.Group, actual.SharingType);
            Assert.AreEqual(true, actual.AllowExternalSharing);
            Assert.AreEqual(false, actual.SendEmail);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the shared dossier details method when shared at company level.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetSharedDossierDetailsWhenSharedByCompanyTest()
        {
            //Arrange
            const long dossierId = 7845;
            const int companyId = 1;
            var companyDetail = new CompanyDTO
            {
                AllowInterCompanyDossierSharing = true,
                CompanyType = CompanyFilterType.AllCompanies
            };
            var dossierDetails = Common.TestData.DossierInfoWithCompanySharing;
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>())).Returns(dossierDetails);
            _mockCompanyRepository.Setup(x => x.GetCompanyDetail(It.IsAny<int>())).Returns(companyDetail);
            _mockSharedDossierRepository.Setup(x => x.GetExternalDossierSharedUsers(It.IsAny<long>()));
            _mockSharedDossierRepository.Setup(x => x.GetSharedDossierUsers(It.IsAny<long>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetSharedDossierDetails(dossierId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SharingAccessType.Write, actual.CompanyAccessType);
            Assert.AreEqual("Jurisprudentie Arbeidsrecht", actual.DossierName);
            Assert.AreEqual(false, actual.IsShowOnPublicDossier);
            Assert.AreEqual(false, actual.IsExternalCompanySharing);
            Assert.AreEqual(SharingTypes.Company, actual.SharingType);
            Assert.AreEqual(true, actual.AllowExternalSharing);
            Assert.AreEqual(false, actual.SendEmail);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the shared dossier details method when null response.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetSharedDossierDetailsWhenNullResponse()
        {
            //Arrange
            const long dossierId = 7845;
            const int companyId = 1;
            _mockDossierRepository.Setup(x => x.GetDossierInformation(It.IsAny<long>()));

            //Act
            var actual = _target.GetSharedDossierDetails(dossierId, companyId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get all dossier owners.
        /// Expectation: response should not be null and returns dossier owner items.
        /// </summary>
        [TestMethod]
        public void GetDossierOwnerInformationSuccessTest()
        {
            //Arrange
            var requestData = new DossierOwnerRequest
            {
                UserId = 1
            };
            requestData.DossierIds.AddRange(DossierIds);
            _mockDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetDossierCollection());
            _mockSharedDossierRepository.Setup(x => x.GetUsersForChangeDossierOwner(It.IsAny<long>())).Returns(GetReplaceOwnersData);
            _mockDossierRepository.Setup(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>())).Returns(It.IsAny<ICollection<AlertDTO>>());

            //Act
            var actual = _target.GetDossierOwnerInformation(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(7895, actual.ElementAt(0).DossierId);
            Assert.AreEqual("DOSSIER", actual.ElementAt(0).DossierType);
            Assert.AreEqual(true, actual.ElementAt(0).HasWriteAccess);
            Assert.AreEqual(0, actual.ElementAt(0).MappedAlerts.Count);
            Assert.AreEqual("DossierTesting", actual.ElementAt(0).Name);
            Assert.AreEqual(2, actual.ElementAt(0).Owners.Count);
            Assert.AreEqual(115586, actual.ElementAt(0).Owners.ElementAt(0).Key);
            Assert.AreEqual("Nikita", actual.ElementAt(0).Owners.ElementAt(0).Value);
            Assert.AreEqual(115623, actual.ElementAt(0).Owners.ElementAt(1).Key);
            Assert.AreEqual("NK User1", actual.ElementAt(0).Owners.ElementAt(1).Value);
        }

        /// <summary>
        /// Scenario: Test method to get dossier information from admin.
        /// Expectation: response should not be null and returns dossier owner items.
        /// </summary>
        [TestMethod]
        public void GetDossierOwnerInformationByAdminSuccessTest()
        {
            //Arrange
            var requestData = new DossierOwnerRequest
            {
                UserId = 1,
                CompanyId = 2
            };
            requestData.DossierIds.AddRange(DossierIds);
            _mockUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockDossierRepository.Setup(x => x.GetDossiersForAdmin(It.IsAny<ICollection<long>>())).Returns(GetDossierCollection());
            _mockSharedDossierRepository.Setup(x => x.GetUsersForChangeDossierOwner(It.IsAny<long>())).Returns(GetReplaceOwnersData);
            _mockDossierRepository.Setup(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>())).Returns(GetAlertDetails);

            //Act
            var actual = _target.GetDossierOwnerInformation(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(7895, actual.ElementAt(0).DossierId);
            Assert.AreEqual("DOSSIER", actual.ElementAt(0).DossierType);
            Assert.AreEqual(true, actual.ElementAt(0).HasWriteAccess);
            Assert.AreEqual(2, actual.ElementAt(0).MappedAlerts.Count);
            Assert.AreEqual("DossierTesting", actual.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method to get dossier information from other user.
        /// Expectation: response should not be null and returns dossier owner items.
        /// </summary>
        [TestMethod]
        public void GetDossierOwnerInformationByOtherUserTest()
        {
            //Arrange
            var requestData = new DossierOwnerRequest
            {
                UserId = 11,
                CompanyId = 2
            };
            requestData.DossierIds.AddRange(DossierIds);
            _mockUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockDossierRepository.Setup(x => x.GetDossiersForAdmin(It.IsAny<ICollection<long>>())).Returns(GetDossierCollection());
            _mockSharedDossierRepository.Setup(x => x.GetUsersForChangeDossierOwner(It.IsAny<long>())).Returns(GetReplaceOwnersData);
            _mockDossierRepository.Setup(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>())).Returns(GetAlertDetails);
            _mockDossierRepository.Setup(x => x.GetUserIdByDossierId(It.IsAny<long>())).Returns(2);

            //Act
            var actual = _target.GetDossierOwnerInformation(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(7895, actual.ElementAt(0).DossierId);
            Assert.AreEqual("DOSSIER", actual.ElementAt(0).DossierType);
            Assert.AreEqual(true, actual.ElementAt(0).HasWriteAccess);
            Assert.AreEqual(2, actual.ElementAt(0).MappedAlerts.Count);
            Assert.AreEqual("DossierTesting", actual.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method to get dossier information from dossier overview page.
        /// Expectation: response should not be null and returns dossier owner items.
        /// </summary>
        [TestMethod]
        public void GetDossierOwnerInformationTest()
        {
            //Arrange
            var requestData = new DossierOwnerRequest
            {
                UserId = 11,
                CompanyId = 2
            };
            requestData.DossierIds.AddRange(DossierIds);
            _mockUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(GetDossierCollection());
            _mockSharedDossierRepository.Setup(x => x.GetUsersForChangeDossierOwner(It.IsAny<long>())).Returns(GetReplaceOwnersData);
            _mockDossierRepository.Setup(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>())).Returns(GetAlertDetails);
            _mockDossierRepository.Setup(x => x.GetUserIdByDossierId(It.IsAny<long>())).Returns(2);

            //Act
            var actual = _target.GetDossierOwnerInformation(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(7895, actual.ElementAt(0).DossierId);
            Assert.AreEqual("DOSSIER", actual.ElementAt(0).DossierType);
            Assert.AreEqual(false, actual.ElementAt(0).HasWriteAccess);
            Assert.AreEqual(2, actual.ElementAt(0).MappedAlerts.Count);
            Assert.AreEqual("DossierTesting", actual.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method to get dossier information from other company user.
        /// Expectation: response should not be null and returns dossier owner items.
        /// </summary>
        [TestMethod]
        public void GetDossierOwnerInformationByOtherCompanyUserTest()
        {
            //Arrange
            var requestData = new DossierOwnerRequest
            {
                UserId = 11,
                CompanyId = 2
            };
            requestData.DossierIds.AddRange(DossierIds);
            _mockUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockDossierRepository.Setup(x => x.GetDossiersForAdmin(It.IsAny<ICollection<long>>())).Returns(GetDossierCollection());
            _mockSharedDossierRepository.Setup(x => x.GetUsersForChangeDossierOwner(It.IsAny<long>())).Returns(GetReplaceOwnersData);
            _mockDossierRepository.Setup(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>())).Returns(GetAlertDetails);

            //Act
            var actual = _target.GetDossierOwnerInformation(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(7895, actual.ElementAt(0).DossierId);
            Assert.AreEqual("DOSSIER", actual.ElementAt(0).DossierType);
            Assert.AreEqual(true, actual.ElementAt(0).HasWriteAccess);
            Assert.AreEqual(2, actual.ElementAt(0).MappedAlerts.Count);
            Assert.AreEqual("DossierTesting", actual.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method is verifying when request is null.
        /// Expectation: Result should be empty list.
        /// </summary>
        [TestMethod]
        public void GetDossierOwnerInformationNullRequestTest()
        {
            _mockDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.GetUsersForChangeDossierOwner(It.IsAny<int>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.GetDossierOwnerInformation(null);

            //Assert
            _mockDossierRepository.Verify(x => x.GetDossiers(It.IsAny<int>(), It.IsAny<ICollection<long>>()), Times.Never);
            _mockSharedDossierRepository.Verify(x => x.GetUsersForChangeDossierOwner(It.IsAny<int>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>()), Times.Never);
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying empty list response.
        /// Expectation: Result should be empty list.
        /// </summary>
        [TestMethod]
        public void GetDossierOwnerInformationNotFoundTest()
        {
            //Arrange
            var requestData = new DossierOwnerRequest
            {
                UserId = 1
            };
            requestData.DossierIds.AddRange(DossierIds);
            _mockDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>(), It.IsAny<ICollection<long>>())).Returns(It.IsAny<DataSet>());
            _mockSharedDossierRepository.Setup(x => x.GetUsersForChangeDossierOwner(It.IsAny<int>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.GetDossierOwnerInformation(requestData);

            //Assert
            _mockSharedDossierRepository.Verify(x => x.GetUsersForChangeDossierOwner(It.IsAny<int>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetAlerts(It.IsAny<int>(), It.IsAny<long>()), Times.Never);
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get Document Tag details.
        /// Expectation: Response should not be null and returns current and other tags with success status.
        /// </summary>
        [TestMethod]
        public void GetDocumentTagDetailsSuccessTest()
        {
            //Arrange
            var requestData = new DocumentTagRequest
            {
                UserId = 115586,
                DossierId = 7533,
                DocumentsId = DocumentsIds
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetCurrentTags(It.IsAny<ICollection<string>>(), requestData.DossierId)).Returns(CurrentTagsCollection());
            _mockDossierRepository.Setup(x => x.GetOtherTags(It.IsAny<ICollection<string>>(), requestData.DossierId, It.IsAny<ICollection<long>>())).Returns(OtherTagsCollection());

            //Act
            var actual = _target.GetDocumentTagDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(2, actual.ExistingTagItems.Count);
            Assert.AreEqual(646, actual.ExistingTagItems.ElementAt(0).Id);
            Assert.AreEqual("MyTag1", actual.ExistingTagItems.ElementAt(0).Name);
            Assert.AreEqual(647, actual.ExistingTagItems.ElementAt(1).Id);
            Assert.AreEqual("MyTag2", actual.ExistingTagItems.ElementAt(1).Name);
            Assert.AreEqual(1, actual.OtherTagItems.Count);
            Assert.AreEqual(647, actual.OtherTagItems.ElementAt(0).Id);
            Assert.AreEqual("MyTag45", actual.OtherTagItems.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Test method is verifying when request is null.
        /// Expectation: Response should be not be null and returns Failure.
        /// </summary>
        [TestMethod]
        public void GetDocumentTagDetailsNullRequestTest()
        {
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetCurrentTags(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetOtherTags(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<ICollection<long>>())).Verifiable();

            //Act
            var actual = _target.GetDocumentTagDetails(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual.Status);
            Assert.AreEqual(0, actual.ExistingTagItems.Count);
            Assert.AreEqual(0, actual.OtherTagItems.Count);
            _mockDossierAuthorization.Verify(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetCurrentTags(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetOtherTags(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<ICollection<long>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is verifying dossier access.
        /// Expectation: Response should be not be null and returns No Access.
        /// </summary>
        [TestMethod]
        public void GetDocumentTagDetailsNoAccessTest()
        {
            //Arrange
            var requestData = new DocumentTagRequest
            {
                UserId = 115586,
                DossierId = 7533
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetCurrentTags(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetOtherTags(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<ICollection<long>>())).Verifiable();

            //Act
            var actual = _target.GetDocumentTagDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            Assert.AreEqual(0, actual.ExistingTagItems.Count);
            Assert.AreEqual(0, actual.OtherTagItems.Count);
            _mockDossierRepository.Verify(x => x.GetCurrentTags(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetOtherTags(It.IsAny<ICollection<string>>(), It.IsAny<long>(), It.IsAny<ICollection<long>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is to verify SaveDocumentTag for success.
        /// Expectation: Response should be not be null and returns Success.
        /// </summary>
        [TestMethod]
        public void SaveDocumentTagSuccessTest()
        {
            //Arrange
            var requestData = new DocumentTagRequest
            {
                UserId = 115586,
                DossierId = 7533,
                DocumentsId = DocumentsIds,
                TagItems = new List<string> { "Tag12" },
                TagsId = new List<string> { "646:F" },
                UncheckedTagsId = new List<string> { "646" }
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierDocuments(requestData.DocumentsId, requestData.DossierId)).Returns(DossierDocDetails());
            _mockDossierRepository.Setup(x => x.CheckTagName(It.IsAny<string>())).Returns(645);
            _mockDossierRepository.Setup(x => x.InsertNewTag(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(1);
            _mockDossierRepository.Setup(x => x.PerformExistingCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>()));
            _mockDossierRepository.Setup(x => x.PerformExistingNotCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>()));

            //Act
            var actual = _target.SaveDocumentTag(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierRepository.Verify(x => x.GetDossierDocuments(requestData.DocumentsId, requestData.DossierId), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is to verify SaveDocumentTag for null request.
        /// Expectation: Response should be not be null and returns Falure.
        /// </summary>
        [TestMethod]
        public void SaveDocumentTagNullRequestTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDossierDocuments(DocumentsIds, It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.CheckTagName(It.IsAny<string>())).Verifiable();
            _mockDossierRepository.Setup(x => x.InsertNewTag(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(1);
            _mockDossierRepository.Setup(x => x.PerformExistingCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.PerformExistingNotCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.SaveDocumentTag(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockDossierAuthorization.Verify(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetDossierDocuments(DocumentsIds, It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.CheckTagName(It.IsAny<string>()), Times.Never);
            _mockDossierRepository.Verify(x => x.InsertNewTag(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockDossierRepository.Verify(x => x.PerformExistingCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.PerformExistingNotCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is to verify SaveDocumentTag for no access.
        /// Expectation: Response should be not be null and returns NoAccess.
        /// </summary>
        [TestMethod]
        public void SaveDocumentTagNoAccessTest()
        {
            //Arrange
            var requestData = new DocumentTagRequest
            {
                UserId = 115586,
                DossierId = 7533
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetDossierDocuments(DocumentsIds, It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.CheckTagName(It.IsAny<string>())).Verifiable();
            _mockDossierRepository.Setup(x => x.InsertNewTag(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(1);
            _mockDossierRepository.Setup(x => x.PerformExistingCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.PerformExistingNotCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.SaveDocumentTag(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockDossierRepository.Verify(x => x.GetDossierDocuments(DocumentsIds, It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.CheckTagName(It.IsAny<string>()), Times.Never);
            _mockDossierRepository.Verify(x => x.InsertNewTag(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockDossierRepository.Verify(x => x.PerformExistingCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.PerformExistingNotCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is to verify SaveDocumentTag for new tag success.
        /// Expectation: Response should be not be null and returns Success.
        /// </summary>
        [TestMethod]
        public void SaveDocumentNewTagSuccessTest()
        {
            //Arrange
            var requestData = new DocumentTagRequest
            {
                UserId = 115586,
                DossierId = 7533,
                DocumentsId = DocumentsIds,
                TagItems = new List<string> { "New Tag" },
                TagsId = new List<string> { "646:F" },
                UncheckedTagsId = new List<string>()
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierDocuments(requestData.DocumentsId, requestData.DossierId)).Returns(DossierDocDetails());
            _mockDossierRepository.Setup(x => x.CheckTagName(It.IsAny<string>())).Returns(0);
            _mockDossierRepository.Setup(x => x.InsertNewTag(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(1);
            _mockDossierRepository.Setup(x => x.PerformExistingCheckedTagsOperation(It.IsAny<long>(), It.IsAny<long>()));

            //Act
            var actual = _target.SaveDocumentTag(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierRepository.Verify(x => x.GetDossierDocuments(requestData.DocumentsId, requestData.DossierId), Times.Once);
        }

        /// <summary>
        /// Saves the document new tag test.
        /// </summary>
        [TestMethod]
        public void SaveDocumentNewTagTest()
        {
            //Arrange
            var requestData = new DocumentTagRequest
            {
                UserId = 115586,
                DossierId = 7533,
                DocumentsId = DocumentsIds,
                TagItems = new List<string> { "New Tag" },
                TagsId = new List<string> { "646:F" },
                UncheckedTagsId = new List<string>()
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.CheckTagName(It.IsAny<string>())).Returns(0);
            _mockDossierRepository.Setup(x => x.InsertNewTag(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(1);

            //Act
            var actual = _target.SaveDocumentTag(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierRepository.Verify(x => x.GetDossierDocuments(requestData.DocumentsId, requestData.DossierId), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the dossiers. 
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDossiersTest()
        {
            //Arrange
            const int userId = 115639;
            _mockDossierRepository.Setup(x => x.GetDossiers(It.IsAny<int>())).Returns(DossiersData);
            const int expectedDossierId = 6896;
            string expectedDossierValue = "LKJ";

            //Act 
            var actual = _target.GetDossiers(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedDossierId, actual.ElementAt(0).Key);
            Assert.AreEqual(expectedDossierValue, actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method to get collection navigation filters. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetCollectionNavigationFiltersTest()
        {
            //Arrange
            const int userId = 1;
            _mockDossierRepository.Setup(x => x.GetCollections(It.IsAny<int>())).Returns(GetCollection);

            //Act
            var actual = _target.GetCollectionNavigationFilters(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get collection navigation filters with no data. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetCollectionNavigationFiltersNoDataTest()
        {
            //Arrange
            const int userId = 1;
            _mockDossierRepository.Setup(x => x.GetCollections(It.IsAny<int>()));

            //Act
            var actual = _target.GetCollectionNavigationFilters(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert ids list.
        /// </summary>
        /// <value>
        /// The alert ids list.
        /// </value>
        private static List<DeleteDossierData> DossierIdsList
        {
            get
            {
                var list = new List<DeleteDossierData>() { new DeleteDossierData { DossierId = 4236 } };
                return list;
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        private static DossierDTO DossierData
        {
            get
            {
                var sharingInformation = new DossierDTO
                {
                    Type = 2501,
                    UserID = 114789
                };
                return sharingInformation;
            }
        }

        /// <summary>
        /// Gets the change dossier response.
        /// </summary>
        /// <value>
        /// The change dossier response.
        /// </value>
        public static DossierDTO ChangeDossierResponse
        {
            get
            {
                var changeDossierResponse = new DossierDTO
                {
                    Name = "dossier 1",
                    Remarks = "Test Remark",
                    UserID = 114789
                };
                return changeDossierResponse;
            }
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        private static DataSet Dossiers
        {
            get
            {
                var dossiersDataSet = new DataSet("Dossiers") { Locale = CultureInfo.InvariantCulture };

                var typeNavigationTable = new DataTable("TypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                typeNavigationTable.Clear();
                typeNavigationTable.Columns.Add("TypeName", typeof(string));
                typeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                typeNavigationTable.Columns.Add("SharingTypeId", typeof(int));
                var typeNavigationTableDataRow = typeNavigationTable.NewRow();
                typeNavigationTableDataRow["TypeName"] = SharingTypeName.Public;
                typeNavigationTableDataRow["TotalDossier"] = 8;
                typeNavigationTableDataRow["SharingTypeId"] = -1;
                typeNavigationTable.Rows.Add(typeNavigationTableDataRow);
                typeNavigationTableDataRow = typeNavigationTable.NewRow();
                typeNavigationTableDataRow["TypeName"] = string.Empty;
                typeNavigationTableDataRow["TotalDossier"] = 105;
                typeNavigationTableDataRow["SharingTypeId"] = 2501;
                typeNavigationTable.Rows.Add(typeNavigationTableDataRow);
                typeNavigationTableDataRow = typeNavigationTable.NewRow();
                typeNavigationTableDataRow["TypeName"] = string.Empty;
                typeNavigationTableDataRow["TotalDossier"] = 20;
                typeNavigationTableDataRow["SharingTypeId"] = 2502;
                typeNavigationTable.Rows.Add(typeNavigationTableDataRow);
                typeNavigationTableDataRow = typeNavigationTable.NewRow();
                typeNavigationTableDataRow["TypeName"] = string.Empty;
                typeNavigationTableDataRow["TotalDossier"] = 17;
                typeNavigationTableDataRow["SharingTypeId"] = 2504;
                typeNavigationTable.Rows.Add(typeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(typeNavigationTable);


                var sharingTypeNavigationTable = new DataTable("SharingTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                sharingTypeNavigationTable.Clear();
                sharingTypeNavigationTable.Columns.Add("SharingType", typeof(string));
                sharingTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var sharingTypeNavigationTableDataRow = sharingTypeNavigationTable.NewRow();
                sharingTypeNavigationTableDataRow["SharingType"] = "NOT_SHARED";
                sharingTypeNavigationTableDataRow["TotalDossier"] = 110;
                sharingTypeNavigationTable.Rows.Add(sharingTypeNavigationTableDataRow);
                sharingTypeNavigationTableDataRow = sharingTypeNavigationTable.NewRow();
                sharingTypeNavigationTableDataRow["SharingType"] = "PUBLIC_SHARED";
                sharingTypeNavigationTableDataRow["TotalDossier"] = 8;
                sharingTypeNavigationTable.Rows.Add(sharingTypeNavigationTableDataRow);
                sharingTypeNavigationTableDataRow = sharingTypeNavigationTable.NewRow();
                sharingTypeNavigationTableDataRow["SharingType"] = "SHARED_BY_ME";
                sharingTypeNavigationTableDataRow["TotalDossier"] = 7;
                sharingTypeNavigationTable.Rows.Add(sharingTypeNavigationTableDataRow);
                sharingTypeNavigationTableDataRow = sharingTypeNavigationTable.NewRow();
                sharingTypeNavigationTableDataRow["SharingType"] = "SHARED_WITH_ME";
                sharingTypeNavigationTableDataRow["TotalDossier"] = 25;
                sharingTypeNavigationTable.Rows.Add(sharingTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(sharingTypeNavigationTable);

                var dossierTable = new DataTable("DossierTable") { Locale = CultureInfo.InvariantCulture };
                dossierTable.Clear();
                dossierTable.Columns.Add("Id", typeof(long));
                dossierTable.Columns.Add("UserId", typeof(int));
                dossierTable.Columns.Add("DossierRights", typeof(string));
                dossierTable.Columns.Add("TotalSharedDoc", typeof(int));
                dossierTable.Columns.Add("Name", typeof(string));
                dossierTable.Columns.Add("LastChangedDate", typeof(DateTime));
                dossierTable.Columns.Add("DateCreated", typeof(DateTime));
                dossierTable.Columns.Add("TotalDoc", typeof(int));
                dossierTable.Columns.Add("TypeName", typeof(string));
                dossierTable.Columns.Add("SharingType", typeof(string));
                dossierTable.Columns.Add("LastChangedDateSort", typeof(DateTime));
                dossierTable.Columns.Add("Remarks", typeof(string));
                dossierTable.Columns.Add("SharingTypeId", typeof(int));
                dossierTable.Columns.Add("SiteName", typeof(string));
                dossierTable.Columns.Add("OwnerName", typeof(string));
                dossierTable.Columns.Add("DossierType", typeof(string));
                dossierTable.Columns.Add("IsPublic", typeof(bool));
                dossierTable.Columns.Add("ParentNewsletterId", typeof(long));
                var dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 1;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "NOT_SHARED";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = -1;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 2;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test1";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "PUBLIC_SHARED";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = 2501;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 3;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test2";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "SHARED_BY_ME";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = 2502;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 4;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test3";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "SHARED_BY_ME";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = 2502;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 5;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test4";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "SHARED_WITH_ME";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = 2504;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossiersDataSet.Tables.Add(dossierTable);

                var tagNavigationTable = new DataTable("TagNavigationTable") { Locale = CultureInfo.InvariantCulture };
                tagNavigationTable.Clear();
                tagNavigationTable.Columns.Add("ID", typeof(int));
                tagNavigationTable.Columns.Add("Name", typeof(string));
                tagNavigationTable.Columns.Add("Total", typeof(int));
                tagNavigationTable.Columns.Add("Type", typeof(string));
                var tagNavigationTableDataRow = tagNavigationTable.NewRow();
                tagNavigationTableDataRow["ID"] = 1;
                tagNavigationTableDataRow["Name"] = "Tag1";
                tagNavigationTableDataRow["Total"] = 1;
                tagNavigationTableDataRow["Type"] = "Tag";
                tagNavigationTable.Rows.Add(tagNavigationTableDataRow);
                dossiersDataSet.Tables.Add(tagNavigationTable);

                var ownerNavigationTable = new DataTable("OwnerNavigationTable") { Locale = CultureInfo.InvariantCulture };
                ownerNavigationTable.Clear();
                ownerNavigationTable.Columns.Add("ID", typeof(int));
                ownerNavigationTable.Columns.Add("Name", typeof(string));
                ownerNavigationTable.Columns.Add("Total", typeof(int));
                ownerNavigationTable.Columns.Add("Type", typeof(string));
                var ownerNavigationTableDataRow = ownerNavigationTable.NewRow();
                ownerNavigationTableDataRow["ID"] = 1;
                ownerNavigationTableDataRow["Name"] = "Owner1";
                ownerNavigationTableDataRow["Total"] = 1;
                ownerNavigationTableDataRow["Type"] = "Owner";
                ownerNavigationTable.Rows.Add(ownerNavigationTableDataRow);
                dossiersDataSet.Tables.Add(ownerNavigationTable);

                var dossierTypeNavigationTable = new DataTable("dossierTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                dossierTypeNavigationTable.Clear();
                dossierTypeNavigationTable.Columns.Add("DossierType", typeof(string));
                dossierTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var dossierTypeNavigationTableDataRow = dossierTypeNavigationTable.NewRow();
                dossierTypeNavigationTableDataRow["DossierType"] = ArchiveNewsletter.Archive;
                dossierTypeNavigationTableDataRow["TotalDossier"] = 1;
                dossierTypeNavigationTable.Rows.Add(dossierTypeNavigationTableDataRow);
                dossierTypeNavigationTableDataRow = dossierTypeNavigationTable.NewRow();
                dossierTypeNavigationTableDataRow["DossierType"] = DossierType.Collection;
                dossierTypeNavigationTableDataRow["TotalDossier"] = 1;
                dossierTypeNavigationTable.Rows.Add(dossierTypeNavigationTableDataRow);
                dossierTypeNavigationTableDataRow = dossierTypeNavigationTable.NewRow();
                dossierTypeNavigationTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTypeNavigationTableDataRow["TotalDossier"] = 1;
                dossierTypeNavigationTable.Rows.Add(dossierTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(dossierTypeNavigationTable);

                return dossiersDataSet;
            }
        }

        /// <summary>
        /// Gets the dossiers navigation.
        /// </summary>
        /// <value>
        /// The dossiers navigation.
        /// </value>
        private static DataSet DossiersNavigation
        {
            get
            {
                var dossiersDataSet = new DataSet("Dossiers") { Locale = CultureInfo.InvariantCulture };
                var typeNavigationTable = new DataTable("TypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                typeNavigationTable.Clear();
                typeNavigationTable.Columns.Add("TypeName", typeof(string));
                typeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                typeNavigationTable.Columns.Add("SharingTypeId", typeof(int));
                var typeNavigationTableDataRow = typeNavigationTable.NewRow();
                typeNavigationTableDataRow["TypeName"] = string.Empty;
                typeNavigationTableDataRow["TotalDossier"] = 1;
                typeNavigationTableDataRow["SharingTypeId"] = 2501;
                typeNavigationTable.Rows.Add(typeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(typeNavigationTable);

                var sharingTypeNavigationTable = new DataTable("SharingTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                sharingTypeNavigationTable.Clear();
                sharingTypeNavigationTable.Columns.Add("SharingType", typeof(string));
                sharingTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var sharingTypeNavigationTableDataRow = sharingTypeNavigationTable.NewRow();
                sharingTypeNavigationTableDataRow["SharingType"] = "NOT_SHARED";
                sharingTypeNavigationTableDataRow["TotalDossier"] = 1;
                sharingTypeNavigationTable.Rows.Add(sharingTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(sharingTypeNavigationTable);

                var dossierTable = new DataTable("DossierTable") { Locale = CultureInfo.InvariantCulture };
                dossierTable.Clear();
                dossierTable.Columns.Add("Id", typeof(long));
                dossierTable.Columns.Add("UserId", typeof(int));
                dossierTable.Columns.Add("DossierRights", typeof(string));
                dossierTable.Columns.Add("TotalSharedDoc", typeof(int));
                dossierTable.Columns.Add("Name", typeof(string));
                dossierTable.Columns.Add("LastChangedDate", typeof(DateTime));
                dossierTable.Columns.Add("DateCreated", typeof(DateTime));
                dossierTable.Columns.Add("TotalDoc", typeof(int));
                dossierTable.Columns.Add("TypeName", typeof(string));
                dossierTable.Columns.Add("SharingType", typeof(string));
                dossierTable.Columns.Add("LastChangedDateSort", typeof(DateTime));
                dossierTable.Columns.Add("Remarks", typeof(string));
                dossierTable.Columns.Add("SharingTypeId", typeof(int));
                dossierTable.Columns.Add("SiteName", typeof(string));
                dossierTable.Columns.Add("OwnerName", typeof(string));
                dossierTable.Columns.Add("DossierType", typeof(string));
                dossierTable.Columns.Add("IsPublic", typeof(bool));
                dossierTable.Columns.Add("ParentNewsletterId", typeof(long));
                var dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 1;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "NOT_SHARED";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = -1;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 2;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test1";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "PUBLIC_SHARED";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = 2501;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossiersDataSet.Tables.Add(dossierTable);

                var tagNavigationTable = new DataTable("TagNavigationTable") { Locale = CultureInfo.InvariantCulture };
                tagNavigationTable.Clear();
                tagNavigationTable.Columns.Add("ID", typeof(int));
                tagNavigationTable.Columns.Add("Name", typeof(string));
                tagNavigationTable.Columns.Add("Total", typeof(int));
                tagNavigationTable.Columns.Add("Type", typeof(string));
                var tagNavigationTableDataRow = tagNavigationTable.NewRow();
                tagNavigationTableDataRow["ID"] = 1;
                tagNavigationTableDataRow["Name"] = "Tag1";
                tagNavigationTableDataRow["Total"] = 1;
                tagNavigationTableDataRow["Type"] = "Tag";
                tagNavigationTable.Rows.Add(tagNavigationTableDataRow);
                dossiersDataSet.Tables.Add(tagNavigationTable);

                var ownerNavigationTable = new DataTable("OwnerNavigationTable") { Locale = CultureInfo.InvariantCulture };
                ownerNavigationTable.Clear();
                ownerNavigationTable.Columns.Add("ID", typeof(int));
                ownerNavigationTable.Columns.Add("Name", typeof(string));
                ownerNavigationTable.Columns.Add("Total", typeof(int));
                ownerNavigationTable.Columns.Add("Type", typeof(string));
                var ownerNavigationTableDataRow = ownerNavigationTable.NewRow();
                ownerNavigationTableDataRow["ID"] = 1;
                ownerNavigationTableDataRow["Name"] = "Owner1";
                ownerNavigationTableDataRow["Total"] = 1;
                ownerNavigationTableDataRow["Type"] = "Owner";
                ownerNavigationTable.Rows.Add(ownerNavigationTableDataRow);
                dossiersDataSet.Tables.Add(ownerNavigationTable);

                var dossierTypeNavigationTable = new DataTable("dossierTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                dossierTypeNavigationTable.Clear();
                dossierTypeNavigationTable.Columns.Add("DossierType", typeof(string));
                dossierTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var dossierTypeNavigationTableDataRow = dossierTypeNavigationTable.NewRow();
                dossierTypeNavigationTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTypeNavigationTableDataRow["TotalDossier"] = 1;
                dossierTypeNavigationTable.Rows.Add(dossierTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(dossierTypeNavigationTable);

                return dossiersDataSet;
            }
        }

        /// <summary>
        /// Gets the dossiers newsletter archive.
        /// </summary>
        /// <value>
        /// The dossiers newsletter archive.
        /// </value>
        private static DataSet DossiersNewsletterArchive
        {
            get
            {
                var dossiersDataSet = new DataSet("Dossiers") { Locale = CultureInfo.InvariantCulture };
                var typeNavigationTable = new DataTable("TypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                typeNavigationTable.Clear();
                typeNavigationTable.Columns.Add("TypeName", typeof(string));
                typeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                typeNavigationTable.Columns.Add("SharingTypeId", typeof(int));
                var typeNavigationTableDataRow = typeNavigationTable.NewRow();
                typeNavigationTableDataRow["TypeName"] = "NEWSLETTER_ARCHIVE";
                typeNavigationTableDataRow["TotalDossier"] = 2;
                typeNavigationTableDataRow["SharingTypeId"] = 2501;
                typeNavigationTable.Rows.Add(typeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(typeNavigationTable);

                var sharingTypeNavigationTable = new DataTable("SharingTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                sharingTypeNavigationTable.Clear();
                sharingTypeNavigationTable.Columns.Add("SharingType", typeof(string));
                sharingTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var sharingTypeNavigationTableDataRow = sharingTypeNavigationTable.NewRow();
                sharingTypeNavigationTableDataRow["SharingType"] = "NOT_SHARED";
                sharingTypeNavigationTableDataRow["TotalDossier"] = 2;
                sharingTypeNavigationTable.Rows.Add(sharingTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(sharingTypeNavigationTable);

                var dossierTable = new DataTable("DossierTable") { Locale = CultureInfo.InvariantCulture };
                dossierTable.Clear();
                dossierTable.Columns.Add("Id", typeof(long));
                dossierTable.Columns.Add("UserId", typeof(int));
                dossierTable.Columns.Add("DossierRights", typeof(string));
                dossierTable.Columns.Add("TotalSharedDoc", typeof(int));
                dossierTable.Columns.Add("Name", typeof(string));
                dossierTable.Columns.Add("LastChangedDate", typeof(DateTime));
                dossierTable.Columns.Add("DateCreated", typeof(DateTime));
                dossierTable.Columns.Add("TotalDoc", typeof(int));
                dossierTable.Columns.Add("TypeName", typeof(string));
                dossierTable.Columns.Add("SharingType", typeof(string));
                dossierTable.Columns.Add("LastChangedDateSort", typeof(DateTime));
                dossierTable.Columns.Add("Remarks", typeof(string));
                dossierTable.Columns.Add("SharingTypeId", typeof(int));
                dossierTable.Columns.Add("SiteName", typeof(string));
                dossierTable.Columns.Add("OwnerName", typeof(string));
                dossierTable.Columns.Add("DossierType", typeof(string));
                dossierTable.Columns.Add("IsPublic", typeof(bool));
                dossierTable.Columns.Add("ParentNewsletterId", typeof(long));
                var dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 1;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "NOT_SHARED";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = -1;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = ArchiveNewsletter.Archive;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossierTableDataRow = dossierTable.NewRow();
                dossierTableDataRow["Id"] = 2;
                dossierTableDataRow["UserId"] = 113720;
                dossierTableDataRow["DossierRights"] = "Full";
                dossierTableDataRow["TotalSharedDoc"] = 0;
                dossierTableDataRow["Name"] = "test1";
                dossierTableDataRow["LastChangedDate"] = DateTime.Now;
                dossierTableDataRow["DateCreated"] = DateTime.Now;
                dossierTableDataRow["TotalDoc"] = 1;
                dossierTableDataRow["TypeName"] = string.Empty;
                dossierTableDataRow["SharingType"] = "PUBLIC_SHARED";
                dossierTableDataRow["LastChangedDateSort"] = DateTime.Now;
                dossierTableDataRow["Remarks"] = string.Empty;
                dossierTableDataRow["SharingTypeId"] = 2501;
                dossierTableDataRow["SiteName"] = "Legal Intelligence";
                dossierTableDataRow["OwnerName"] = "Harshad Rathod";
                dossierTableDataRow["DossierType"] = ArchiveNewsletter.Archive;
                dossierTableDataRow["IsPublic"] = false;
                dossierTableDataRow["ParentNewsletterId"] = DBNull.Value;
                dossierTable.Rows.Add(dossierTableDataRow);
                dossiersDataSet.Tables.Add(dossierTable);

                var tagNavigationTable = new DataTable("TagNavigationTable") { Locale = CultureInfo.InvariantCulture };
                tagNavigationTable.Clear();
                tagNavigationTable.Columns.Add("ID", typeof(int));
                tagNavigationTable.Columns.Add("Name", typeof(string));
                tagNavigationTable.Columns.Add("Total", typeof(int));
                tagNavigationTable.Columns.Add("Type", typeof(string));
                var tagNavigationTableDataRow = tagNavigationTable.NewRow();
                tagNavigationTableDataRow["ID"] = 1;
                tagNavigationTableDataRow["Name"] = "Tag1";
                tagNavigationTableDataRow["Total"] = 1;
                tagNavigationTableDataRow["Type"] = "Tag";
                tagNavigationTable.Rows.Add(tagNavigationTableDataRow);
                dossiersDataSet.Tables.Add(tagNavigationTable);

                var ownerNavigationTable = new DataTable("OwnerNavigationTable") { Locale = CultureInfo.InvariantCulture };
                ownerNavigationTable.Clear();
                ownerNavigationTable.Columns.Add("ID", typeof(int));
                ownerNavigationTable.Columns.Add("Name", typeof(string));
                ownerNavigationTable.Columns.Add("Total", typeof(int));
                ownerNavigationTable.Columns.Add("Type", typeof(string));
                var ownerNavigationTableDataRow = ownerNavigationTable.NewRow();
                ownerNavigationTableDataRow["ID"] = 1;
                ownerNavigationTableDataRow["Name"] = "Owner1";
                ownerNavigationTableDataRow["Total"] = 1;
                ownerNavigationTableDataRow["Type"] = "Owner";
                ownerNavigationTable.Rows.Add(ownerNavigationTableDataRow);
                dossiersDataSet.Tables.Add(ownerNavigationTable);

                var dossierTypeNavigationTable = new DataTable("dossierTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                dossierTypeNavigationTable.Clear();
                dossierTypeNavigationTable.Columns.Add("DossierType", typeof(string));
                dossierTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var dossierTypeNavigationTableDataRow = dossierTypeNavigationTable.NewRow();
                dossierTypeNavigationTableDataRow["DossierType"] = ArchiveNewsletter.Archive;
                dossierTypeNavigationTableDataRow["TotalDossier"] = 1;
                dossierTypeNavigationTable.Rows.Add(dossierTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(dossierTypeNavigationTable);

                var newsletterArchiveTable = new DataTable("NewsletterArchiveTable") { Locale = CultureInfo.InvariantCulture };
                newsletterArchiveTable.Clear();
                newsletterArchiveTable.Columns.Add("ParentNewsletterId", typeof(long));
                newsletterArchiveTable.Columns.Add("Name", typeof(string));
                newsletterArchiveTable.Columns.Add("TotalNewsletterArchive", typeof(int));
                var newsletterArchiveTableDataRow = newsletterArchiveTable.NewRow();
                newsletterArchiveTableDataRow["ParentNewsletterId"] = 1;
                newsletterArchiveTableDataRow["Name"] = "NewsletterArchive1";
                newsletterArchiveTableDataRow["TotalNewsletterArchive"] = 1;
                newsletterArchiveTable.Rows.Add(newsletterArchiveTableDataRow);
                newsletterArchiveTableDataRow = newsletterArchiveTable.NewRow();
                newsletterArchiveTableDataRow["ParentNewsletterId"] = 2;
                newsletterArchiveTableDataRow["Name"] = "NewsletterArchive2";
                newsletterArchiveTableDataRow["TotalNewsletterArchive"] = 1;
                newsletterArchiveTable.Rows.Add(newsletterArchiveTableDataRow);
                dossiersDataSet.Tables.Add(newsletterArchiveTable);

                return dossiersDataSet;
            }
        }

        /// <summary>
        /// Gets the public type dossiers.
        /// </summary>
        /// <value>
        /// The public type dossiers.
        /// </value>
        private static DataSet PublicTypeDossiers
        {
            get
            {
                var dossiersDataSet = new DataSet("Dossiers") { Locale = CultureInfo.InvariantCulture };
                var typeNavigationTable = new DataTable("TypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                typeNavigationTable.Clear();
                typeNavigationTable.Columns.Add("TypeName", typeof(string));
                typeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                typeNavigationTable.Columns.Add("SharingTypeId", typeof(int));
                var typeNavigationTableDataRow = typeNavigationTable.NewRow();
                typeNavigationTableDataRow["TypeName"] = SharingTypeName.Public;
                typeNavigationTableDataRow["TotalDossier"] = 8;
                typeNavigationTableDataRow["SharingTypeId"] = SharingTypes.Public;
                typeNavigationTable.Rows.Add(typeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(typeNavigationTable);

                var sharingTypeNavigationTable = new DataTable("SharingTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                sharingTypeNavigationTable.Clear();
                sharingTypeNavigationTable.Columns.Add("SharingType", typeof(string));
                sharingTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var sharingTypeNavigationTableDataRow = sharingTypeNavigationTable.NewRow();
                sharingTypeNavigationTableDataRow["SharingType"] = "PUBLIC_SHARED";
                sharingTypeNavigationTableDataRow["TotalDossier"] = 1;
                sharingTypeNavigationTable.Rows.Add(sharingTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(sharingTypeNavigationTable);
                var dossierTable = new DataTable("DossierTable") { Locale = CultureInfo.InvariantCulture };
                dossierTable.Clear();
                dossierTable.Columns.Add("Id", typeof(long));
                dossierTable.Columns.Add("UserId", typeof(int));
                dossierTable.Columns.Add("DossierRights", typeof(string));
                dossierTable.Columns.Add("TotalSharedDoc", typeof(int));
                dossierTable.Columns.Add("Name", typeof(string));
                dossierTable.Columns.Add("LastChangedDate", typeof(DateTime));
                dossierTable.Columns.Add("DateCreated", typeof(DateTime));
                dossierTable.Columns.Add("TotalDoc", typeof(int));
                dossierTable.Columns.Add("TypeName", typeof(string));
                dossierTable.Columns.Add("SharingType", typeof(string));
                dossierTable.Columns.Add("LastChangedDateSort", typeof(DateTime));
                dossierTable.Columns.Add("Remarks", typeof(string));
                dossierTable.Columns.Add("SharingTypeId", typeof(int));
                dossierTable.Columns.Add("SiteName", typeof(string));
                dossierTable.Columns.Add("OwnerName", typeof(string));
                dossierTable.Columns.Add("DossierType", typeof(string));
                dossierTable.Columns.Add("IsPublic", typeof(bool));
                dossierTable.Columns.Add("ParentNewsletterId", typeof(long));
                dossiersDataSet.Tables.Add(dossierTable);

                var tagNavigationTable = new DataTable("TagNavigationTable") { Locale = CultureInfo.InvariantCulture };
                tagNavigationTable.Clear();
                tagNavigationTable.Columns.Add("ID", typeof(int));
                tagNavigationTable.Columns.Add("Name", typeof(string));
                tagNavigationTable.Columns.Add("Total", typeof(int));
                tagNavigationTable.Columns.Add("Type", typeof(string));
                dossiersDataSet.Tables.Add(tagNavigationTable);

                var ownerNavigationTable = new DataTable("OwnerNavigationTable") { Locale = CultureInfo.InvariantCulture };
                ownerNavigationTable.Clear();
                ownerNavigationTable.Columns.Add("ID", typeof(int));
                ownerNavigationTable.Columns.Add("Name", typeof(string));
                ownerNavigationTable.Columns.Add("Total", typeof(int));
                ownerNavigationTable.Columns.Add("Type", typeof(string));
                var ownerNavigationTableDataRow = ownerNavigationTable.NewRow();
                ownerNavigationTableDataRow["ID"] = 1;
                ownerNavigationTableDataRow["Name"] = "Owner1";
                ownerNavigationTableDataRow["Total"] = 1;
                ownerNavigationTableDataRow["Type"] = "Owner";
                ownerNavigationTable.Rows.Add(ownerNavigationTableDataRow);
                dossiersDataSet.Tables.Add(ownerNavigationTable);

                var dossierTypeNavigationTable = new DataTable("dossierTypeNavigationTable") { Locale = CultureInfo.InvariantCulture };
                dossierTypeNavigationTable.Clear();
                dossierTypeNavigationTable.Columns.Add("DossierType", typeof(string));
                dossierTypeNavigationTable.Columns.Add("TotalDossier", typeof(int));
                var dossierTypeNavigationTableDataRow = dossierTypeNavigationTable.NewRow();
                dossierTypeNavigationTableDataRow["DossierType"] = DossierType.Dossier;
                dossierTypeNavigationTableDataRow["TotalDossier"] = 1;
                dossierTypeNavigationTable.Rows.Add(dossierTypeNavigationTableDataRow);
                dossiersDataSet.Tables.Add(dossierTypeNavigationTable);

                return dossiersDataSet;
            }
        }

        /// <summary>
        /// Gets the dossier names list.
        /// </summary>
        /// <value>
        /// The dossier names list.
        /// </value>
        private static ICollection<string> DossierNamesList => new List<string> {"DTEST", "DTEST; Editie 29-05-2020"};

        /// <summary>
        /// Gets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        private static List<long> DossierIds
        {
            get
            {
                var list = new List<long>() { 7895 };
                return list;
            }
        }

        /// <summary>
        /// Gets the dossier collection.
        /// </summary>
        /// <returns></returns>
        private static DataSet GetDossierCollection()
        {
            var dossiersDataSet = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = DossierCollectionStructure();
            var row = table.NewRow();
            row["ID"] = 7895;
            row["Name"] = "DossierTesting";
            row["SortOrder"] = "A";
            row["AccessRights"] = "W";
            row["UserID"] = 1;
            row["Type"] = 2502;
            row["DossierType"] = "DOSSIER";
            table.Rows.Add(row);
            dossiersDataSet.Tables.Add(table);
            return dossiersDataSet;
        }

        /// <summary>
        /// Dossiers the collection structure.
        /// </summary>
        /// <returns>Returns table structure</returns>
        private static DataTable DossierCollectionStructure()
        {
            var table = new DataTable {Locale = CultureInfo.InvariantCulture};
            table.Columns.Add("ID", typeof(long));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("SortOrder", typeof(char));
            table.Columns.Add("AccessRights", typeof(string));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Type", typeof(int));
            table.Columns.Add("DossierType", typeof(string));
            return table.Clone();
        }

        /// <summary>
        /// Gets the replace owners data.
        /// </summary>
        /// <returns>Returns users for change dossier owner</returns>
        private static ICollection<AppUserDTO> GetReplaceOwnersData
        {
            get
            {
                var list = new List<AppUserDTO>
                {
                    new AppUserDTO() { UserID = 115586, FullName = "Nikita" },
                    new AppUserDTO() { UserID = 115623, FullName = "NK User1" }
                };
                return list;
            }
        }

        /// <summary>
        /// Gets the get alert details.
        /// </summary>
        /// <value>
        /// The get alert details.
        /// </value>
        private static ICollection<AlertDTO> GetAlertDetails
        {
            get
            {
                var list = new List<AlertDTO>
                {
                    new AlertDTO { UserID = 1, Name = "Alert1", ID = 11},
                    new AlertDTO { UserID = 2, Name = "Alert2", ID =12}
                };
                return list;
            }
        }

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <value>
        /// The departments.
        /// </value>
        private static DataSet Departments
        {
            get
            {
                var departmentData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var department = new DataTable() { Locale = CultureInfo.InvariantCulture };
                department.Columns.Add("DepartmentName", typeof(string));
                department.Columns.Add("AccessRights", typeof(string));
                department.Columns.Add("ItemType", typeof(string));

                var dataRow = department.NewRow();
                dataRow["DepartmentName"] = "CS";
                dataRow["AccessRights"] = "W";
                dataRow["ItemType"] = SharingTypeFilter.User;
                department.Rows.Add(dataRow);
                dataRow = department.NewRow();
                dataRow["DepartmentName"] = DepartmentType.NoDepartmentv2;
                dataRow["AccessRights"] = "L";
                dataRow["ItemType"] = SharingTypeFilter.Department;
                department.Rows.Add(dataRow);
                departmentData.Tables.Add(department);
                return departmentData;
            }
        }

        private static ICollection<SharedDossierDTO> SharedDossierListForDepartment
        {
              get
                {
                    var list = new List<SharedDossierDTO> { new SharedDossierDTO { ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted ,
                       AddedFrom = DossierSharingAddedFromType.Department } };
                    return list;
                }
            
         }

        private static ICollection<SharedDossierDTO> SharedDossierListExternallyAdded
        {
            get
            {
                var list = new List<SharedDossierDTO> { new SharedDossierDTO { ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted ,
                    AddedFrom = DossierSharingAddedFromType.External } };
                return list;
            }

        }

        private static ICollection<SharedDossierDTO> SharedDossierListForIndividual
        {
            get
            {
                var list = new List<SharedDossierDTO> { new SharedDossierDTO { ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted ,
                    AddedFrom = DossierSharingAddedFromType.Individual } };
                return list;
            }

        }

        /// <summary>
        /// Gets the documents ids.
        /// </summary>
        /// <value>
        /// The documents ids.
        /// </value>
        private static List<string> DocumentsIds
        {
            get
            {
                var list = new List<string> { "3693667" };
                return list;
            }
        }

        /// <summary>
        /// Currents the tags collection.
        /// </summary>
        /// <returns>Returns dataSet</returns>
        private static DataSet CurrentTagsCollection()
        {
            var dossiersDataSet = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = CurrentTagStructure();
            var row1 = table.NewRow();
            row1["TagID"] = 646;
            row1["TagName"] = "MyTag1";
            row1["Count"] = "1";
            table.Rows.Add(row1);
            var row2 = table.NewRow();
            row2["TagID"] = 647;
            row2["TagName"] = "MyTag2";
            row2["Count"] = "2";
            table.Rows.Add(row2);
            dossiersDataSet.Tables.Add(table);
            return dossiersDataSet;
        }

        /// <summary>
        /// Others the tags collection.
        /// </summary>
        /// <returns>Returns dataSet</returns>
        private static DataSet OtherTagsCollection()
        {
            var dossiersDataSet = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = CurrentTagStructure();
            var row = table.NewRow();
            row["TagID"] = 647;
            row["TagName"] = "MyTag45";
            row["Count"] = "1";
            table.Rows.Add(row);
            dossiersDataSet.Tables.Add(table);
            return dossiersDataSet;
        }

        /// <summary>
        /// Currents the tag structure.
        /// </summary>
        /// <returns>Returns table structure</returns>
        private static DataTable CurrentTagStructure()
        {
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("TagID", typeof(long));
            table.Columns.Add("TagName", typeof(string));
            table.Columns.Add("Count", typeof(int));
            return table.Clone();
        }

        /// <summary>
        /// Dossiers the document details.
        /// </summary>
        /// <returns>Returns dataSet</returns>
        private static DataSet DossierDocDetails()
        {
            var dossiersDataSet = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = DossierDocDetailsStructure();
            var row = table.NewRow();
            row["DossierId"] = 7533;
            row["DossierDocID"] = "398768";
            row["DocumentId"] = "3693667";
            row["DocType"] = "GENERAL";
            row["FinalDocumentID"] = "3693667";
            table.Rows.Add(row);
            dossiersDataSet.Tables.Add(table);
            return dossiersDataSet;
        }

        /// <summary>
        /// Dossiers the document details structure.
        /// </summary>
        /// <returns>Returns table structure</returns>
        private static DataTable DossierDocDetailsStructure()
        {
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("DossierId", typeof(long));
            table.Columns.Add("DossierDocID", typeof(long));
            table.Columns.Add("DocumentId", typeof(string));
            table.Columns.Add("DocType", typeof(string));
            table.Columns.Add("FinalDocumentID", typeof(string));
            return table.Clone();
        }

        /// <summary>
        /// Gets the note uuids.
        /// </summary>
        /// <value>
        /// The note uuids.
        /// </value>
        private static Dictionary<long, string> DossiersData
        {
            get
            {
                var response = new Dictionary<long, string>
                {
                    {6896,"LKJ"}
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the collection.
        /// </summary>
        /// <returns>
        /// Returns Collection details
        /// </returns>
        private static DataSet GetCollection()
        {
            var dossiersDataSet = new DataSet() { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("Id", typeof(long));
            table.Columns.Add("Name", typeof(string));
            var row = table.NewRow();
            row["Id"] = 7895;
            row["Name"] = "DossierTesting";
            table.Rows.Add(row);
            dossiersDataSet.Tables.Add(table);
            return dossiersDataSet;
        }

        #endregion

    }
}
