using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Library;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.AccessRights;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using LibraryCollectionAccess = LI.Model.BusinessModel.AccessRights.LibraryCollectionAccess;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Library Book Collection Access Manager Test Class
    /// </summary>
    [TestClass]
    public class LibraryBookCollectionAccessManagerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock library collection access repository
        /// </summary>
        private Mock<ILibraryCollectionAccessRepository> _mockLibraryCollectionAccessRepository;

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookCollectionAccessManager _target;

        /// <summary>
        /// The mock library access rights manager
        /// </summary>
        private Mock<ILibraryAccessRightsManager> _mockLibraryAccessRightsManager;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock book reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockBookReadingLockRepository;

        /// <summary>
        /// The mock library book collection access unit of work
        /// </summary>
        private ILibraryBookCollectionAccessUnitOfWork _libraryBookCollectionAccessUnitOfWork;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockLibraryCollectionAccessRepository = new Mock<ILibraryCollectionAccessRepository>();
            _mockLibraryAccessRightsManager = new Mock<ILibraryAccessRightsManager>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _libraryBookCollectionAccessUnitOfWork = new LibraryBookCollectionAccessUnitOfWork(_mockCompanyAccessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockLibraryCollectionAccessRepository.Object, _mockPublicationTitlesRepository.Object, _mockBookPurchaseRepository.Object, _mockBookLicenseRepository.Object, _mockBookReadingLockRepository.Object);
            InitializeTest();
            _target = new LibraryBookCollectionAccessManager(subSiteCode, MockSolrSearcher.Object, _mockLibraryAccessRightsManager.Object, _libraryBookCollectionAccessUnitOfWork)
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
        /// Scenario: The test method is verifying an adding access of collection access for specified company.
        /// Expectation: Expected response result should contain success status and save access collection items.
        ///</summary>
        [TestMethod]
        public void LibraryBookCollectionAddAccessTest()
        {
            //Arrange
            Data.Entity.LibraryCollectionAccess expectedSaveCollectionRequest = null;
            SaveCompanyAccessRightRequest expectedSaveRequest = null;
            ICollection<string> expectedAccessCodes = null;
            var request = new LibraryBookCollectionAccessSaveRequest
            {
                CompanyId = 1,
                LogOnUserId = 1,
                Publisher = "Kluwer"
            };
            _mockLibraryCollectionAccessRepository.Setup(x => x.Save(It.IsAny<Data.Entity.LibraryCollectionAccess>())).Callback((Data.Entity.LibraryCollectionAccess collectionAccess) => { expectedSaveCollectionRequest = collectionAccess; }).Verifiable();
            request.LibraryCollectionsAccess.AddRange(new List<LibraryCollectionAccess>
            {
                new LibraryCollectionAccess {PublicationTitleId = 1, SiteId = 1, License = 100}
            });
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySubSiteAccess);
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetLibraryBookCollectionAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new List<LibraryCollectionAccessDTO>());
            _mockLibraryCollectionAccessRepository.Setup(x => x.Save(It.IsAny<Data.Entity.LibraryCollectionAccess>())).Callback((Data.Entity.LibraryCollectionAccess collectionAccess) => { expectedSaveCollectionRequest = collectionAccess; }).Verifiable();
            _mockPublicationTitlesRepository.Setup(x => x.GetLibraryCollectionPublicationTitlesById(It.IsAny<int>())).Returns(new PublicationTitleDTO { AccessCode = "DIGIBIEBCOLL_KLUWER_K_A", PublisherName = "Kluwer" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookCollectionAccess).Returns(LibraryBookCollectionDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedLibraryBookAccessCodesByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes(It.IsAny<List<string>>())).Callback((ICollection<string> accessCodes) => { expectedAccessCodes = accessCodes; }).Returns(LibraryAccessCodes);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Callback((SaveCompanyAccessRightRequest actualRequest) => { expectedSaveRequest = actualRequest; });

            //Act
            var actual = _target.SaveLibraryBookCollectionAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockLibraryCollectionAccessRepository.Verify(x => x.Save(It.IsAny<Data.Entity.LibraryCollectionAccess>()), Times.Once);
            Assert.AreEqual(6, expectedAccessCodes.Count, "Access code count should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", expectedAccessCodes.ElementAt(0), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150567", expectedAccessCodes.ElementAt(1), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150995", expectedAccessCodes.ElementAt(2), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150997", expectedAccessCodes.ElementAt(3), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150992", expectedAccessCodes.ElementAt(4), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150991", expectedAccessCodes.ElementAt(5), "Access code should be same");
            Assert.IsNotNull(expectedSaveCollectionRequest, "Should not be null");
            Assert.AreEqual(1, expectedSaveCollectionRequest.PublicationTitleId, "Publication title identifier should be same");
            Assert.AreEqual(100, expectedSaveCollectionRequest.License, "License value should be same");
            Assert.AreEqual(1, expectedSaveCollectionRequest.SiteId, "SubSite Id should be same");
            Assert.IsNotNull(expectedSaveRequest);
            Assert.AreEqual(6, expectedSaveRequest.AccessCodes.Count, "Expected count should be same");
            Assert.AreEqual(6, expectedSaveRequest.BookLicenses.Count, "Expected count should be same");
            Assert.AreEqual(6, expectedSaveRequest.BookAccess.Count, "Expected count should be same");
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: The test method is verifying an adding access of collection access for specified company.
        /// Expectation: Expected response result should contain success status and save access collection items.
        ///</summary>
        [TestMethod]
        public void LibraryBookCollectionExtendedTest()
        {
            //Arrange
            Data.Entity.LibraryCollectionAccess expectedSaveCollectionRequest = null;
            SaveCompanyAccessRightRequest expectedSaveRequest = null;
            ICollection<string> expectedAccessCodes = null;
            var request = new LibraryBookCollectionAccessSaveRequest
            {
                CompanyId = 1,
                LogOnUserId = 1,
                Publisher = "Kluwer"
            };
            _mockLibraryCollectionAccessRepository.Setup(x => x.Save(It.IsAny<Data.Entity.LibraryCollectionAccess>())).Callback((Data.Entity.LibraryCollectionAccess collectionAccess) => { expectedSaveCollectionRequest = collectionAccess; }).Verifiable();
            request.LibraryCollectionsAccess.AddRange(new List<LibraryCollectionAccess>
            {
                new LibraryCollectionAccess {PublicationTitleId = 1, SiteId = 1, License = 100,IsExtendLicense=true}
            });
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySubSiteAccess);
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetLibraryBookCollectionAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new List<LibraryCollectionAccessDTO>());
            _mockLibraryCollectionAccessRepository.Setup(x => x.Save(It.IsAny<Data.Entity.LibraryCollectionAccess>())).Callback((Data.Entity.LibraryCollectionAccess collectionAccess) => { expectedSaveCollectionRequest = collectionAccess; }).Verifiable();
            _mockPublicationTitlesRepository.Setup(x => x.GetLibraryCollectionPublicationTitlesById(It.IsAny<int>())).Returns(new PublicationTitleDTO { AccessCode = "DIGIBIEBCOLL_KLUWER_K_A", PublisherName = "Kluwer" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookCollectionAccess).Returns(LibraryBookCollectionDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedLibraryBookAccessCodesByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes(It.IsAny<List<string>>())).Callback((ICollection<string> accessCodes) => { expectedAccessCodes = accessCodes; }).Returns(LibraryAccessCodes);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Callback((SaveCompanyAccessRightRequest actualRequest) => { expectedSaveRequest = actualRequest; });
            _mockLibraryCollectionAccessRepository.Setup(x => x.UpdateSubSiteLicense(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SaveLibraryBookCollectionAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockLibraryCollectionAccessRepository.Verify(x => x.Save(It.IsAny<Data.Entity.LibraryCollectionAccess>()), Times.Once);
            Assert.AreEqual(6, expectedAccessCodes.Count, "Access code count should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", expectedAccessCodes.ElementAt(0), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150567", expectedAccessCodes.ElementAt(1), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150995", expectedAccessCodes.ElementAt(2), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150997", expectedAccessCodes.ElementAt(3), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150992", expectedAccessCodes.ElementAt(4), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150991", expectedAccessCodes.ElementAt(5), "Access code should be same");
            Assert.IsNotNull(expectedSaveCollectionRequest, "Should not be null");
            Assert.AreEqual(1, expectedSaveCollectionRequest.PublicationTitleId, "Publication title identifier should be same");
            Assert.AreEqual(100, expectedSaveCollectionRequest.License, "License value should be same");
            Assert.AreEqual(1, expectedSaveCollectionRequest.SiteId, "SubSite Id should be same");
            Assert.IsNotNull(expectedSaveRequest);
            Assert.AreEqual(6, expectedSaveRequest.AccessCodes.Count, "Expected count should be same");
            Assert.AreEqual(6, expectedSaveRequest.BookLicenses.Count, "Expected count should be same");
            Assert.AreEqual(6, expectedSaveRequest.BookAccess.Count, "Expected count should be same");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLibraryCollectionAccessRepository.Verify(x => x.UpdateSubSiteLicense(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }


        /// <summary>
        /// Scenario: The test method is verifying an updation of collection access for specified company.
        /// Expectation: Expected response result should contain success status.
        ///</summary>
        [TestMethod]
        public void LibraryBookCollectionUpdateAccessTest()
        {
            //Arrange
            ICollection<string> expectedAccessCodes = null;
            SaveCompanyAccessRightRequest expectedSaveRequest = null;
            var request = new LibraryBookCollectionAccessSaveRequest
            {
                CompanyId = 1,
                LogOnUserId = 1,
                Publisher = "Kluwer"
            };
            request.LibraryCollectionsAccess.AddRange(new List<LibraryCollectionAccess>
            {
                new LibraryCollectionAccess {PublicationTitleId = 1, SiteId = 1, License = 200}
            });
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySubSiteAccess);
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetLibraryBookCollectionAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new List<LibraryCollectionAccessDTO>
            {
                new LibraryCollectionAccessDTO
                {
                    PublicationTitleId = 1, SiteId = 1, License = 100
                }
            });
            _mockPublicationTitlesRepository.Setup(x => x.GetLibraryCollectionPublicationTitlesById(It.IsAny<int>())).Returns(new PublicationTitleDTO { AccessCode = "DIGIBIEBCOLL_KLUWER_K_A", PublisherName = "Kluwer" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookCollectionAccess).Returns(LibraryBookCollectionDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedLibraryBookAccessCodesByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "DIGIBIEB_9789013150568" });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes(It.IsAny<List<string>>())).Callback((ICollection<string> accessCodes) => { expectedAccessCodes = accessCodes; }).Returns(LibraryAccessCodes);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Callback((SaveCompanyAccessRightRequest actualRequest) => { expectedSaveRequest = actualRequest; });

            //Act
            var actual = _target.SaveLibraryBookCollectionAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, expectedAccessCodes.Count, "Access code count should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", expectedAccessCodes.ElementAt(0), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150567", expectedAccessCodes.ElementAt(1), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150995", expectedAccessCodes.ElementAt(2), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150997", expectedAccessCodes.ElementAt(3), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150992", expectedAccessCodes.ElementAt(4), "Access code should be same");
            Assert.AreEqual("DIGIBIEB_9789013150991", expectedAccessCodes.ElementAt(5), "Access code should be same");
            Assert.AreEqual(6, expectedSaveRequest.AccessCodes.Count, "Expected count should be same");
            Assert.AreEqual(6, expectedSaveRequest.BookLicenses.Count, "Expected count should be same");
            Assert.AreEqual(6, expectedSaveRequest.BookAccess.Count, "Expected count should be same");
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: The test method is verifying a removal of collection access for specified company.
        /// Expectation: Expected response result should contain success status and update access collection items.
        ///</summary>
        [TestMethod]
        public void RemoveLibraryBookCollectionAccessTest()
        {
            //Arrange
            var request = new LibraryBookCollectionAccessSaveRequest
            {
                CompanyId = 1,
                LogOnUserId = 1,
                Publisher = "Kluwer"
            };
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySubSiteAccess);
            _mockLibraryCollectionAccessRepository.SetupSequence(x => x.GetLibraryBookCollectionAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new List<LibraryCollectionAccessDTO>
            {
                new LibraryCollectionAccessDTO
                {
                    PublicationTitleId = 1, SiteId = 1, License = 100
                }

            }).Returns(new List<LibraryCollectionAccessDTO>
            {
                new LibraryCollectionAccessDTO
                {
                    PublicationTitleId = 1, SiteId = 2, License = 100
                }

            }).Returns(new List<LibraryCollectionAccessDTO>());
            _mockPublicationTitlesRepository.Setup(x => x.GetLibraryCollectionPublicationTitlesById(It.IsAny<int>())).Returns(new PublicationTitleDTO { AccessCode = "DIGIBIEBCOLL_KLUWER_K_A", PublisherName = "Kluwer" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookCollectionAccess).Returns(LibraryBookCollectionDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedLibraryBookAccessCodesByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes(It.IsAny<List<string>>())).Returns(LibraryAccessCodes);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Verifiable();
            _mockLibraryCollectionAccessRepository.Setup(x => x.Remove(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Verifiable();
            _mockLibraryCollectionAccessRepository.SetupSequence(x => x.GetLibraryBookCollectionPublicationTitleIds(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new List<int> { 1 }).Returns(new List<int> { 1 });
            _mockPublicationTitlesRepository.Setup(x => x.GetLibraryCollectionPublicationTitles(It.IsAny<ICollection<int>>())).Returns(new List<PublicationTitleDTO> { new PublicationTitleDTO { PublisherName = "Kluwer", AccessCode = "DIGIBIEBCOLL_KLUWER_K_A" } });
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesBySubSite(It.IsAny<int>(), It.IsAny<int>())).Returns(GetAssignedLibraryBookCompanyAccess());
            _mockLibraryAccessRightsManager.Setup(x => x.RemoveLibraryBookAccess(It.IsAny<ICollection<CompanyAccessCode>>(), It.IsAny<SaveCompanyAccessRightRequest>(), It.IsAny<CompanySiteAccessDTO>())).Returns(AccessRightResponseStatus.Success);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode> { new Data.Entity.AccessCode { AccessCode1 = "DIGIBIEB_9789013150996" } });
            
            //Act
            var actual = _target.SaveLibraryBookCollectionAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLibraryCollectionAccessRepository.Verify(x => x.Remove(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Exactly(2));
            _mockLibraryAccessRightsManager.Verify(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>()), Times.Once);
            _mockBookPurchaseRepository.Verify(x => x.SaveBook(It.Is<BookPurchase>(p => p.Remarks == DigibiebAccessCodeActionType.Remove)), Times.Exactly(6));
            _mockBookLicenseRepository.Verify(x => x.RemoveLicense(It.IsAny<int>(), It.IsAny<ICollection<int?>>()), Times.Exactly(1));
            _mockBookReadingLockRepository.Verify(x => x.DeleteBookUserLockBySources(It.IsAny<ICollection<int?>>(), It.IsAny<int>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: The test method is verifying an adding access of collection access for specified company.
        /// Expectation: Expected response result should contain success status.
        ///</summary>
        [TestMethod]
        public void LibraryBookCollectionAccessTest()
        {
            //Arrange
            SaveCompanyAccessRightRequest expectedSaveRequest = null;
            var request = new LibraryBookCollectionAccessSaveRequest
            {
                CompanyId = 1,
                LogOnUserId = 1,
                Publisher = "Kluwer"
            };
            request.LibraryCollectionsAccess.AddRange(new List<LibraryCollectionAccess>
            {
                new LibraryCollectionAccess {PublicationTitleId = 1, SiteId = 1, License = 100},
                new LibraryCollectionAccess {PublicationTitleId = 2, SiteId = 1, License = 100},
                new LibraryCollectionAccess {PublicationTitleId = 3, SiteId = 1, License = 100}
            });
            _mockLibraryCollectionAccessRepository.Setup(x => x.GetLibraryBookCollectionAccess(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new List<LibraryCollectionAccessDTO>
            {
                new LibraryCollectionAccessDTO
                {
                    PublicationTitleId = 1, SiteId = 1, License = 100
                },
                new LibraryCollectionAccessDTO
                {
                    PublicationTitleId = 2, SiteId = 1, License = 150
                },
                new LibraryCollectionAccessDTO
                {
                    PublicationTitleId = 4, SiteId = 1, License = 150
                }
            });
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(new List<CompanySiteAccessDTO>
                {new CompanySiteAccessDTO {ID = 1, SiteID = 1, SiteName = "LI"}});
            _mockPublicationTitlesRepository.Setup(x => x.GetLibraryCollectionPublicationTitlesById(It.IsAny<int>())).Returns(new PublicationTitleDTO { AccessCode = "DIGIBIEBCOLL_KLUWER_K_A", PublisherName = "Kluwer" });
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookCollectionAccess).Returns(GetLibraryBookCollectionDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedLibraryBookAccessCodesByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "DIGIBIEB_9789013150568", "DIGIBIEB_9789013150567", "DIGIBIEB_9789013150995" });
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes(It.IsAny<List<string>>())).Returns(LibraryBookAccessCodes);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>()));
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Callback((SaveCompanyAccessRightRequest actualRequest) => { expectedSaveRequest = actualRequest; });

            //Act
            var actual = _target.SaveLibraryBookCollectionAccess(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(3, expectedSaveRequest.AccessCodes.Count, "Expected count should be same");
            Assert.AreEqual(3, expectedSaveRequest.BookLicenses.Count, "Expected count should be same");
            Assert.AreEqual(3, expectedSaveRequest.BookAccess.Count, "Expected count should be same");
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library access codes.
        /// </summary>
        /// <value>
        /// The library access codes.
        /// </value>
        private static ICollection<Data.Entity.AccessCode> LibraryAccessCodes =>
            new List<Data.Entity.AccessCode>
            {
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150568", AccessCodeID = 1},
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150567", AccessCodeID = 2},
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3},
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 4},
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150992", AccessCodeID = 5},
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150997", AccessCodeID = 6}
            };

        /// <summary>
        /// Gets the library book access codes.
        /// </summary>
        /// <value>
        /// The library book access codes.
        /// </value>
        private static ICollection<Data.Entity.AccessCode> LibraryBookAccessCodes =>
            new List<Data.Entity.AccessCode>
            {
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 4},
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150992", AccessCodeID = 5},
                new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150997", AccessCodeID = 6}
            };

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <value>
        /// The library book collection access.
        /// </value>
        private static SolrResult LibraryBookCollectionAccess => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        SearchIndex.AccessCode,
                        new JsonFacet
                        {
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Value = "DIGIBIEB_9789013150568", Count = 1
                                },
                                new JsonFacetBucket
                                {
                                    Value = "DIGIBIEB_9789013150567", Count = 1
                                },
                                new JsonFacetBucket
                                {
                                    Value = "DIGIBIEB_9789013150995", Count = 1
                                },
                                new JsonFacetBucket
                                {
                                    Value = "DIGIBIEB_9789013150997", Count = 1
                                },
                                new JsonFacetBucket
                                {
                                    Value = "DIGIBIEB_9789013150992", Count = 1
                                },
                                new JsonFacetBucket
                                {
                                    Value = "DIGIBIEB_9789013150991", Count = 1
                                }
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the assigned library book company access.
        /// </summary>
        /// <returns>
        /// Returns assigned library book access to company
        /// </returns>
        private static ICollection<AccessCodesDTO> GetAssignedLibraryBookCompanyAccess()
        {
            return new List<AccessCodesDTO>
            {
                new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9789013150568" },
                new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9789013150567" },
                new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9789013150995" },
                new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9789013150997" },
                new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9789013150992" },
                new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9789013150991" },
                new AccessCodesDTO { AccessCode1 = "DIGIBIEB_9789013150996" }
            };
        }

        /// <summary>
        /// Gets the library book collection documents.
        /// </summary>
        /// <value>
        /// The library book collection documents.
        /// </value>
        private static SolrResult LibraryBookCollectionDocuments =>
            new SolrResult
            {
                NumberFound = 6,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_A", "DIGIBIEB_9789013150568"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"De ruïne van een paradigma: de konfliktregel - druk: 1 - 1976"}),
                            new DocumentField(SearchIndex.SourceId, 12345),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_A", "DIGIBIEB_9789013150567"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"Dépeçage: een rechtsbegrip dat in het internationaal privaatrecht misstaat? - druk: 1 - 1994"}),
                            new DocumentField(SearchIndex.SourceId, 12346),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_B", "DIGIBIEB_9789013150995"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"Europese coördinatie van aanvullende pensioenen - druk: 1 - 1999"}),
                            new DocumentField(SearchIndex.SourceId, 12347),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150991"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"De zwoegers uit het vooronder: over ambtelijke taakuitoefening, ministeriële verantwoordelijkheid en parlementaire controle - druk: 1 - 2001"}),
                            new DocumentField(SearchIndex.SourceId, 12348),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150992"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"Is het wenselijk de huidige positie van bedrijfsverenigingen en werknemers, financiers en leveranciers en de fiscus bij surséanc... - druk: 1 - 1986"}),
                            new DocumentField(SearchIndex.SourceId, 12349),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150997"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"'Koude uitsluiting: materiële problemen en onbillijkheden na scheiding van in koude uitsluiting gehuwde echtgenoten en na scheid... - druk: 1 - 2011"}),
                            new DocumentField(SearchIndex.SourceId, 12350),
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the library book collection documents.
        /// </summary>
        /// <value>
        /// The library book collection documents.
        /// </value>
        private static SolrResult GetLibraryBookCollectionDocuments =>
            new SolrResult
            {
                NumberFound = 3,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150991"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"De zwoegers uit het vooronder: over ambtelijke taakuitoefening, ministeriële verantwoordelijkheid en parlementaire controle - druk: 1 - 2001"}),
                            new DocumentField(SearchIndex.SourceId, 12348),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150992"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"Is het wenselijk de huidige positie van bedrijfsverenigingen en werknemers, financiers en leveranciers en de fiscus bij surséanc... - druk: 1 - 1986"}),
                            new DocumentField(SearchIndex.SourceId, 12349),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150997"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.Source, new[] {"'Koude uitsluiting: materiële problemen en onbillijkheden na scheiding van in koude uitsluiting gehuwde echtgenoten en na scheid... - druk: 1 - 2011"}),
                            new DocumentField(SearchIndex.SourceId, 12350),
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the company sub site access.
        /// </summary>
        /// <value>
        /// The company sub site access.
        /// </value>
        private static ICollection<CompanySiteAccessDTO> CompanySubSiteAccess => new List<CompanySiteAccessDTO>
        {
            new CompanySiteAccessDTO { ID = 1, SiteID =1, SiteName = "LI"},
            new CompanySiteAccessDTO { ID = 2, SiteID =2, SiteName = "PI"},
            new CompanySiteAccessDTO { ID = 3, SiteID =3, SiteName = "PI"}

        };

        #endregion
    }
}
