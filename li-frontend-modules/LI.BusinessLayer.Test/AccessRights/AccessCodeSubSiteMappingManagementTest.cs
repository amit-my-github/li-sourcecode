using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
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
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Access code sub site mapping management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AccessCodeSubSiteMappingManagementTest : TestBase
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
        /// The publisher title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPublisherTitleContractRepository;

        /// <summary>
        /// The mock application user repository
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
        private IAccessCodeSubSiteMappingManagement _target;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            InitializeTest();
            _target = new AccessCodeSubSiteMappingManagement(SubSiteCode.LegalIntelligence, _accessRightUnitOfWork, _mockSubSiteInformation.Object, _mockLogger.Object)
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
        /// Scenario: Test to get paid access code sub-site mapping details.
        /// Expectation: Returns null result.
        /// </summary>
        [TestMethod]
        public void GetPaidAccessCodeSubSiteMappingDetailsNullTest()
        {
            //Arrange
            var filterOption = AccessCodeSubSiteMappingFilterOptions.Publisher;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodeDetails(It.IsAny<string>(), It.IsAny<string>())).Returns(AccessCodeSubSiteMappingManagementTestData.EmptyAccessCodeDataSet);

            //Act
            var actual = _target.GetPaidAccessCodeSubSiteMappingDetails(AccessCodeSubSiteMappingFilterOptions.Publisher, string.Empty);

            //Assert
            Assert.IsNull(actual);
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodeSubSiteMappingData(filterOption, string.Empty), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test to get paid access code sub-site mapping details.
        /// Expectation: Returns paid access code sub-site mapping details.
        /// </summary>
        [TestMethod]
        public void GetPaidAccessCodeSubSiteMappingDetailsTest()
        {
            //Arrange
            var filterOption = AccessCodeSubSiteMappingFilterOptions.Publisher;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodeDetails(filterOption, string.Empty)).Returns(AccessCodeSubSiteMappingManagementTestData.AccessCodeDetailsDataSet);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodeSubSiteMappingData(filterOption, string.Empty)).Returns(AccessCodeSubSiteMappingManagementTestData.AccessCodeSubSiteMappingDataSet);
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(AccessCodeSubSiteMappingManagementTestData.SubSiteInformation.ToList());
            _mockPublisherRepository.Setup(x => x.GetUniqueAccessCodes()).Returns(AccessCodeSubSiteMappingManagementTestData.AccessCodes);

            //Act
            var actual = _target.GetPaidAccessCodeSubSiteMappingDetails(filterOption, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodeSubSiteMappingDetail = (List<AccessCodeSubSiteMappingDetail>)actual;
            Assert.AreEqual(1, accessCodeSubSiteMappingDetail[0].PublisherId);
            Assert.AreEqual("1", accessCodeSubSiteMappingDetail[0].PublisherName);
            var accessCodeDetails = (List<AccessCodeDetail>)accessCodeSubSiteMappingDetail[0].AccessCodeDetails;
            Assert.AreEqual(2015, accessCodeDetails[0].Id);
            Assert.AreEqual("NIBESVV_BEURSBENGEL_NE3", accessCodeDetails[0].Code);
            Assert.AreEqual("NEW", accessCodeDetails[0].Title);
            var subSites = (List<SubSiteMapper>)accessCodeDetails[0].SubSites;
            Assert.AreEqual(2, subSites[0].SubSiteId);
            Assert.AreEqual(false, subSites[0].IsMapped);
            Assert.AreEqual(3, subSites[1].SubSiteId);
            Assert.AreEqual(false, subSites[1].IsMapped);
        }

        /// <summary>
        /// Scenario: Test to get publisher name.
        /// Expectation: Returns publisher name.
        /// </summary>
        [TestMethod]
        public void GetPublisherNameForAutoCompleteTest()
        {
            //Arrange
            _mockPublisherRepository.Setup(x => x.GetPublisherNameForAutoComplete(string.Empty)).Returns(AccessCodeSubSiteMappingManagementTestData.PublisherName);

            //Act
            var actual = _target.GetPublisherNameForAutoComplete(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (Collection<string>)actual;
            Assert.AreEqual("Kluwer", publishers[0]);
            Assert.AreEqual("Reed Business", publishers[1]);
        }

        /// <summary>
        /// Scenario: Test to get display codes.
        /// Expectation: Returns display codes.
        /// </summary>
        [TestMethod]
        public void GetDisplayCodesForAutoCompleteTest()
        {
            //Arrange
            _mockPublicationTitleRepository.Setup(x => x.GetDisplayCodesForAutoComplete(string.Empty)).Returns(AccessCodeSubSiteMappingManagementTestData.DisplayCodes);

            //Act
            var actual = _target.GetDisplayCodesForAutoComplete(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (Collection<string>)actual;
            Assert.AreEqual("NJ", publishers[0]);
            Assert.AreEqual("IER", publishers[1]);
        }

        /// <summary>
        /// Scenario: Test to get access codes.
        /// Expectation: Returns access codes.
        /// </summary>
        [TestMethod]
        public void GetAccessCodeForAutoCompleteTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodeForAutoComplete(string.Empty)).Returns(AccessCodeSubSiteMappingManagementTestData.AccessCodes);

            //Act
            var actual = _target.GetAccessCodeForAutoComplete(string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            var publishers = (Collection<string>)actual;
            Assert.AreEqual("KLU_Ass", publishers[0]);
            Assert.AreEqual("KLU_ESV", publishers[1]);
        }

        /// <summary>
        /// Scenario: Test save method with empty access code subsite mapping details data .
        /// Expectation: Save method should never call repository method from business and returns no found response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveEmptyAccessCodeSubSiteMappingDetailsTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.Save(AccessCodeSubSiteMappingManagementTestData.AccessCodeSubSiteMappingRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockAccessCodeRepository.Verify(x => x.GetAccessCodeSubSiteMappingData(AccessCodeSubSiteMappingManagementTestData.AccessCodeSubSiteMappingRequest.FilterOption, AccessCodeSubSiteMappingManagementTestData.AccessCodeSubSiteMappingRequest.FilterText), Times.Never);
            _mockSiteAccessCodeMappingRepository.Verify(x => x.GetAccessCodeSubSiteMappingData(), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.GetCompanyAccessData(), Times.Never);
            _mockCompanySiteAccessRepository.Verify(x => x.GetCompanyIds(), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.GetAccessCodeDetails(1), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetAllSubSites(), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.Add(It.IsAny<List<CompanyAccess>>()), Times.Never);
            _mockCompanyAccessRepository.Verify(x => x.Delete(It.IsAny<List<CompanyAccess>>()), Times.Never);
            _mockPublisherTitleContractRepository.Verify(x => x.DeletePublicationTitleContracts(It.IsAny<List<CompanyAccess>>()), Times.Never);
            _mockUserAccessRepository.Verify(x => x.Delete(It.IsAny<List<CompanyAccess>>()), Times.Never);
            _mockPublicationTitleRepository.Verify(x => x.GetPublicationTitlesByAccessCodeIds(It.IsAny<List<int>>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetBasicInformation(It.IsAny<int>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.GetCompanyNameById(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test save method with empty access code subsite mapping details data .
        /// Expectation: Save method should call repository method from business and returns success response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAccessCodeSubSiteMappingDetailsTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodeSubSiteMappingData(It.IsAny<string>(), It.IsAny<string>())).Returns(AccessCodeSubSiteMappingManagementTestData.SaveAccessCodeSubSiteMappingDataSet);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns(AccessCodeSubSiteMappingManagementTestData.SiteAccessCodeMappings);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.Add(It.IsAny<List<SiteAccessCodeMapping>>()));
            _mockSiteAccessCodeMappingRepository.Setup(x => x.Delete(It.IsAny<List<SiteAccessCodeMapping>>()));
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessData()).Returns(AccessCodeSubSiteMappingManagementTestData.CompanyAccesses);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanyIds()).Returns(AccessCodeSubSiteMappingManagementTestData.CompanyIds);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodeDetails(It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.AccessCodesData);
            _mockCompanySiteAccessRepository.Setup(x => x.HasCompanySiteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.CompanyAccessDetails);
            _mockCompanyAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanyAccess>>()));
            _mockCompanyAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyAccess>>()));
            _mockPublisherTitleContractRepository.Setup(x => x.DeletePublicationTitleContracts(It.IsAny<List<CompanyAccess>>()));
            _mockUserAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyAccess>>()));
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesByAccessCodeIds(It.IsAny<List<int>>())).Returns(AccessCodeSubSiteMappingManagementTestData.PublicationTitlesDataSet);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccess(It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.SubSiteAccesses.ToList());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.UserBasicInformation);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(AccessCodeSubSiteMappingManagementTestData.SubSiteInformation.ToList());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(AccessCodeSubSiteMappingManagementTestData.LegalIntelligenceData);

            //Act
            var actual = _target.Save(AccessCodeSubSiteMappingManagementTestData.SaveAccessCodeSubSiteMappingRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test save method with empty access code subsite mapping details data .
        /// Expectation: Save method should call repository method from business and returns success response.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithNullAccessCodeSubSiteMappingTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodeSubSiteMappingData(It.IsAny<string>(), It.IsAny<string>())).Returns(AccessCodeSubSiteMappingManagementTestData.SaveAccessCodeSubSiteMappingDataSet);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.GetAccessCodeSubSiteMappingData()).Returns((ICollection<SiteAccessCodeMapping>)null);
            _mockSiteAccessCodeMappingRepository.Setup(x => x.Add(It.IsAny<List<SiteAccessCodeMapping>>()));
            _mockSiteAccessCodeMappingRepository.Setup(x => x.Delete(It.IsAny<List<SiteAccessCodeMapping>>()));
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessData()).Returns(AccessCodeSubSiteMappingManagementTestData.CompanyAccesses);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanyIds()).Returns(AccessCodeSubSiteMappingManagementTestData.CompanyIds);
            _mockCompanyAccessRepository.Setup(x => x.GetAccessCodeDetails(It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.AccessCodesData);
            _mockCompanySiteAccessRepository.Setup(x => x.HasCompanySiteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockCompanyAccessRepository.Setup(x => x.GetCompanyAccessDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.CompanyAccessDetails);
            _mockCompanyAccessRepository.Setup(x => x.Add(It.IsAny<List<CompanyAccess>>()));
            _mockCompanyAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyAccess>>()));
            _mockPublisherTitleContractRepository.Setup(x => x.DeletePublicationTitleContracts(It.IsAny<List<CompanyAccess>>()));
            _mockUserAccessRepository.Setup(x => x.Delete(It.IsAny<List<CompanyAccess>>()));
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesByAccessCodeIds(It.IsAny<List<int>>())).Returns(AccessCodeSubSiteMappingManagementTestData.PublicationTitlesDataSet);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccess(It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.SubSiteAccesses.ToList());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AccessCodeSubSiteMappingManagementTestData.UserBasicInformation);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test");
            _mockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(AccessCodeSubSiteMappingManagementTestData.SubSiteInformation.ToList());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(AccessCodeSubSiteMappingManagementTestData.LegalIntelligenceData);

            //Act
            var actual = _target.Save(AccessCodeSubSiteMappingManagementTestData.SaveAccessCodeSubSiteMappingRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        #endregion

    }
}
