using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Company access rights provider test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class CompanyAccessRightsProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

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
        /// The user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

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
        private Mock<IAppUserRepository> _mockApUserRepository;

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
        private ICompanyAccessRightsProvider _target;

        /// <summary>
        /// The mock internal knowhow access code provider
        /// </summary>
        private Mock<IInternalKnowhowAccessCodeProvider> _mockInternalKnowhowAccessCodeProvider;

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
        /// The mock reading lock repository
        /// </summary>
        private Mock<Data.Repository.Document.IBookReadingLockRepository> _mockReadingLockRepository;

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
            _mockApUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockInternalKnowhowAccessCodeProvider = new Mock<IInternalKnowhowAccessCodeProvider>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockReadingLockRepository = new Mock<Data.Repository.Document.IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object,_mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockApUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new CompanyAccessRightsProvider(subSiteCode, _accessRightUnitOfWork, _mockInternalKnowhowAccessCodeProvider.Object)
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
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Publisher list should be an empty collection.
        ///</summary>
        [TestMethod]
        public void GetPublishersNullTest()
        {
            //Arrange
            const int companyId = 0;
            _mockPublisherRepository.Setup(x => x.GetPublishersByCompany(It.IsAny<int>())).Returns(PublishersData.Clone());
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesCount(It.IsAny<int>())).Returns(AccessCodeCountData.Clone());
            _mockCompanyAccessRepository.Setup(x => x.GetMappedAccessCodesCountByCompany(It.IsAny<int>())).Returns(MappedAccessCodeCountData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData.Clone());
            _mockAccessRightsDetailRepository.Setup(x => x.GetPublishersInvoiceByCompany(It.IsAny<int>(), It.IsAny<List<int>>())).Returns((ICollection<AccessRightDetailDTO>)null);
            _mockPublisherContractRepository.Setup(x => x.GetContractByCompany(It.IsAny<int>())).Returns((List<int>)null);

            //Act 
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying publishers list for specific company. 
        /// Expectation: Expected publisher details should be same. 
        ///</summary>
        [TestMethod]
        public void GetPublishersTest()
        {
            //Arrange
            const int companyId = 615;
            _mockPublisherRepository.Setup(x => x.GetPublishersByCompany(It.IsAny<int>())).Returns(PublishersData);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesCount(It.IsAny<int>())).Returns(AccessCodeCountData);
            _mockCompanyAccessRepository.Setup(x => x.GetMappedAccessCodesCountByCompany(It.IsAny<int>())).Returns(MappedAccessCodeCountData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockAccessRightsDetailRepository.Setup(x => x.GetPublishersInvoiceByCompany(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(InvoiceData);
            _mockPublisherContractRepository.Setup(x => x.GetContractByCompany(It.IsAny<int>())).Returns(new List<int> { 3 });
             MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.KluwerPublisherIds, It.IsAny<string>())).Returns("5");

            //Act 
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (List<AccessRightPublisher>)actual;
            Assert.AreEqual(4, publishers.Count, "Publisher count are not equal");
            Assert.AreEqual(1, publishers[0].Id, "Publisher Id is not equal");
            Assert.AreEqual("--", publishers[0].Name, "Publisher name is not equal");
            Assert.AreEqual(true, publishers[0].IsActive, "Publisher is not active");
            Assert.AreEqual(504, publishers[0].AccessCount, "Access count is not equal");
            Assert.AreEqual("Remark-1", publishers[0].Remark, "Remark is not equal");
            Assert.AreEqual("Uitgever", publishers[0].InvoicingMethod, "Invoice type is not equal");
            Assert.AreEqual("NAN", publishers[0].AccessStatus, "Access is not equal");
            Assert.AreEqual(false, publishers[0].IsContractDefined, "Publisher contract is not equal");
            Assert.AreEqual(3, publishers[0].SubSiteCount, "SubSite count is not equal");
            Assert.AreEqual(3, publishers[1].Id, "Publisher Id is not equal");
            Assert.AreEqual("Ars Aequi", publishers[1].Name, "Publisher name is not equal");
            Assert.AreEqual(true, publishers[1].IsActive, "Publisher is not active");
            Assert.AreEqual(3, publishers[1].AccessCount, "Access count is not equal");
            Assert.AreEqual("ALL", publishers[1].AccessStatus, "Access is not equal");
            Assert.AreEqual(true, publishers[1].IsContractDefined, "Publisher contract is not equal");
            Assert.AreEqual("Remark-2", publishers[1].Remark, "Remark is not equal");
            Assert.AreEqual("Jongbloed", publishers[1].InvoicingMethod, "Invoice type is not equal");
            Assert.AreEqual(3, publishers[1].SubSiteCount, "SubSite count is not equal");
            Assert.AreEqual(48, publishers[2].Id, "Publisher Id is not equal");
            Assert.AreEqual("Dirkzwager", publishers[2].Name, "Publisher name is not equal");
            Assert.AreEqual(false, publishers[2].IsActive, "Publisher is active");
            Assert.AreEqual(70, publishers[2].AccessCount, "Access count is not equal");
            Assert.AreEqual("NAN", publishers[2].AccessStatus, "Access is not equal");
            Assert.AreEqual(false, publishers[2].IsContractDefined, "Publisher contract is not equal");
            Assert.AreEqual(3, publishers[2].SubSiteCount, "SubSite count is not equal");
            Assert.AreEqual("Remark-3", publishers[2].Remark, "Remark is not equal");
            Assert.AreEqual("Uitgever", publishers[2].InvoicingMethod, "Invoice type is not equal");
            Assert.AreEqual(40, publishers[3].AccessCount, "Access count is not equal");
            Assert.AreEqual("abc@gmail.comx", publishers[3].ContactEmailAddress, "Email does not match");
            Assert.AreEqual(100011, publishers[3].Id, "Publisher Id is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying profile details for specific publisher.
        /// Expectation: Expected profile list should be same
        ///</summary>
        [TestMethod]
        public void GetProfilesByPublisherNullableArgumentTest()
        {
            //Arrange
            _mockAccessRightsProfileRepository.Setup(x => x.GetProfilesByPublisher(null)).Returns(AccessRightProfileDataForNullablePublisherId);

            //Act
            var actual = _target.GetProfilesByPublisher(null);

            //Assert
            Assert.IsNotNull(actual);
            var profiles = (List<AccessRightProfile>)actual;
            Assert.AreEqual("Test-Profile-1", profiles[0].Name, "Profile name is not equal");
            Assert.AreEqual("Test-Profile-2", profiles[1].Name, "Profile name is not equal");
            Assert.AreEqual("Test-Profile-3", profiles[2].Name, "Profile name is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable list. 
        /// Expectation: Profile list should be an empty collection.
        ///</summary>
        [TestMethod]
        public void GetProfilesByPublisherNullTest()
        {
            //Arrange
            _mockAccessRightsProfileRepository.Setup(x => x.GetProfilesByPublisher(It.IsAny<int>())).Returns((List<Data.Entity.AccessRightsProfile>)null);

            //Act
            var actual = _target.GetProfilesByPublisher(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(actual, "Profile list is not null");
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying profile details for specific publisher.
        /// Expectation: Expected profile list should be same
        ///</summary>
        [TestMethod]
        public void GetProfilesByPublisherTest()
        {
            //Arrange
            _mockAccessRightsProfileRepository.Setup(x => x.GetProfilesByPublisher(It.IsAny<int>())).Returns(AccessRightProfileData);

            //Act
            var actual = _target.GetProfilesByPublisher(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(actual);
            var profiles = (List<AccessRightProfile>)actual;
            Assert.AreEqual("BJU-1", profiles[0].Name, "Profile name is not equal");
            Assert.AreEqual("BJU-2", profiles[1].Name, "Profile name is not equal");
            Assert.AreEqual("BJU-3", profiles[2].Name, "Profile name is not equal");
        }

        /// <summary>
        /// Scenario: 
        /// Expectation: 
        ///</summary>
        [TestMethod]
        public void UserDeviationAccessCodesNullableArgumentTest()
        {
            //Act
            var actual = _target.UserDeviationAccessCodes(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying deviated access code when 
        /// no access code exists for specific access codeIds.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void UserDeviationAccessCodesNoDataTest()
        {
            //Arrange
            var accessCodeIds = new List<int> { 1351, 1361, 1371 };
            _mockAccessCodeRepository.Setup(x => x.GetAccessCode(accessCodeIds)).Returns(AccessCodes.Clone());

            //Act
            var actual = _target.UserDeviationAccessCodes(accessCodeIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying deviated access code.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void UserDeviationAccessCodesTest()
        {
            //Arrange
            var accessCodeIds = new List<int> { 135, 136, 137 };
            _mockAccessCodeRepository.Setup(x => x.GetAccessCode(accessCodeIds)).Returns(AccessCodes);

            //Act
            var actual = _target.UserDeviationAccessCodes(accessCodeIds);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<string>)actual;
            Assert.AreEqual("ARS_AAK", accessCodes[0], "Access code  is not equal");
            Assert.AreEqual("ARS_AA", accessCodes[1], "Access code is not equal");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", accessCodes[2], "Access code is not equal");
        }

        /// <summary>
        /// Scenario: 
        /// Expectation: 
        ///</summary>
        [TestMethod]
        public void GetCompanyAccessRightsDataByCompanyTest()
        {
            //Arrange
            const int companyId = 615;
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessRightsDataByCompany(companyId)).Returns(CompanyUserAccessCodesData);

            //Act
            var actual = _target.GetCompanyAccessRightsDataByCompany(companyId);

            //Assert
            Assert.IsNotNull(actual);
            var companyAccessRightCodes = (List<CompanyAccessCode>)actual;
            Assert.AreEqual(9, actual.Count, "Access code count is not equal");
            Assert.AreEqual(135, companyAccessRightCodes[0].Id, "Access code id is not equal");
            Assert.AreEqual(136, companyAccessRightCodes[3].Id, "Access code id is not equal");
            Assert.AreEqual(143, companyAccessRightCodes[6].Id, "Access code id is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code for particular company when access code not exist.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void GetCompanyAccessRightsDataByCompanyDataNotExistTest()
        {
            //Arrange
            const int companyId = 111;
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessRightsDataByCompany(companyId)).Returns(CompanyUserAccessCodesData.Clone());

            //Act
            var actual = _target.GetCompanyAccessRightsDataByCompany(companyId);

            //Assert
            Assert.IsNotNull(actual, "Access code for specific company is not null");
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list based on publisherId for specific company.
        /// Expectation: Expected access code list values should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(AccessCodesData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            _mockPublisherTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>())).Returns(PublisherContractData);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act
            var actual = _target.GetAccessCodes(publisherId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual(3, accessCodes.Count, "Access code count is not same");
            Assert.AreEqual(1, accessCodes[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(135, accessCodes[0].Id, "Access code count is not same");
            Assert.AreEqual("ARS_AAK", accessCodes[0].Code, "Access code count is not same");
            Assert.AreEqual(true, accessCodes[0].HasAccess, "Access is not same");
            Assert.AreEqual(true, accessCodes[0].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[0].IsExcluded, "Excluded access right value is not same");
            var sources = (List<AccessRightSource>)accessCodes[0].Sources;
            var subSiteAccesses = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not same");
            GetAccessCodesTestAssert(subSiteAccesses);
            Assert.AreEqual(new DateTime(2016, 08, 02, 00, 00, 00, DateTimeKind.Unspecified), accessCodes[0].ContractStartDate, "Contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 08, 07, 00, 00, 00, DateTimeKind.Unspecified), accessCodes[0].ContractEndDate, "Contract end date is not same");
            Assert.AreEqual(1, accessCodes[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[1].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(136, accessCodes[1].Id, "Access code id is not same");
            Assert.AreEqual("ARS_AA", accessCodes[1].Code, "Access code is not same");
            Assert.AreEqual(true, accessCodes[1].HasAccess, "Access is not same");
            Assert.AreEqual(true, accessCodes[1].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[1].IsExcluded, "Excluded access right value is not same");
            sources = (List<AccessRightSource>)accessCodes[1].Sources;
            subSiteAccesses = (List<SubSiteAccess>)accessCodes[1].SubSites;
            Assert.AreEqual("AA", sources[0].DisplayCode, "Display code is not same");
            GetAccessCodesTestAssert(subSiteAccesses);
            Assert.AreEqual(new DateTime(2016, 08, 11, 00, 00, 00, DateTimeKind.Unspecified), accessCodes[1].ContractStartDate, "Contract start date is not same");
            Assert.AreEqual(null, accessCodes[1].ContractEndDate, "Contract end date is not same");
            Assert.AreEqual(1, accessCodes[2].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[2].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(143, accessCodes[2].Id, "Access code id is not same");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", accessCodes[2].Code, "Access code is not same");
            Assert.AreEqual(true, accessCodes[2].HasAccess, "Access is not same");
            Assert.AreEqual(true, accessCodes[2].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[2].IsExcluded, "Excluded access right value is not same");
            sources = (List<AccessRightSource>)accessCodes[2].Sources;
            subSiteAccesses = (List<SubSiteAccess>)accessCodes[2].SubSites;
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht", sources[0].DisplayCode, "Display code is not same");
            Assert.AreEqual(true, subSiteAccesses[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSiteAccesses[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSiteAccesses[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSiteAccesses[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSiteAccesses[1].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSiteAccesses[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSiteAccesses[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSiteAccesses[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSiteAccesses[2].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSiteAccesses[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSiteAccesses[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSiteAccesses[2].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(null, accessCodes[2].ContractStartDate, "Contract start date is not same");
            Assert.AreEqual(new DateTime(2016, 08, 15, 00, 00, 00, DateTimeKind.Unspecified), accessCodes[2].ContractEndDate, "Contract end date is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list based on publisherId for specific company and.
        /// no access code entry present in CompanyAccess table in DB.
        /// Expectation: Expected access code list values should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesNoMappingSaveTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(AccessCodesData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            _mockPublisherTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>())).Returns(PublisherContractData);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act
            var actual = _target.GetAccessCodes(publisherId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual(3, accessCodes.Count, "Access code count is not same");
            Assert.AreEqual(1, accessCodes[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(135, accessCodes[0].Id, "Access code count is not same");
            Assert.AreEqual("ARS_AAK", accessCodes[0].Code, "Access code count is not same");
            Assert.AreEqual(false, accessCodes[0].HasAccess, "Access is not same");
            Assert.AreEqual(false, accessCodes[0].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[0].IsExcluded, "Excluded access right value is not same");
            var sources = (List<AccessRightSource>)accessCodes[0].Sources;
            var subSites = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not same");
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(1, accessCodes[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[1].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(136, accessCodes[1].Id, "Access code id is not same");
            Assert.AreEqual("ARS_AA", accessCodes[1].Code, "Access code is not same");
            Assert.AreEqual(false, accessCodes[1].HasAccess, "Access is not same");
            Assert.AreEqual(false, accessCodes[1].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[1].IsExcluded, "Excluded access right value is not same");
            sources = (List<AccessRightSource>)accessCodes[1].Sources;
            subSites = (List<SubSiteAccess>)accessCodes[1].SubSites;
            Assert.AreEqual("AA", sources[0].DisplayCode, "Display code is not same");
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(1, accessCodes[2].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[2].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(143, accessCodes[2].Id, "Access code id is not same");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", accessCodes[2].Code, "Access code is not same");
            Assert.AreEqual(false, accessCodes[2].HasAccess, "Access is not same");
            Assert.AreEqual(false, accessCodes[2].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[2].IsExcluded, "Excluded access right value is not same");
            sources = (List<AccessRightSource>)accessCodes[2].Sources;
            subSites = (List<SubSiteAccess>)accessCodes[2].SubSites;
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht", sources[0].DisplayCode, "Display code is not same");
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list based on publisherId for specific company with excluded access.
        /// Expectation: Expected access code list values should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithExcludedAccessTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(AccessCodesData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessWithExcludeAccessData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            _mockPublisherTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>())).Returns(PublisherContractData);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act
            var actual = _target.GetAccessCodes(publisherId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual(3, accessCodes.Count, "Access code count is not same");
            Assert.AreEqual(1, accessCodes[0].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(135, accessCodes[0].Id, "Access code count is not same");
            Assert.AreEqual("ARS_AAK", accessCodes[0].Code, "Access code count is not same");
            Assert.AreEqual(true, accessCodes[0].HasAccess, "Access is not same");
            Assert.AreEqual(true, accessCodes[0].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[0].IsExcluded, "Excluded access right value is not same");
            var sources = (List<AccessRightSource>)accessCodes[0].Sources;
            var subSites = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not same");
            GetAccessCodesCommonAsserts(subSites);
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(1, accessCodes[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[1].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(136, accessCodes[1].Id, "Access code id is not same");
            Assert.AreEqual("ARS_AA", accessCodes[1].Code, "Access code is not same");
            Assert.AreEqual(true, accessCodes[1].HasAccess, "Access is not same");
            Assert.AreEqual(true, accessCodes[1].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(false, accessCodes[1].IsExcluded, "Excluded access right value is not same");
            sources = (List<AccessRightSource>)accessCodes[1].Sources;
            subSites = (List<SubSiteAccess>)accessCodes[1].SubSites;
            Assert.AreEqual("AA", sources[0].DisplayCode, "Display code is not same");
            GetAccessCodesCommonAsserts(subSites);
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(1, accessCodes[2].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[2].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(143, accessCodes[2].Id, "Access code id is not same");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", accessCodes[2].Code, "Access code is not same");
            Assert.AreEqual(false, accessCodes[2].HasAccess, "Access is not same");
            Assert.AreEqual(false, accessCodes[2].HasAccessToAll, "Access to all value is not same");
            Assert.AreEqual(true, accessCodes[2].IsExcluded, "Excluded access right value is not same");
            sources = (List<AccessRightSource>)accessCodes[2].Sources;
            subSites = (List<SubSiteAccess>)accessCodes[2].SubSites;
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht", sources[0].DisplayCode, "Display code is not same");
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(false, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(false, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list when no publisher contract is define.
        /// Expectation: Access code list should not be null.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesWithSearchTextTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(AccessCodesData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            _mockPublisherTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>())).Returns(PublisherContractData.Clone());
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act
            var actual = _target.GetAccessCodes(publisherId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list when no data exist.
        /// Expectation: Access code list should not be null.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesNoDataTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(AccessCodesData.Clone());
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData.Clone());
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns((ICollection<SiteAccessCodeMappingDTO>)null);
            _mockPublisherTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>())).Returns(PublisherContractData.Clone());
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act
            var actual = _target.GetAccessCodes(publisherId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying access code list for internal knowhow access code.
        /// Expectation: Internal access code list should not be null.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesInternalKnowhowAccessCodesTest()
        {

            const int companyId = 2;
            var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
            {
                var dataTable = PublisherDataTable();
                var dataRow = dataTable.NewRow();
                dataRow["Name"] = null;
                dataRow["Displaycode"] = null;
                dataRow["Status"] = "Y";
                dataRow["Description"] = null;
                dataRow["AccessCodeID"] = 1154;
                dataRow["AccessCode"] = "LI_Internal_1";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Name"] = null;
                dataRow["Displaycode"] = null;
                dataRow["Status"] = "Y";
                dataRow["Description"] = null;
                dataRow["AccessCodeID"] = 1155;
                dataRow["AccessCode"] = "LI_Internal_2";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Name"] = null;
                dataRow["Displaycode"] = null;
                dataRow["Status"] = "Y";
                dataRow["Description"] = null;
                dataRow["AccessCodeID"] = 1156;
                dataRow["AccessCode"] = "LI_Internal_3";
                dataTable.Rows.Add(dataRow);
                publisher.Tables.Add(dataTable);
            }
            var companyInternalKnowHowAccessCodes = new Dictionary<int, ICollection<string>>
            {
                    {
                        1154,
                        new Collection<string>
                        {
                            "LI","TI"
                        }
                    },
                    {
                        1155,
                        new Collection<string>
                        {
                            "all"
                        }
                    },
                    {
                        1156,
                        new Collection<string>
                        {
                            "PI"
                        }
                    }
            };
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(null, companyId, "Internal")).Returns(publisher);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            _mockPublisherTitleContractRepository.Setup(x => x.GetPublicationTitleContractByCompany(It.IsAny<int>())).Returns(PublisherContractData);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = true });
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodesWithSubSite(It.IsAny<int>(), null)).Returns(companyInternalKnowHowAccessCodes);

            //Act
            var actual = _target.GetAccessCodes(null, companyId, "Internal");

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual(3, accessCodes.Count, "Access code count is not same");
            var subSites = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site Id is not same");
            subSites = (List<SubSiteAccess>)accessCodes[1].SubSites;
            GetAccessCodesCommonAsserts(subSites);
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
            subSites = (List<SubSiteAccess>)accessCodes[2].SubSites;
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[0].SubSiteId, "Sub site Id is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable list.
        /// Expectation: Access right profile list should be null.
        ///</summary>
        [TestMethod]
        public void AccessRightProfilesNullTest()
        {
            //Arrange
            _mockAccessRightsProfileDetailRepository.Setup(x => x.AccessRightProfiles(It.IsAny<ICollection<int>>())).Returns((ICollection<Data.Entity.AccessRightsProfileDetail>)null);

            //Act
            var actual = _target.AccessRightProfiles(It.IsAny<List<int>>());

            //Assert
            Assert.IsNull(actual, "Profile details not null");
        }

        /// <summary>
        /// Scenario: Test method for verifying profile details.
        /// Expectation: List of access right profile should not be null.
        ///</summary>
        [TestMethod]
        public void AccessRightProfilesTest()
        {
            var profiles = new List<int> { 1, 2, 3 };
            //Arrange
            _mockAccessRightsProfileDetailRepository.Setup(x => x.AccessRightProfiles(profiles)).Returns(Profiles);

            //Act
            var actual = _target.AccessRightProfiles(profiles);

            //Assert
            Assert.IsNotNull(actual, "Profile details is null");
            var profile = (List<AccessRightProfileDetail>)actual;
            Assert.AreEqual(3, profile.Count, "Profile count is not same");
            Assert.AreEqual(1733, profile[0].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(true, profile[0].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(false, profile[0].IsExcluded, "Exclude access is not same");
            Assert.AreEqual(130, profile[1].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(false, profile[1].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(true, profile[1].IsExcluded, "Exclude access is not same");
            Assert.AreEqual(137, profile[2].AccessCodeId, "Access code id is not same");
            Assert.AreEqual(false, profile[2].IsAccessToAllUsers, "Access to all access is not same");
            Assert.AreEqual(false, profile[2].IsExcluded, "Exclude access is not same");
        }

        /// <summary>
        /// Scenario: Test method to get contact email address.
        /// Expectation: Response should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetContactEmailAddressTest()
        {
            //Arrange
            const string emailAddress = "admin@li.comx";
            _mockAccessRightsDetailRepository.Setup(x => x.GetContactEmailAddress(It.IsAny<int>())).Returns(emailAddress);

            //Act
            var actual = _target.GetContactEmailAddress(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(emailAddress, actual);
        }

        /// <summary>
        /// Scenario: Test method to get contact email address with invalid company id.
        /// Expectation: Response should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetContactEmailAddressWithInvalidCompanyIdTest()
        {
            //Act
            var actual = _target.GetContactEmailAddress(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
            _mockAccessRightsDetailRepository.Verify(x => x.GetContactEmailAddress(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Gets the access codes common asserts.
        /// </summary>
        /// <param name="subSites">The sub sites.</param>
        private static void GetAccessCodesCommonAsserts(IReadOnlyList<SubSiteAccess> subSites)
        {
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
        }

        /// <summary>
        /// Publishers the data table.
        /// </summary>
        /// <returns>
        /// Returns Data table
        /// </returns>
        private static DataTable PublisherDataTable()
        {
            var dataTable = new DataTable("Publisher") { Locale = CultureInfo.InvariantCulture };
            dataTable.Clear();
            dataTable.Columns.Add("Name", typeof(string));
            dataTable.Columns.Add("Displaycode", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("AccessCodeID", typeof(int));
            dataTable.Columns.Add("AccessCode", typeof(string));
            return dataTable;
        }

        /// <summary>
        /// Gets the access codes test assert.
        /// </summary>
        /// <param name="subSites">The sub sites.</param>
        private static void GetAccessCodesTestAssert(IReadOnlyList<SubSiteAccess> subSites)
        {
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[2].SubSiteId, "Sub site Id is not same");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static DataSet PublishersData
        {
            get
            {
                var publisherData = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var publisherDataTable = new DataTable("PublisherData") { Locale = CultureInfo.InvariantCulture };
                    publisherDataTable.Clear();
                    publisherDataTable.Columns.Add("PublisherID", typeof(int));
                    publisherDataTable.Columns.Add("Name", typeof(string));
                    publisherDataTable.Columns.Add("IsActive", typeof(string));
                    publisherDataTable.Columns.Add("ContactEmailAddress", typeof(string));
                    var publisherDataRow = publisherDataTable.NewRow();
                    publisherDataRow["PublisherID"] = 1;
                    publisherDataRow["Name"] = "--";
                    publisherDataRow["IsActive"] = "Y";
                    publisherDataTable.Rows.Add(publisherDataRow);
                    publisherDataRow = publisherDataTable.NewRow();
                    publisherDataRow["PublisherID"] = 3;
                    publisherDataRow["Name"] = "Ars Aequi";
                    publisherDataRow["IsActive"] = "Y";
                    publisherDataTable.Rows.Add(publisherDataRow);
                    publisherDataRow = publisherDataTable.NewRow();
                    publisherDataRow["PublisherID"] = 48;
                    publisherDataRow["Name"] = "Dirkzwager";
                    publisherDataRow["IsActive"] = "N";
                    publisherDataTable.Rows.Add(publisherDataRow);
                    publisherData.Tables.Add(publisherDataTable);
                    publisherDataRow = publisherDataTable.NewRow();
                    publisherDataRow["PublisherID"] = 100011;
                    publisherDataRow["Name"] = "Praktizijnsbibliotheek";
                    publisherDataRow["IsActive"] = "N";
                    publisherDataRow["ContactEmailAddress"] = "abc@gmail.comx";
                    publisherDataTable.Rows.Add(publisherDataRow);
                }
                return publisherData;
            }
        }

        /// <summary>
        /// Gets the access code count.
        /// </summary>
        /// <value>
        /// The access code count.
        /// </value>
        private static DataSet AccessCodeCountData
        {
            get
            {
                var accessCodeCount = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("AccessCodeCount") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("PublisherID", typeof(int));
                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("AccessCount", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 1;
                    dataRow["Name"] = "--";
                    dataRow["AccessCount"] = 504;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 3;
                    dataRow["Name"] = "Ars Aequi";
                    dataRow["AccessCount"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 48;
                    dataRow["Name"] = "Dirkzwager";
                    dataRow["AccessCount"] = 70;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 100011;
                    dataRow["Name"] = "Praktizijnsbibliotheek";
                    dataRow["AccessCount"] = 40;
                    dataTable.Rows.Add(dataRow);
                    accessCodeCount.Tables.Add(dataTable);
                }
                return accessCodeCount;
            }
        }

        /// <summary>
        /// Gets the mapped access code count data.
        /// </summary>
        /// <value>
        /// The mapped access code count data.
        /// </value>
        private static DataSet MappedAccessCodeCountData
        {
            get
            {
                var mappedAccessCodeCount = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("MappedAccessCodeCount") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("PublisherID", typeof(int));
                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("AccessCount", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 3;
                    dataRow["Name"] = "Ars Aequi";
                    dataRow["AccessCount"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 0;
                    dataRow["Name"] = "--";
                    dataRow["AccessCount"] = 1;
                    dataTable.Rows.Add(dataRow);
                    mappedAccessCodeCount.Tables.Add(dataTable);
                }
                return mappedAccessCodeCount;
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
                var siteInformation = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("SiteInformation") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("Code", typeof(string));
                    dataTable.Columns.Add("SiteID", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["Code"] = "LI";
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["Code"] = "PI";
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["Code"] = "TI";
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    siteInformation.Tables.Add(dataTable);
                }
                return siteInformation;
            }
        }

        /// <summary>
        /// Gets the access right profile data.
        /// </summary>
        /// <value>
        /// The access right profile data.
        /// </value>
        private static List<Data.Entity.AccessRightsProfile> AccessRightProfileData
        {
            get
            {
                return new List<Data.Entity.AccessRightsProfile>
                {
                    new Data.Entity.AccessRightsProfile {ID = 1, ProfileName = "BJU-1"},
                    new Data.Entity.AccessRightsProfile {ID = 2, ProfileName = "BJU-2"},
                    new Data.Entity.AccessRightsProfile {ID = 3, ProfileName = "BJU-3"},
                };
            }
        }

        /// <summary>
        /// Gets the invoice data.
        /// </summary>
        /// <value>
        /// The invoice data.
        /// </value>
        private static List<AccessRightDetailDTO> InvoiceData
        {
            get
            {
                return new List<AccessRightDetailDTO>
                {
                    new AccessRightDetailDTO {PublisherID = 1, InvoicingMethod = "Uitgever", Remarks ="Remark-1"},
                    new AccessRightDetailDTO {PublisherID = 3, InvoicingMethod = "Jongbloed", Remarks ="Remark-2"},
                    new AccessRightDetailDTO {PublisherID = 48, InvoicingMethod = "Uitgever", Remarks ="Remark-3"},
                    new AccessRightDetailDTO {PublisherID = 100011, InvoicingMethod = "Uitgever", Remarks ="Remark-4", ContactEmailAddress = "abc@gmail.comx"},
                };
            }
        }

        /// <summary>
        /// Gets the access right profile data for nullable publisher identifier.
        /// </summary>
        /// <value>
        /// The access right profile data for nullable publisher identifier.
        /// </value>
        private static List<Data.Entity.AccessRightsProfile> AccessRightProfileDataForNullablePublisherId
        {
            get
            {
                return new List<Data.Entity.AccessRightsProfile>
                {
                    new Data.Entity.AccessRightsProfile {ID = 1, ProfileName = "Test-Profile-1"},
                    new Data.Entity.AccessRightsProfile {ID = 2, ProfileName = "Test-Profile-2"},
                    new Data.Entity.AccessRightsProfile {ID = 3, ProfileName = "Test-Profile-3"},
                };
            }
        }

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static DataSet AccessCodes
        {
            get
            {
                var accessCode = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("AccessCodes") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCode", typeof(string));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCode"] = "ARS_AAK";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCode"] = "ARS_AA";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCode"] = "ARS_JPB_MediaEnInfo";
                    dataTable.Rows.Add(dataRow);
                    accessCode.Tables.Add(dataTable);
                }
                return accessCode;
            }
        }

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static DataSet AccessCodesData
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = PublisherDataTable();
                    var dataRow = dataTable.NewRow();
                    dataRow["Name"] = "Ars Aequi KwartaalSignaal";
                    dataRow["Displaycode"] = "AAK";
                    dataRow["Status"] = "Y";
                    dataRow["Description"] = "Driemaandelijks verschijnt bij het Ars Aequi Maandblad de bijlage Katern. In Katern worden de rechtsontwikkelingen op vrijwel alle juridische deelterreinen besproken door een aantal vaste, professionele medewerkers. Per rechtsgebied worden de meest rece" +
                                             "nte ontwikkelingen op het gebied van jurisprudentie, wetgeving en literatuur gesignaleerd. Katern biedt een compleet overzicht van de juridische actualiteit.";
                    dataRow["AccessCodeID"] = 135;
                    dataRow["AccessCode"] = "ARS_AAK";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["Name"] = "Ars Aequi Maandblad";
                    dataRow["Displaycode"] = "AA";
                    dataRow["Status"] = "Y";
                    dataRow["Description"] = "Ars Aequi is Nederlands grootste  juridisch vakblad. Het is een onmisbare steun voor  iedere jurist en bij de juridische studie. Per jaargang  bedraagt het aantal redactionele pagina's inclusief  Katern ruim 1.300 pagina's. Ars Aequi is Nederlands  grootste juridisch vakblad. Het is een onmisbare  steun voor iedere jurist en bij de juridische studie.  Per jaargang bedraagt het aantal redactionele pagina's  inclusief Katern ruim 1.300 pagina's.";
                    dataRow["AccessCodeID"] = 136;
                    dataRow["AccessCode"] = "ARS_AA";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["Name"] = "Juris. Media- en Informatierecht";
                    dataRow["Displaycode"] = "Jurisprudentie Media- en Informatierecht";
                    dataRow["Status"] = "Y";
                    dataRow["Description"] = "De belangrijkste rechterlijke uitspraken op gebied van Media- en informatierecht (ISBN 90-6916-592-9)";
                    dataRow["AccessCodeID"] = 143;
                    dataRow["AccessCode"] = "ARS_JPB_MediaEnInfo";
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);
                }
                return publisher;
            }
        }

        /// <summary>
        /// Gets the access code data for company.
        /// </summary>
        /// <value>
        /// The access code data for company.
        /// </value>
        private static DataSet CompanyAccessData
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("CompanyAccess") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("IsAccessToAllUsers", typeof(bool));
                    dataTable.Columns.Add("IsExcluded", typeof(bool));
                    dataTable.Columns.Add("SiteID", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);
                }
                return publisher;
            }
        }

        /// <summary>
        /// Gets the company access rights data.
        /// </summary>
        /// <value>
        /// The company access rights data.
        /// </value>
        private static DataSet CompanyUserAccessCodesData
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("CompanyAccess") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("SiteID", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 135;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 135;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 135;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 136;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 136;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 136;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 143;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 143;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeId"] = 143;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);

                }
                return publisher;
            }
        }

        /// <summary>
        /// Gets the access code data for company.
        /// </summary>
        /// <value>
        /// The access code data for company.
        /// </value>
        private static DataSet CompanyAccessWithExcludeAccessData
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("CompanyAccess") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("IsAccessToAllUsers", typeof(bool));
                    dataTable.Columns.Add("IsExcluded", typeof(bool));
                    dataTable.Columns.Add("SiteID", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["IsAccessToAllUsers"] = true;
                    dataRow["IsExcluded"] = false;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["IsAccessToAllUsers"] = false;
                    dataRow["IsExcluded"] = true;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);
                }
                return publisher;
            }
        }

        /// <summary>
        /// Gets the site access code mapping data.
        /// </summary>
        /// <value>
        /// The site access code mapping data.
        /// </value>
        private static List<SiteAccessCodeMappingDTO> SiteAccessCodeMappingData
        {
            get
            {
                return new List<SiteAccessCodeMappingDTO>
                {
                    new SiteAccessCodeMappingDTO {AccessCodeID = 135, Code ="LI" },
                    new SiteAccessCodeMappingDTO {AccessCodeID = 135, Code ="TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 135, Code ="PI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 136, Code ="LI" },
                    new SiteAccessCodeMappingDTO {AccessCodeID = 136, Code ="TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 136, Code ="PI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 143, Code ="LI" },
                    new SiteAccessCodeMappingDTO {AccessCodeID = 143, Code ="TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 143, Code ="PI"}
                };
            }
        }

        /// <summary>
        /// Gets the publisher contract data.
        /// </summary>
        /// <value>
        /// The publisher contract data.
        /// </value>
        private static DataSet PublisherContractData
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("PublicationTitleContract") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("StartDate", typeof(DateTime));
                    dataTable.Columns.Add("EndDate", typeof(DateTime));
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["StartDate"] = new DateTime(2016, 08, 11, 00, 00, 00, DateTimeKind.Unspecified);
                    dataRow["EndDate"] = DBNull.Value;
                    dataRow["AccessCodeID"] = 136;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["StartDate"] = new DateTime(2016, 08, 02, 00, 00, 00, DateTimeKind.Unspecified);
                    dataRow["EndDate"] = new DateTime(2016, 08, 07, 00, 00, 00, DateTimeKind.Unspecified);
                    dataRow["AccessCodeID"] = 135;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["StartDate"] = DBNull.Value;
                    dataRow["EndDate"] = new DateTime(2016, 08, 15, 00, 00, 00, DateTimeKind.Unspecified);
                    dataRow["AccessCodeID"] = 143;
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);
                }
                return publisher;
            }
        }

        /// <summary>
        /// Gets the profiles.
        /// </summary>
        /// <value>
        /// The profiles.
        /// </value>
        private static ICollection<Data.Entity.AccessRightsProfileDetail> Profiles
        {
            get
            {
                return new List<Data.Entity.AccessRightsProfileDetail>
                {
                    new Data.Entity.AccessRightsProfileDetail {ProfileID = 26, AccessCode_PubTitle_ID = 1733, IsAccessToAllUsers = true, IsExcluded = false},
                    new Data.Entity.AccessRightsProfileDetail {ProfileID = 27, AccessCode_PubTitle_ID = 130, IsAccessToAllUsers = false, IsExcluded = true},
                    new Data.Entity.AccessRightsProfileDetail {ProfileID = 39, AccessCode_PubTitle_ID = 137, IsAccessToAllUsers = false, IsExcluded = false}
                };
            }
        }

        #endregion
    }
}