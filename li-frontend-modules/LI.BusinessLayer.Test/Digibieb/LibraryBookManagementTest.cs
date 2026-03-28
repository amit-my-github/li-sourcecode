using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Digibieb;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Digibieb
{
    /// <summary>
    /// Library book management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryBookManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private LibraryBookManagement _target;

        /// <summary>
        /// The mock law area provider
        /// </summary>
        private Mock<ILawAreaProvider> _mockLawAreaProvider;

        /// <summary>
        /// The mock library book unit of work
        /// </summary>
        private Mock<ILibraryBookUnitOfWork> _mockLibraryBookUnitOfWork;

        /// <summary>
        /// The mock library book price updater
        /// </summary>
        private Mock<ILibraryBookPriceUpdater> _mockLibraryBookPriceUpdater;

        /// <summary>
        /// The mock logger 
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockLawAreaProvider = new Mock<ILawAreaProvider>();
            _mockLibraryBookUnitOfWork = new Mock<ILibraryBookUnitOfWork>();
            _mockLibraryBookPriceUpdater = new Mock<ILibraryBookPriceUpdater>();
            _mockLibraryBookUnitOfWork.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _target = new LibraryBookManagement(SubSiteCode.LegalIntelligence, _mockLawAreaProvider.Object, _mockLibraryBookUnitOfWork.Object, _mockLibraryBookPriceUpdater.Object, MockSolrSearcher.Object, _mockLogger.Object)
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
        /// Scenario: Test method is to verify method when user identifier is invalid.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookUploadEssentialDataWithInvalidUserIdentifierTest()
        {
            //Act
            var actual = _target.GetLibraryBookUploadEssentialData(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual.PublisherName));
            Assert.AreEqual(0, actual.LawAreas.Count);
        }

        /// <summary>
        /// Scenario: Test method is to get the required information for library book upload.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetLibraryBookUploadEssentialDataTest()
        {
            //Arrange
            const int userId = 114907;
            const string publisherName = "   BJU";
            var bjuPublisherInfo = new PublisherDTO { ID = 7, Name = PublisherName.Bju };
            _mockLibraryBookUnitOfWork.Setup(x => x.AppUserRepository.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockLibraryBookUnitOfWork.Setup(x => x.PublisherRepository.GetPublisherByCompanyId(729)).Returns(bjuPublisherInfo);
            _mockLawAreaProvider.Setup(x => x.GetLawAreas()).Returns(LawAreaResultTestData);
            _mockLibraryBookUnitOfWork.Setup(x => x.PublicationTitlesRepository.GetLibraryCollectionPublicationTitles(7)).Returns(SampleLibraryCollectionNames);

            //Act
            var actual = _target.GetLibraryBookUploadEssentialData(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(publisherName.Trim(), actual.PublisherName);
            Assert.AreEqual(3, actual.LawAreas.Count);
            Assert.AreEqual(10, actual.LibraryCollectionNames.Count);
            Assert.IsTrue(!actual.LibraryCollectionNames.Any(x => x.StartsWith(PublicationTitleName.LibraryCollectionNamePrefix, StringComparison.OrdinalIgnoreCase)));
            Assert.AreEqual("Arbeidsrecht", actual.LibraryCollectionNames.ElementAt(0));
            Assert.AreEqual("Gezondheidsrecht", actual.LibraryCollectionNames.ElementAt(1));
            Assert.AreEqual("Personen- en familierecht DIGIBIEB collectie", actual.LibraryCollectionNames.ElementAt(2));
            Assert.AreEqual("Financieel recht", actual.LibraryCollectionNames.ElementAt(3));
            Assert.AreEqual("Internationaal Recht", actual.LibraryCollectionNames.ElementAt(4));
            Assert.AreEqual("Ondernemingsrecht en Insolventierecht", actual.LibraryCollectionNames.ElementAt(5));
            Assert.AreEqual("Insolventierecht", actual.LibraryCollectionNames.ElementAt(6));
            Assert.AreEqual("Burgerlijk Procesrecht", actual.LibraryCollectionNames.ElementAt(7));
            Assert.AreEqual("Verbintenissenrecht", actual.LibraryCollectionNames.ElementAt(8));
            Assert.AreEqual("Strafrecht", actual.LibraryCollectionNames.ElementAt(9));
        }

        /// <summary>
        /// Scenario: Test method is to get the knowhow customer integration settings when company identifier is not valid.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetKnowhowCustomerIntegrationDataWithInvalidCompanyIdentifierTest()
        {
            //Act
            var actual = _target.GetKnowhowCustomerIntegrationData(0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is to get the knowhow customer integration settings with company identifier.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetKnowhowCustomerIntegrationData()
        {
            //Arrange
            _mockLibraryBookUnitOfWork.Setup(x => x.KnowhowCustomerIntegrationRepository.GetLibraryKnowhowDetail(It.IsAny<int>(), It.IsAny<string>())).Returns(KnowhowCustomerIntegrationDTO);

            //Act
            var actual = _target.GetKnowhowCustomerIntegrationData(729);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(KnowhowCustomerIntegrationDTO.AccountName, actual.AccountName);
            Assert.AreEqual(KnowhowCustomerIntegrationDTO.AccountPassword, actual.AccountPassword);
            Assert.AreEqual(KnowhowCustomerIntegrationDTO.RemotePath, actual.RemotePath);
        }

        /// <summary>
        /// Scenario: Test method to save library book information along with authors.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            const long expectedLibraryBookId = 1;
            _mockLibraryBookUnitOfWork.Setup(x => x.LibraryBookRepository.Save(It.IsAny<LibraryBook>())).Returns(expectedLibraryBookId);
            _mockLibraryBookUnitOfWork.Setup(x => x.LibraryBookAuthorRepository.Save(It.IsAny<ICollection<LibraryBookAuthor>>())).Verifiable();

            //Act
            var actual = _target.Save(GetLibraryBookUploadRequest());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedLibraryBookId, actual);
            _mockLibraryBookUnitOfWork.Verify(x => x.LibraryBookRepository.Save(It.IsAny<LibraryBook>()), Times.Once);
            _mockLibraryBookUnitOfWork.Verify(x => x.LibraryBookAuthorRepository.Save(It.Is<ICollection<LibraryBookAuthor>>(y => y.All(p => p.LibraryBookId == expectedLibraryBookId))), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to update the status of library book once the documents upload successfully.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void UpdateBookUploadStatusTest()
        {
            //Arrange
            const long libraryBookId = 1;
            _mockLibraryBookUnitOfWork.Setup(x => x.LibraryBookRepository.UpdateBookUploadStatus(It.IsAny<long>())).Verifiable();

            //Act
            _target.UpdateBookUploadStatus(libraryBookId);

            //Assert
            _mockLibraryBookUnitOfWork.Verify(x => x.LibraryBookRepository.UpdateBookUploadStatus(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "UpdateLibraryBookPrice" method.
        /// Expectation: Result should returns empty response status. 
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookWithUnauthorizedPublisherTest()
        {
            //Arrange
            var libraryBookPriceRequest = new LibraryBookPriceRequest
            {
                CompanyId = 1,
                Price = 99,
                DocumentId = "4919245",
                UserId = 1,
                PublishingStatus = "04"
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookDocument);
            _mockLibraryBookUnitOfWork.Setup(x => x.PublisherRepository.GetPublisherByCompanyId(1)).Returns(new PublisherDTO { Name = "Bju" });

            //Act
            var actual = _target.UpdateLibraryBookPrice(libraryBookPriceRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
            _mockLibraryBookPriceUpdater.Verify(x => x.UpdatePrice(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "UpdateLibraryBookPrice" method.
        /// Expectation: Result should returns success response status. 
        ///</summary>
        [TestMethod]
        public void UpdateLibraryBookPriceTestForKluwerPublisher()
        {
            //Arrange
            var libraryBookPriceRequest = new LibraryBookPriceRequest
            {
                CompanyId = 1,
                Price = 99,
                DocumentId = "4919245",
                UserId = 1,
                PublishingStatus = "04"
            };
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookDocument);
            _mockLibraryBookUnitOfWork.Setup(x => x.PublisherRepository.GetPublisherByCompanyId(1)).Returns(new PublisherDTO { Name = "Kluwer" });
            _mockLibraryBookPriceUpdater.Setup(x => x.UpdatePrice(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.Success);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.UpdateLibraryBookPrice(libraryBookPriceRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the law area result test data.
        /// </summary>
        /// <value>
        /// The law area result test data.
        /// </value>
        private static ICollection<string> LawAreaResultTestData => new List<string>
        {
            "Algemeen",
            "Belastingrecht",
            "Sportrecht"
        };

        /// <summary>
        /// Gets the knowhow customer integration dto.
        /// </summary>
        /// <value>
        /// The knowhow customer integration dto.
        /// </value>
        private static KnowhowCustomerIntegrationDTO KnowhowCustomerIntegrationDTO => new KnowhowCustomerIntegrationDTO
        {
            AccountName = "mas",
            AccountPassword = "mas-001",
            RemotePath = "https://files.google.com/remote.php/webdav//publishers/mas/"
        };

        /// <summary>
        /// Gets the library book upload request.
        /// </summary>
        /// <value>
        /// The library book upload request.
        /// </value>
        private static LibraryBookUploadRequest GetLibraryBookUploadRequest()
        {
            var libraryBookUploadRequest = new LibraryBookUploadRequest
            {
                SeriesNumber = "MAS01",
                Uuid = "9c4ecee2-daf7-4681-98f2-0750ca73b53f",
                TitleTextOfSeries = "DE NUMERUS IN HEX CLAUSUS GOEDERENRECHX",
                TitleTextOfBook = "Onderneming & Recht",
                SubtitleTextOfBook = "Onderneming & Recht - DE NUMERUS IN HEX CLAUSUS GOEDERENRECHX",
                EditionNumber = "1",
                Summary = "Voor u ligt een boek dat volgens de auteur ervan - gelet op het onderwerp- ongetwijfeld \"alarmingly short is.Het is gewijd aan de herkomsten de betekenis van de geslotenheid van het goederenrechtelijk systeem.Deze regel van goederenrecht,vaak kortweg aangeduid als de numerusclausus,krijgt in de literatuur meestal een beperkte uitleg: partijen kunnenslechts de in de wet geregelde goederenrechtelijke rechten vestigen. Overde rechtvaardiging en reikwijdte van deze regel blijkt echter veel meer tezeggen. De numerus clausus wordtnamelijk gedragen door grote algemenebeginselen en pas in het licht van deze beginselen kan de geslotenheidvan het goederenrechtelijk systeem echt worden begrepen. Zij drukt hetprimaat van de wetgever uit, maar reikt tevens de rechter gezichtspuntenaan met behulp waarvan hij de goederenrechtelijke regels kan uitleggen.Het proefschrift van Struycken bevat negen hoofdstukken.Na een inleidingen verantwoording betreffen de hoofdstukken 2,3 en 5 respectievelijkde wettelijke verankering, de herkomst en de ratio van de numerusclausus en bevat hoofdstuk 4 een rechtsvergelijkend overzicht van de geslotenheidvan het goederenrechtelijk systeem in een aantal vreemderechtsstelsels.Hoofdstuk 6 behandelt - uitgaande van de gedachte van eenbeperkte partijautonomie in het goederenrecht -de mogelijkheden en onmogelijkhedenbij de vestiging van beperkte rechten. Hoofdstuk 7 gaatdieper in op andere(on)mogelijke vormen van splitsing van rechten en afsplitsingvan bevoegdheden.Hoofdstuk 8 richt zich op de(wetssystematische)gevolgen van de numerus clausus, met aandacht voor de inwisselbaarheidvan wettelijk toegestane typen goederenrechtelijke rechten envoor het gebruik van verbintenisrechtelijke figuren in plaats van goederenrechtelijke.Hoofdstuk 9 ten slotte weeft de gesponnen draden aaneentot een eindoordeel over het belang en de toekomst van de numerus clausus.Het bevat een opdracht aan de wetgever, rechter en wetenschap.De studie van Struycken geeft niet alleen de liefhebber van dogmatischeexercities de nodige stof ter overdenking, maar bevat ook voor depraktijkjurist veel lezens-en behartigingswaardigs.Het boek nodigt beidenuit tot kritische overpeinzing.De redactie is verheugd dat ditboek inde Serie Onderneming en Recht verschijnt.",
                Sku = "SKU000123456",
                Isbn = "1234567890123",
                PublisherName = "Kluwer",
                IssueYear = "2019",
                PublicationDate = new DateTime().AddMonths(2),
                CityOfPublication = "De Pier",
                LawArea = "Algemeen",
                PublishingStatus = "08",
                Pages = 80,
                Price = 78.45M,
                PublisherCompanyId = 729,
                UploadedByUserId = 104907,
                UploadedOnDateTime = DateTime.Now
            };
            libraryBookUploadRequest.Authors.AddRange(new List<string> { "Manish Solanki", "Jaimin Patel" });
            return libraryBookUploadRequest;
        }

        /// <summary>
        /// Gets the library book document.
        /// </summary>
        /// <value>
        /// The library book document.
        /// </value>
        private static SolrResult LibraryBookDocument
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
                                new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                                new DocumentField(SearchIndex.BookPrice, 99.0f),
                                new DocumentField(SearchIndex.Source, new[] {"Handboek Handel met voorwetenschap - druk: 1 - 2018"}),
                            }
                        }
                    },
                };
            }
        }

        /// <summary>
        /// Gets the sample library collection names.
        /// </summary>
        /// <value>
        /// The sample library collection names.
        /// </value>
        private static ICollection<string> SampleLibraryCollectionNames => new List<string>
        {
            "DIGIBIEB collectie Arbeidsrecht",
            "digibieb collectie Gezondheidsrecht",
            "DIGIBIEB collectie Personen- en familierecht DIGIBIEB collectie     ",
            "DIGIBIEB collectie Financieel recht",
            "DIGIBIEB collectie           Internationaal Recht",
            "DIGIBIEB collectie Ondernemingsrecht en Insolventierecht",
            "DIGIBIEB collectie Insolventierecht",
            "DIGIBIEB collectie Burgerlijk Procesrecht",
            "DIGIBIEB collectie Verbintenissenrecht   ",
            "DIGIBIEB collectie       Strafrecht       "
        };

        #endregion

    }
}
