using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Digibieb;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Library Book Parser Test Class
    /// </summary>
    [TestClass]
    public class LibraryBookParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookParser _target;

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The mock solr document parser
        /// </summary>
        private Mock<ISolrDocumentParser> _mockISolrDocumentParser;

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
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockBookReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockKnowhowCustomerIntegrationRepository = new Mock<IKnowhowCustomerIntegrationRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _mockISolrDocumentParser = new Mock<ISolrDocumentParser>();
            _target = new LibraryBookParser(SubSiteCode.LegalIntelligence, _digibiebUnitOfWork, MockSolrSearcher.Object, _mockISolrDocumentParser.Object)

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

        #region Test Methods

        /// <summary>
        /// Scenario: Test method is verifying reset method which will reset the list. 
        /// Expectation: Expected list will initilize with zero items. 
        /// </summary>
        [TestMethod]
        public void ResetTest()
        {
            //Act
            _target.Reset();

            //Assert
            Assert.AreEqual(0, _target.BooksPurchasedFromShop.Count);
            Assert.AreEqual(0, _target.DigibiebAllottedBooks.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying getbook method. 
        /// Expectation: Expected list will initilize with zero items. 
        /// </summary>
        [TestMethod]
        public void GetBooksTest()
        {
            //Arrange
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails);

            //Act
            _target.GetBooks(1, null);

            //Assert
            Assert.AreEqual(1, _target.BooksPurchasedFromShop.Count);
            Assert.AreEqual(1, _target.DigibiebAllottedBooks.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying parse method which convert raw solr document model to library book object. 
        /// Expectation: Expected result should contain book item. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ParseTest()
        {
            //Arrange
            var companyId = 1;
            var digibiebBookResponse = new DigibiebBookshopResponse();
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments).Returns(ImageDocuments);
            _mockLibraryCreditRepository.Setup(x => x.GetRemainingCreditAmount(It.IsAny<int>())).Returns(RemainingLibraryCredits);
            _mockISolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(BookDocument);
            _target.Reset();
            _target.DigibiebAllottedBooks.AddRange(BookPurchasedDetails.Tables[0].AsEnumerable().Select(x => new BookPurchaseDTO { Reference = x.Field<string>("Reference"), Price = x.Field<decimal>("Price"), BookPrice = x.Field<decimal?>("Price"), License = x.Field<int>("License"), PurchaseOn = x.Field<DateTime?>("PurchasedDate"), AddedFrom = x.Field<string>("AddedFrom"), SourceId = 12345 }).ToList());
            _target.BooksPurchasedFromShop.AddRange(_target.DigibiebAllottedBooks.Where(x => x.AddedFrom == DigibiebAddedFromType.Shopping).Select(x => x.SourceId).Distinct().ToList());
            _target.IsSubSiteCheckRequired = true;
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccess);
            _mockCompanyAccessRepository.Setup(x => x.GetLibraryBookSubSiteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<int> { 1, 3 });
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(1)).Returns(new PublisherDTO { Name = "Kluwer" });

            //Act
            _target.Parse(companyId, SolrResult, digibiebBookResponse, DigibiebAccessCodes, CompanyAccessCodes, null);

            //Assert
            Assert.AreEqual(1, _target.BooksPurchasedFromShop.Count);
            Assert.AreEqual(1, _target.DigibiebAllottedBooks.Count);
            Assert.AreEqual(1, digibiebBookResponse.Books.Count, "Book Count should be same");
            Assert.AreEqual(3, digibiebBookResponse.Books.ElementAt(0).SubSites.Count, "Sub-site book count should be same");
            Assert.AreEqual(12345, digibiebBookResponse.Books.ElementAt(0).SourceId, "Book Title should be same");
            Assert.AreEqual("9789013150568", digibiebBookResponse.Books.ElementAt(0).Isbn, "Isbn should be same");
            Assert.AreEqual(true, digibiebBookResponse.Books.ElementAt(0).IsBookPurchased, "Book purchased status should be same");
            Assert.AreEqual(1, digibiebBookResponse.Books.ElementAt(0).AccessCodeId, "AccessCodeId should be same");
            Assert.AreEqual(true, digibiebBookResponse.Books.ElementAt(0).SubSites.ElementAt(2).HasAccess, "Sub site access should be same");
            Assert.AreEqual(true, digibiebBookResponse.Books.ElementAt(0).SubSites.ElementAt(2).HasAccess, "Sub site access should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying library access code existence. 
        /// Expectation: Expected response object should contain AccessCodeNotAvailable status. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void LibraryAccessCodeTest()
        {
            //Arrange
            var companyId = 1;
            var digibiebBookResponse = new DigibiebBookshopResponse();
            _mockBookPurchaseRepository.Setup(x => x.GetBookByCompany(It.IsAny<int>(), null)).Returns(BookPurchasedDetails);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments).Returns(ImageDocuments);
            _mockLibraryCreditRepository.Setup(x => x.GetRemainingCreditAmount(It.IsAny<int>())).Returns(RemainingLibraryCredits);
            _mockISolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(BookDocument);
            _target.Reset();

            //Act
            _target.Parse(companyId, SolrResult, digibiebBookResponse, null, null, null);

            //Assert
            Assert.AreEqual(0, _target.BooksPurchasedFromShop.Count);
            Assert.AreEqual(0, _target.DigibiebAllottedBooks.Count);
            Assert.AreEqual(LibraryBookResponseStatus.AccessCodeNotAvailable, digibiebBookResponse.Status, "Status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying multiple digibieb library access code existence. 
        /// Expectation: Expected response object should not contain ACCESS_CODE_NOT_AVAILABLE status. 
        /// </summary>
        [TestMethod]
        public void MultipleDigibiebAccessCodeExistenceTest()
        {
            //Arrange
            var companyId = 1;
            var digibiebBookResponse = new DigibiebBookshopResponse();
            _mockKnowhowCustomerIntegrationRepository.Setup(x => x.GetPublisherInfo(It.IsAny<string>())).Returns(PublisherInfo);
            _mockBookContractRepository.Setup(x => x.IsExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockLibraryCreditRepository.Setup(x => x.IsExistCreditOnOrder(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _target.Reset();
            _target.IsSubSiteCheckRequired = true;
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(CompanySiteAccess);
            _mockISolrDocumentParser.Setup(x => x.Parse(It.IsAny<ICollection<SolrDocument>>())).Returns(BjuBookDocument);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ImageDocuments);

            //Act
            _target.Parse(companyId, BjuEntitlementDocument, digibiebBookResponse, DigibiebAccessCodes, null, null);

            //Assert
            Assert.AreNotEqual(LibraryBookResponseStatus.AccessCodeNotAvailable, digibiebBookResponse.Status, "Status code should be same");
            Assert.AreNotEqual(LibraryBookResponseStatus.PublisherEmailNotAvailable, digibiebBookResponse.Status, "Status code should be same");
            Assert.AreEqual(1, digibiebBookResponse.Books.Count, "Book count should be same");
            Assert.AreEqual(1, digibiebBookResponse.Books.ElementAt(0).AccessCodeId, "Book count should be same");
            Assert.AreEqual("12345", digibiebBookResponse.Books.ElementAt(0).CoverImageDocumentId, "Book count should be same");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the remaining library credits.
        /// </summary>
        /// <value>
        /// The remaining library credits.
        /// </value>
        private static DataSet RemainingLibraryCredits
        {
            get
            {
                var libraryCredit = new DataSet("LibraryCredit")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var credit = new DataTable("Credit")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                credit.Clear();
                credit.Columns.Add("Publisher", typeof(string));
                credit.Columns.Add("Amount", typeof(decimal));
                var subSiteDataRow = credit.NewRow();
                subSiteDataRow["Publisher"] = "Kluwer";
                subSiteDataRow["Amount"] = 100.50;
                credit.Rows.Add(subSiteDataRow);
                subSiteDataRow = credit.NewRow();
                subSiteDataRow["Publisher"] = "SDU";
                subSiteDataRow["Amount"] = 200;
                credit.Rows.Add(subSiteDataRow);
                libraryCredit.Tables.Add(credit);
                return libraryCredit;
            }
        }

        /// <summary>
        /// Gets the publisher information.
        /// </summary>
        /// <value>
        /// The publisher information.
        /// </value>
        private static DataSet PublisherInfo
        {
            get
            {
                var publishers = new DataSet("Publishers")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publisher = new DataTable("Publisher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                publisher.Clear();
                publisher.Columns.Add("BillingEmailAddress", typeof(string));
                publisher.Columns.Add("BillingMethod", typeof(string));
                publisher.Columns.Add("DefaultLanguage", typeof(string));
                var publisherRow = publisher.NewRow();
                publisherRow["BillingEmailAddress"] = "bjupublisher@test.comx";
                publisherRow["BillingMethod"] = "DIRECT";
                publisherRow["DefaultLanguage"] = "nl-NL";
                publisher.Rows.Add(publisherRow);
                publishers.Tables.Add(publisher);
                return publishers;
            }
        }

        /// <summary>
        /// Gets the book purchased details.
        /// </summary>
        /// <value>
        /// The book purchased details.
        /// </value>
        private static DataSet BookPurchasedDetails
        {
            get
            {
                var purchaseDetails = new DataSet("PurchasedDetails")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var purchasedBookCount = new DataTable("PurchasedDetailsTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                purchasedBookCount.Clear();
                purchasedBookCount.Columns.Add("Id", typeof(long));
                purchasedBookCount.Columns.Add("SourceId", typeof(int));
                purchasedBookCount.Columns.Add("Price", typeof(decimal));
                purchasedBookCount.Columns.Add("PurchasedDate", typeof(DateTime));
                purchasedBookCount.Columns.Add("License", typeof(int));
                purchasedBookCount.Columns.Add("AddedFrom", typeof(string));
                purchasedBookCount.Columns.Add("Reference", typeof(string));
                var dataRow = purchasedBookCount.NewRow();
                dataRow["SourceId"] = 12345;
                dataRow["Price"] = 100.00;
                dataRow["PurchasedDate"] = DateTime.Now.AddDays(-90);
                dataRow["License"] = 3;
                dataRow["AddedFrom"] = DigibiebAddedFromType.Shopping;
                dataRow["Reference"] = string.Empty;
                dataRow["Id"] = 25648;
                purchasedBookCount.Rows.Add(dataRow);
                purchaseDetails.Tables.Add(purchasedBookCount);
                return purchaseDetails;
            }
        }

        /// <summary>
        /// Gets the company access codes.
        /// </summary>
        /// <value>
        /// The company access codes.
        /// </value>
        private static ICollection<Data.Entity.AccessCode> CompanyAccessCodes
        {
            get
            {
                return new List<Data.Entity.AccessCode>
                {
                    new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 2},
                    new Data.Entity.AccessCode {AccessCode1 = "DIGIBIEB_9789013150568", AccessCodeID = 1}
                };
            }
        }

        /// <summary>
        /// Gets the book document.
        /// </summary>
        /// <value>
        /// The book document.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> BookDocument
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "18309466",
                        Publisher = "Kluwer",
                        Authors = new[]{"Boetzelaer van-Gulyas, I.A.M."},
                        Url = "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013127706_Staatssteun.pdf",
                        Sources = new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"},
                        NumericPublicationDate = 20181009,
                        LawArea = new[] {"Bank- en effectenrecht"},
                        DocumentType = "Rechtspraak",
                        NumericDateAdded = 20190626,
                        BookPrice =  100.00f,
                        Isbn = "9789013150568",
                        AccessCode = new[] {"DIGIBIEB_9789013150568"},
                        SourceId = 12345
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the bju book document.
        /// </summary>
        /// <value>
        /// The bju book document.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> BjuBookDocument
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document
                    {
                        Id = "12345",
                        Publisher = "BJu",
                        Authors = new[]{"Boetzelaer van-Gulyas, I.A.M."},
                        Sources = new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"},
                        Title = "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend",
                        BookPrice =  18.3f,
                        Isbn = "9789013150568",
                        AccessCode = new[] {"DIGIBIEBCOLL_BJU_BP_ABR", "DIGIBIEB_9789013150568"},
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the digibieb access codes.
        /// </summary>
        /// <value>
        /// The digibieb access codes.
        /// </value>
        private static ICollection<AccessCodesDTO> DigibiebAccessCodes
        {
            get
            {
                return new List<AccessCodesDTO>
                {
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150568", AccessCodeID = 1},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 2},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144536", AccessCodeID = 3}
                };
            }
        }

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend")
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the bju entitlement document.
        /// </summary>
        /// <value>
        /// The bju entitlement document.
        /// </value>
        private static SolrResult BjuEntitlementDocument
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "12345"),
                                new DocumentField(SearchIndex.Publisher, "BJu"),
                                new DocumentField(SearchIndex.AccessCode, new[] { "DIGIBIEBCOLL_BJU_BP_ABR", "DIGIBIEB_9789013150568"}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.BookPrice, "18.3"),
                                new DocumentField(SearchIndex.Authors,  new[] { "Hampsink, R.", "Unger, E."}),
                                new DocumentField(SearchIndex.SummaryText,"Summary-Text-1")
                            }
                        }
                    }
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
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Bank- en effectenrecht"}),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150991"}),
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk1: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "DIGIBIEB_9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f)
                            }
                        }
                    },
                };
            }
        }

        /// <summary>
        /// Gets the image documents.
        /// </summary>
        /// <value>
        /// The image documents.
        /// </value>
        private static SolrResult ImageDocuments
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.Id, "12345")
                            }
                        },
                    }
                };
            }
        }

        /// <summary>
        /// Gets the list of company site access information.
        /// </summary>
        /// <value>
        /// The company site access information.
        /// </value>
        private static List<CompanySiteAccessDTO> CompanySiteAccess
        {
            get
            {
                return new List<CompanySiteAccessDTO>
                {
                    new CompanySiteAccessDTO { ID = 1, SiteID =1, SiteName = "LI"},
                    new CompanySiteAccessDTO { ID = 2, SiteID =2, SiteName = "PI"},
                    new CompanySiteAccessDTO { ID = 3, SiteID =3, SiteName = "TI"}
                };
            }
        }

        #endregion

    }
}