using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Mail;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Digibieb book exporter test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DigibiebBookExporterTest : TestBase
    {
        #region  Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebBookExporter _target;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock book reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockBookReadingLockRepository;

        /// <summary>
        /// The mock digibieb excel generator
        /// </summary>
        private Mock<IDigibiebExcelGenerator> _mockDigibiebExcelGenerator;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock knowhow customer integration repository
        /// </summary>
        private Mock<IKnowhowCustomerIntegrationRepository> _mockKnowhowCustomerIntegrationRepository;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;



        /// <summary>
        /// The mock library book title searcher
        /// </summary>
        private Mock<ILibraryBookTitleSearcher> _mockLibraryBookTitleSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            MockSolrSearcher = new Mock<ISolrSearcher>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockDigibiebExcelGenerator = new Mock<IDigibiebExcelGenerator>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();


            _mockLibraryBookTitleSearcher = new Mock<ILibraryBookTitleSearcher>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _target = new DigibiebBookExporter(SubSiteCode.LegalIntelligence, _digibiebUnitOfWork, MockSolrSearcher.Object, _mockDigibiebExcelGenerator.Object, _mockMailManager.Object, _mockLibraryBookTitleSearcher.Object)

            {
                UiCultureCode = CultureCode.DutchNetherlands
            };

        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDigibiebBookDataToExportTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                IsExport = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "druk"},
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Publisher, Value = "Kluwer"}
            });
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockDigibiebExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockDigibiebExcelGenerator.Setup(x => x.ExcelData).Returns(new List<DigibiebBook>());
            _mockDigibiebExcelGenerator.Setup(x => x.Export()).Returns(ExportedExcelData);
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(CompanySiteAccess);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySubSiteAccessId(It.IsAny<int>())).Returns(new List<int> { 1, 3 });


            //Act
            var actual = _target.Export(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method for verify the export when no data available. 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportNullableTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                IsExport = true
            };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockDigibiebExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockDigibiebExcelGenerator.Setup(x => x.ExcelData).Returns(new List<DigibiebBook>());

            //Act
            var actual = _target.Export(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                IsExport = true
            };
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockDigibiebExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockDigibiebExcelGenerator.Setup(x => x.ExcelData).Returns(new List<DigibiebBook>());
            _mockDigibiebExcelGenerator.Setup(x => x.Export()).Returns(ExportedExcelData);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(), null)).Returns(LibraryShopExportData);
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(CompanySiteAccess);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySubSiteAccessId(It.IsAny<int>())).Returns(new List<int> { 1, 3 });

            //Act
            var actual = _target.Export(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method for getting export search on title data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>

        [TestMethod]
        public void ExportSearchOnTitleTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                IsExport = true,
                IsSearchTriggered = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "druk"},
            });
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocument);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockDigibiebExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockDigibiebExcelGenerator.Setup(x => x.ExcelData).Returns(new List<DigibiebBook>());
            _mockDigibiebExcelGenerator.Setup(x => x.Export()).Returns(ExportedExcelData);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(), It.IsAny<int>())).Returns(LibraryShopExportData);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignLibraryBookCompanyIds(It.IsAny<string>())).Returns(CompanyAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetAccessCodeId(It.IsAny<string>())).Returns(3957);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(CompanySiteAccess);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySubSiteAccessId(It.IsAny<int>())).Returns(new List<int> { 1, 3 });

            //Act
            var actual = _target.Export(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method for getting export search on isbn data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void ExportSearchOnIsbnTest()
        {
            //Arrange
            var digibiebBookListRequest = new DigibiebBookListRequest
            {
                CompanyId = 1,
                IsExport = true,
                IsSearchTriggered = true
            };
            digibiebBookListRequest.NavigationRequest.AddRange(new List<DigibiebNavigationRequest>
            {
                new DigibiebNavigationRequest {Type = DigibiebShopFilterType.Search, Value = "9789013150568"},
            });
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocument);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockDigibiebExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockDigibiebExcelGenerator.Setup(x => x.ExcelData).Returns(new List<DigibiebBook>());
            _mockDigibiebExcelGenerator.Setup(x => x.Export()).Returns(ExportedExcelData);
            _mockBookPurchaseRepository.Setup(x => x.GetBooksLicense(It.IsAny<int>(), It.IsAny<int>())).Returns(LibraryShopExportData);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignLibraryBookCompanyIds(It.IsAny<string>())).Returns(CompanyAccess);
            _mockBookPurchaseRepository.Setup(x => x.GetAccessCodeId(It.IsAny<string>())).Returns(3957);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookAccessCodesByCompany(It.IsAny<int>())).Returns(CompanySiteAccess);
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySubSiteAccessId(It.IsAny<int>())).Returns(new List<int> { 1, 3 });

            //Act
            var actual = _target.Export(digibiebBookListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company site access.
        /// </summary>
        /// <value>
        /// The company site access.
        /// </value>
        private static List<AccessCodesDTO> CompanySiteAccess
        {
            get
            {
                return new List<AccessCodesDTO>
                {
                    new AccessCodesDTO { AccessCodeID = 3957, SiteId =1, AccessCode1 = "DIGIBIEB_9789013150568"},
                    new AccessCodesDTO { AccessCodeID = 3958, SiteId =2, AccessCode1 = "DIGIBIEB_9789013150995"},
                    new AccessCodesDTO { AccessCodeID = 3959, SiteId =3, AccessCode1 = "DIGIBIEB_9789013144536"}
                };
            }
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        private static ICollection<CompanyAccessDTO> CompanyAccess
        {
            get
            {
                return new List<CompanyAccessDTO>
                {
                    new CompanyAccessDTO { AccessCodeID = 3957,CompID = 1},
                    new CompanyAccessDTO { AccessCodeID = 3958,CompID = 742},
                    new CompanyAccessDTO { AccessCodeID = 3959,CompID = 742}
                };
            }
        }

        /// <summary>
        /// Gets the digibieb access documents.
        /// </summary>
        /// <value>
        /// The digibieb access documents.
        /// </value>
        private static SolrResult DigibiebAccessDocuments
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                                new DocumentField(SearchIndex.SourceId,12345),
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150995"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Putter de, P.J.","Handgraaf, S.","Havekes, H.J.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150995"),
                                new DocumentField(SearchIndex.TitleText, "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"),
                                new DocumentField(SearchIndex.SourceId,12346)
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144536"}),
                                new DocumentField(SearchIndex.Source, new[] {"Belastingwetten - pocketeditie 2018 - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144536"),
                                new DocumentField(SearchIndex.TitleText, "Belastingwetten - pocketeditie 2018 - druk: 1"),
                                new DocumentField(SearchIndex.SourceId,12347)
                            }
                        }

                    }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb access document.
        /// </summary>
        /// <value>
        /// The digibieb access document.
        /// </value>
        private static SolrResult DigibiebAccessDocument
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Pieterse, L.J.A."}),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                                new DocumentField(SearchIndex.SourceId,12345),
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the exported excel data.
        /// </summary>
        /// <value>
        /// The exported excel data.
        /// </value>
        private static byte[] ExportedExcelData
        {
            get
            {
                const string excelData = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(excelData);
            }
        }

        /// <summary>
        /// Gets the library shop export data.
        /// </summary>
        /// <value>
        /// The library shop export data.
        /// </value>
        private static DataSet LibraryShopExportData
        {
            get
            {
                var libraryShopExportData = new DataSet("LibraryShopExportData")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var libraryShopExportTable = new DataTable("LibraryShopExportTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                libraryShopExportTable.Clear();
                libraryShopExportTable.Columns.Add("DateModified", typeof(DateTime));
                libraryShopExportTable.Columns.Add("License", typeof(int));
                libraryShopExportTable.Columns.Add("AddedFrom", typeof(string));
                libraryShopExportTable.Columns.Add("FullName", typeof(string));
                libraryShopExportTable.Columns.Add("Email", typeof(string));
                libraryShopExportTable.Columns.Add("Price", typeof(decimal));
                libraryShopExportTable.Columns.Add("SourceId", typeof(int));
                libraryShopExportTable.Columns.Add("CompanyId", typeof(int));
                libraryShopExportTable.Columns.Add("Reference", typeof(string));
                libraryShopExportTable.Columns.Add("CompanyName", typeof(string));
                var dataRow = libraryShopExportTable.NewRow();
                dataRow["DateModified"] = new DateTime(2018, 10, 5);
                dataRow["License"] = 1;
                dataRow["AddedFrom"] = DigibiebAddedFromType.AccessAllIn;
                dataRow["FullName"] = "User-x";
                dataRow["Email"] = "Userx@xyz.com";
                dataRow["Price"] = new decimal(0.0);
                dataRow["SourceId"] = 12345;
                dataRow["CompanyId"] = 1;
                dataRow["CompanyName"] = "Company-X";
                libraryShopExportTable.Rows.Add(dataRow);
                dataRow = libraryShopExportTable.NewRow();
                dataRow["DateModified"] = new DateTime(2018, 1, 5);
                dataRow["License"] = 2;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                dataRow["FullName"] = "User-x";
                dataRow["Email"] = "Userx@xyz.com";
                dataRow["Price"] = new decimal(50.50);
                dataRow["SourceId"] = 12346;
                dataRow["CompanyId"] = 1;
                dataRow["CompanyName"] = "Company-X";
                libraryShopExportTable.Rows.Add(dataRow);
                dataRow = libraryShopExportTable.NewRow();
                dataRow["DateModified"] = new DateTime(2018, 1, 5);
                dataRow["License"] = 2;
                dataRow["AddedFrom"] = DigibiebAddedFromType.ShoppingCredit;
                dataRow["FullName"] = "User-x";
                dataRow["Email"] = "Userx@xyz.com";
                dataRow["Price"] = new decimal(50.50);
                dataRow["SourceId"] = 12347;
                dataRow["CompanyId"] = 1;
                dataRow["CompanyName"] = "Company-X";
                libraryShopExportTable.Rows.Add(dataRow);
                libraryShopExportData.Tables.Add(libraryShopExportTable);
                return libraryShopExportData;
            }
        }

        #endregion
    }
}