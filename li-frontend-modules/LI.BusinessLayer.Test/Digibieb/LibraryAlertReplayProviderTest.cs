using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Search;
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
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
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
    /// Library Alert Replay Provider Test Class
    /// </summary>
    [TestClass]
    public class LibraryAlertReplayProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryAlertReplayProvider _target;

        /// <summary>
        /// The mock digibieb bookshop provider
        /// </summary>
        private Mock<IDigibiebBookshopProvider> _mockDigibiebBookshopProvider;

        /// <summary>
        /// The mock search executor
        /// </summary>
        private Mock<ISearchExecutor> _mockSearchExecutor;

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
        /// The mock library book parser
        /// </summary>
        private Mock<ILibraryBookParser> _mockLibraryBookParser;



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
            _mockDigibiebBookshopProvider = new Mock<IDigibiebBookshopProvider>();
            _mockSearchExecutor = new Mock<ISearchExecutor>();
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
            _mockLibraryBookParser = new Mock<ILibraryBookParser>();
            _digibiebUnitOfWork = new DigibiebUnitOfWork(_mockBookLicenseRepository.Object, _mockCompanyAccessRepository.Object, _mockBookReadingLockRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockBookPurchaseRepository.Object, _mockCompanySiteAccessRepository.Object, _mockAccessCodeRepository.Object, _mockKnowhowCustomerIntegrationRepository.Object, _mockPublisherRepository.Object, _mockLibraryCreditRepository.Object, _mockBookContractRepository.Object);
            _target = new LibraryAlertReplayProvider(SubSiteCode.LegalIntelligence, _mockDigibiebBookshopProvider.Object, _mockSearchExecutor.Object, _digibiebUnitOfWork, _mockLibraryBookParser.Object)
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
        /// Scenario: This test is verifying nullable parameter test.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void ExecuteNullableTest()
        {
            //Act
            var actual = _target.Execute(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Books.Count, "Book count should be same");
        }

        /// <summary>
        /// Scenario: This test is verifying library alert execution test .
        /// Expectation: Result should contain book items. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange 
            var response = new SearchResponse
            {
                Count = 1
            };
            response.Documents.AddRange(LibraryBookDocuments);
            response.Status = ResponseStatus.Success;
            response.AlertDetail = new AlertDetail
            {
                Name = "Alert-1",
                Note = "Note-1"
            };
            response.NavigationGroups.Add(new NavigationGroup
            {
                DisplayText = "Publisher Group",
                Field = SearchIndex.Publisher,
                NavigationItems = new List<NavigationItem>()
            });
            response.NavigationGroups.ElementAt(0).NavigationItems.Add(new NavigationItem() { Count = 1, DisplayText = "Kluwer", Value = "Kluwer" });
            var searchRequest = new SearchRequest
            {
                Sort = TextSearchSortOrder.RelevanceDesc,
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ViewId = "93042704-4c5b-45a2-9dc0-6103979a2d44"
                },
                StartOffset = 0,
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true
                },
                SearchLogging = new SearchLogging
                {
                    SearchAction = "Replay"
                }
            };
            _mockSearchExecutor.Setup(x => x.Execute(It.IsAny<SearchRequest>())).Returns(response);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments).Returns(ImageDocument);
            _mockCompanyAccessRepository.Setup(x => x.GetAssignedDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(new List<Data.Entity.AccessCode>());
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(AccessCodes);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(1)).Returns(1);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockLibraryBookParser.Setup(x => x.Parse(It.IsAny<int?>(), It.IsAny<SolrResult>(), It.IsAny<DigibiebBookshopResponse>(), It.IsAny<ICollection<AccessCodesDTO>>(), It.IsAny<ICollection<Data.Entity.AccessCode>>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Callback(
                (int? compId, SolrResult solrResult, DigibiebBookshopResponse digibiebResponse, ICollection<AccessCodesDTO> accessCodes, ICollection<Data.Entity.AccessCode> assignedAccessCode, ICollection<Model.BusinessModel.SearchV2.Document> documents) => digibiebResponse.Books.Add(new DigibiebBook() { AccessCodeId = 1234 }));
            //Act
            var actual = _target.Execute(searchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Books.Count, "Book count should be same");
            Assert.AreEqual("Alert-1", actual.AlertDetail.Name, "Alert name should be same");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library book documents.
        /// </summary>
        /// <value>
        /// The library book documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> LibraryBookDocuments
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
                        Isbn = "9789013150991"
                    }
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets the image documents.
        /// </summary>
        /// <value>
        /// The image documents.
        /// </value>
        private static SolrResult ImageDocument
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
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.Id, "18309466")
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
                                new DocumentField(SearchIndex.Source, new[] {"Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Basisboek Socialezekerheidsrecht 2018 - druk: onbekend"),
                                new DocumentField(SearchIndex.SummaryText, "Basisboek Socialezekerheidsrecht 2018 wijst u als student of (rechts)hulpverlener gemakkelijk de weg binnen het lastige rechtsgebied dat socialezekerheidsrecht heet. De belangrijkste onderwerpen in de Nederlandse sociale zekerheid? en de aanpak hiervan door de (decentrale) overheid? komen aan bod. Het gaat dan om: kinderen, ouderdom, overlijden, gezondheid, zorg en ondersteuning, ziekte, arbeidsongeschiktheid, werkloosheid, behoeftigheid, re-integratie en handhaving. Vanuit de praktijkDe wet- en regelgeving in deze jaarlijkse uitgave gaat leven door de rijke casuïstiek. De auteur schreef de teksten vanuit de praktijk? dus met een duidelijk oog voor mogelijk lastige punten in wet- en regelgeving waar u onherroepelijk tegenaan loopt. Elk hoofdstuk is volgens een vast stramien opgebouwd: inleiding, uitvoering en aanvraag, voorwaarden, ingang, hoogte en duur, beëindiging, verplichtingen en jurisprudentie. Het eind van elk hoofdstuk bevat een korte samenvatting, gepresenteerd in overzichtelijke schema?s.Ten opzichte van de editie 2017 is wet- en regelgeving geactualiseerd en recente jurisprudentie toegevoegd, inclusief een aantal voorbeeldbeschikkingen. Met recht een praktisch, helder basisboek wanneer u studie- of beroepsmatig aan de slag wilt (of moet) met socialezekerheidsrecht."),
                                new DocumentField(SearchIndex.BookPrice, 100.00f)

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
        private static ICollection<AccessCodesDTO> AccessCodes
        {
            get
            {
                return new List<AccessCodesDTO>
                {
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150991", AccessCodeID = 3957},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144592", AccessCodeID = 3958},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144593", AccessCodeID = 3959}
                };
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

        #endregion
    }
}