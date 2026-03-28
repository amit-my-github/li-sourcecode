using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Library;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{

    /// <summary>
    /// Digibieb access rights management test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DigibiebAccessRightsManagementTest : TestBase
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
        private IDigibiebAccessRightsManagement _target;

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
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
        /// The mock library access rights manager
        /// </summary>
        private Mock<ILibraryAccessRightsManager> _mockLibraryAccessRightsManager;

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
        /// The mock library collection access repository
        /// </summary>
        private Mock<ILibraryCollectionAccessRepository> _mockLibraryCollectionAccessRepository;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockLibraryAccessRightsManager = new Mock<ILibraryAccessRightsManager>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _mockLibraryCollectionAccessRepository = new Mock<ILibraryCollectionAccessRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new DigibiebAccessRightsManagement(subSiteCode, _accessRightUnitOfWork, _mockLibraryCollectionAccessRepository.Object, _mockSolrSearcher.Object, _mockAuthorizer.Object, _mockAccessCodeCache.Object, _mockLibraryAccessRightsManager.Object)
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
        /// Scenario: Test method for verifying digibieb book order module. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void RemoveDigibiebAccessCodesTest()
        {
            //Arrange
            var companyDigibiebAccessCodes = new List<CompanyAccessCode>
            {
                new CompanyAccessCode {Id = 3959, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Belastingwetten - pocketeditie 2018 - druk: 1", PublisherName = "Kluwer"},
                new CompanyAccessCode {Id = 3958, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", PublisherName = "Kluwer"}
            };
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<int>>())).Returns(AccessCodes);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookAccessCodes);

            //Act 
            var actual = _target.RemoveDigibiebAccessCodes(companyDigibiebAccessCodes);

            //Assert
            Assert.IsNotNull(actual, "Access code changed details");
        }


        /// <summary>
        /// Scenario: Test method for verifying digibieb book order module. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void ExcludeDigibiebAccessCodesTest()
        {
            //Arrange
            var companyDigibiebAccessCodes = new List<CompanyAccessCode>
            {
                new CompanyAccessCode {Id = 3959, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Belastingwetten - pocketeditie 2018 - druk: 1", PublisherName = "Kluwer"},
                new CompanyAccessCode {Id = 3958, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", PublisherName = "Kluwer"}
            };
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<int>>())).Returns(AccessCodes);
            _mockBookContractRepository.Setup(x => x.AccessToBookContract(It.IsAny<ICollection<int>>(), It.IsAny<int>())).Returns(new List<int?>
            {
                3959, 3958
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookAccessCodes);

            //Act 
            var actual = _target.RemoveDigibiebAccessCodes(companyDigibiebAccessCodes);

            //Assert
            Assert.IsNotNull(actual, "Access code changed details");
        }

        /// <summary>
        /// Scenario: Test method for verifying digibieb book order module. 
        /// Expectation: Expected response should be successful.
        ///</summary>
        [TestMethod]
        public void ExcludeCollectionDigibiebAccessCodesTest()
        {
            //Arrange
            var companyDigibiebAccessCodes = new List<CompanyAccessCode>
            {
                new CompanyAccessCode {Id = 3959, CompanyId = 615, SubSiteId = 1, PublicationTitleName = "Belastingwetten - pocketeditie 2018 - druk: 1", PublisherName = "Kluwer"},
            };
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodesDetails(It.IsAny<ICollection<int>>())).Returns(AccessCodes);
            _mockLibraryCollectionAccessRepository.Setup(x => x.AccessToCollection(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(new List<string>
            {
                "DIGIBIEBCOLL_KLUWER_K_A"
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookAccessCodes);

            //Act 
            var actual = _target.RemoveDigibiebAccessCodes(companyDigibiebAccessCodes);

            //Assert
            Assert.IsNotNull(actual, "Access code changed details");
        }

        /// <summary>
        /// Scenario: Test method for request nullable test.
        /// Expectation: Expected response should be no access.
        /// </summary>
        [TestMethod]
        public void ImportAccessRequestNullableTest()
        {
            //Act 
            var actual = _target.ImportAccess(null);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for request digibieb import items nullable test.
        /// Expectation: Expected response should be no access.
        /// </summary>
        [TestMethod]
        public void ImportAccessRequestDigibiebTest()
        {
            //Arrange
            var requestData = new ImportDigibiebAccessRequest { LogOnUserId = 1, CompanyId = 784 };
            requestData.DigibiebImportItems.AddRange(new List<DigibiebImportItem>());

            //Act 
            var actual = _target.ImportAccess(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for import digibieb access when no digibieb access code available in db.
        /// Expectation: Expected response should be no access.
        /// </summary>
        [TestMethod]
        public void ImportAccessNoAccessCodeTest()
        {
            //Arrange
            var requestData = new ImportDigibiebAccessRequest { LogOnUserId = 1, CompanyId = 784 };
            requestData.DigibiebImportItems.AddRange(DigibiebImportItemsRequest);
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(new List<Data.Entity.DTO.AccessCodesDTO>());

            //Act 
            var actual = _target.ImportAccess(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for import digibieb access when no subsite access is available in db.
        /// Expectation: Expected response should be no access.
        /// </summary>
        [TestMethod]
        public void ImportAccessNoSubSiteAccessTest()
        {
            //Arrange
            var requestData = new ImportDigibiebAccessRequest { LogOnUserId = 1, CompanyId = 784 };
            requestData.DigibiebImportItems.AddRange(DigibiebImportItemsRequest);
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebImportAccessCodes);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess.Clone());

            //Act 
            var actual = _target.ImportAccess(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for import digibieb access when all isbn numbers are invalid.
        /// Expectation: Expected response should be import invalid isbn status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void ImportAccessInvalidIsbnTest()
        {
            //Arrange
            var requestData = new ImportDigibiebAccessRequest { LogOnUserId = 1, CompanyId = 784, ImportOption = DigibiebAddedFromType.Access };
            requestData.DigibiebImportItems.AddRange(DigibiebImportItemsRequest);
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebImportAccessCodes);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act 
            var actual = _target.ImportAccess(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.ImportInvalidIsbn, actual.Status);
            Assert.AreEqual(2, actual.FailedDigibiebAccesses.Count, "Invalid isbn count should be same");
        }


        /// <summary>
        /// Scenario: Test method for verifying unauthorize access when saving digibieb access code. 
        /// Expectation: Expected response should be no access.
        ///</summary>
        [TestMethod]
        public void ImportAccessAuthorizeAccessTest()
        {
            //Arrange
            var requestData = new ImportDigibiebAccessRequest { LogOnUserId = 1, CompanyId = 784, ImportOption = DigibiebAddedFromType.Access };
            requestData.DigibiebImportItems.AddRange(DigibiebImportItemsRequest);
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebImportAccessCodes);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebImportDocuments);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Returns(AccessRightResponseStatus.NoAccess);

            //Act 
            var actual = _target.ImportAccess(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AccessRightResponseStatus.NoAccess, actual.Status);
            Assert.AreEqual(0, actual.FailedDigibiebAccesses.Count, "Invalid Isbn count should be same");
        }

        /// <summary>
        /// Scenario: Test method for import digibieb access when some isbn numbers are invalid.
        /// Expectation: Expected response should be import invalid isbn status.
        /// </summary>
        [TestMethod]
        public void ImportAccessWithFailedDigibiebAccessesDataTest()
        {
            //Arrange
            var invalidDigibiebImportItem = new DigibiebImportItem { Publisher = "IBR", Title = "De koop-/aannemingsovereenkomst in breed perspectief: (proefschrift) - druk: 1 - 2010", Isbn = "9789078066378", License = 2 };
            invalidDigibiebImportItem.SubSiteCodes.AddRange(new List<string>
            {
                SubSiteCode.LegalIntelligence,
                SubSiteCode.TaxIntelligence,
                SubSiteCode.PublicIntelligence
            });

            var requestData = new ImportDigibiebAccessRequest { LogOnUserId = 1, CompanyId = 784, ImportOption = DigibiebAddedFromType.Access };
            requestData.DigibiebImportItems.AddRange(DigibiebImportItemRequest);
            requestData.DigibiebImportItems.Add(invalidDigibiebImportItem);
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebImportAccessCodes);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebImportDocuments);
            _mockLibraryAccessRightsManager.Setup(x => x.SaveDigibiebAccessCodes(It.IsAny<SaveCompanyAccessRightRequest>())).Returns(AccessRightResponseStatus.Success);


            //Act 
            var actual = _target.ImportAccess(requestData);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.Success, actual.Status);
            Assert.AreEqual(1, actual.FailedDigibiebAccesses.Count, "Invalid Isbn count should be same");
            Assert.AreEqual("9789078066378", actual.FailedDigibiebAccesses.ElementAt(0), "Isbn value should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying Expire access code .
        /// Expectation: Expected response should be import invalid isbn status.
        /// </summary>
        [TestMethod]
        public void ExpireCacheTest()
        {
            //Arrange 
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>())).Verifiable();

            //Act 
            _target.ExpireAccessCodeByCompany(1);

            //Assert
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeCache(It.IsAny<int>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireCompanyExcludedAccessCodeCache(It.IsAny<int>()), Times.Exactly(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library book access codes.
        /// </summary>
        /// <value>
        /// The library book access codes.
        /// </value>
        private static SolrResult LibraryBookAccessCodes
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_A", "DIGIBIEB_9789462907881"}),
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144536"}),
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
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
                    dataTable.Columns.Add("AccessCodeId", typeof(int));
                    var dataRow = dataTable.NewRow();
                    dataRow["AccessCode"] = "DIGIBIEB_9789462907881";
                    dataRow["AccessCodeId"] = "3958";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["AccessCode"] = "DIGIBIEB_9789462907882";
                    dataRow["AccessCodeId"] = "3959";
                    dataTable.Rows.Add(dataRow);

                    accessCode.Tables.Add(dataTable);
                }
                return accessCode;
            }
        }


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
        /// Gets the import digibieb access codes.
        /// </summary>
        /// <value>
        /// The  digibieb import access codes.
        /// </value>
        private static ICollection<Data.Entity.DTO.AccessCodesDTO> DigibiebImportAccessCodes
        {
            get
            {
                return new List<Data.Entity.DTO.AccessCodesDTO>
                {
                    new Data.Entity.DTO.AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3957},
                    new Data.Entity.DTO.AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144536", AccessCodeID = 3958}
                };
            }
        }

        /// <summary>
        /// Gets the digibieb import items request.
        /// </summary>
        /// <value>
        /// The digibieb import items request.
        /// </value>
        private static ICollection<DigibiebImportItem> DigibiebImportItemsRequest
        {
            get
            {
                var digibiebImportItemsRequest = new List<DigibiebImportItem>();
                var digibiebImportItem = new DigibiebImportItem { Publisher = "Kluwer", Title = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", Isbn = "9789013150995", License = 1 };
                digibiebImportItem.SubSiteCodes.AddRange(new List<string>
                {
                    SubSiteCode.LegalIntelligence,
                    SubSiteCode.TaxIntelligence,
                    SubSiteCode.PublicIntelligence
                });
                digibiebImportItemsRequest.Add(digibiebImportItem);
                var digibiebImportItem1 = new DigibiebImportItem { Publisher = "Kluwer", Title = "Belastingwetten - pocketeditie 2018 - druk: 1", Isbn = "9789013144536", License = 1 };
                digibiebImportItem1.SubSiteCodes.AddRange(new List<string>
                {
                    SubSiteCode.LegalIntelligence,
                    SubSiteCode.TaxIntelligence
                });
                digibiebImportItemsRequest.Add(digibiebImportItem1);
                return digibiebImportItemsRequest;
            }
        }

        /// <summary>
        /// Gets the digibieb import items request.
        /// </summary>
        /// <value>
        /// The digibieb import items request.
        /// </value>
        private static ICollection<DigibiebImportItem> DigibiebImportItemRequest
        {
            get
            {
                var digibiebImportItemsRequest = new List<DigibiebImportItem>();
                var digibiebImportItem = new DigibiebImportItem { Publisher = "Kluwer", Title = "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", Isbn = "9789013150995", License = 1 };
                digibiebImportItem.SubSiteCodes.AddRange(new List<string>
                {
                    SubSiteCode.LegalIntelligence,
                    SubSiteCode.TaxIntelligence,
                    SubSiteCode.PublicIntelligence
                });
                digibiebImportItemsRequest.Add(digibiebImportItem);
                var digibiebImportItem1 = new DigibiebImportItem { Publisher = "Kluwer", Title = "Belastingwetten - pocketeditie 2018 - druk: 1", Isbn = "9789013144536", License = 1 };
                digibiebImportItem1.SubSiteCodes.AddRange(new List<string>
                {
                    SubSiteCode.LegalIntelligence,
                    SubSiteCode.TaxIntelligence
                });
                digibiebImportItemsRequest.Add(digibiebImportItem1);
                var digibiebImportItem2 = new DigibiebImportItem { Publisher = "Kluwer", Title = "Belastingwetten - pocketeditie 2018 - druk: 1", Isbn = "9789013144536", License = 1 };
                digibiebImportItemsRequest.Add(digibiebImportItem2);
                return digibiebImportItemsRequest;
            }
        }

        /// <summary>
        /// Gets the  digibieb import documents.
        /// </summary>
        /// <value>
        /// The digibieb import documents.
        /// </value>
        private static SolrResult DigibiebImportDocuments
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150995"}),
                                new DocumentField(SearchIndex.Source, new[] {"Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"}),
                                new DocumentField(SearchIndex.BookPrice, 0f)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144536"}),
                                new DocumentField(SearchIndex.Source, new[] {"Belastingwetten - pocketeditie 2018 - druk: 1"}),
                                new DocumentField(SearchIndex.BookPrice, 0f)
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
