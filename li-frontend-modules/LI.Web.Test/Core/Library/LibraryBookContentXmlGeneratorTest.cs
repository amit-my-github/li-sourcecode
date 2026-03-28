using LI.Core.Extensions;
using LI.Core.IO;
using LI.Model.BusinessModel.Digibieb;
using LI.Web.Core.Library;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Text;

namespace LI.Web.Test.Core.Library
{
    /// <summary>
    /// Library book content XML generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryBookContentXmlGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookContentXmlGenerator _target;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private IFileWrapper _mockFileWrapper;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockFileWrapper = MockRepository.GenerateMock<IFileWrapper>();
            _target = new LibraryBookContentXmlGenerator { FileWrapper = _mockFileWrapper };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test Generates method.
        /// Expectation: Metadata files should have same information.
        /// </summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange

            const string publisherFolderName = @"D:\MISC\LibraryBookContent\114907\";
            const string publisherFileName = "1234567890123";
            var request = GetLibraryBookUploadRequest();
            request.CollectionName = "Arbeidsrecht";
            var actualFileContent = string.Empty;
            var expectedFileContent = TestData.GetTextFromFile("LI.Web.Test.TestResources.LibraryBook.1234567890123.xml");
            _mockFileWrapper.Expect(x => x.WriteAllText(string.Empty, string.Empty, Encoding.UTF8)).Callback((string path, string contents, Encoding encoding) =>
            {
                actualFileContent = contents;
                return true;
            });


            //Act
            var actual = _target.Generate(request, publisherFolderName, publisherFileName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.FilePath);
            Assert.IsNotNull(actual.ContentType);
            Assert.IsNotNull(actualFileContent);
            Assert.AreEqual(expectedFileContent, actualFileContent);
        }

        /// <summary>
        /// Scenario: Generates the test without price data.
        /// Expectation: Metadata files should have same information.
        /// </summary>
        [TestMethod]
        public void GenerateWithoutPriceDataTest()
        {
            //Arrange

            const string publisherFolderName = @"D:\MISC\LibraryBookContent\114907\";
            const string publisherFileName = "1234567890124";
            var request = GetLibraryBookUploadRequest();
            request.Price = null;
            request.Isbn = "1234567890124";
            var actualFileContent = string.Empty;
            var expectedFileContent = TestData.GetTextFromFile("LI.Web.Test.TestResources.LibraryBook.1234567890124.xml");
            _mockFileWrapper.Expect(x => x.WriteAllText(string.Empty, string.Empty, Encoding.UTF8)).Callback((string path, string contents, Encoding encoding) =>
            {
                actualFileContent = contents;
                return true;
            });


            //Act
            var actual = _target.Generate(request, publisherFolderName, publisherFileName);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.FilePath);
            Assert.IsNotNull(actual.ContentType);
            Assert.IsNotNull(actualFileContent);
            Assert.AreEqual(expectedFileContent, actualFileContent);
        }

        #endregion

        #region Test Data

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
                PublicationDate = new DateTime(2018, 12, 11),
                CityOfPublication = "De Pier",
                LawArea = "Algemeen",
                PublishingStatus = "08",
                Pages = 80,
                Price = 78.45M,
                PublisherCompanyId = 729,
                UploadedByUserId = 104907,
                UploadedOnDateTime = new DateTime(2019, 12, 11, 10, 53, 00, 00)
            };
            libraryBookUploadRequest.Authors.AddRange(new List<string> { "Manish Solanki", "Jaimin Patel" });
            return libraryBookUploadRequest;
        }

        #endregion
    }
}
