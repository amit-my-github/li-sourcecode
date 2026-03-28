using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;
using CompanyLanguageAccess = LI.Data.Entity.CompanyLanguageAccess;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company management test class
    /// </summary>
    [TestClass]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class CompanyManagementTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyManagement _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;
        
        /// <summary>
        /// The mock company sso saml data repository
        /// </summary>
        private Mock<ICompanySsoSamlDataRepository> _mockCompanySsoSamlDataRepository;

        /// <summary>
        /// The mock customer email suffix repository
        /// </summary>
        private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

        /// <summary>
        /// The mock customer ip repository
        /// </summary>
        private Mock<ICustomerIpRepository> _mockCustomerIpRepository;

        /// <summary>
        /// The mock self service email suffix repository
        /// </summary>
        private Mock<ISelfServiceEmailSuffixRepository> _mockSelfServiceEmailSuffixRepository;

        /// <summary>
        /// The mock recently viewed company repository
        /// </summary>
        private Mock<IRecentlyViewedCompanyRepository> _mockRecentlyViewedCompanyRepository;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock homepage template awareness repository
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateAwarenessRepository;

        /// <summary>
        /// The mock homepage template dossier repository
        /// </summary>
        private Mock<IHomepageTemplateDossierRepository> _mockHomepageTemplateDossierRepository;

        /// <summary>
        /// The mock homepage template repository
        /// </summary>
        private Mock<IHomepageTemplateRepository> _mockHomepageTemplateRepository;

        /// <summary>
        /// The mock homepage template source repository
        /// </summary>
        private Mock<IHomepageTemplateSourceRepository> _mockHomepageTemplateSourceRepository;

        /// <summary>
        /// The mock share homepage template department repository
        /// </summary>
        private Mock<IShareHomepageTemplateDepartmentRepository> _mockShareHomepageTemplateDepartmentRepository;

        /// <summary>
        /// The mock share homepage template individual repository
        /// </summary>
        private Mock<IShareHomepageTemplateIndividualRepository> _mockShareHomepageTemplateIndividualRepository;

        /// <summary>
        /// The mock access rights details repository
        /// </summary>
        private Mock<IAccessRightsDetailsRepository> _mockAccessRightsDetailsRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock recent search repository
        /// </summary>
        private Mock<IRecentSearchRepository> _mockRecentSearchRepository;

        /// <summary>
        /// The mock user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The company unit of work
        /// </summary>
        private ICompanyUnitOfWork _companyUnitOfWork;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock custom filter adjustment
        /// </summary>
        private Mock<ICustomFilterAdjustment> _mockCustomFilterAdjustment;

        /// <summary>
        /// The mock self service email suffix
        /// </summary>
        private Mock<ISelfServiceEmailSuffix> _mockSelfServiceEmailSuffix;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock company logger
        /// </summary>
        private Mock<ICompanyLogger> _mockCompanyLogger;

        /// <summary>
        /// The mock feature user access repository
        /// </summary>
        private Mock<IFeatureUserAccessRepository> _mockFeatureUserAccessRepository;

        /// <summary>
        /// The mock feature role access repository
        /// </summary>
        private Mock<IFeatureRoleAccessRepository> _mockFeatureRoleAccessRepository;

        /// <summary>
        /// The mock homepage widget position repository
        /// </summary>
        private Mock<IHomepageWidgetPositionRepository> _mockHomepageWidgetPositionRepository;

        /// <summary>
        /// The mock homepage RSS feed repository
        /// </summary>
        private Mock<IHomepageRssFeedRepository> _mockHomepageRssFeedRepository;

        /// <summary>
        /// The mock homepage template RSS feed repository
        /// </summary>
        private Mock<IHomepageTemplateRssRepository> _mockHomepageTemplateRssRepository;

        /// <summary>
        /// The mock homepage bronnen repository
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

        /// <summary>
        /// The mock custom link repository
        /// </summary>
        private Mock<IHomepageCustomLinkRepository> _mockCustomLinkRepository;

        /// <summary>
        /// The mock custom link template repository
        /// </summary>
        private Mock<IHomepageTemplateCustomLinkRepository> _mockHomepageTemplateCustomLinkRepository;

        /// <summary>
        /// The mock knowhow repository
        /// </summary>
        private Mock<IKnowhowCustomerIntegrationRepository> _mockKnowhowCustomerIntegrationRepository;

        /// <summary>
        /// The mock Publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock homepage knowhow filter repository
        /// </summary>
        private Mock<IHomepageKnowhowFilterRepository> _mockHomepageKnowhowFilterRepository;

        /// <summary>
        /// The mock source access rights change repository
        /// </summary>
        private Mock<ISourceAccessRightsChangeRepository> _mockSourceAccessRightsChangeRepository;

        /// <summary>
        /// The mock customer segment repository
        /// </summary>
        private Mock<ICustomerSegmentRepository> _mockCustomerSegmentRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock homepage template widget position repository
        /// </summary>
        private Mock<IHomepageTemplateWidgetPositionRepository> _mockHomepageTemplateWidgetPositionRepository;

        /// <summary>
        /// The mock homepage library catalog repository
        /// </summary>
        private Mock<IHomepageLibraryCatalogRepository> _mockHomepageLibraryCatalogRepository;

        /// <summary>
        /// The mock company language access repository
        /// </summary>
        private Mock<ICompanyLanguageAccessRepository> _mockCompanyLanguageAccessRepository;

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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockCompanySsoSamlDataRepository = new Mock<ICompanySsoSamlDataRepository>();
            _mockCustomerEmailSuffixRepository = new Mock<ICustomerEmailSuffixRepository>();
            _mockCustomerIpRepository = new Mock<ICustomerIpRepository>();
            _mockSelfServiceEmailSuffixRepository = new Mock<ISelfServiceEmailSuffixRepository>();
            _mockRecentlyViewedCompanyRepository = new Mock<IRecentlyViewedCompanyRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockHomepageTemplateDossierRepository = new Mock<IHomepageTemplateDossierRepository>();
            _mockHomepageTemplateRepository = new Mock<IHomepageTemplateRepository>();
            _mockHomepageTemplateSourceRepository = new Mock<IHomepageTemplateSourceRepository>();
            _mockShareHomepageTemplateDepartmentRepository = new Mock<IShareHomepageTemplateDepartmentRepository>();
            _mockShareHomepageTemplateIndividualRepository = new Mock<IShareHomepageTemplateIndividualRepository>();
            _mockAccessRightsDetailsRepository = new Mock<IAccessRightsDetailsRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockRecentSearchRepository = new Mock<IRecentSearchRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockFeatureUserAccessRepository = new Mock<IFeatureUserAccessRepository>();
            _mockFeatureRoleAccessRepository = new Mock<IFeatureRoleAccessRepository>();
            _mockHomepageWidgetPositionRepository = new Mock<IHomepageWidgetPositionRepository>();
            _mockHomepageRssFeedRepository = new Mock<IHomepageRssFeedRepository>();
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockCustomLinkRepository = new Mock<IHomepageCustomLinkRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockHomepageTemplateRssRepository = new Mock<IHomepageTemplateRssRepository>();
            _mockCustomerSegmentRepository = new Mock<ICustomerSegmentRepository>();
            _mockHomepageTemplateCustomLinkRepository = new Mock<IHomepageTemplateCustomLinkRepository>();
            _mockHomepageKnowhowFilterRepository = new Mock<IHomepageKnowhowFilterRepository>();
            _mockSourceAccessRightsChangeRepository = new Mock<ISourceAccessRightsChangeRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockHomepageTemplateWidgetPositionRepository = new Mock<IHomepageTemplateWidgetPositionRepository>();
            _mockHomepageLibraryCatalogRepository = new Mock<IHomepageLibraryCatalogRepository>();
            _mockCompanyLanguageAccessRepository = new Mock<ICompanyLanguageAccessRepository>();
            _companyUnitOfWork = new CompanyUnitOfWork(_mockCompanyAccessRepository.Object, _mockCompanyRepository.Object, _mockCompanySsoSamlDataRepository.Object, _mockCustomerEmailSuffixRepository.Object, _mockRecentlyViewedCompanyRepository.Object, _mockCustomerIpRepository.Object, _mockSelfServiceEmailSuffixRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockSharedDossierRepository.Object, _mockHomepageAwarenessRepository.Object, _mockHomepageDossierRepository.Object, _mockHomepageTemplateAwarenessRepository.Object, _mockHomepageTemplateDossierRepository.Object, _mockHomepageTemplateRepository.Object, _mockHomepageTemplateSourceRepository.Object, _mockShareHomepageTemplateDepartmentRepository.Object, _mockShareHomepageTemplateIndividualRepository.Object, _mockAccessRightsDetailsRepository.Object, _mockAppUserRepository.Object, _mockRecentSearchRepository.Object, _mockUserAccessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockFeatureUserAccessRepository.Object, _mockFeatureRoleAccessRepository.Object, _mockHomepageWidgetPositionRepository.Object, _mockHomepageRssFeedRepository.Object, _mockHomepageBronnenRepository.Object, _mockCustomLinkRepository.Object, _mockPublisherRepository.Object, _mockHomepageTemplateRssRepository.Object, _mockHomepageTemplateCustomLinkRepository.Object, _mockHomepageKnowhowFilterRepository.Object, _mockSourceAccessRightsChangeRepository.Object, _mockAppUserRoleRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockCustomerSegmentRepository.Object, _mockHomepageTemplateWidgetPositionRepository.Object, _mockHomepageLibraryCatalogRepository.Object, _mockCompanyLanguageAccessRepository.Object);
            _mockCustomFilterAdjustment = new Mock<ICustomFilterAdjustment>();
            _mockSelfServiceEmailSuffix = new Mock<ISelfServiceEmailSuffix>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockCompanyLogger = new Mock<ICompanyLogger>();
            _target = new CompanyManagement(SubSiteCode.LegalIntelligence, _companyUnitOfWork, _mockCustomFilterAdjustment.Object, _mockSelfServiceEmailSuffix.Object, _mockAccessCodeCache.Object, _mockCompanyLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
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
        /// Scenario: Request to get company name by passing company id.
        /// Expectation: The GetCompanyNameById function should call GetCompanyNameById from repository and return name of company.
        /// </summary>
        [TestMethod]
        public void GetCompanyNameByIdTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(CompanyName);

            //Act
            var actual = _target.GetCompanyNameById(companyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(CompanyName, actual);
        }

        /// <summary>
        /// Scenario: Request to remove companies with RemoveCompanyRequest
        /// Expectation: The DeleteCompanies function should call methods from repositories and InsertLog from business
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteCompaniesTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var removeUserRequest = new RemoveCompanyRequest
            {
                LoggedInUserId = 1,
                CompanyIds = new List<int> { 1, 2 }
            };
            _mockCompanyRepository.Setup(x => x.DeleteCompanies(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateAwarenessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateDossierRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateSourceRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockShareHomepageTemplateDepartmentRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockShareHomepageTemplateIndividualRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateRepository.Setup(x => x.DeleteTemplateSourceByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateWidgetPositionRepository.Setup(x => x.DeleteTemplateWidgetPositionByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageTemplateRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.DeleteUsersByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockAccessRightsDetailsRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockRecentlyViewedCompanyRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>(), It.IsAny<int>())).Verifiable();
            _mockCompanyAccessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockUserAccessRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerEmailSuffixRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomerIpRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.UpdateByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCompanySsoSamlDataRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(LoggedInUserData);
            _mockCompanyRepository.SetupSequence(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test").Returns("New");
            _mockAppUserRepository.Setup(x => x.GetUserDataForRemoveCompany(It.IsAny<List<int>>())).Returns(UsersData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(2);
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(1);
            _mockCompanyLogger.Setup(x => x.LogForMultipleDeleteUser(It.IsAny<List<int>>(), It.IsAny<int>())).Verifiable();
            _mockCompanyLogger.Setup(x => x.LogForDeleteCompanies(It.IsAny<List<int>>(), It.IsAny<int>())).Verifiable();
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureCompanyAndUserAccessByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockFeatureRoleAccessRepository.Setup(x => x.DeleteFeatureRoleAccessByCompanyIds(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.DeleteWidgetPositionByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageRssFeedRepository.Setup(x => x.DeleteRssFeedsByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.DeleteBronnenByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockCustomLinkRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockSourceAccessRightsChangeRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageLibraryCatalogRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actual = _target.DeleteCompanies(removeUserRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockCompanyRepository.Verify();
            _mockHomepageAwarenessRepository.Verify();
            _mockHomepageDossierRepository.Verify();
            _mockRecentSearchRepository.Verify();
            _mockHomepageTemplateAwarenessRepository.Verify();
            _mockHomepageTemplateDossierRepository.Verify();
            _mockHomepageTemplateSourceRepository.Verify();
            _mockShareHomepageTemplateDepartmentRepository.Verify();
            _mockShareHomepageTemplateIndividualRepository.Verify();
            _mockHomepageTemplateRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockAccessRightsDetailsRepository.Verify();
            _mockRecentlyViewedCompanyRepository.Verify();
            _mockCompanyAccessRepository.Verify();
            _mockUserAccessRepository.Verify();
            _mockCustomerEmailSuffixRepository.Verify();
            _mockCustomerIpRepository.Verify();
            _mockSharedDossierRepository.Verify();
            _mockPreSelectionProfilesRepository.Verify();
            _mockCompanySsoSamlDataRepository.Verify();
            _mockSelfServiceEmailSuffixRepository.Verify();
            _mockCompanyLogger.Verify();
            _mockFeatureUserAccessRepository.Verify();
            _mockFeatureRoleAccessRepository.Verify();
            _mockHomepageWidgetPositionRepository.Verify();
            _mockHomepageRssFeedRepository.Verify();
            _mockHomepageBronnenRepository.Verify();
            _mockCustomLinkRepository.Verify();
            _mockSourceAccessRightsChangeRepository.Verify();
            _mockHomepageLibraryCatalogRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to remove companies with RemoveCompanyRequest
        /// Expectation: Returns null without delete any records.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteCompaniesNullTest()
        {
            //Act
            var actual = _target.DeleteCompanies(null);

            //Assert
            Assert.IsNull(actual);
            _mockCompanyRepository.Verify(x => x.DeleteCompanies(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageAwarenessRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageDossierRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockRecentSearchRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageTemplateAwarenessRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageTemplateDossierRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageTemplateSourceRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockShareHomepageTemplateDepartmentRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageTemplateWidgetPositionRepository.Setup(x => x.DeleteTemplateWidgetPositionByCompanyId(It.IsAny<List<int>>())).Verifiable();
            _mockShareHomepageTemplateIndividualRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageTemplateRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageTemplateRepository.Verify(x => x.DeleteTemplateSourceByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.DeleteUsersByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockAccessRightsDetailsRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockRecentlyViewedCompanyRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>(), It.IsAny<int>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockCustomerEmailSuffixRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockCustomerIpRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockSharedDossierRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockPreSelectionProfilesRepository.Verify(x => x.UpdateByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockCompanySsoSamlDataRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockSelfServiceEmailSuffix.Verify(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetBasicInformation(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetUserDataForRemoveCompany(It.IsAny<List<int>>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetUserCountByCompany(It.IsAny<int>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetFreeUserCountByCompany(It.IsAny<int>()), Times.Never);
            _mockCompanyLogger.Verify(x => x.LogForMultipleDeleteUser(It.IsAny<List<int>>(), It.IsAny<int>()), Times.Never);
            _mockCompanyLogger.Verify(x => x.LogForDeleteCompanies(It.IsAny<List<int>>(), It.IsAny<int>()), Times.Never);
            _mockFeatureUserAccessRepository.Verify(x => x.DeleteFeatureCompanyAndUserAccessByCompanyIds(It.IsAny<List<int>>()), Times.Never);
            _mockFeatureRoleAccessRepository.Verify(x => x.DeleteFeatureRoleAccessByCompanyIds(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageWidgetPositionRepository.Verify(x => x.DeleteWidgetPositionByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageRssFeedRepository.Verify(x => x.DeleteRssFeedsByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageBronnenRepository.Verify(x => x.DeleteBronnenByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockCustomLinkRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
            _mockHomepageLibraryCatalogRepository.Verify(x=>x.DeleteByCompanyId(It.IsAny<List<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Get company details data when company edit.
        /// Expectation: The GetCompanyData function should call methods from repositories and get company details data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCompanyDataTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CompanyManagementTestData.GetCustomerSegments);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(4);
            _mockSelfServiceEmailSuffix.Setup(x => x.GetEmailSuffixes(It.IsAny<int>())).Returns(CompanyManagementTestData.EmailSuffixes.ToList());
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetAll(It.IsAny<int>())).Returns(CompanyManagementTestData.RecentlyViewedCompanies.ToList());
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetLastViewedCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyManagementTestData.RecentlyViewedCompany);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.Update(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyLanguageAccesses(companyId)).Returns(CompanyManagementTestData.CompanyLanguageAccesses);

            //Act
            var actual = _target.GetCompanyData(companyId, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(companyId, actual.Id, "Id is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.Name, actual.Name, "Name is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.ConPerName, actual.PrimaryContact.Name, "Primary contact name is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.PriContPerFunction, actual.PrimaryContact.FunctionArea, "Primary function area is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.PhoneNo, actual.PrimaryContact.PhoneNo, "Primary phoneno is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.PriContPerEmailAdd, actual.PrimaryContact.EmailAddress, "Primary email address is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.Postcode, actual.PrimaryContact.Postcode, "Primary postcode is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.City, actual.PrimaryContact.City, "Primary city is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.MaxUsers, actual.MaxUsers, "Max user count is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.CustomerSegmentId, actual.CustomerSegmentId, "Customer Segment's Id is not equal");
            CollectionAssert.AreEqual(CompanyManagementTestData.GetCustomerSegments.Select(x => x.Name).ToList(), actual.CustomerSegmentsGroup.Select(x => x.Name).ToList(), "Customer segments group(s) not match.");
            CollectionAssert.AreEqual(CompanyManagementTestData.GetCustomerSegments.Select(x => x.CustomerSegmentUnitName).ToList(), actual.CustomerSegmentsGroup.Select(x => x.CustomerSegmentUnitName).ToList(), "Customer segments group(s) not match.");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanySiteAccessData.Count, actual.CompanySubSiteAccess.Count, "Subsite access count is not equal");
            Assert.AreEqual(true, actual.IsPublisher, "Publisher is not exist");
            Assert.AreEqual(10, actual.PublisherId, "Publisher id is not equal");
            Assert.AreEqual(true, actual.IsHelpdesk, "Helpdesk is not exist");
            Assert.AreEqual("test@test.com", actual.HelpdeskEmail, "Helpdesk email is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.EnableHelpDeskChat, actual.CompanyOptions.EnableHelpdeskChat, "Helpdesk chat access is not equal");
            Assert.AreEqual(CompanyManagementTestData.ExpectedCompanyData.LogVisitedDocumentAndSource, actual.CompanyOptions.LogVisitedDocumentAndSource, "Log visited document and source is not equal");
            Assert.AreEqual(CompanyManagementTestData.CompanyLanguageAccesses.Count, actual.CompanyLanguageAccesses.Count);
            Assert.AreEqual(CompanyManagementTestData.CompanyLanguageAccesses.ElementAt(0).CultureCode, actual.CompanyLanguageAccesses.ElementAt(0).CultureCode);
            Assert.AreEqual("Dutch (Netherlands) / nl-NL", actual.CompanyLanguageAccesses.ElementAt(0).Name);
            Assert.AreEqual(CompanyManagementTestData.CompanyLanguageAccesses.ElementAt(1).CultureCode, actual.CompanyLanguageAccesses.ElementAt(1).CultureCode);
            Assert.AreEqual("English (United States) / en-US", actual.CompanyLanguageAccesses.ElementAt(1).Name);
            Assert.AreEqual("test address", actual.BillingInformation.Address);
            Assert.AreEqual("test city", actual.BillingInformation.City);
            Assert.AreEqual("123", actual.BillingInformation.Postcode);
            Assert.AreEqual("user@invoice.comx", actual.BillingInformation.EmailAddress);
            _mockRecentlyViewedCompanyRepository.Verify();
        }

        /// <summary>
        /// Scenario: Delete company logo.
        /// Expectation: The DeleteCompanyLogo function should call methods from repositories and delete company logo from business.
        /// </summary>
        [TestMethod]
        public void DeleteCompanyLogoTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.DeleteCompanyLogo(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.DeleteCompanyLogo(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Activate the company.
        /// Expectation: The GetCompanyActivate function should call methods from repositories and get company details data from business and return company status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCompanyActivateTest()
        {
            //Arrange
            string expectedStatus = string.Empty;
            Data.Entity.Company expectedCompany = null;
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.ActivateCompany);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true).Callback((Data.Entity.Company company) => { expectedCompany = company; });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            // Act
            var actual = _target.Update(CompanyManagementTestData.UpdateActivateCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.CompanyStatus, "Status is not equal");
            Assert.IsNotNull(expectedCompany);
        }

        /// <summary>
        /// Scenario: Expire the company.
        /// Expectation: The GetCompanyExpired function should call methods from repositories and get company details data from business and return company status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCompanyExpiredTest()
        {
            //Arrange
            const string expectedStatus = CompanyStatus.Expired;
            Data.Entity.Company expectedCompany = null;
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.DeactivateCompany);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true).Callback((Data.Entity.Company company) => { expectedCompany = company; });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetDataByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            // Act
            var actual = _target.Update(CompanyManagementTestData.UpdateExpireCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.CompanyStatus, "Status is not equal");
            Assert.IsNotNull(expectedCompany);
        }

        /// <summary>
        /// Scenario: Update company data.
        /// Expectation: The Update function should call methods from repositories and update company data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.Company expectedCompany = null;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true).Callback((Data.Entity.Company company) => { expectedCompany = company; });
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CompanyManagementTestData.NullUserSsoDetails);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CompanyManagementTestData.GetCustomerSegments);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            Assert.IsNotNull(expectedCompany);
            Assert.AreEqual(true, expectedCompany.NotifyInternalNews);
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Update company data.
        /// Expectation: The Update function should call methods from repositories and update company data from business.
        /// </summary>
        [TestMethod]
        public void UpdateFalseTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Update company data without self service email suffix.
        /// Expectation: The Update function should call methods from repositories and update company data with delete self email suffix data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateForDeleteSelfServiceEmailSuffixTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetailForSelfServiceEmailSuffix);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Update company data with duplicate company name.
        /// Expectation: The Update function should call methods from repositories and check duplicate company name from business.
        /// </summary>
        [TestMethod]
        public void UpdateTestForDuplicateCompanyName()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Duplicate;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Update company data when Alumni type already exists.
        /// Expectation: The Update function should call methods from repositories and check alumni type is exist or not.
        /// </summary>
        [TestMethod]
        public void UpdateTestForAlumniTypeAlreadyExists()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.AlumniTypeAlreadyExists;
            _mockCompanyRepository.Setup(x => x.IsAlumniTypeExist(It.IsAny<int?>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetailWhenAlumniTypeIsExists);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Update company with max user limit reached.
        /// Expectation: The Update function should call methods from repositories and check max user limit reached from business.
        /// </summary>
        [TestMethod]
        public void UpdateTestForMaxLimitReached()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(12);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetailForSelfServiceEmailSuffix);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Add company data.
        /// Expectation: The Add function should call methods from repositories and add company data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExistForAdd(It.IsAny<string>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.GetNextCompanyId()).Returns(100);
            _mockCompanyRepository.Setup(x => x.Add(It.IsAny<Data.Entity.Company>())).Returns(101);
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanyLogger.Setup(x => x.ChangesMadeForAddCompany(It.IsAny<CompanyDetails>())).Returns("Add solr");
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>()));
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment()).Returns(CompanyManagementTestData.GetCustomerSegments);
            _mockCompanyLanguageAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanyLanguageAccess>>()));

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check duplicate company name when add new company.
        /// Expectation: The Add function should call methods from repositories and check dupluicate company name from business.
        /// </summary>
        [TestMethod]
        public void AddTestForDuplicateCompanyName()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Duplicate;
            _mockCompanyRepository.Setup(x => x.IsCompanyExistForAdd(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check company type alumni already exist when add new company.
        /// Expectation: The Add function should call methods from repositories and check company type alumni already exists.
        /// </summary>
        [TestMethod]
        public void AddTestForAlumniTypeAlreadyExists()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.AlumniTypeAlreadyExists;
            _mockCompanyRepository.Setup(x => x.IsAlumniTypeExist(It.IsAny<int?>())).Returns(true);

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailCompanyTypeAlumni);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check null self email suffix data when add new company.
        /// Expectation: The Add function should call methods from repositories and check self email suffix from business.
        /// </summary>
        [TestMethod]
        public void AddCompanyOptionValidationForSelfServiceEmailSuffixRequired()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.SelfServiceEmailSuffixRequired;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailSelfServiceEmailSuffixRequired);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check null self email suffix data when add new company.
        /// Expectation: The Add function should call methods from repositories and check self email suffix from business.
        /// </summary>
        [TestMethod]
        public void AddCompanyOptionValidationForValidSelfServiceEmailSuffix()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidDomainAddress;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailSelfServiceEmailSuffixInvalidDomain);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Add company data with existence self email suffix data.
        /// Expectation: The Add function should call methods from repositories and check existence self service email data from business.
        /// </summary>
        [TestMethod]
        public void AddTestForExistenceSelfServiceEmailSuffix()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.SelfServiceEmailSuffixExist;
            _mockCompanyRepository.Setup(x => x.IsCompanyExistForAdd(It.IsAny<string>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.GetNextCompanyId()).Returns(100);
            _mockCompanyRepository.Setup(x => x.Add(It.IsAny<Data.Entity.Company>())).Returns(101);
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check null pilot send user mails after days when add new company.
        /// Expectation: The Add function should call methods from repositories and check null pilot send user mails after days from business.
        /// </summary>
        [TestMethod]
        public void AddCompanyOptionValidationForPilotSendUserMailingRequired()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.SendUserMailingRequired;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailPilotSendUserMailingRequired);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Check invalid pilot send user mails after days when add new company.
        /// Expectation: The Add function should call methods from repositories and check invalid pilot send user mails after days from business.
        /// </summary>
        [TestMethod]
        public void AddCompanyOptionValidationForPilotSendUserMailingInvalid()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.SendUserMailingRequired;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailPilotSendUserMailingInvalid);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check helpdesk email is required when add new company.
        /// Expectation: The Add function should call methods from repositories and check helpdesk email is required from business.
        /// </summary>
        [TestMethod]
        public void AddCompanyOptionHelpdeskEmailRequired()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.HelpdeskEmailRequired;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailHelpdeskEmailRequired);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check helpdesk feedback is required when add new company.
        /// Expectation: The Add function should call methods from repositories and check helpdesk feedback is required from business.
        /// </summary>
        [TestMethod]
        public void AddCompanyOptionHelpdeskFeedbackRequired()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.HelpdeskFeedbackTextRequired;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailHelpdeskFeedbackRequired);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check contract date when add new company.
        /// Expectation: The Add function should call methods from repositories and check contract from business.
        /// </summary>
        [TestMethod]
        public void AddTestForInvalidContractDate()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidDate;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailInvalidContractDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check company sub-site access selection when add new company.
        /// Expectation: The Add function should call methods from repositories and check company sub-site access selection from business.
        /// </summary>
        [TestMethod]
        public void AddTestForCompanySubSiteSelection()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.SelectAtleastOneSubSite;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyCompanySubSiteSelection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check publisher required when add new company.
        /// Expectation: The Add function should call methods from repositories and check publisher required from business.
        /// </summary>
        [TestMethod]
        public void AddTestForPublisherRequired()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.PublisherRequired;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyPublisherRequired);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check publisher required when add new company.
        /// Expectation: The Add function should call methods from repositories and check max user count.
        /// </summary>
        [TestMethod]
        public void AddTestForInvalidMaxUser()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidMaxUser;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyInvalidMaxUsersCount);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Check max users count invalid when add new company.
        /// Expectation: The Add function should call methods from repositories and check max users count invalid from business.
        /// </summary>
        [TestMethod]
        public void AddTestForInvalidIpAddress()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidIpAddress;

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailInvalidIpAddress);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Update company for alternative user identification test.
        /// Expectation: The Add function should call methods from repositories and check for alternative user identification from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateCompanyForAlternativeIdentificationTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.UniversityCompany);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CompanyManagementTestData.UserSsoDetails);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Update comapny for email verified false test.
        /// Expectation: The Add function should call methods from repositories and check foremail verified false from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateCompanyForIsEmailVerifiedFalseTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.UniversityCompany);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CompanyManagementTestData.UserSsoDetails);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformationEmailVerifiedFalse);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Update comapny with null customer sso detail test.
        /// Expectation: The Add function should call methods from repositories and check for null customer sso detail from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateCompanyForNullCustomerSsoDetailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.UniversityCompany);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CompanyManagementTestData.NullUserSsoDetails);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformationAlternativeUserId);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Update company details if a company is sso and no control user limit is on in sso page.
        /// Expectation: If company is sso with no control user limit is on then, max user limit will not be checked in company setting page while updating details.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateForSsoWithNoUserLimitTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.Company expectedCompany = null;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true).Callback((Data.Entity.Company company) => { expectedCompany = company; });
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CompanyManagementTestData.NullUserSsoDetails);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.SkipUserLimitCheck(It.IsAny<int>())).Returns(true);
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetailWithMaxUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            Assert.IsNotNull(expectedCompany);
            Assert.AreEqual(true, expectedCompany.NotifyInternalNews);
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Shows a message that is, maximum limit is reached while updating details in company setting page.
        /// Expectation: If company is not sso then, check user limit in company setting page while updating details.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateForSsoWithUserLimitCheckTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(12);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyRepository.Setup(x => x.SkipUserLimitCheck(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetailWithMaxUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Delete add recently viewed company.
        /// Expectation: The GetCompanyData function should call methods from repositories and get company details data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateRecentlyViewedCompanyTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(4);
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSelfServiceEmailSuffix.Setup(x => x.GetEmailSuffixes(It.IsAny<int>())).Returns(CompanyManagementTestData.EmailSuffixes.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetAll(It.IsAny<int>())).Returns(CompanyManagementTestData.RecentlyViewedCompaniesMaximum.ToList());
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetLastViewedCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyManagementTestData.NullRecentlyViewedCompany);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.UpdateLastViewedCompany(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyLanguageAccesses(companyId)).Returns(CompanyManagementTestData.CompanyLanguageAccesses);

            //Act
            var actual = _target.GetCompanyData(companyId, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(companyId, actual.Id, "Id is not equal");
            _mockRecentlyViewedCompanyRepository.Verify();
        }

        /// <summary>
        /// Scenario: Delete add recently viewed company.
        /// Expectation: The GetCompanyData function should call methods from repositories and get company details data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void NullRecentlyViewedCompanyTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(4);
            _mockSelfServiceEmailSuffix.Setup(x => x.GetEmailSuffixes(It.IsAny<int>())).Returns(CompanyManagementTestData.EmailSuffixes.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetAll(It.IsAny<int>())).Returns((List<RecentlyViewedCompany>)null);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.Add(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyLanguageAccesses(companyId)).Returns(CompanyManagementTestData.CompanyLanguageAccesses);

            //Act
            var actual = _target.GetCompanyData(companyId, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(companyId, actual.Id, "Id is not equal");
            _mockRecentlyViewedCompanyRepository.Verify();
        }

        /// <summary>
        /// Scenario: Get company details data.
        /// Expectation: The GetCompanyData function returns null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetCompanyDataNullTest()
        {
            //Arrange
            const int companyId = 1;
            
            //Act
            var actual = _target.GetCompanyData(companyId, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Add recently viewed company.
        /// Expectation: The GetCompanyData function should call methods from repositories and get company details data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddRecentlyViewedCompanyTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(4);
            _mockSelfServiceEmailSuffix.Setup(x => x.GetEmailSuffixes(It.IsAny<int>())).Returns(CompanyManagementTestData.EmailSuffixes.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetAll(It.IsAny<int>())).Returns(CompanyManagementTestData.RecentlyViewedCompanies.ToList());
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetLastViewedCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyManagementTestData.NullRecentlyViewedCompany);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.Add(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyLanguageAccesses(companyId)).Returns(CompanyManagementTestData.CompanyLanguageAccesses);

            //Act
            var actual = _target.GetCompanyData(companyId, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(companyId, actual.Id, "Id is not equal");
            _mockRecentlyViewedCompanyRepository.Verify();
        }

        /// <summary>
        /// Scenario: Update recently viewed company with not reached max recently viewed company count and view from recently list company list.
        /// Expectation: The GetCompanyData function should call methods from repositories and get company details data from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateRecentlyViewedCompanyWithNotReachedMaxRecentlyViewedCompanyTest()
        {
            //Arrange
            const int companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(4);
            _mockSelfServiceEmailSuffix.Setup(x => x.GetEmailSuffixes(It.IsAny<int>())).Returns(CompanyManagementTestData.EmailSuffixes.ToList());
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetAll(It.IsAny<int>())).Returns(CompanyManagementTestData.RecentlyViewedCompaniesMaximum.ToList());
            _mockRecentlyViewedCompanyRepository.Setup(x => x.GetLastViewedCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyManagementTestData.RecentlyViewedCompany);
            _mockRecentlyViewedCompanyRepository.Setup(x => x.Update(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.GetCompanyData(companyId, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(companyId, actual.Id, "Id is not equal");
            _mockRecentlyViewedCompanyRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method to get sub site access list by company id.
        /// Expectation: Return value should not be null.
        /// </summary>
        [TestMethod]
        public void GetSubSiteAccessByCompanyIdTest()
        {
            //Arrange
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccessList);

            //Act
            var actual = _target.GetSubSiteAccessByCompanyId(526);

            //Assert
            Assert.IsNotNull(actual);
            var subSiteInformation = (List<Model.BusinessModel.SubSite.SubSiteInformation>)actual;
            Assert.AreEqual(1, subSiteInformation[0].Id);
            Assert.AreEqual("LI", subSiteInformation[0].Name);
        }

        /// <summary>
        /// Scenario: Test method to get site ids.
        /// Expectation: Return value should not be null.
        /// </summary>
        [TestMethod]
        public void GetCompanySiteAccessDataTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyDataSiteIds(It.IsAny<int>())).Returns(new List<int>(new[] { 1, 2 }));

            //Act
            var actual = _target.GetCompanyDataSiteIds(1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method that validate company which has accessrights sync authority.
        /// Expectation: Return value should not be null.
        /// </summary>
        [TestMethod]
        public void IsValidCompanyForSyncRightsTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyValidForSyncAccessRights(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsValidCompanyForSyncRights(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Update company data for enable Nps feedback campaign.
        /// Expectation: The Update function should call methods from repositories and update company data with enable Nps feedback campaign.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateForEnableNpsFeedbackCampaignTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetailForEnableNpsFeedbackCampaign);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Update company data for disable nps feedback campaign when internal company.
        /// Expectation: The Update function should call methods from repositories and update company data with disable nps feedback campaign when internal company..
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateForInternalCompanyWithEnableNpsFeedbackCampaignTest()
        {
            //Arrange
            var request = CompanyManagementTestData.UpdateCompanyDetailForEnableNpsFeedbackCampaign;
            request.CompanyOptions.IsInternalCompany = true;
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(10);
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockRecentSearchRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<List<int>>()));
            _mockAppUserRepository.Setup(x => x.UpdateValidStatusForDeactivatedUserForCompany(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.UpdateUserAutoLogOnTokenStatus(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.DeleteSelfServiceEmailSuffix(It.IsAny<List<int>>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanySiteAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyFreeAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAccessCodePublicSourceMappingCache(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsCompanyLogoExist(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyDataByCompanyId(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanyData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);
            _mockCompanyRepository.Setup(x => x.UpdateModifiedOn(It.IsAny<int>()));
            _mockCompanyLanguageAccessRepository.Setup(x => x.Update(It.IsAny<List<CompanyLanguageAccess>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyLanguageAccess>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Update(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            _mockCompanyLogger.Verify();
            _mockCompanySiteAccessRepository.Verify();
            _mockAccessCodeCache.Verify();
            _mockCompanyLanguageAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Add company data for enable Nps feedback campaign when internal company.
        /// Expectation: The Add function should call methods from repositories and enable Nps feedback campaign when internal company.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddForEnableNpsFeedbackCampaignTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExistForAdd(It.IsAny<string>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.GetNextCompanyId()).Returns(100);
            _mockCompanyRepository.Setup(x => x.Add(It.IsAny<Data.Entity.Company>())).Returns(101);
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanyLogger.Setup(x => x.ChangesMadeForAddCompany(It.IsAny<CompanyDetails>())).Returns("Add solr");
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>()));
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLanguageAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanyLanguageAccess>>()));

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetailEnableNpsFeedbackCampaign);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Add company data for disable Nps feedback campaign.
        /// Expectation: The Add function should call methods from repositories and disable Nps feedback campaign.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddForDisableNpsFeedbackCampaignTest()
        {
            //Arrange
            var request = CompanyManagementTestData.AddCompanyDetailEnableNpsFeedbackCampaign;
            request.CompanyOptions.IsInternalCompany = true;
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyRepository.Setup(x => x.IsCompanyExistForAdd(It.IsAny<string>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.GetNextCompanyId()).Returns(100);
            _mockCompanyRepository.Setup(x => x.Add(It.IsAny<Data.Entity.Company>())).Returns(101);
            _mockSelfServiceEmailSuffix.Setup(x => x.SaveSelfServiceEmailSuffix(It.IsAny<int>(), It.IsAny<List<string>>(), It.IsAny<bool>()));
            _mockSelfServiceEmailSuffix.Setup(x => x.IsExistEmailSuffixExist(It.IsAny<List<string>>(), It.IsAny<int>())).Returns(false);
            _mockCompanyLogger.Setup(x => x.ChangesMadeForAddCompany(It.IsAny<CompanyDetails>())).Returns("Add solr");
            _mockCompanyLogger.Setup(x => x.CompanyLogging(It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<CompanyDetails>(), It.IsAny<Data.Entity.Company>())).Verifiable();
            _mockCompanySiteAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanySiteAccess>>(), It.IsAny<int>()));
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(CompanyManagementTestData.UserBasicInformation);
            _mockCompanyLanguageAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanyLanguageAccess>>()));

            //Act
            var actual = _target.Add(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            _mockCompanyLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test "GetCompanyUniqueIdById" method for get company unique id by company id.
        /// Expectation: Result should not be null and get unique id.
        /// </summary>
        [TestMethod]
        public void GetCompanyUniqueIdByIdTest()
        {
            //Arrange
            var uniqueId = Guid.NewGuid().ToString();
            var companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyUniqueIdById(It.IsAny<int>())).Returns(uniqueId);

            //Act
            var actual = _target.GetCompanyUniqueIdById(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(uniqueId, actual);
        }

        /// <summary>
        /// Scenario: Test "GetCompanyUniqueIdById" method When comapny does not have unique id with respective companyid, forthat it require to create new uniquiid and update company data.
        /// Expectation: Result should not be null and get unique id.
        /// </summary>
        [TestMethod]
        public void UpdateCompanyWithNewUniqueIdTest()
        {
            //Arrange
            var compId = 1;
            string expected = null;
            _mockCompanyRepository.Setup(x => x.GetCompanyUniqueIdById(It.IsAny<int>())).Returns("");
            _mockCompanyRepository.Setup(x => x.UpdateUniqueId(It.IsAny<int>(), It.IsAny<string>())).Callback((int companyId, string uniqueId) => { expected = uniqueId; }).Verifiable();

            //Act
            var actual = _target.GetCompanyUniqueIdById(compId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
            _mockCompanyRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test "GetCompanyUniqueIdById" method When invalid company identifier.
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void GetCompanyUniqueIdByIdWithInvalidCompanyIdTest()
        {
            //Arrange
            var companyId = 0;

            //Act
            var actual = _target.GetCompanyUniqueIdById(companyId);

            //Assert
            Assert.AreEqual("", actual);
        }

        /// <summary>
        /// Scenario: Call delete method when allow access if false.
        /// Expectation: The Update function should call delete role methods if allow access is false in company data.
        /// </summary>
        [TestMethod]
        public void UpdateTestForDeletionOfRoleIfAllowAccessFalse()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRoleByCompanyId(It.IsAny<int>(), It.IsAny<ICollection<string>>()));
            _mockCompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(CompanyManagementTestData.Company);
            _mockCompanyRepository.Setup(x => x.Update(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanyLogo(It.IsAny<Data.Entity.CompanyData>()));
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessData(It.IsAny<int>())).Returns(CompanyManagementTestData.CompanySiteAccessData);

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetailForAllowAccessFalse);

            //Assert
            Assert.IsNotNull(actual);
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRoleByCompanyId(It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Exactly(1));
        }

        /// <summary>
        ///Scenario: Checks for duplicate publisher for the existing company when new company is added.
        /// Expectation: The Add function should call methods from repositories and check duplicate publisher from business.
        /// </summary>
        [TestMethod]
        public void AddTestForAlreadyExistPublisher()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.PublisherAlreadyExist;
            _mockCompanyRepository.Setup(x => x.IsPublisherExistForCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Add(CompanyManagementTestData.AddCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockCompanyLogger.Verify();

        }

        /// <summary>
        ///Scenario: Checks for duplicate publisher for the existing company when company is updated.
        /// Expectation: The Update function should call methods from repositories and check duplicate publisher from business.
        /// </summary>
        [TestMethod]
        public void UpdateTestForAlreadyExistPublisher()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.PublisherAlreadyExist;
            _mockCompanyRepository.Setup(x => x.IsPublisherExistForCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Update(CompanyManagementTestData.UpdateCompanyDetail);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        ///Scenario: This method is verifying a content api access check for specific company.
        /// Expectation: Expected response should be true.
        /// </summary>
        [TestMethod]
        public void IsContentApiAccessEnableTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsContentApiAccessEnable(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsContentApiAccessEnable(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Check sap identifier when add new company.
        /// Expectation: The Add function should call methods from repositories and check sap identifier required from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        [TestMethod]
        public void AddCompanyWithoutSapIdTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.SapIdRequired;

            //Act
            var actual = _target.Add(CompanyManagementTestData.CompanyDetailWithoutSapId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Check sap identifier when add new company.
        /// Expectation: The Add function should call methods from repositories and check sap identifier required from business.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        [TestMethod]
        public void ValidateSapIdTest()
        {
            //Act 
            var actual = _target.Add(CompanyManagementTestData.CompanyDetailWithoutSapIdForUniversityCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get helpdesk email method.
        /// Expectation: Result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetHelpdeskEmailTest()
        {
            //Arrange
            const int companyId = 832;
            _mockCompanyRepository.Setup(x => x.GetHelpdeskDetails(It.IsAny<int>())).Returns(new CompanyDTO {IsHelpdesk = true, HelpdeskEmail = "test@comx.com"});

            //Act
            var actual = _target.GetHelpdeskEmail(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("test@comx.com", actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get helpdesk email method when helpdesk option is disabled.
        /// Expectation: Result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetHelpdeskEmailWhenHelpdeskOptionIsDisabledTest()
        {
            //Arrange
            const int companyId = 832;
            _mockCompanyRepository.Setup(x => x.GetHelpdeskDetails(It.IsAny<int>())).Returns(new CompanyDTO { IsHelpdesk = false, HelpdeskEmail = "test@comx.com" });

            //Act
            var actual = _target.GetHelpdeskEmail(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method to test save billing information method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SaveBillingInformationTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetBillingInformation(It.IsAny<int>())).Returns(CompanyBillingInformation);
            _mockCompanyRepository.Setup(x => x.UpdateBillingInformation(It.IsAny<Data.Entity.Company>())).Returns(true);
            _mockCompanyLogger.Setup(x => x.ValidateBillingInformationChange(It.IsAny<Data.Entity.Company>(), It.IsAny<BillingInformation>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockCompanyLogger.Setup(x => x.LogChangesMadeInBillingInformation(It.IsAny<string>(), It.IsAny<AppUserDTO>(), It.IsAny<BillingInformation>()));

            //Act
            var actual = _target.SaveBillingInformation(BillingInformation());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockCompanyLogger.Verify(x => x.LogChangesMadeInBillingInformation(It.IsAny<string>(), It.IsAny<AppUserDTO>(), It.IsAny<BillingInformation>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        private static string CompanyName
        {
            get { return "test company"; }
        }

        /// <summary>
        /// Gets the logged in user data.
        /// </summary>
        /// <value>
        /// The logged in user data.
        /// </value>
        private static AppUserDTO LoggedInUserData
        {
            get
            {
                return new AppUserDTO { UserID = 1, FullName = "Harshad Rathod", Email = "harshad.rathod@gatewaytechnolabs.co.in", CompanyName = "test", CompID = 526 };
            }
        }

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        private static List<CompanySiteAccessDTO> CompanySiteAccessList
        {
            get
            {
                return new List<CompanySiteAccessDTO>
                {
                    new CompanySiteAccessDTO { ID = 1, SiteID =1, SiteName = "LI"},
                    new CompanySiteAccessDTO { ID = 2, SiteID =1, SiteName = "PI"}
                };
            }
        }

        /// <summary>
        /// Gets the users data.
        /// </summary>
        /// <value>
        /// The users data.
        /// </value>
        private static List<AppUserDTO> UsersData
        {
            get
            {
                return new List<AppUserDTO>
                {
                    new AppUserDTO{UserID = 1,FullName = "Harshad Rathod",Email = "harshad.rathod@gatewaytechnolabs.co.in",CompanyName = "test", CompID = 526},
                    new AppUserDTO{UserID = 2,FullName = "Harshad",Email = "harshad.rathod@gatewaytechnolabs.com",CompanyName = "test123", CompID = 1}
                };
            }
        }

        /// <summary>
        /// Customs the filters change owner.
        /// </summary>
        /// <returns>
        /// Returns custom filters
        /// </returns>
        private static List<KnowhowCustomerIntegrationDTO> CompanyData()
        {
            var data = new List<KnowhowCustomerIntegrationDTO>
                {
                    new KnowhowCustomerIntegrationDTO
                        {
                           KnowhowCustomerId = 764,
                           KnowhowLibrarySystemId = 201
                        },
                    new KnowhowCustomerIntegrationDTO
                        {
                            KnowhowCustomerId = 201,
                           KnowhowLibrarySystemId = 165
                        },
                };

            return data;
        }

        /// <summary>
        /// The company billing information.
        /// </summary>
        /// <returns>
        /// Returns company billing information
        /// </returns>
        public static CompanyDTO CompanyBillingInformation()
        {
            return new CompanyDTO
            {
                InvoiceAddress = "test address",
                InvoiceCity = "test city",
                InvoicePostCode = "123",
                InvoiceEmailAddress = "user@invoice.comx"
            };
        }

        /// <summary>
        /// The billing information.
        /// </summary>
        /// <returns>
        /// Returns billing information
        /// </returns>
        public static BillingInformation BillingInformation()
        {
            return new BillingInformation
            {
                Address = "test address",
                City = "test city",
                Postcode = "123",
                EmailAddress = "user@invoice.comx"
            };
        }

        #endregion
    }
}
