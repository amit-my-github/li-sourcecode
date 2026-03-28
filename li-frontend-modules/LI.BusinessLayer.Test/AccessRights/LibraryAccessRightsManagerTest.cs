using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Digibieb;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using BookContract = LI.Model.BusinessModel.AccessRights.BookContract;
using BookLicense = LI.Model.BusinessModel.AccessRights.BookLicense;
using LibraryCredit = LI.Data.Entity.LibraryCredit;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Library access rights manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class LibraryAccessRightsManagerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The access rights detail repository
        /// </summary>
        private Mock<IAccessRightsDetailRepository> _mockAccessRightsDetailRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The publisher contract repository
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

        /// <summary>
        /// The site access code mapping repository
        /// </summary>
        private Mock<ISiteAccessCodeMappingRepository> _mockSiteAccessCodeMappingRepository;

        /// <summary>
        /// The access rights profile repository
        /// </summary>
        private Mock<IAccessRightsProfileRepository> _mockAccessRightsProfileRepository;

        /// <summary>
        /// The access rights profile detail repository
        /// </summary>
        private Mock<IAccessRightsProfileDetailRepository> _mockAccessRightsProfileDetailRepository;

        /// <summary>
        /// The pub title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPublisherTitleContractRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The access right unit of work
        /// </summary>
        private IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryAccessRightsManager _target;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockReadingLockRepository;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock library credit transaction repository
        /// </summary>
        private Mock<ILibraryCreditTransactionRepository> _mockLibraryCreditTransactionRepository;

        /// <summary>
        /// The mock book purchase credit transaction mapping repository
        /// </summary>
        private Mock<IBookPurchaseCreditTransactionMappingRepository> _mockBookPurchaseCreditTransactionMappingRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockAccessRightsDetailRepository = new Mock<IAccessRightsDetailRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockSiteAccessCodeMappingRepository = new Mock<ISiteAccessCodeMappingRepository>();
            _mockAccessRightsProfileRepository = new Mock<IAccessRightsProfileRepository>();
            _mockAccessRightsProfileDetailRepository = new Mock<IAccessRightsProfileDetailRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockPublisherTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new LibraryAccessRightsManager(subSiteCode, _accessRightUnitOfWork, _mockLogger.Object, _mockAuthorizer.Object, _mockAccessCodeCache.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test method is verifying null request parameter test. 
        /// Expectation: Expected result should be null.
        ///</summary>
        [TestMethod]
        public void SaveDigibiebAccessCodesNullableTest()
        {
            //Act 
            var actual = _target.SaveDigibiebAccessCodes(null);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying authorized access for user to add a new access code . 
        /// Expectation: Expected result should contain no access status.
        ///</summary>
        [TestMethod]
        public void SaveDigibiebAccessCodesAuthorizedAccessTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 526,
                CompanyAdminId = 1,
                AddedFrom = DigibiebAddedFromType.Shopping
            };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method to purchase book via credit. 
        /// Expectation: Returns should match with expectation value.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PurchaseByCreditTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 526,
                CompanyAdminId = 1,
                AddedFrom = DigibiebAddedFromType.Shopping
            };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12345,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",AddedFrom = DigibiebAddedFromType.Shopping}
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12345, AddedBy = 10,ExtendLicense = true, DateAdded = new DateTime(2018, 02, 01)},
            });
            var bookLicense = BookLicensesEntityItems.Where(x => x.SourceId == 12345).Select(x => x).ToList();
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(bookLicense);
            _mockBookPurchaseRepository.Setup(x => x.SaveBook(It.IsAny<BookPurchase>())).Returns(110);
            _mockBookContractRepository.Setup(x => x.IsExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockLibraryCreditRepository.Setup(x => x.GetOnHandLibraryCredits(It.IsAny<int>(), It.IsAny<string>())).Returns(LibraryCredits);
            _mockLibraryCreditTransactionRepository.Setup(x => x.GetTransactionAmounts(It.IsAny<long>())).Returns(new List<decimal> { 2 });
            _mockLibraryCreditTransactionRepository.Setup(x => x.Add(It.IsAny<LibraryCreditTransaction>())).Returns(1);
            _mockLibraryCreditRepository.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(User);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockBookPurchaseCreditTransactionMappingRepository.Setup(x => x.Add(It.IsAny<BookPurchaseCreditTransactionMapping>())).Verifiable();
            _mockBookPurchaseRepository.Setup(x => x.UpdateAddedFrom(It.IsAny<long>())).Verifiable();

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(3, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.LibraryBookPurchase, expectedApplicationUsageLog.ElementAt(2).EventId);
            _mockLibraryCreditRepository.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
            _mockBookPurchaseCreditTransactionMappingRepository.Verify(x => x.Add(It.IsAny<BookPurchaseCreditTransactionMapping>()), Times.Exactly(2));
            _mockBookPurchaseRepository.Verify(x => x.UpdateAddedFrom(It.IsAny<long>()), Times.Once);
            Assert.AreEqual(EventType.LibraryCredit, expectedApplicationUsageLog.ElementAt(1).EventId);
        }

        /// <summary>
        /// Scenario: Test method to purchase when all-in contract exist. 
        /// Expectation: Returns should match with expectation value.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PurchaseWhenContractExistTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 526,
                CompanyAdminId = 1,
                AddedFrom = DigibiebAddedFromType.Shopping
            };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",SourceId = 12345},
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12345, AddedBy = 10,ExtendLicense = true, DateAdded = new DateTime(2018, 02, 01)},
            });
            var bookLicense = BookLicensesEntityItems.Where(x => x.SourceId == 12345).Select(x => x).ToList();
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(bookLicense);
            _mockBookPurchaseRepository.Setup(x => x.SaveBook(It.IsAny<BookPurchase>())).Returns(110);
            _mockBookContractRepository.Setup(x => x.IsExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockLibraryCreditRepository.Setup(x => x.GetOnHandLibraryCredits(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockLibraryCreditTransactionRepository.Setup(x => x.GetTransactionAmounts(It.IsAny<long>())).Verifiable();
            _mockLibraryCreditTransactionRepository.Setup(x => x.Add(It.IsAny<LibraryCreditTransaction>())).Verifiable();
            _mockLibraryCreditRepository.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(User);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockBookPurchaseCreditTransactionMappingRepository.Setup(x => x.Add(It.IsAny<BookPurchaseCreditTransactionMapping>())).Verifiable();
            _mockBookPurchaseRepository.Setup(x => x.UpdateAddedFrom(It.IsAny<long>())).Verifiable();

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(2, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.ElementAt(0).EventId);
            _mockLibraryCreditRepository.Verify(x => x.GetOnHandLibraryCredits(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockLibraryCreditTransactionRepository.Verify(x => x.GetTransactionAmounts(It.IsAny<long>()), Times.Never);
            _mockLibraryCreditTransactionRepository.Verify(x => x.Add(It.IsAny<LibraryCreditTransaction>()), Times.Never);
            _mockLibraryCreditRepository.Verify(x => x.Update(It.IsAny<long>()), Times.Never);
            _mockBookPurchaseCreditTransactionMappingRepository.Verify(x => x.Add(It.IsAny<BookPurchaseCreditTransactionMapping>()), Times.Never);
            _mockBookPurchaseRepository.Verify(x => x.UpdateAddedFrom(It.IsAny<long>()), Times.Never);
            Assert.AreEqual(EventType.LibraryBookPurchase, expectedApplicationUsageLog.ElementAt(1).EventId);
        }

        /// <summary>
        /// Scenario: Test method for verifying add access right. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddAccessCodeTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10
            };
            requestData.AccessCodes.AddRange(new List<CompanyAccessCode>()
                {
                    new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = true }
                });
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 1, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",SourceId = 12345},
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
            });
            requestData.BookContracts.AddRange(new List<BookContract>
            {
                new BookContract {CompanyId = 615, License = 1, StartDate = new DateTime(2019, 10, 01, 00, 00, 00), EndDate = new DateTime(2019, 10, 10, 00, 00, 00)},
            });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Admin User", CompanyName = "Admin Company" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<AccessCodesDTO>());
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            _mockBookContractRepository.Setup(x => x.Remove(It.IsAny<int>())).Verifiable();
            _mockBookContractRepository.Setup(x => x.Add(It.IsAny<int>(), It.IsAny<ICollection<Data.Entity.BookContract>>())).Verifiable();

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
            _mockBookContractRepository.Verify(x => x.Remove(It.IsAny<int>()), Times.Once);
            _mockBookContractRepository.Verify(x => x.Add(It.IsAny<int>(), It.IsAny<ICollection<Data.Entity.BookContract>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying add exclude access right. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddExcludeAccessCodeTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10
            };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 0, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",SourceId = 12345},
            });
            requestData.AccessCodes.AddRange(new List<CompanyAccessCode>()
                {
                    new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = false, IsExcluded = true}
                });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 0, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01), IsExcluded = true},
            });
            requestData.BookContracts.AddRange(new List<BookContract>
            {
                new BookContract {CompanyId = 615, License = 1, StartDate = new DateTime(2019, 10, 01, 00, 00, 00), EndDate = new DateTime(2019, 10, 10, 00, 00, 00)},
            });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Admin User", CompanyName = "Admin Company" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<AccessCodesDTO>());
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            _mockBookContractRepository.Setup(x => x.Remove(It.IsAny<int>())).Verifiable();
            _mockBookContractRepository.Setup(x => x.Add(It.IsAny<int>(), It.IsAny<ICollection<Data.Entity.BookContract>>())).Verifiable();

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
            _mockBookContractRepository.Verify(x => x.Remove(It.IsAny<int>()), Times.Once);
            _mockBookContractRepository.Verify(x => x.Add(It.IsAny<int>(), It.IsAny<ICollection<Data.Entity.BookContract>>()), Times.Once);
        }



        /// <summary>
        /// Scenario: Test method for verifying add access right. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddUpdateRemoveAccessCodeTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10
            };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 1, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", SourceId = 12345},
                new DigibiebBookAccess {AccessCodeId = 3958, License = 2, Price = new decimal(100.50), Publisher = "Kluwer", Source = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", SourceId = 12346},
                new DigibiebBookAccess {AccessCodeId = 3959, License = 0, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Belastingwetten - pocketeditie 2018 - druk: 1", SourceId = 12347},
                new DigibiebBookAccess {AccessCodeId = 3960, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12348,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3961, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12349,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3962, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12350,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3963, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12351,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3964, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12352,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3965, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12353,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3966, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12354,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3967, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12355,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3968, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12356,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3969, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12357,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3970, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12358,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3971, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12359,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3972, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12360,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3973, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12361,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3974, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12362,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3975, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12363,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3976, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12364,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3977, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12365,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3978, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12366,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3979, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12367,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3980, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12368,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3981, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12369,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3982, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12370,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3983, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12371,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3984, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12372,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3985, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12373,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3986, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12374,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3987, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12375,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3988, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12376,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3989, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12377,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3990, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12378,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3991, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12379,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3992, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12380,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3993, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12381,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"},
                new DigibiebBookAccess {AccessCodeId = 3994, License = 0, Price = new decimal(50.0), Publisher = "Kluwer", SourceId = 12382,Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}
            });
            requestData.AccessCodes.AddRange(new List<CompanyAccessCode>()
                {
                    new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = true },
                    new CompanyAccessCode { Id = 3958, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", PublisherName = "Kluwer", HasAccessToAll = true }
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = true},
                new BookLicense {CompanyId = 615, License = 5, SourceId = 12346, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12347, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12348, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12349, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12350, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12351, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12352, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12353, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12354, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12355, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12356, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12357, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12358, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12359, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12360, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12361, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12362, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12363, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12364, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12365, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12366, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12367, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12368, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12369, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12370, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12371, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12372, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12373, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12374, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12375, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12376, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12377, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12378, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12379, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true},
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12380, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01),IsExcluded = false, ExtendLicense = true}
            });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Admin User", CompanyName = "Admin Company" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150985", AccessCodeID = 3958},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3959},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3960},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3961},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3962},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3963},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3964},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3965},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3966},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3967},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3968},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3969},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3970},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3971},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3972},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3973},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3974},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3975},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3976},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3977},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3978},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3979},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3980},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3981},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3982},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3983},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3984},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3985},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3986},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3987},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3988},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3989}
            });
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>
            {
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12345},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12346},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12347},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12348},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12349},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12350},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12351},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12352},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12353},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12354},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12355},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12356},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12357},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12358},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12359},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12360},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12361},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12362},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12363},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12364},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12365},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12366},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12367},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12368},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12369},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12370},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12371},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12372},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12373},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12374},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12375},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12376},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12377},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12378},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12379},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12380}
            });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(28));
        }

        /// <summary>
        /// Scenario: Test method for verifying add exclude access right. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddUpdateRemoveExcludeAccessCodeTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10
            };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 0, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", SourceId = 12345},
                new DigibiebBookAccess {AccessCodeId = 3958, License = 0, Price = new decimal(100.50), Publisher = "Kluwer", Source = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", SourceId = 12346},
                new DigibiebBookAccess {AccessCodeId = 3959, License = 0, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Belastingwetten - pocketeditie 2018 - druk: 1", SourceId = 12347}
            });
            requestData.AccessCodes.AddRange(new List<CompanyAccessCode>()
                {
                   new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = false,IsExcluded = true},
                    new CompanyAccessCode { Id = 3958, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", PublisherName = "Kluwer", HasAccessToAll = false,IsExcluded = true},
                    new CompanyAccessCode { Id = 3959, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Belastingwetten - pocketeditie 2018 - druk: 1", PublisherName = "Kluwer", HasAccessToAll = false,IsExcluded = true}
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 0, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
                new BookLicense {CompanyId = 615, License = 0, SourceId = 12346, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
                new BookLicense {CompanyId = 615, License = 0, SourceId = 12347, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)}
            });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Admin User", CompanyName = "Admin Company" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150985", AccessCodeID = 3958},
                new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3959}
            });
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>
            {
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12345},
                new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01),SourceId = 12346}
            });

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying import access right feature. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ImportAccessCodeTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10
            };
            requestData.AccessCodes.AddRange(new List<CompanyAccessCode>()
                {
                   new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = true },
                    new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 2, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = true }
            });
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = -1, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",SourceId = 12345},
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {ExtendLicense = true,CompanyId = 615, License = -1, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
            });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Admin User", CompanyName = "Admin Company" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<AccessCodesDTO>
            {
                new AccessCodesDTO {AccessCodeID = 3957},
            });
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>
            {
                new BookLicenseDTO {Id = 1, License = 1, SourceId = 12345, CompanyId = 615, AddedBy = 10, DateAdded = new DateTime(2018, 01, 01)}
            });
            _mockCompanyAccessRepository.Setup(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);


            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
            _mockCompanyAccessRepository.Verify(x => x.RemoveAccessCodes(It.IsAny<int>(), It.IsAny<int>()), Times.Once, "Method call should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying removal of Library access right. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveLibraryAccessTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10
            };
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AddedFrom = DigibiebAddedFromType.Access ,AccessCodeId = 3957, License = 1, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",SourceId = 12345}
            });
            requestData.AccessCodes.AddRange(new List<CompanyAccessCode>()
                {
                    new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = true }
            });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Admin User", CompanyName = "Admin Company" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>
            {
                new BookLicenseDTO{ AddedBy = 1,CompanyId = 1,DateAdded = new DateTime(2020,12,01),Id=1,License = 1,SourceId = 12345 }
            });
            _mockBookLicenseRepository.Setup(x => x.RemoveBookLicense(It.IsAny<int>(), It.IsAny<List<long>>())).Verifiable();
            _mockBookPurchaseRepository.Setup(x => x.SaveBook(It.IsAny<BookPurchase>())).Returns(1).Verifiable();


            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
            _mockBookLicenseRepository.Verify(x => x.RemoveBookLicense(It.IsAny<int>(), It.IsAny<List<long>>()), Times.Once);
            _mockBookPurchaseRepository.Verify(x => x.SaveBook(It.IsAny<BookPurchase>()), Times.Once);

        }

        /// <summary>
        /// Scenario: Test method for verifying SaveDigibiebAccessCodes. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveDigibiebAccessCodesNotCalledByServiceTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10,
                IsServiceCall = true
            };
            requestData.AccessCodes.AddRange(new List<CompanyAccessCode>()
                {
                    new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Kluwer", HasAccessToAll = true }
            });
            requestData.BookAccess.AddRange(new List<DigibiebBookAccess>
            {
                new DigibiebBookAccess {AccessCodeId = 3957, License = 1, Price = new decimal(0.0), Publisher = "Kluwer", Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",SourceId = 12345},
            });
            requestData.BookLicenses.AddRange(new List<BookLicense>
            {
                new BookLicense {CompanyId = 615, License = 1, SourceId = 12345, AddedBy = 10, DateAdded = new DateTime(2018, 02, 01)},
            });
            requestData.BookContracts.AddRange(new List<BookContract>
            {
                new BookContract {CompanyId = 615, License = 1, StartDate = new DateTime(2019, 10, 01, 00, 00, 00), EndDate = new DateTime(2019, 10, 10, 00, 00, 00)},
            });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Admin User", CompanyName = "Admin Company" });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("User Company");
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<AccessCodesDTO>());
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            _mockBookContractRepository.Setup(x => x.Remove(It.IsAny<int>())).Verifiable();
            _mockBookContractRepository.Setup(x => x.Add(It.IsAny<int>(), It.IsAny<ICollection<Data.Entity.BookContract>>())).Verifiable();

            //Act 
            var actual = _target.SaveDigibiebAccessCodes(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
            _mockBookContractRepository.Verify(x => x.Remove(It.IsAny<int>()), Times.Once);
            _mockBookContractRepository.Verify(x => x.Add(It.IsAny<int>(), It.IsAny<ICollection<Data.Entity.BookContract>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying SaveAccessCodes. 
        /// Expectation: Expected response should be successful
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest
            {
                CompanyId = 615,
                CompanyAdminId = 10
            };

            //Act 
            var actual = _target.SaveAccessCodes(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying null request parameter test. 
        /// Expectation: Expected result should be null.
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesNullableTest()
        {
            //Act 
            var actual = _target.SaveAccessCodes(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, actual, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method when request parameter is invalid.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void RemoveLibraryBookAccessWithInvalidCompanyAccessCodesTest()
        {
            //Act
            var actual = _target.RemoveLibraryBookAccess(null, new SaveCompanyAccessRightRequest(), new CompanySiteAccessDTO());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, actual);
        }

        /// <summary>
        /// Scenario: Test method to remove library books which are associated to collection.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void RemoveLibraryBookAccessTest()
        {
            //Arrange
            ApplicationUsageLog expectedApplicationUsageLog = null;
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 10 };
            var subSite = new CompanySiteAccessDTO { SiteID = 1, SiteCode = SubSiteCode.LegalIntelligence };
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("MS SSO Company");
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(new AppUserDTO { FullName = "Manish", CompanyName = "MS Comany"});
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog = logData; });

            //Act
            var actual = _target.RemoveLibraryBookAccess(CompanyAccessCodes, requestData, subSite);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsNotNull(expectedApplicationUsageLog);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.EventId);
            _mockLibraryCreditRepository.Verify(x => x.GetOnHandLibraryCredits(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockLibraryCreditTransactionRepository.Verify(x => x.GetTransactionAmounts(It.IsAny<long>()), Times.Never);
            _mockLibraryCreditTransactionRepository.Verify(x => x.Add(It.IsAny<LibraryCreditTransaction>()), Times.Never);
            _mockLibraryCreditRepository.Verify(x => x.Update(It.IsAny<long>()), Times.Never);
            _mockBookPurchaseCreditTransactionMappingRepository.Verify(x => x.Add(It.IsAny<BookPurchaseCreditTransactionMapping>()), Times.Never);
            _mockBookPurchaseRepository.Verify(x => x.UpdateAddedFrom(It.IsAny<long>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.DeleteAccessCode(It.IsAny<CompanyAccess>()), Times.Exactly(CompanyAccessCodes.Count));
        }

        #endregion

        #region  TestData

        /// <summary>
        /// Gets the multiple sub site access.
        /// </summary>
        /// <value>
        /// The multiple sub site access.
        /// </value>
        private static DataSet MultipleSubSiteAccess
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

        /// <summary>
        /// Gets the site information data.
        /// </summary>
        /// <value>
        /// The site information data.
        /// </value>
        private static DataSet SubSiteData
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

        /// <summary>
        /// Gets the login user data.
        /// </summary>
        /// <value>
        /// The login user data.
        /// </value>
        private static AppUserDTO LoginUserData => new AppUserDTO
        {
            FullName = "Test Name",
            CompanyName = "Test Company"
        };

        /// <summary>
        /// Gets the book licenses entity items.
        /// </summary>
        /// <value>
        /// The book licenses entity items.
        /// </value>
        private static ICollection<BookLicenseDTO> BookLicensesEntityItems => new List<BookLicenseDTO>
        {
            new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, SourceId = 12345},
            new BookLicenseDTO {Id = 2, License = 3, CompanyId = 615, SourceId = 12346},
            new BookLicenseDTO {Id = 3, License = 4, CompanyId = 615, SourceId = 12347}
        };

        /// <summary>
        /// Gets the library credits.
        /// </summary>
        /// <value>
        /// The library credits.
        /// </value>
        private static ICollection<LibraryCredit> LibraryCredits => new List<LibraryCredit>
        {
            new LibraryCredit
            {
                Id = 1,
                StartDate = new DateTime(2019, 11, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 10, 00, 00, 00),
                Amount = 10
            },
            new LibraryCredit
            {
                Id = 1,
                StartDate = new DateTime(2019, 11, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 11, 15, 00, 00, 00),
                Amount = 50
            }
        };

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        private static AppUserDTO User => new AppUserDTO
        {
            FullName = "TestCompany",
            CompID = 1
        };

        /// <summary>
        /// Gets the company access codes.
        /// </summary>
        /// <value>
        /// The company access codes.
        /// </value>
        private static ICollection<CompanyAccessCode> CompanyAccessCodes => new List<CompanyAccessCode>()
        {
            new CompanyAccessCode { Id = 3957, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1", PublisherName = "Bju" },          
            new CompanyAccessCode { Id = 3958, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", PublisherName = "Bju" },
            new CompanyAccessCode { Id = 3959, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Belastingwetten - pocketeditie 2018 - druk: 1", PublisherName = "Bju" }
        };

        #endregion
    }
}
