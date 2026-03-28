using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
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
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// User access rights provider test class
    /// </summary>
    [TestClass]
    public class UserAccessRightsProviderTest : TestBase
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
        /// The mock internal knowhow access code provider
        /// </summary>
        private Mock<IInternalKnowhowAccessCodeProvider> _mockInternalKnowhowAccessCodeProvider;

        /// <summary>
        /// The target
        /// </summary>
        private IUserAccessRightsProvider _target;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock book licence repository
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
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockInternalKnowhowAccessCodeProvider = new Mock<IInternalKnowhowAccessCodeProvider>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockReadingLockRepository = new Mock<Data.Repository.Document.IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockApUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new UserAccessRightsProvider(subSiteCode, _mockInternalKnowhowAccessCodeProvider.Object, _accessRightUnitOfWork)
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
        /// Scenario: Test method for verifying publishers list for specific user. 
        /// Expectation: Expected publisher details should be same. 
        ///</summary>
        [TestMethod]
        public void GetPublishersTest()
        {
            //Arrange
            const int companyId = 615;
            const int userId = 114186;
            _mockPublisherRepository.Setup(x => x.GetPublishers(It.IsAny<int>())).Returns(PublishersData);
            _mockCompanyAccessRepository.Setup(x => x.GetMappedAccessCodesCountByCompany(It.IsAny<int>())).Returns(AccessCodeCountData);
            _mockCompanyAccessRepository.Setup(x => x.GetMappedAccessCodesCountByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(MappedAccessCodeCountData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockAccessRightsDetailRepository.Setup(x => x.GetPublishersInvoiceByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(InvoiceData);
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns((List<string>)null);

            //Act 
            var actual = _target.GetPublishers(userId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (List<AccessRightPublisher>)actual;
            Assert.AreEqual(4, publishers.Count, "Publisher count are not equal");
            Assert.AreEqual(0, publishers[0].Id, "Publisher Id is not equal");
            Assert.AreEqual("--", publishers[0].Name, "Publisher name is not equal");
            Assert.AreEqual(true, publishers[0].IsActive, "Publisher is not active");
            Assert.AreEqual(1, publishers[0].AccessCount, "Access count is not equal");
            Assert.AreEqual("PARTIAL", publishers[0].AccessStatus, "Access is not equal");
            Assert.AreEqual(false, publishers[0].IsContractDefined, "Publisher contract is not equal");
            Assert.AreEqual(3, publishers[0].SubSiteCount, "SubSite count is not equal");
            Assert.AreEqual("Remark-1", publishers[0].Remark, "Remark is not equal");
            Assert.AreEqual(3, publishers[1].Id, "Publisher Id is not equal");
            Assert.AreEqual("Ars Aequi", publishers[1].Name, "Publisher name is not equal");
            Assert.AreEqual(true, publishers[1].IsActive, "Publisher is not active");
            Assert.AreEqual(3, publishers[1].AccessCount, "Access count is not equal");
            Assert.AreEqual("ALL", publishers[1].AccessStatus, "Access is not equal");
            Assert.AreEqual(false, publishers[1].IsContractDefined, "Publisher contract is not equal");
            Assert.AreEqual("Remark-2", publishers[1].Remark, "Remark is not equal");
            Assert.AreEqual(3, publishers[1].SubSiteCount, "SubSite count is not equal");
            Assert.AreEqual(48, publishers[2].Id, "Publisher Id is not equal");
            Assert.AreEqual("Dirkzwager", publishers[2].Name, "Publisher name is not equal");
            Assert.AreEqual(false, publishers[2].IsActive, "Publisher is active");
            Assert.AreEqual(2, publishers[2].AccessCount, "Access count is not equal");
            Assert.AreEqual("PARTIAL", publishers[2].AccessStatus, "Access is not equal");
            Assert.AreEqual(false, publishers[2].IsContractDefined, "Publisher contract is not equal");
            Assert.AreEqual(3, publishers[2].SubSiteCount, "SubSite count is not equal");
            Assert.AreEqual("Remark-3", publishers[2].Remark, "Remark is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Publisher list should be an empty collection.
        ///</summary>
        [TestMethod]
        public void GetPublishersNullTest()
        {
            //Arrange
            const int companyId = 615;
            const int userId = 114186;
            _mockPublisherRepository.Setup(x => x.GetPublishers(It.IsAny<int>())).Returns(PublishersData.Clone());
            _mockCompanyAccessRepository.Setup(x => x.GetMappedAccessCodesCountByCompany(It.IsAny<int>())).Returns(AccessCodeCountData.Clone());
            _mockCompanyAccessRepository.Setup(x => x.GetMappedAccessCodesCountByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(MappedAccessCodeCountData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData.Clone());
            _mockAccessRightsDetailRepository.Setup(x => x.GetPublishersInvoiceByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns((List<AccessRightDetailDTO>)null);
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns((List<string>)null);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act 
            var actual = _target.GetPublishers(userId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying access code items when access code assign at company and user level for specific user.
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [TestMethod]
        public void GetAccessCodesTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            const int userId = 114186;
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns((List<string>)null);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<List<int>>())).Returns(SourceData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCodeAccessDetails);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessRightsDataByCompany(It.IsAny<int>())).Returns(CompanyAccesCodeData);
            _mockUserAccessRepository.Setup(x => x.GetUserAccessCodesByUser(It.IsAny<int>())).Returns(UserAccesCodeData);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act
            var actual = _target.GetAccessCodes(publisherId, userId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            var sources = (List<AccessRightSource>)accessCodes[0].Sources;
            var subSites = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(3, accessCodes.Count, "Access code count is not same");
            Assert.AreEqual(1, sources.Count, "Source count is not equal");
            Assert.AreEqual(3, subSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(135, accessCodes[0].Id, "Access code count is not same");
            Assert.AreEqual("ARS_AAK", accessCodes[0].Code, "Access code count is not same");
            Assert.AreEqual(true, accessCodes[0].HasAccess, "Access is not same");
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not same");
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(1, accessCodes[1].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[1].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(136, accessCodes[1].Id, "Access code id is not same");
            Assert.AreEqual("ARS_AA", accessCodes[1].Code, "Access code is not same");
            Assert.AreEqual(true, accessCodes[1].HasAccess, "Access is not same");
            sources = (List<AccessRightSource>)accessCodes[1].Sources;
            Assert.AreEqual("AA", sources[0].DisplayCode, "Display code is not same");
            subSites = (List<SubSiteAccess>)accessCodes[1].SubSites;
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(1, accessCodes[2].Sources.Count, "Source count is not equal");
            Assert.AreEqual(3, accessCodes[2].SubSites.Count, "Sub Site count is not equal");
            Assert.AreEqual(143, accessCodes[2].Id, "Access code id is not same");
            sources = (List<AccessRightSource>)accessCodes[2].Sources;
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht", sources[0].DisplayCode, "Display code is not same");
            Assert.AreEqual(true, accessCodes[2].HasAccess, "Access is not same");
            subSites = (List<SubSiteAccess>)accessCodes[2].SubSites;
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[1].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[1].HasAccess, "Sub site access is not same");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site Id is not same");
            Assert.AreEqual(true, subSites[2].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[2].HasAccess, "Sub site access is not same");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site Id is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code items when access code assign only at company level. 
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesAssignToCompanyTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            const int userId = 114186;
            var filter = new DataSet { Locale = CultureInfo.InvariantCulture };
            filter.Tables.Add(SourceData.Tables[0].Clone());
            var drfilter = SourceData.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == 135).Select(x => x).ToArray();
            if (drfilter.HasItem())
            {
                filter.Tables[0].Merge(drfilter.CopyToDataTable());
            }
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<List<int>>())).Returns(filter);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCodeAccessDetailsDataSet(false, null));
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            filter = new DataSet { Locale = CultureInfo.InvariantCulture };
            filter.Tables.Add(CompanyAccesCodeData.Tables[0].Clone());
            drfilter = CompanyAccesCodeData.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == 135 && x.Field<int>("SiteId") == 1).Select(x => x).ToArray();
            if (drfilter.HasItem())
            {
                filter.Tables[0].Merge(drfilter.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessRightsDataByCompany(It.IsAny<int>())).Returns(filter);
            _mockUserAccessRepository.Setup(x => x.GetUserAccessCodesByUser(It.IsAny<int>())).Returns(UserAccesCodeData.Clone);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO {EnableEnhancedInternalKnowHowAccess = false});

            //Act
            var actual = _target.GetAccessCodes(publisherId, userId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual(1, accessCodes.Count, "Access code count is not same");
            Assert.AreEqual(135, accessCodes[0].Id, "Access code id is not same");
            Assert.AreEqual("ARS_AAK", accessCodes[0].Code, "Access code is not same");
            Assert.AreEqual(false, accessCodes[0].HasAccess, "Access is not same");
            var sources = (List<AccessRightSource>)accessCodes[0].Sources;
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not same");
            var subSites = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(false, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying access code items when access code assign explicitly to specific user. 
        /// Expectation: Expected access code list should be same.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesExplicitlyAssignToUserTest()
        {
            //Arrange
            const int publisherId = 3;
            const int companyId = 615;
            const int userId = 114186;
            var filter = new DataSet { Locale = CultureInfo.InvariantCulture };
            filter.Tables.Add(SourceData.Tables[0].Clone());
            var drfilter = SourceData.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == 135).Select(x => x).ToArray();
            if (drfilter.HasItem())
            {
                filter.Tables[0].Merge(drfilter.CopyToDataTable());
            }
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<List<int>>())).Returns(filter);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCodeAccessDetailsDataSet(true, 1));
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            filter = new DataSet { Locale = CultureInfo.InvariantCulture };
            filter.Tables.Add(CompanyAccesCodeData.Tables[0].Clone());
            drfilter = CompanyAccesCodeData.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == 135 && x.Field<int>("SiteId") == 1).Select(x => x).ToArray();
            if (drfilter.HasItem())
            {
                filter.Tables[0].Merge(drfilter.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessRightsDataByCompany(It.IsAny<int>())).Returns(filter);
            _mockUserAccessRepository.Setup(x => x.GetUserAccessCodesByUser(It.IsAny<int>())).Returns(UserAccesCodeData);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = false });

            //Act
            var actual = _target.GetAccessCodes(publisherId, userId, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual(1, accessCodes.Count, "Access code count is not same");
            Assert.AreEqual(135, accessCodes[0].Id, "Access code id is not same");
            Assert.AreEqual("ARS_AAK", accessCodes[0].Code, "Access code is not same");
            Assert.AreEqual(true, accessCodes[0].HasAccess, "Access is not same");
            var sources = (List<AccessRightSource>)accessCodes[0].Sources;
            Assert.AreEqual("AAK", sources[0].DisplayCode, "Display code is not same");
            var subSites = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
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
            const int userId = 1;
            var source = new DataSet { Locale = CultureInfo.InvariantCulture };
            {
                var dataTable = new DataTable("Source") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("Displaycode", typeof(string));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("Description", typeof(string));
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("AccessCode", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["Name"] = null;
                dataRow["Displaycode"] = null;
                dataRow["Status"] = "Y";
                dataRow["Description"] = null;
                dataRow["AccessCodeID"] = 1707;
                dataRow["AccessCode"] = "Pels_KnowHow";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Name"] = null;
                dataRow["Displaycode"] = null;
                dataRow["Status"] = "Y";
                dataRow["Description"] = null;
                dataRow["AccessCodeID"] = 1708;
                dataRow["AccessCode"] = "Pels_Strafrecht";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Name"] = null;
                dataRow["Displaycode"] = null;
                dataRow["Status"] = "Y";
                dataRow["Description"] = null;
                dataRow["AccessCodeID"] = 1709;
                dataRow["AccessCode"] = "Pels_Undefined";
                dataTable.Rows.Add(dataRow);
                source.Tables.Add(dataTable);
            }
            var companyInternalKnowHowAccessCodes = new Dictionary<int, ICollection<string>>
            {
                {
                    1707,
                    new Collection<string>
                    {
                        "LI",
                    }
                },
                {
                    1708,
                    new Collection<string>
                    {
                        "all"
                    }
                },
                {
                    1709,
                    new Collection<string>
                    {
                        "all"
                    }
                }
            };
            var userInternalKnowHowAccessCodes = new Dictionary<int, ICollection<string>>
            {
                {
                    1707,
                    new Collection<string>
                    {
                        "LI",
                    }
                },
                {
                    1708,
                    new Collection<string>
                    {
                        "all"
                    }
                }
            };
            var accessCodeId = new DataSet { Locale = CultureInfo.InvariantCulture };
            {
                var dataTable = new DataTable("AccessCodeID") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 1707;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 1708;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 1709;
                dataTable.Rows.Add(dataRow);
                accessCodeId.Tables.Add(dataTable);
            }
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesByPublisher(null, It.IsAny<int>(), It.IsAny<string>(), It.IsAny<List<int>>())).Returns(source);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCodeAccessDetails);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetSiteAccessCodeMapping()).Returns(SiteAccessCodeMappingData);
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessRightsDataByCompany(It.IsAny<int>())).Returns(CompanyAccesCodeData);
            _mockUserAccessRepository.Setup(x => x.GetUserAccessCodesByUser(It.IsAny<int>())).Returns(UserAccesCodeData);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { EnableEnhancedInternalKnowHowAccess = true });
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodes(companyId, null, true)).Returns(new List<string> { "Pels_KnowHow", "Pels_Strafrecht", "Pels_Undefined" });
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodeIds(new List<string> { "Pels_KnowHow", "Pels_Strafrecht", "Pels_Undefined" })).Returns(accessCodeId);
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodesWithSubSite(companyId, userId)).Returns(userInternalKnowHowAccessCodes);
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodesWithSubSite(companyId, null)).Returns(companyInternalKnowHowAccessCodes);


            //Act
            var actual = _target.GetAccessCodes(null, userId, companyId, "Pels");

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = (List<Model.BusinessModel.AccessRights.AccessCode>)actual;
            Assert.AreEqual(3, accessCodes.Count, "Access code count is not same");
            var subSites = (List<SubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(true, subSites[0].IsDefault, "Mapping not found");
            Assert.AreEqual(true, subSites[0].HasAccess, "Sub site access is not same");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site code is not same");
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site Id is not same");
            subSites = (List<SubSiteAccess>)accessCodes[1].SubSites;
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
            subSites = (List<SubSiteAccess>)accessCodes[2].SubSites;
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
        /// Accesses the code access details data set.
        /// </summary>
        /// <param name="hasAccess">if set to <c>true</c> [has access].</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet AccessCodeAccessDetailsDataSet(bool hasAccess, int? siteId)
        {

            var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
            {
                var dataTable = new DataTable("UserAccess") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("HasAccess", typeof(bool));
                dataTable.Columns.Add("SiteID", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["AccessCodeID"] = 135;
                dataRow["HasAccess"] = hasAccess;
                dataRow["SiteID"] = siteId.HasValue ? (object)siteId.Value : DBNull.Value;
                dataTable.Rows.Add(dataRow);
                publisher.Tables.Add(dataTable);
            }
            return publisher;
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
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("Publisher") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("PublisherID", typeof(int));
                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("IsActive", typeof(string));
                    var dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 0;
                    dataRow["Name"] = "--";
                    dataRow["IsActive"] = "Y";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 3;
                    dataRow["Name"] = "Ars Aequi";
                    dataRow["IsActive"] = "Y";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 48;
                    dataRow["Name"] = "Dirkzwager";
                    dataRow["IsActive"] = "N";
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 5;
                    dataRow["Name"] = "Paris";
                    dataRow["IsActive"] = "N";
                    dataTable.Rows.Add(dataRow);
                    publisher.Tables.Add(dataTable);
                }
                return publisher;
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
                    var dataTable = new DataTable("Publisher") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("PublisherID", typeof(int));
                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("AccessCount", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 0;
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
                    var dataTable = new DataTable("Publisher") { Locale = CultureInfo.InvariantCulture };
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
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 48;
                    dataRow["Name"] = "Dirkzwager";
                    dataRow["AccessCount"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["PublisherID"] = 5;
                    dataRow["Name"] = "Paris";
                    dataRow["AccessCount"] = 0;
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
                    var dataTable = new DataTable("Publisher") { Locale = CultureInfo.InvariantCulture };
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
                    new AccessRightDetailDTO {PublisherID = 0, Remarks = "Remark-1"},
                    new AccessRightDetailDTO {PublisherID = 3, Remarks = "Remark-2"},
                    new AccessRightDetailDTO {PublisherID = 48, Remarks = "Remark-3"},
                };
            }
        }

        /// <summary>
        /// Gets the source data.
        /// </summary>
        /// <value>
        /// The source data.
        /// </value>
        private static DataSet SourceData
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("Publisher") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("Name", typeof(string));
                    dataTable.Columns.Add("Displaycode", typeof(string));
                    dataTable.Columns.Add("Status", typeof(string));
                    dataTable.Columns.Add("Description", typeof(string));
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("AccessCode", typeof(string));
                    var dataRow = dataTable.NewRow();
                    dataRow["Name"] = "Ars Aequi KwartaalSignaal";
                    dataRow["Displaycode"] = "AAK";
                    dataRow["Status"] = "Y";
                    dataRow["Description"] = "Driemaandelijks verschijnt bij het Ars Aequi Maandblad de bijlage Katern. In Katern worden de rechtsontwikkelingen op vrijwel alle juridische deelterreinen besproken door een aantal vaste, professionele medewerkers. Per rechtsgebied worden de meest recente ontwikkelingen op het gebied van jurisprudentie, wetgeving en literatuur gesignaleerd. Katern biedt een compleet overzicht van de juridische actualiteit.";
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
        /// Gets the access code access details.
        /// </summary>
        /// <value>
        /// The access code access details.
        /// </value>
        private static DataSet AccessCodeAccessDetails
        {
            get
            {
                var publisher = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("AccessCodeAccess") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("HasAccess", typeof(bool));
                    dataTable.Columns.Add("SiteID", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["HasAccess"] = true;
                    dataRow["SiteID"] = 3;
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
                    new SiteAccessCodeMappingDTO {AccessCodeID = 135, Code = "LI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 135, Code = "TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 135, Code = "PI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 136, Code = "LI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 136, Code = "TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 136, Code = "PI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 143, Code = "LI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 143, Code = "TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 143, Code = "PI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1707, Code = "LI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1707, Code = "TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1707, Code = "PI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1708, Code = "LI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1708, Code = "TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1708, Code = "PI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1709, Code = "LI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1709, Code = "TI"},
                    new SiteAccessCodeMappingDTO {AccessCodeID = 1709, Code = "PI"}
                };
            }
        }

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static DataSet CompanyAccesCodeData
        {
            get
            {
                var accessCode = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("AccessCodes") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("SiteId", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["SiteId"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["SiteId"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["SiteId"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["SiteId"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["SiteId"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 136;
                    dataRow["SiteId"] = 3;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["SiteId"] = 1;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["SiteId"] = 2;
                    dataTable.Rows.Add(dataRow);
                    dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 143;
                    dataRow["SiteId"] = 3;
                    dataTable.Rows.Add(dataRow);
                    accessCode.Tables.Add(dataTable);
                }
                return accessCode;
            }
        }

        /// <summary>
        /// Gets the user acces code data.
        /// </summary>
        /// <value>
        /// The user acces code data.
        /// </value>
        private static DataSet UserAccesCodeData
        {
            get
            {
                var accessCode = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = new DataTable("AccessCodes") { Locale = CultureInfo.InvariantCulture };
                    dataTable.Clear();
                    dataTable.Columns.Add("AccessCodeID", typeof(int));
                    dataTable.Columns.Add("IsAccess", typeof(bool));
                    dataTable.Columns.Add("SiteId", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCodeID"] = 135;
                    dataRow["IsAccess"] = true;
                    dataRow["SiteId"] = 1;
                    dataTable.Rows.Add(dataRow);
                    accessCode.Tables.Add(dataTable);
                }
                return accessCode;
            }
        }

        #endregion
    }
}