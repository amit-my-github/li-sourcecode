using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Access rights access code management test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class AccessCodeRightsManagementTest : TestBase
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
        private IAccessCodeRightsManagement _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The _mock authorizer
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
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockLogger = new Mock<ILogger>();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockApUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new AccessCodeRightsManagement(subSiteCode, _accessRightUnitOfWork, _mockAccessCodeCache.Object, _mockLogger.Object, _mockAuthorizer.Object)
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
        /// Scenario: Test method for null request. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesForCompanyNullRequestTest()
        {
            //Act 
            var actual = _target.SaveAccessCodesForCompany(null);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(0, actual.DeviationCodes.Count);
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesForCompanyNullTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(NoDeviationData.Clone());
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(0, actual.DeviationCodes.Count);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual.Status, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying authorization when saving access code. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesForCompanyAuthorizeTest()
        {
            //Arrange
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(0, actual.DeviationCodes.Count);
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual.Status, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying adding multiple access codes. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForCompanyAddTest()
        {
            //Arrange
            var publishersIds = PublisherData.Tables[0].AsEnumerable().Select(x => x.Field<int>("PublisherID"));
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.AccessCodeIds.AddRange(new List<int> { 135, 136, 143 });
            requestData.AccessCodes.AddRange(AddAccessCodes);
            requestData.PublisherIds.AddRange(publishersIds.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(NoDeviationData.Clone());
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(0, actual.DeviationCodes.Count);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual.Status, "Response status is not equal");
            _mockCompanyAccessRepository.Verify(x => x.AddAccessCode(It.IsAny<List<CompanyAccess>>()), Times.Exactly(3), "Method(AddAccessCode) calling count is not same");
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(6));
        }

        /// <summary>
        /// Scenario: Test method for verifying adding access codes for single sub site. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForCompanyTest()
        {
            //Arrange
            var publishersIds = PublisherData.Tables[0].AsEnumerable().Select(x => x.Field<int>("PublisherID"));
            var accessCodes = AddAccessCodes.Where(x => x.SubSiteId == 1).Select(x => x).ToList();
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.AccessCodeIds.AddRange(new List<int> { 135, 136, 143 });
            requestData.AccessCodes.AddRange(accessCodes);
            requestData.PublisherIds.AddRange(publishersIds.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(NoDeviationData.Clone());
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(0, actual.DeviationCodes.Count);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual.Status, "Response status is not equal");
            _mockCompanyAccessRepository.Verify(x => x.AddAccessCode(It.IsAny<List<CompanyAccess>>()), Times.Exactly(1), "Method(AddAccessCode) calling count is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying updating access codes. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForCompanyUpdateTest()
        {
            //Arrange        
            var publishersIds = PublisherData.Tables[0].AsEnumerable().Select(x => x.Field<int>("PublisherID"));
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.AccessCodeIds.AddRange(new List<int> { 135, 136, 143 });
            requestData.AccessCodes.AddRange(UpdateAccessCodes);
            requestData.PublisherIds.AddRange(publishersIds.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(NoDeviationData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(0, actual.DeviationCodes.Count);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual.Status, "Response status is not equal");
            _mockCompanyAccessRepository.Verify(x => x.UpdateAccessCode(It.IsAny<List<CompanyAccess>>()), Times.Exactly(3), "Method(UpdateAccessCode) calling count is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying deleting access codes. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForCompanyDeleteTest()
        {
            //Arrange
            var publishersIds = PublisherData.Tables[0].AsEnumerable().Select(x => x.Field<int>("PublisherID"));
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.AccessCodeIds.AddRange(new List<int> { 135, 136, 143 });
            requestData.AccessCodes.AddRange(DeleteAccessCodes);
            requestData.PublisherIds.AddRange(publishersIds.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(NoDeviationData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(0, actual.DeviationCodes.Count);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual.Status, "Response status is not equal");
            _mockCompanyAccessRepository.Verify(x => x.DeleteAccessCode(It.IsAny<List<CompanyAccess>>()), Times.Exactly(3), "Method(DeleteAccessCode) calling count is not same");
        }

        /// <summary>
        /// Scenario: Test method for verifying saving user deviation access codes. 
        /// Expectation: Expected access code deviation list should not be null and return with delete mode status.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForCompanyDeviationDeleteModeTest()
        {
            //Arrange
            var publishersIds = PublisherData.Tables[0].AsEnumerable().Select(x => x.Field<int>("PublisherID"));
            var accessCodes = AddAccessCodes.Where(x => x.Id != 135).Select(x => x).ToList();
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.AccessCodeIds.AddRange(new List<int> { 135, 136, 143 });
            requestData.AccessCodes.AddRange(accessCodes);
            requestData.PublisherIds.AddRange(publishersIds.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            var siteWiseUserDeviationData = SubSiteWiseUserDeviationDataSet;
            var drDeviationData = UserDeviationData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 1).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                siteWiseUserDeviationData.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(1, requestData.CompanyId)).Returns(siteWiseUserDeviationData);
            siteWiseUserDeviationData.Tables[0].Clear();
            drDeviationData = UserDeviationData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 2).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                siteWiseUserDeviationData.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(2, requestData.CompanyId)).Returns(siteWiseUserDeviationData);
            siteWiseUserDeviationData.Tables[0].Clear();
            drDeviationData = UserDeviationData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 3).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                siteWiseUserDeviationData.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(3, requestData.CompanyId)).Returns(siteWiseUserDeviationData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(3, actual.DeviationCodes.Count);
            Assert.AreEqual(true, actual.DeviationCodes.All(x => x.Mode == "DELETE"));
            Assert.AreEqual(AccessRightResponseStatus.AccessCodeDeviation, actual.Status, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user deviation access codes for edit mode. 
        /// Expectation: Expected access code deviation list should not be null and return with edit mode status.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForCompanyDeviationEditModeTest()
        {
            //Arrange
            var publishersIds = PublisherData.Tables[0].AsEnumerable().Select(x => x.Field<int>("PublisherID"));
            var accessCodes = AddAccessCodes.Where(x => x.Id == 135).Select(x => x).ToList();
            foreach (var item in accessCodes)
            {
                item.IsExcluded = true;
                item.HasAccessToAll = false;
            }
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.AccessCodeIds.AddRange(new List<int> { 135, 136, 143 });
            requestData.AccessCodes.AddRange(accessCodes);
            requestData.PublisherIds.AddRange(publishersIds.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            var siteWiseUserDeviationData = SubSiteWiseUserDeviationDataSet;
            var drDeviationData = UserDeviationData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 1).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                siteWiseUserDeviationData.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(1, requestData.CompanyId)).Returns(siteWiseUserDeviationData);
            siteWiseUserDeviationData.Tables[0].Clear();
            drDeviationData = UserDeviationData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 2).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                siteWiseUserDeviationData.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(2, requestData.CompanyId)).Returns(siteWiseUserDeviationData);
            siteWiseUserDeviationData.Tables[0].Clear();
            drDeviationData = UserDeviationData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 3).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                siteWiseUserDeviationData.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(3, requestData.CompanyId)).Returns(siteWiseUserDeviationData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(3, actual.DeviationCodes.Count);
            Assert.AreEqual(true, actual.DeviationCodes.All(x => x.Mode == "EDIT"));
            Assert.AreEqual(AccessRightResponseStatus.AccessCodeDeviation, actual.Status, "Response status is not equal");
        }

        /// <summary>
        /// Scenario:  Test method for verifying user deviation access codes for single sub site access
        /// Expectation: Expected access code deviation list should not be null and return with delete mode status.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForCompanyDeviationSingleSubSiteAccessTest()
        {
            //Arrange
            var publishersIds = PublisherData.Tables[0].AsEnumerable().Select(x => x.Field<int>("PublisherID"));
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = 615, CompanyAdminId = 1 };
            requestData.AccessCodeIds.AddRange(new List<int> { 135, 136, 143 });
            requestData.PublisherIds.AddRange(publishersIds.ToList());
            var subSite = SubSiteWiseNonExcludeAccessCodeDataSet;
            var drSubSite = SubSiteData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == 1).Select(x => x).ToArray();
            if (drSubSite.HasItem())
            {
                subSite.Tables[0].Merge(drSubSite.CopyToDataTable());
            }
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(subSite);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            var siteWiseUserDeviationData = SubSiteWiseUserDeviationDataSet;
            var drDeviationData = UserDeviationData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 1).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                siteWiseUserDeviationData.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesDeviationBySubSite(1, requestData.CompanyId)).Returns(siteWiseUserDeviationData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForCompany(requestData);

            //Assert
            Assert.IsNotNull(actual.DeviationCodes);
            Assert.AreEqual(1, actual.DeviationCodes.Count);
            Assert.AreEqual(true, actual.DeviationCodes.All(x => x.Mode == "DELETE"));
            Assert.AreEqual(AccessRightResponseStatus.AccessCodeDeviation, actual.Status, "Response status is not equal");
        }



        /// <summary>
        /// Scenario: Test method for verifying unauthorize access when saving access rights details. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessRightsDetailsUserNullRequestTest()
        {
            //Act 
            var actual = _target.SaveAccessRightDetails(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying nullable. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void SaveAccessRightsDetailsNullTest()
        {
            //Arrange
            var requestData = new SaveAccessRightsDetailRequest { CompanyId = 615, PublisherIds = new List<int> { 0, 3, 48 }, Invoices = null, UserId = null };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessRightDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying unauthorize access when saving access rights details. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessRightsDetailsUserAuthorizedUserTest()
        {
            //Arrange
            var requestData = new SaveAccessRightsDetailRequest { CompanyId = 615, PublisherIds = new List<int> { 0, 3, 48 }, Invoices = null, UserId = null };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act 
            var actual = _target.SaveAccessRightDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying adding access rights details details at company level. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void SaveAccessRightsDetailsAddAccessRightsDetailsForCompanyTest()
        {
            //Arrange
            var invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, InvoiceMethod = "Jongbloed", Remarks = "Remarks" } };
            var requestData = new SaveAccessRightsDetailRequest { CompanyId = 615, PublisherIds = new List<int> { 0, 3, 48 }, Invoices = invoices, UserId = null };
            _mockAccessRightsDetailRepository.Setup(x => x.CheckAccessRightsDetailsByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessRightDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            _mockAccessRightsDetailRepository.Verify(x => x.Add(It.IsAny<AccessRightsDetail>()), Times.Once, "Method UpdateInvoice should be called once");
            _mockAccessRightsDetailRepository.Verify(x => x.RemoveInvoice(null, requestData.CompanyId, new List<int> { 3 }, requestData.PublisherIds), Times.Once, "Method RemoveInvoice should be called once");
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);

        }

        /// <summary>
        /// Scenario: Test method is verifying updating access rights details details at company level. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void SaveAccessRightsDetailsUpdateAccessRightsDetailsForCompanyTest()
        {
            //Arrange
            var invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, InvoiceMethod = "Uitgever", Remarks = "Remarks-1" } };
            var requestData = new SaveAccessRightsDetailRequest { CompanyId = 615, PublisherIds = new List<int> { 0, 3, 48 }, Invoices = invoices, UserId = null };
            _mockAccessRightsDetailRepository.Setup(x => x.CheckAccessRightsDetailsByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessRightDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            _mockAccessRightsDetailRepository.Verify(x => x.UpdateInvoice(null, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<AccessRightsDetail>()), Times.Once, "Method UpdateInvoice should be called once");
            _mockAccessRightsDetailRepository.Verify(x => x.RemoveInvoice(null, requestData.CompanyId, new List<int> { 3 }, requestData.PublisherIds), Times.Once, "Method RemoveInvoice should be called once");
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);

        }

        /// <summary>
        /// Scenario: Test method is verifying adding access rights details details at user level.
        /// Expectation: Expected response should be successful.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightsDetailsAddAccessRightsDetailsForUserTest()
        {
            //Arrange
            var invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, Remarks = "Remarks" } };
            var requestData = new SaveAccessRightsDetailRequest { CompanyId = 615, PublisherIds = new List<int> { 0, 3, 48 }, Invoices = invoices, UserId = 114186 };
            _mockAccessRightsDetailRepository.Setup(x => x.CheckAccessRightsDetailsByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(0);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessRightDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            _mockAccessRightsDetailRepository.Verify(x => x.Add(It.IsAny<AccessRightsDetail>()), Times.Once, "Method UpdateInvoice should be called once");
            _mockAccessRightsDetailRepository.Verify(x => x.RemoveInvoice(requestData.UserId, requestData.CompanyId, new List<int> { 3 }, requestData.PublisherIds), Times.Once, "Method RemoveInvoice should be called once");
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);

        }

        /// <summary>
        /// Scenario: Test method is verifying updating access rights details details at company level. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void SaveAccessRightDetailsUpdateInvoiceForUserTest()
        {
            //Arrange
            var invoices = new List<AccessRightDetails> { new AccessRightDetails { PublisherId = 3, Remarks = "Remarks-1" } };
            var requestData = new SaveAccessRightsDetailRequest { CompanyId = 615, PublisherIds = new List<int> { 0, 3, 48 }, Invoices = invoices, UserId = 114186 };
            _mockAccessRightsDetailRepository.Setup(x => x.CheckAccessRightsDetailsByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessRightDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            _mockAccessRightsDetailRepository.Verify(x => x.UpdateInvoice(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<AccessRightsDetail>()), Times.Once, "Method UpdateInvoice should be called once");
            _mockAccessRightsDetailRepository.Verify(x => x.RemoveInvoice(requestData.UserId, requestData.CompanyId, new List<int> { 3 }, requestData.PublisherIds), Times.Once, "Method RemoveInvoice should be called once");
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);

        }

        /// <summary>
        /// Scenario: Test method is verifying null request parameter test. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveDeviatedAccessCodeNullRequestTest()
        {
            //Act 
            var actual = _target.SaveDeviatedAccessCode(null);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying user deviation access codes  
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void SaveDeviatedAccessCodeEditModeTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            var requestData = new SaveAccessCodeDeviationRequest { CompanyId = 615, CompanyAdminId = 1, AccessCodes = EditAccessCodeDeviationData };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveDeviatedAccessCode(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying user deviation access codes. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void SaveDeviatedAccessCodeDeleteModeTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            var requestData = new SaveAccessCodeDeviationRequest { CompanyId = 615, CompanyAdminId = 1, AccessCodes = DelteAccessCodeDeviationData };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act 
            var actual = _target.SaveDeviatedAccessCode(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(4));
        }

        /// <summary>
        /// Scenario: Test method is verifying unauthorize access when saving user deviation access codes. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveDeviatedAccessCodeAuthorizedUserTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            var requestData = new SaveAccessCodeDeviationRequest { CompanyId = 615, CompanyAdminId = 1, AccessCodes = DelteAccessCodeDeviationData };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act 
            var actual = _target.SaveDeviatedAccessCode(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method for null Request. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesForUserNullRequestTest()
        {
            //Act 
            var actual = _target.SaveAccessCodesForUser(null);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying unauthorize access when saving access code at user level. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesForUserAuthorizedUserTest()
        {
            //Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = false, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, AccessCodes = accessCodes, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 0, 48 } };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying access code for user level when remove access code assignment. 
        /// Expectation: Response status should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForUserRemoveExplicitAccessCodeAssignmentTest()
        {
            //Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = false, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, AccessCodes = accessCodes, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 0, 48 } };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            var singleSubSiteAccess = SingleSubSiteAccessDataSet;
            var drDeviationData = SubSiteData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == 1).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                singleSubSiteAccess.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(singleSubSiteAccess);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodes(requestData.CompanyId, 1, requestData.AccessCodeIds)).Returns(NonExcludeAccessCodeDataSet);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying access code for user level when adding access code assignment. 
        /// assignment at user level. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForUserAddExplicitAccessCodeAssignmentTest()
        {
            //Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, AccessCodes = accessCodes, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 0, 48 } };
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            var singleSubSiteAccess = SingleSubSiteAccessDataSet;
            var drDeviationData = SubSiteData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == 1).Select(x => x).ToArray();
            if (drDeviationData.HasItem())
            {
                singleSubSiteAccess.Tables[0].Merge(drDeviationData.CopyToDataTable());
            }
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(singleSubSiteAccess);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodes(requestData.CompanyId, 1, requestData.AccessCodeIds)).Returns(NonExcludeAccessCodeWithFalseIsAccessToAllUsers);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying access code for user level. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodesForUserTest()
        {
            //Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 2, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 3, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 136, IsAccess = true, SubSiteId = 1, PublicationTitleName = "Ars Aequi Maandblad", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 136, IsAccess = true, SubSiteId = 2, PublicationTitleName = "Ars Aequi Maandblad", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 136, IsAccess = true, SubSiteId = 3, PublicationTitleName = "Ars Aequi Maandblad", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 143, IsAccess = true, SubSiteId = 1, PublicationTitleName = "Juris. Media- en Informatierecht", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 143, IsAccess = true, SubSiteId = 2, PublicationTitleName = "Juris. Media- en Informatierecht", PublisherName = "Ars Aequi" }, new UserAccessCode { Id = 143, IsAccess = true, SubSiteId = 3, PublicationTitleName = "Juris. Media- en Informatierecht", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, AccessCodes = accessCodes, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 0, 48 } };
            var nonExclude = NonExcludeDataSet;
            var filterRows = NonExcludeAccessCodeData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 1).Select(x => x).ToArray();
            if (filterRows.HasItem())
            {
                nonExclude.Tables[0].Merge(filterRows.CopyToDataTable());
            }
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodes(requestData.CompanyId, 1, requestData.AccessCodeIds)).Returns(nonExclude);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            filterRows = NonExcludeAccessCodeData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 2).Select(x => x).ToArray();
            nonExclude.Tables[0].Clear();
            if (filterRows.HasItem())
            {
                nonExclude.Tables[0].Merge(filterRows.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodes(requestData.CompanyId, 2, requestData.AccessCodeIds)).Returns(nonExclude);
            filterRows = NonExcludeAccessCodeData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SubSiteId") == 3).Select(x => x).ToArray();
            nonExclude.Tables[0].Clear();
            if (filterRows.HasItem())
            {
                nonExclude.Tables[0].Merge(filterRows.CopyToDataTable());
            }
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodes(requestData.CompanyId, 3, requestData.AccessCodeIds)).Returns(nonExclude);
            _mockUserAccessRepository.Setup(x => x.GetUserAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Returns(UserAccessCodeData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying authorization for access code 
        /// at user level when tempered access code passed. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesForUserAuthorizedSaveAccessCodeTest()
        {
            //Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 1111, IsAccess = false, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, AccessCodes = accessCodes, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 0, 48 } };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData);

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying authorization for access code at the user level when no access codes are provided.
        /// Expectation: The expected response should be success since no access codes are passed for the user.
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesForUserAuthorizedSaveNoCodeTest()
        {
            //Arrange
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 0, 48 } };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData);

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying authorization for access code at the user level when no access code IDs are provided.
        /// Expectation: The expected response should be success since no specific access code IDs are passed for the user.
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesForUserNoAccessCodeIdsTest()
        {
            // Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest
            {
                AccessCodeIds = new List<int>(),
                AccessCodes = accessCodes,
                CompanyId = 615,
                CompanyAdminId = 1,
                PublisherIds = new List<int> { 0, 48 }
            };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodesByCompany(It.IsAny<int>())).Returns(CompanyAccessData);

            // Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            // Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying authorization for access code at the user level when invalid access codes are provided.
        /// Expectation: The expected response should be success since the provided access codes are not used for authorization in this case.
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesForNoAccessCodesTest()
        {
            // Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { } };
            var requestData = new SaveUserAccessRightRequest
            {
                AccessCodeIds = new List<int> { },
                AccessCodes = accessCodes,
                CompanyId = 615,
                CompanyAdminId = 1,
                PublisherIds = new List<int> { 0, 48 }
            };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            // Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            // Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual, "Response status is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying cleanup of user deviation access code. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CleanUserDeviationAccessCodeTest()
        {
            //Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, AccessCodes = accessCodes, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 1 } };
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Company-X");
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(NonExcludeAccessCodeDataSet.Clone());
            _mockUserAccessRepository.Setup(x => x.DeleteAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserDeviationCache(It.IsAny<int>())).Verifiable();

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);
            _mockUserAccessRepository.Verify(x => x.DeleteAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Once());
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()), Times.Once());
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Once());
            _mockAccessCodeCache.Verify(x => x.ExpireUserDeviationCache(It.IsAny<int>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test method is verifying cleanup of user deviation access code. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CleanAllUserDeviationAccessCodeTest()
        {
            //Arrange
            var accessCodes = new List<UserAccessCode> { new UserAccessCode { Id = 135, IsAccess = true, SubSiteId = 1, PublicationTitleName = "Ars Aequi KwartaalSignaal", PublisherName = "Ars Aequi" } };
            var requestData = new SaveUserAccessRightRequest { AccessCodeIds = new List<int> { 135, 136, 143 }, AccessCodes = accessCodes, CompanyId = 615, CompanyAdminId = 1, PublisherIds = new List<int> { 1 } };
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SubSiteData);
            _mockApUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(LoginUserData);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(requestData.CompanyAdminId)).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Company-X");
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(NonExcludeAccessCodes);
            _mockUserAccessRepository.Setup(x => x.DeleteAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockUserAccessRepository.Setup(x => x.GetUserAccessCodesByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(AssignedUserAccessCodes);

            //Act 
            var actual = _target.SaveAccessCodesForUser(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.Success, actual);
            _mockUserAccessRepository.Verify(x => x.DeleteAccessCode(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Once());
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()), Times.Once());
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Once());
            _mockAccessCodeCache.Verify(x => x.ExpireUserDeviationCache(It.IsAny<int>()), Times.Once());
        }

        #endregion

        #region Test Data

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
                var subSiteInformation = new DataSet("SubSiteInformation") { Locale = CultureInfo.InvariantCulture };
                var subSite = new DataTable("SubSite") { Locale = CultureInfo.InvariantCulture };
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
        /// Gets the user detail.
        /// </summary>
        /// <value>
        /// The user detail.
        /// </value>
        private static AppUserDTO LoginUserData
        {
            get
            {
                return new AppUserDTO
                {
                    FullName = "Test Name",
                    CompanyName = "Test Company"
                };
            }
        }

        /// <summary>
        /// Gets the access codes deviation data.
        /// </summary>
        /// <value>
        /// The access codes deviation data.
        /// </value>
        private static DataSet NoDeviationData
        {
            get
            {
                var publisher = new DataSet("Publisher") { Locale = CultureInfo.InvariantCulture };
                var noDeviation = new DataTable("NoDeviation") { Locale = CultureInfo.InvariantCulture };
                noDeviation.Clear();
                noDeviation.Columns.Add("PublicationTitle", typeof(string));
                noDeviation.Columns.Add("PublisherName", typeof(string));
                noDeviation.Columns.Add("AccessCodeID", typeof(int));
                noDeviation.Columns.Add("IsAccessToAllUsers", typeof(bool));
                noDeviation.Columns.Add("IsExcluded", typeof(bool));
                noDeviation.Columns.Add("CompID", typeof(int));
                noDeviation.Columns.Add("UserDeviationCount", typeof(int));
                var dataRow = noDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                noDeviation.Rows.Add(dataRow);
                dataRow = noDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi Maandblad";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                noDeviation.Rows.Add(dataRow);
                dataRow = noDeviation.NewRow();
                dataRow["PublicationTitle"] = "Juris. Media- en Informatierecht";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                noDeviation.Rows.Add(dataRow);
                publisher.Tables.Add(noDeviation);
                return publisher;
            }
        }

        /// <summary>
        /// Gets the user deviation data.
        /// </summary>
        /// <value>
        /// The user deviation data.
        /// </value>
        private static DataSet UserDeviationData
        {
            get
            {
                var publisher = new DataSet("Publisher") { Locale = CultureInfo.InvariantCulture };
                var userDeviation = new DataTable("UserDeviation") { Locale = CultureInfo.InvariantCulture };
                userDeviation.Clear();
                userDeviation.Columns.Add("PublicationTitle", typeof(string));
                userDeviation.Columns.Add("PublisherName", typeof(string));
                userDeviation.Columns.Add("AccessCodeID", typeof(int));
                userDeviation.Columns.Add("IsAccessToAllUsers", typeof(bool));
                userDeviation.Columns.Add("IsExcluded", typeof(bool));
                userDeviation.Columns.Add("CompID", typeof(int));
                userDeviation.Columns.Add("UserDeviationCount", typeof(int));
                userDeviation.Columns.Add("SubSiteId", typeof(int));
                var dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 1;
                dataRow["SubSiteId"] = 1;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi Maandblad";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                dataRow["SubSiteId"] = 1;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Juris. Media- en Informatierecht";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                dataRow["SubSiteId"] = 1;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 1;
                dataRow["SubSiteId"] = 2;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi Maandblad";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                dataRow["SubSiteId"] = 2;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Juris. Media- en Informatierecht";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                dataRow["SubSiteId"] = 2;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 1;
                dataRow["SubSiteId"] = 3;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Ars Aequi Maandblad";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                dataRow["SubSiteId"] = 3;
                userDeviation.Rows.Add(dataRow);
                dataRow = userDeviation.NewRow();
                dataRow["PublicationTitle"] = "Juris. Media- en Informatierecht";
                dataRow["PublisherName"] = "Ars Aequi";
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["IsExcluded"] = false;
                dataRow["CompID"] = 615;
                dataRow["UserDeviationCount"] = 0;
                dataRow["SubSiteId"] = 3;
                userDeviation.Rows.Add(dataRow);
                publisher.Tables.Add(userDeviation);
                return publisher;
            }
        }

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static DataSet PublisherData
        {
            get
            {
                var publisher = new DataSet("Publisher") { Locale = CultureInfo.InvariantCulture };
                var publisherDetails = new DataTable("PublisherDetails") { Locale = CultureInfo.InvariantCulture };
                publisherDetails.Clear();
                publisherDetails.Columns.Add("PublisherID", typeof(int));
                publisherDetails.Columns.Add("Name", typeof(string));
                var dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 1;
                dataRow["Name"] = "Kluwer";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 2;
                dataRow["Name"] = "Reed Business";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 3;
                dataRow["Name"] = "Ars Aequi";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 4;
                dataRow["Name"] = "SDU";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 5;
                dataRow["Name"] = "Paris";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 6;
                dataRow["Name"] = "Den Hollander";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 7;
                dataRow["Name"] = "BJU";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 8;
                dataRow["Name"] = "Berghauser Pont";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 10;
                dataRow["Name"] = "Diversen";
                publisherDetails.Rows.Add(dataRow);
                dataRow = publisherDetails.NewRow();
                dataRow["PublisherID"] = 11;
                dataRow["Name"] = "deLex";
                publisherDetails.Rows.Add(dataRow);
                publisher.Tables.Add(publisherDetails);
                return publisher;
            }
        }

        /// <summary>
        /// Gets the add access codes data.
        /// </summary>
        /// <value>
        /// The add access codes data.
        /// </value>
        private static List<CompanyAccessCode> AddAccessCodes
        {
            get
            {
                return new List<CompanyAccessCode>
                {
                    new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"},
                    new CompanyAccessCode {Id = 551,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Water Governance",PublisherName = "Baltzer Science Publishers"}
                };
            }
        }

        /// <summary>
        /// Gets the update access codes data.
        /// </summary>
        /// <value>
        /// The update access codes data.
        /// </value>
        private static List<CompanyAccessCode> UpdateAccessCodes
        {
            get
            {
                return new List<CompanyAccessCode>
                {
                    new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = false,IsExcluded = true,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 2,HasAccessToAll = false,IsExcluded = true,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 3,HasAccessToAll = false,IsExcluded = true,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                };
            }
        }

        /// <summary>
        /// Gets the access codes for delete.
        /// </summary>
        /// <value>
        /// The access codes for delete.
        /// </value>
        private static List<CompanyAccessCode> DeleteAccessCodes
        {
            get
            {
                return new List<CompanyAccessCode>
                {
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 136,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi Maandblad",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                    new CompanyAccessCode {Id = 143,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Juris. Media- en Informatierecht",PublisherName = "Ars Aequi"},
                };
            }
        }

        /// <summary>
        /// Gets the edit access code deviation data.
        /// </summary>
        /// <value>
        /// The edit access code deviation data.
        /// </value>
        private static List<AccessCodeDeviation> EditAccessCodeDeviationData
        {
            get
            {
                return new List<AccessCodeDeviation>
                {
                    new AccessCodeDeviation {Mode = "EDIT",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "EDIT",SubSiteId = 2,DeviationCode = new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "EDIT",SubSiteId = 3,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} }
                };
            }
        }

        /// <summary>
        /// Gets the delte access code deviation data.
        /// </summary>
        /// <value>
        /// The delte access code deviation data.
        /// </value>
        private static List<AccessCodeDeviation> DelteAccessCodeDeviationData
        {
            get
            {
                return new List<AccessCodeDeviation>
                {
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 2,DeviationCode = new CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 2,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 3,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 3,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} },
                    new AccessCodeDeviation {Mode = "DELETE",SubSiteId = 1,DeviationCode = new  CompanyAccessCode {Id = 135,CompanyId = 615,SubSiteId = 1,HasAccessToAll = true,IsExcluded = false,PublicationTitleName = "Ars Aequi KwartaalSignaal",PublisherName = "Ars Aequi"} }
                };
            }
        }

        /// <summary>
        /// Gets the non exclude access code data.
        /// </summary>
        /// <value>
        /// The non exclude access code data.
        /// </value>
        private static DataSet NonExcludeAccessCodeData
        {
            get
            {
                var publisher = new DataSet("Publisher") { Locale = CultureInfo.InvariantCulture };
                var nonExcludeAccessCode = new DataTable("NonExcludeAccessCode") { Locale = CultureInfo.InvariantCulture };
                nonExcludeAccessCode.Clear();
                nonExcludeAccessCode.Columns.Add("AccessCodeID", typeof(int));
                nonExcludeAccessCode.Columns.Add("IsAccessToAllUsers", typeof(bool));
                nonExcludeAccessCode.Columns.Add("SubSiteId", typeof(int));
                var dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = false;
                dataRow["SubSiteId"] = 1;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = false;
                dataRow["SubSiteId"] = 2;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = false;
                dataRow["SubSiteId"] = 3;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 1;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 2;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 3;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 1;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 2;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 3;
                nonExcludeAccessCode.Rows.Add(dataRow);
                publisher.Tables.Add(nonExcludeAccessCode);
                return publisher;
            }
        }

        /// <summary>
        /// Gets the user access code data.
        /// </summary>
        /// <value>
        /// The user access code data.
        /// </value>
        private static DataSet UserAccessCodeData
        {
            get
            {
                var publisher = new DataSet("Publisher") { Locale = CultureInfo.InvariantCulture };
                var userAccessCode = new DataTable("UserAccessCode") { Locale = CultureInfo.InvariantCulture };
                userAccessCode.Clear();
                userAccessCode.Columns.Add("UserID", typeof(int));
                userAccessCode.Columns.Add("AccessCodeID", typeof(int));
                userAccessCode.Columns.Add("IsAccess", typeof(bool));
                userAccessCode.Columns.Add("SiteID", typeof(int));
                userAccessCode.Columns.Add("PubTitleName", typeof(string));
                userAccessCode.Columns.Add("PublisherName", typeof(string));
                var dataRow = userAccessCode.NewRow();
                dataRow["UserID"] = 114186;
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccess"] = false;
                dataRow["SiteID"] = 1;
                dataRow["PubTitleName"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                userAccessCode.Rows.Add(dataRow);
                dataRow = userAccessCode.NewRow();
                dataRow["UserID"] = 114186;
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccess"] = false;
                dataRow["SiteID"] = 1;
                dataRow["PubTitleName"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                userAccessCode.Rows.Add(dataRow);
                publisher.Tables.Add(userAccessCode);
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
                var companyAccessDataSet = new DataSet("CompanyAccess") { Locale = CultureInfo.InvariantCulture };
                var companyAccessTable = new DataTable("CompanyAccessTable") { Locale = CultureInfo.InvariantCulture };
                companyAccessTable.Clear();
                companyAccessTable.Columns.Add("AccessCodeID", typeof(int));
                companyAccessTable.Columns.Add("IsAccessToAllUsers", typeof(bool));
                companyAccessTable.Columns.Add("IsExcluded", typeof(bool));
                companyAccessTable.Columns.Add("SiteID", typeof(int));
                var companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 135;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 1;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 135;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 2;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 135;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 3;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 136;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 1;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 136;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 2;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 136;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 3;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 143;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 1;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 143;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 2;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataRow = companyAccessTable.NewRow();
                companyAccessDataRow["AccessCodeID"] = 143;
                companyAccessDataRow["IsAccessToAllUsers"] = true;
                companyAccessDataRow["IsExcluded"] = false;
                companyAccessDataRow["SiteID"] = 3;
                companyAccessTable.Rows.Add(companyAccessDataRow);
                companyAccessDataSet.Tables.Add(companyAccessTable);
                return companyAccessDataSet;
            }
        }

        /// <summary>
        /// Gets the non exclude data set.
        /// </summary>
        /// <value>
        /// The non exclude data set.
        /// </value>
        private static DataSet NonExcludeDataSet
        {
            get
            {
                var nonExclude = new DataSet("NonExclude") { Locale = CultureInfo.InvariantCulture };
                nonExclude.Tables.Add(NonExcludeAccessCodeData.Tables[0].Clone());
                return nonExclude;
            }
        }

        /// <summary>
        /// Gets the non exclude access code data set.
        /// </summary>
        /// <value>
        /// The non exclude access code data set.
        /// </value>
        private static DataSet NonExcludeAccessCodeDataSet
        {
            get
            {
                var nonExclude = new DataSet("NonExclude") { Locale = CultureInfo.InvariantCulture };
                var nonExcludeAccessCode = new DataTable("NonExcludeAccessCode") { Locale = CultureInfo.InvariantCulture };
                nonExcludeAccessCode.Clear();
                nonExcludeAccessCode.Columns.Add("AccessCodeID", typeof(int));
                nonExcludeAccessCode.Columns.Add("IsAccessToAllUsers", typeof(bool));
                nonExcludeAccessCode.Columns.Add("SubSiteId", typeof(int));
                var dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 1;
                nonExcludeAccessCode.Rows.Add(dataRow);
                nonExclude.Tables.Add(nonExcludeAccessCode);
                return nonExclude;
            }
        }

        /// <summary>
        /// Gets the non exclude access codes.
        /// </summary>
        /// <value>
        /// The non exclude access codes.
        /// </value>
        private static DataSet NonExcludeAccessCodes
        {
            get
            {
                var nonExclude = new DataSet("NonExclude") { Locale = CultureInfo.InvariantCulture };
                var nonExcludeAccessCode = new DataTable("NonExcludeAccessCode") { Locale = CultureInfo.InvariantCulture };
                nonExcludeAccessCode.Clear();
                nonExcludeAccessCode.Columns.Add("AccessCodeID", typeof(int));
                nonExcludeAccessCode.Columns.Add("IsAccessToAllUsers", typeof(bool));
                nonExcludeAccessCode.Columns.Add("SubSiteId", typeof(int));
                var dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 1;
                nonExcludeAccessCode.Rows.Add(dataRow);
                dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 137;
                dataRow["IsAccessToAllUsers"] = true;
                dataRow["SubSiteId"] = 1;
                nonExcludeAccessCode.Rows.Add(dataRow);
                nonExclude.Tables.Add(nonExcludeAccessCode);
                return nonExclude;
            }
        }


        /// <summary>
        /// Gets the assigned user access codes.
        /// </summary>
        /// <value>
        /// The assigned user access codes.
        /// </value>
        private static DataSet AssignedUserAccessCodes
        {

            get
            {
                var publisher = new DataSet("Publisher") { Locale = CultureInfo.InvariantCulture };
                var userAccessCode = new DataTable("UserAccessCode") { Locale = CultureInfo.InvariantCulture };
                userAccessCode.Clear();
                userAccessCode.Columns.Add("UserID", typeof(int));
                userAccessCode.Columns.Add("AccessCodeID", typeof(int));
                userAccessCode.Columns.Add("IsAccess", typeof(bool));
                userAccessCode.Columns.Add("SiteID", typeof(int));
                userAccessCode.Columns.Add("PubTitleName", typeof(string));
                userAccessCode.Columns.Add("PublisherName", typeof(string));
                var dataRow = userAccessCode.NewRow();
                dataRow["UserID"] = 114186;
                dataRow["AccessCodeID"] = 136;
                dataRow["IsAccess"] = false;
                dataRow["SiteID"] = 1;
                dataRow["PubTitleName"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                userAccessCode.Rows.Add(dataRow);
                dataRow = userAccessCode.NewRow();
                dataRow["UserID"] = 114186;
                dataRow["AccessCodeID"] = 143;
                dataRow["IsAccess"] = false;
                dataRow["SiteID"] = 1;
                dataRow["PubTitleName"] = "Ars Aequi KwartaalSignaal";
                dataRow["PublisherName"] = "Ars Aequi";
                userAccessCode.Rows.Add(dataRow);
                publisher.Tables.Add(userAccessCode);
                return publisher;
            }
        }

        /// <summary>
        /// Gets the non exclude access code with false is access to all users.
        /// </summary>
        /// <value>
        /// The non exclude access code with false is access to all users.
        /// </value>
        private static DataSet NonExcludeAccessCodeWithFalseIsAccessToAllUsers
        {
            get
            {
                var nonExclude = new DataSet("NonExclude") { Locale = CultureInfo.InvariantCulture };
                var nonExcludeAccessCode = new DataTable("NonExcludeAccessCode") { Locale = CultureInfo.InvariantCulture };
                nonExcludeAccessCode.Clear();
                nonExcludeAccessCode.Columns.Add("AccessCodeID", typeof(int));
                nonExcludeAccessCode.Columns.Add("IsAccessToAllUsers", typeof(bool));
                nonExcludeAccessCode.Columns.Add("SubSiteId", typeof(int));
                var dataRow = nonExcludeAccessCode.NewRow();
                dataRow["AccessCodeID"] = 135;
                dataRow["IsAccessToAllUsers"] = false;
                dataRow["SubSiteId"] = 1;
                nonExcludeAccessCode.Rows.Add(dataRow);
                nonExclude.Tables.Add(nonExcludeAccessCode);
                return nonExclude;
            }
        }

        /// <summary>
        /// Gets the sub site wise non exclude access code data set.
        /// </summary>
        /// <value>
        /// The sub site wise non exclude access code data set.
        /// </value>
        private static DataSet SubSiteWiseNonExcludeAccessCodeDataSet
        {
            get
            {
                var subSite = new DataSet("SubSite") { Locale = CultureInfo.InvariantCulture };
                subSite.Tables.Add(NonExcludeAccessCodeData.Tables[0].Clone());
                return subSite;
            }
        }

        /// <summary>
        /// Gets the sub site wise user deviation data set.
        /// </summary>
        /// <value>
        /// The sub site wise user deviation data set.
        /// </value>
        private static DataSet SubSiteWiseUserDeviationDataSet
        {
            get
            {
                var subSiteWiseUserDeviationDataSet = new DataSet("SubSiteWiseUserDeviationDataSet") { Locale = CultureInfo.InvariantCulture };
                subSiteWiseUserDeviationDataSet.Tables.Add(UserDeviationData.Tables[0].Clone());
                return subSiteWiseUserDeviationDataSet;
            }
        }

        /// <summary>
        /// Gets the single sub site access data set.
        /// </summary>
        /// <value>
        /// The single sub site access data set.
        /// </value>
        private static DataSet SingleSubSiteAccessDataSet
        {
            get
            {
                var singleSubSiteAccess = new DataSet("SingleSubSiteAccess ") { Locale = CultureInfo.InvariantCulture };
                singleSubSiteAccess.Tables.Add(SubSiteData.Tables[0].Clone());
                return singleSubSiteAccess;
            }
        }

        #endregion
    }
}