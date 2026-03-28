using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.AccessCode.Data;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessCode
{
    /// <summary>
    /// Access code provider test class
    /// </summary>
    [TestClass]
    public class AccessCodeProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessCodeProvider _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock internal knowhow access code provider
        /// </summary>
        private Mock<IInternalKnowhowAccessCodeProvider> _mockInternalKnowhowAccessCodeProvider;

        /// <summary>
        /// The mock user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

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
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockInternalKnowhowAccessCodeProvider = new Mock<IInternalKnowhowAccessCodeProvider>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _target = new AccessCodeProvider(Core.Common.Constants.SubSiteCode.LegalIntelligence, _mockAccessCodeCache.Object, new AccessCodeUnitOfWork(_mockAccessCodeRepository.Object, _mockCompanyRepository.Object, _mockUserAccessRepository.Object, _mockCompanySiteAccessRepository.Object, null, null, _mockPublicationTitleRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object), _mockSubSiteInformation.Object, _mockInternalKnowhowAccessCodeProvider.Object)
            {
                UiCultureCode = Core.Common.Constants.CultureCode.DutchNetherlands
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
        /// Scenario: Test "GetAccessCodesByUser" method when Cache not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByUserWhenCacheNotExistTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns((AccessCache) null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO {ID = 1});
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO {IsAllowInternalContent = true, EnableEnhancedInternalKnowHowAccess = true, IsAllowAccessToLibraryCatalog = true});
            _mockInternalKnowhowAccessCodeProvider.SetupSequence(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(new List<string> { "Internal_1" }).Returns((ICollection<string>)null).Returns(new List<string> { "Internal_1" });
            _mockUserAccessRepository.Setup(x => x.GetAccessCodesWithContract(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetAccessCodes());
            _mockAccessCodeCache.Setup(x => x.GetUserAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns((AccessCache)null);
            _mockUserAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(false);
            _mockUserLevelAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockAccessCodeCache.Setup(x => x.SetCompanyAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCache>()));
            _mockAccessCodeCache.Setup(x => x.SetUserAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCache>()));
            _mockAccessCodeCache.Setup(x => x.SetUserDeviationCache(It.IsAny<int>(), It.IsAny<DeviationCache>()));

            //Act
            var actual = _target.GetAccessCodesByUser(userId, companyId);

            //Assert
            Assert.AreEqual(4, actual.AccessCodes.Count);
            Assert.AreEqual("Internal_2_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("KLU_NJ_NW", actual.AccessCodes.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesByUser" method when no deviation
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesByUserWhenNoDeviationTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new AccessCache { Timestamp = DateTime.Now.AddMinutes(-30), AccessCodes = new List<string> { "KLU_CIVIEL_APPEL_NW", "KLU_NJF", "SDU_SAFETY_NW" } });
            _mockAccessCodeCache.Setup(x => x.GetUserDeviation(It.IsAny<int>())).Returns(new DeviationCache {HasDeviation = false, Timestamp = DateTime.Now.AddMinutes(-30)});

            //Act
            var actual = _target.GetAccessCodesByUser(userId, companyId);

            //Assert
            Assert.AreEqual(3, actual.AccessCodes.Count);
            Assert.AreEqual("KLU_CIVIEL_APPEL_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("KLU_NJF", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("SDU_SAFETY_NW", actual.AccessCodes.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesByUser" method when Cache expired at company level
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByUserWhenCacheExpiredAtCompanyLevelTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new AccessCache { AllowInternalContent = true, AllowAccessToLibraryCatalog = true, Timestamp = DateTime.Now.AddMinutes(-10), AccessCodes = new List<string> { "KLU_CIVIEL_APPEL_NW", "KLU_NJF", "SDU_SAFETY_NW" } });
            _mockAccessCodeCache.Setup(x => x.GetUserDeviation(It.IsAny<int>())).Returns(new DeviationCache { HasDeviation = true, Timestamp = DateTime.Now.AddMinutes(-30) });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true, EnableEnhancedInternalKnowHowAccess = false, IsAllowAccessToLibraryCatalog = true});
            _mockInternalKnowhowAccessCodeProvider.SetupSequence(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns((ICollection<string>)null).Returns((ICollection<string>)null);
            _mockUserAccessRepository.Setup(x => x.GetAccessCodesWithContract(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetAccessCodes());
            _mockAccessCodeCache.Setup(x => x.GetUserAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new AccessCache { AllowInternalContent = true, AllowAccessToLibraryCatalog = true, Timestamp = DateTime.Now.AddMinutes(-30), AccessCodes = new List<string> { "KLU_CIVIEL_APPEL_NW", "KLU_NJF", "SDU_SAFETY_NW", "SDU_TOP_NW" } });
            _mockUserAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockUserLevelAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(false);
            _mockAccessCodeCache.Setup(x => x.SetCompanyAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCache>()));
            _mockAccessCodeCache.Setup(x => x.SetUserAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCache>()));
            _mockAccessCodeCache.Setup(x => x.SetUserDeviationCache(It.IsAny<int>(), It.IsAny<DeviationCache>()));

            //Act
            var actual = _target.GetAccessCodesByUser(userId, companyId);

            //Assert
            Assert.AreEqual(3, actual.AccessCodes.Count);
            Assert.AreEqual("Internal_2_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("KLU_NJ_NW", actual.AccessCodes.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesByCompany" method when Cache not exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesByCompanyWhenCacheNotExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns((AccessCache)null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true, EnableEnhancedInternalKnowHowAccess = true, IsAllowAccessToLibraryCatalog = true});
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(new List<string> { "Internal_1" });
            _mockUserAccessRepository.Setup(x => x.GetAccessCodesWithContract(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetAccessCodes());
            _mockAccessCodeCache.Setup(x => x.SetCompanyAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCache>()));

            //Act
            var actual = _target.GetAccessCodesByCompany(companyId);

            //Assert
            Assert.AreEqual(4, actual.AccessCodes.Count);
            Assert.AreEqual("Internal_2_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("KLU_NJ_NW", actual.AccessCodes.ElementAt(2));
            Assert.AreEqual("Internal_1", actual.AccessCodes.ElementAt(3));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesByCompany" method when Cache exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAccessCodesByCompanyWhenCacheExistTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new AccessCache { AllowInternalContent = false, Timestamp = DateTime.Now.AddMinutes(-10), AccessCodes = new List<string> { "KLU_CIVIEL_APPEL_NW", "KLU_NJF", "SDU_SAFETY_NW" } });
            
            //Act
            var actual = _target.GetAccessCodesByCompany(companyId);

            //Assert
            Assert.AreEqual(3, actual.AccessCodes.Count);
            Assert.AreEqual("KLU_CIVIEL_APPEL_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("KLU_NJF", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("SDU_SAFETY_NW", actual.AccessCodes.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteAccessCodesByUser" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteAccessCodesByUserTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new AccessCache { Timestamp = DateTime.Now.AddMinutes(-30), AccessCodes = new List<string> { "KLU_CIVIEL_APPEL_NW", "KLU_NJF", "SDU_SAFETY_NW" }});
            _mockAccessCodeCache.Setup(x => x.GetUserDeviation(It.IsAny<int>())).Returns(new DeviationCache { HasDeviation = false, Timestamp = DateTime.Now.AddMinutes(-30) });

            //Act
            var actual = _target.GetAllSubSiteAccessCodesByUser(userId, companyId);

            //Assert
            Assert.AreEqual(3, actual.AccessCodes.Count);
            Assert.AreEqual("KLU_CIVIEL_APPEL_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("KLU_NJF", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("SDU_SAFETY_NW", actual.AccessCodes.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteAccessCodesByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteAccessCodesByCompanyTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new AccessCache { AllowInternalContent = false, Timestamp = DateTime.Now.AddMinutes(-10), AccessCodes = new List<string> { "KLU_CIVIEL_APPEL_NW", "KLU_NJF", "SDU_SAFETY_NW" } });

            //Act
            var actual = _target.GetAllSubSiteAccessCodesByCompany(companyId);

            //Assert
            Assert.AreEqual(3, actual.AccessCodes.Count);
            Assert.AreEqual("KLU_CIVIEL_APPEL_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("KLU_NJF", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("SDU_SAFETY_NW", actual.AccessCodes.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetFreeAccessCodes" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFreeAccessCodesTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyFreeAccessCodeCache(It.IsAny<int>())).Returns((FreeAccessCodeCache)null);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodeWithSubSite(It.IsAny<int>())).Returns(GetFreeAccessCodes());
            _mockAccessCodeCache.Setup(x => x.SetCompanyFreeAccessCodeCache(It.IsAny<int>(), It.IsAny<FreeAccessCodeCache>()));
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccess(It.IsAny<int>())).Returns(new List<string> { "LI", "TI", "PI" });

            //Act
            var actual = _target.GetFreeAccessCodes(companyId);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("_FREE_", actual.ElementAt(0));
            Assert.AreEqual("_FREE_NW_", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetFreeAccessCodes" method when free access code bot exist
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFreeAccessCodesWhenNoFreeAccessCodeTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyFreeAccessCodeCache(It.IsAny<int>())).Returns((FreeAccessCodeCache)null);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodeWithSubSite(It.IsAny<int>())).Returns((DataSet)null);
            _mockAccessCodeCache.Setup(x => x.SetCompanyFreeAccessCodeCache(It.IsAny<int>(), It.IsAny<FreeAccessCodeCache>()));
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccess(It.IsAny<int>())).Returns(new List<string> { "LI", "TI", "PI" });

            //Act
            var actual = _target.GetFreeAccessCodes(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteFreeAccessCodes" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteFreeAccessCodesTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyFreeAccessCodeCache(It.IsAny<int>())).Returns((FreeAccessCodeCache)null);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodeWithSubSite(It.IsAny<int>())).Returns(GetFreeAccessCodes());
            _mockAccessCodeCache.Setup(x => x.SetCompanyFreeAccessCodeCache(It.IsAny<int>(), It.IsAny<FreeAccessCodeCache>()));
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccess(It.IsAny<int>())).Returns(new List<string> { "LI", "TI", "PI" });

            //Act
            var actual = _target.GetAllSubSiteFreeAccessCodes(companyId);

            //Assert
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("_FREE_", actual.ElementAt(0));
            Assert.AreEqual("_FREE_NW_", actual.ElementAt(1));
            Assert.AreEqual("BJU_ARBAC_NW", actual.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "GetExcludedAccessCodesByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetExcludedAccessCodesByCompanyTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyExcludedAccessCodeCache(It.IsAny<int>(), It.IsAny<string>())).Returns((ExcludedAccessCodeCache)null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyAccessRepository.Setup(x => x.GetExcludedAccessCodes(It.IsAny<int>(), It.IsAny<int?>())).Returns(GetExcludedAccessCodes());
            _mockAccessCodeCache.Setup(x => x.SetCompanyExcludedAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<ExcludedAccessCodeCache>()));

            //Act
            var actual = _target.GetExcludedAccessCodesByCompany(companyId);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("AB_BC_CD_DE_1", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetAllSubSiteExcludedAccessCodesByCompany" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetAllSubSiteExcludedAccessCodesByCompanyTest()
        {
            //Arrange
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyExcludedAccessCodeCache(It.IsAny<int>(), It.IsAny<string>())).Returns((ExcludedAccessCodeCache)null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyAccessRepository.Setup(x => x.GetExcludedAccessCodes(It.IsAny<int>(), It.IsAny<int?>())).Returns(GetExcludedAccessCodes());
            _mockAccessCodeCache.Setup(x => x.SetCompanyExcludedAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<ExcludedAccessCodeCache>()));

            //Act
            var actual = _target.GetAllSubSiteExcludedAccessCodesByCompany(companyId);

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("AB_BC_CD_DE_1", actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetInternalContentAccessCode" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetInternalContentAccessCodeTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = Core.Common.Constants.SubSiteCode.LegalIntelligence;

            //Act
            var actual = AccessCodeProvider.GetInternalContentAccessCode(companyId, subSiteCode);

            //Assert
            Assert.AreEqual("Internal_2_NW", actual);
        }

        /// <summary>
        /// Scenario: Test "GetInternalContentAccessCode" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLibraryCatalogAccessCodeTest()
        {
            //Arrange
            const int companyId = 2;
            const string subSiteCode = Core.Common.Constants.SubSiteCode.LegalIntelligence;

            //Act
            var actual = AccessCodeProvider.GetLibraryCatalogAccessCode(companyId, subSiteCode);

            //Assert
            Assert.AreEqual("LICATALOG_2_NW", actual);
        }

        /// <summary>
        /// Scenario: Test "GetExcludedSources" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetExcludedSourcesTest()
        {
            //Arrange
            _mockPublicationTitleRepository.Setup(x => x.GetExcludedSourcesId()).Returns(GetExcludedSourcesId());

            //Act
            var actual = _target.GetExcludedSourcesId();

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(1422, actual.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetDossierNotePublicAccessCode" method
        /// Expectation: Result should be DOSSIER_NOTE_220_PUBLIC. 
        ///</summary>
        [TestMethod]
        public void GetDossierNotePublicAccessCodeTest()
        {
            //Arrange
            const int dossierId = 220;
            const string expected = "DOSSIER_NOTE_220_PUBLIC";

            //Act
            var actual = _target.GetDossierNotePublicAccessCode(dossierId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetDossierNotePrivateAccessCode" method
        /// Expectation: Result should be DOSSIER_NOTE_220_1109. 
        ///</summary>
        [TestMethod]
        public void GetDossierNotePrivateAccessCodeTest()
        {
            //Arrange
            const int dossierId = 220;
            const int userId = 1109;
            const string expected = "DOSSIER_NOTE_220_1109";

            //Act
            var actual = _target.GetDossierNotePrivateAccessCode(dossierId, userId);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetDossierNoteAccessCodes" method
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetDossierNoteAccessCodesTest()
        {
            //Arrange
            const int dossierId = 220;
            const int userId = 1109;

            //Act
            var actual = _target.GetDossierNoteAccessCodes(dossierId, userId);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("DOSSIER_NOTE_220_PUBLIC", actual.ElementAt(0));
            Assert.AreEqual("DOSSIER_NOTE_220_1109", actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetAccessCodesByUser" method when user level access
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByUserWhenUserLevelAccessExistTest()
        {
            //Arrange
            const int userId = 11109;
            const int companyId = 2;
            _mockAccessCodeCache.Setup(x => x.GetCompanyAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns((AccessCache)null);
            _mockAccessCodeCache.Setup(x => x.GetUserDeviation(It.IsAny<int>())).Returns((DeviationCache)null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true, EnableEnhancedInternalKnowHowAccess = false, IsAllowAccessToLibraryCatalog = true });
            _mockUserAccessRepository.SetupSequence(x => x.GetAccessCodesWithContract(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(GetAccessCodes()).Returns(GetAccessCodes());
            _mockAccessCodeCache.Setup(x => x.GetUserAccessCode(It.IsAny<int>(), It.IsAny<string>())).Returns((AccessCache)null);
            _mockUserAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(false);
            _mockUserLevelAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockAccessCodeCache.Setup(x => x.SetCompanyAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCache>()));
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUserId(It.IsAny<int>(), It.IsAny<int?>())).Returns(GetUserLevelAccessCodes());
            _mockAccessCodeCache.Setup(x => x.SetUserAccessCodeCache(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<AccessCache>()));
            _mockAccessCodeCache.Setup(x => x.SetUserDeviationCache(It.IsAny<int>(), It.IsAny<DeviationCache>()));

            //Act
            var actual = _target.GetAccessCodesByUser(userId, companyId);

            //Assert
            Assert.AreEqual(4, actual.AccessCodes.Count);
            Assert.AreEqual("Internal_2_NW", actual.AccessCodes.ElementAt(0));
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCodes.ElementAt(1));
            Assert.AreEqual("KLU_NJ_NW", actual.AccessCodes.ElementAt(2));
            Assert.AreEqual("KLU_NJF_NW", actual.AccessCodes.ElementAt(3));
        }

        /// <summary>
        /// Scenario: Test "GetUserDeviation" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetUserDeviationTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 1111;
            _mockAccessCodeCache.Setup(x => x.GetUserDeviation(It.IsAny<int>())).Returns((DeviationCache)null);
            _mockCompanyRepository.Setup(x => x.GetAccessCodeRelatedSettings(It.IsAny<int>())).Returns(new CompanyDTO { IsAllowInternalContent = true, EnableEnhancedInternalKnowHowAccess = true, IsAllowAccessToLibraryCatalog = true });
            _mockUserAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockUserLevelAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockAccessCodeCache.Setup(x => x.SetUserDeviationCache(It.IsAny<int>(), It.IsAny<DeviationCache>()));
            _mockInternalKnowhowAccessCodeProvider.Setup(x => x.GetAccessCodes(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<bool>())).Returns(new List<string> { "Internal_1" });

            //Act
            var actual = _target.GetUserDeviation(userId, companyId, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.HasDeviation);
        }

        /// <summary>
        /// Scenario: Test "GetUserDeviation" method when no deviation
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetUserDeviationWhenNoDeviationTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 1111;
            _mockAccessCodeCache.Setup(x => x.GetUserDeviation(It.IsAny<int>())).Returns((DeviationCache)null);
            _mockUserAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(false);
            _mockUserLevelAccessRepository.Setup(x => x.HasDeviationForUser(It.IsAny<int>(), It.IsAny<int?>())).Returns(false);
            _mockAccessCodeCache.Setup(x => x.SetUserDeviationCache(It.IsAny<int>(), It.IsAny<DeviationCache>()));

            //Act
            var actual = _target.GetUserDeviation(userId, companyId, false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.HasDeviation);
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>
        /// Returns access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetAccessCodes()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AccessCode", typeof(string));
            var row = table.NewRow();
            row["AccessCode"] = "KLU_NJ_NW";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>
        /// Returns access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetUserLevelAccessCodes()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AccessCode", typeof(string));
            var row = table.NewRow();
            row["AccessCode"] = "KLU_NJ_NW";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "KLU_NJF_NW";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the free access codes.
        /// </summary>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetFreeAccessCodes()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AccessCode", typeof(string));
            table.Columns.Add("Code", typeof(string));
            var row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["Code"] = "LI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["Code"] = "TI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["Code"] = "PI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_NW_";
            row["Code"] = "LI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "BJU_ARBAC_NW";
            row["Code"] = "TI";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the excluded access codes.
        /// </summary>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetExcludedAccessCodes()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AccessCode", typeof(string));
            var row = table.NewRow();
            row["AccessCode"] = "AB_BC_CD_DE_1";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the excluded sources.
        /// </summary>
        /// <returns>
        /// Returns excluded sources
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetExcludedSourcesId()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("SourceId", typeof(int));
            var row = table.NewRow();
            row["SourceId"] = 1422;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        #endregion
    }
}
