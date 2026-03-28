using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Highlighting data provider test class
    /// </summary>
    [TestClass]
    public class HighlightingDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHighlightingDataProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock highlight document repository
        /// </summary>
        private Mock<IHighlightDocumentRepository> _mockHighlightDocumentRepository;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _mockHighlightDocumentRepository = new Mock<IHighlightDocumentRepository>();
            _target = new HighlightingDataProvider("LI", _mockSolrSearcher.Object, _mockHighlightDocumentRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test Execute with null search text.
        /// Expectation: Actual output should be null.
        /// </summary>
        [TestMethod]
        public void ExecuteWithNullSearchTextTest()
        {
            //Arrange 
            _target.SearchText = null;

            //Act
            var actual = _target.Execute();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test Execute with valid data.
        /// Expectation: Actual output should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExecuteWithValidDataTest()
        {
            //Arrange 
            _target.SearchText = "poging fietsen";
            _target.DocumentIds = new List<string> { "123" };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(HighlightingData);

            //Act
            var actual = _target.Execute();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(2, actual.ElementAt(0).Snippets.Count);
            Assert.AreEqual("Parketnummer: 23-003315-15 Datum uitspraak: 23 augustus 2016 VERSTEK Verkort arrest van het gerechtshof Amsterdam gewezen op het hoger beroep, ingesteld tegen het vonnis van de politierechter in de rechtbank Amsterdam van 5 augustus 2015 in de gevoegde strafzaken onder de parketnummers 13/093758-15 en 13/126475-15 tegen [verdachte] , geboren te [geboorteplaats] (Suriname) op [geboortedag] 1964, adres: [adres]. Onderzoek van de zaak Dit arrest is gewezen naar aanleiding van het onderzoek ter terechtzitting in hoger beroep van 9 augustus 2016 en, overeenkomstig het bepaalde bij artikel 422, tweede lid, van het Wetboek van Strafvordering, het onderzoek op de terechtzitting in eerste aanleg. Het hof heeft kennisgenomen van de vordering van de advocaat-generaal. Tenlasteleggingen Aan de verdachte is ten laste gelegd dat: Zaak met parketnummer 13/093758-15: hij op of omstreeks 14 mei 2015 te Amsterdam met het oogmerk van wederrechtelijke toe-eigening heeft weggenomen een <em>fiets</em>, in elk geval enig goed, geheel of ten dele toebehorende aan een ander of anderen dan aan verdachte. Zaak met parketnummer 13/126475-15 (gevoegd): hij op of omstreeks 27 juni 2015 te Amsterdam, in elk geval in Nederland, ter uitvoering van het door verdachte voorgenomen misdrijf om met het oogmerk van wederrechtelijke toe-eigening weg te nemen een <em>fiets</em>, geheel of ten dele toebehorende aan een ander of anderen dan aan verdachte en die/dat weg te nemen <em>fiets</em> onder zijn bereik te brengen door middel van braak en/of verbreking, zich opzettelijk naar voornoemde <em>fiets</em> heeft begeven met een schaar, in elk geval een soortgelijk voorwerp, waarna hij, verdachte, met voornoemde schaar in het slot van voornoemde <em>fiets</em> heeft gewrikt, terwijl de uitvoering van dat voorgenomen misdrijf niet is voltooid. Voor zover in de tenlasteleggingen taal- en/of schrijffouten voorkomen, zal het hof deze verbeterd lezen. De verdachte wordt daardoor niet in de verdediging geschaad. Vonnis waarvan beroep Het vonnis waarvan beroep zal op grond van proceseconomische redenen worden vernietigd. Bewezenverklaring Het hof acht wettig en overtuigend bewezen dat de verdachte het in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 ten laste gelegde heeft begaan, met dien verstande dat: Zaak met parketnummer 13/093758-15: hij op 14 mei 2015 te Amsterdam met het oogmerk van wederrechtelijke toe-eigening heeft weggenomen een <em>fiets</em>, toebehorende aan ander of anderen dan aan verdachte. Zaak met parketnummer 13/126475-15 (gevoegd): hij op 27 juni 2015 te Amsterdam ter uitvoering van het door verdachte voorgenomen misdrijf om met het oogmerk van wederrechtelijke toe-eigening weg te nemen een <em>fiets</em>, toebehorende aan een ander of anderen dan aan verdachte en die weg te nemen <em>fiets</em> onder zijn bereik te brengen door middel van verbreking, zich opzettelijk naar voornoemde <em>fiets</em> heeft begeven met een schaar, waarna hij, verdachte, met voornoemde schaar in het slot van voornoemde <em>fiets</em> heeft gewrikt, terwijl de uitvoering van dat voorgenomen misdrijf niet is voltooid. Hetgeen in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 meer of anders is ten laste gelegd, is niet bewezen. De verdachte moet hiervan worden vrijgesproken. Het hof grondt zijn overtuiging dat de verdachte het bewezen verklaarde heeft begaan op de feiten en omstandigheden die in de volgende bewijsmiddelen zijn vervat. Strafbaarheid van het bewezen verklaarde Er is geen omstandigheid aannemelijk geworden die de strafbaarheid van het in de zaak met parketnummer 13-093758-15 en in de zaak met parketnummer 13-126475-15 bewezen verklaarde uitsluit, zodat dit strafbaar is. Het in de zaak met parketnummer 13-093758-15 bewezen verklaarde levert op: diefstal. Het in de zaak met parketnummer 13-126475-15 bewezen verklaarde levert op: <em>poging</em> tot diefstal waarbij de schuldige het weg te nemen goed onder zijn bereik heeft gebracht door middel van verbreking. Strafbaarheid van de verdachte Er is geen omstandigheid aannemelijk geworden die de strafbaarheid van de verdachte ten aanzien van het in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 bewezen verklaarde uitsluit, zodat de verdachte strafbaar is. Oplegging van straf De politierechter in de rechtbank Amsterdam heeft de verdachte voor het in eerste aanleg bewezen verklaarde veroordeeld tot een gevangenisstraf voor de duur van drie weken, met aftrek van de tijd die verdachte voor de tenuitvoerlegging van de uitspraak in verzekering heeft doorgebracht. Tegen voormeld vonnis is door de verdachte hoger beroep ingesteld. De advocaat-generaal heeft gevorderd dat de verdachte zal worden veroordeeld tot dezelfde straf als door de rechter in eerste aanleg opgelegd. Het hof heeft in hoger beroep de op te leggen straf bepaald op grond van de ernst van de feiten en de omstandigheden waaronder deze zijn begaan en gelet op de persoon van de verdachte. Het hof heeft daarbij in het bijzonder het volgende in beschouwing genomen. De verdachte heeft eenmaal een <em>fiets</em> gestolen en eenmaal geprobeerd dat te doen. Fietsendiefstal dan wel een <em>poging</em> daartoe is een vervelend strafbaar feit nu dit van weinig respect voor het eigendomsrecht van een ander getuigt, tot overlast kan leiden en tot gevolg kan hebben dat schade wordt toegebracht aan de eigenaar. Blijkens een de verdachte betreffend uittreksel uit de Justitiële Documentatie van 21 juli 2016 is hij eerder meermalen malen onherroepelijk veroordeeld voor diefstallen. Gelet op het voorgaande, zijn er naar het oordeel van het hof geen omstandigheden gebleken om af te wijken van de straf die de politierechter in eerste aanleg heeft opgelegd. Alles afwegende is naar het oordeel van het hof een onvoorwaardelijke gevangenisstraf van na te volgen duur passend en geboden. Toepasselijke wettelijke voorschriften De op te leggen straf is gegrond op de artikelen 45, 57, 63 en 310 van het Wetboek van Strafrecht. Deze wettelijke voorschriften worden toegepast zoals geldend ten tijde van het bewezen verklaarde. BESLISSING Het hof: Vernietigt het vonnis waarvan beroep en doet opnieuw recht: Verklaart zoals hiervoor overwogen bewezen dat de verdachte het in de zaak met parketnummer13/093758-15 en in de zaak met parketnummer 13/126475-15 ten laste gelegde heeft begaan. Verklaart niet bewezen hetgeen de verdachte meer of anders is ten laste gelegd dan hierboven is bewezen verklaard en spreekt de verdachte daarvan vrij. Verklaart het in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 bewezen verklaarde strafbaar, kwalificeert dit als hiervoor vermeld en verklaart de verdachte strafbaar. Veroordeelt de verdachte tot een gevangenisstraf voor de duur van 3 (drie) weken . Beveelt dat de tijd die door de verdachte vóór de tenuitvoerlegging van deze uitspraak in enige in artikel 27, eerste lid, of artikel 27a van het Wetboek van Strafrecht bedoelde vorm van voorarrest is doorgebracht, bij de uitvoering van de opgelegde gevangenisstraf in mindering zal worden gebracht, voor zover die tijd niet reeds op een andere straf in mindering is gebracht. Dit arrest is gewezen door de meervoudige strafkamer van het gerechtshof Amsterdam, waarin zitting hadden mr. A.D.R.M. Boumans, mr. F.M.D. Aardema en mr. G.M. Boekhoudt, in tegenwoordigheid van mr. C.J.J. Kwint, griffier, en is uitgesproken op de openbare terechtzitting van dit gerechtshof van 23 augustus 2016. [.......] [.......]. Diefstal en <em>poging</em> diefstal <em>fiets</em>. . ECLI:NL:GHAMS:2016:3414 . 23-003315-15 . Uitspraak . Strafrecht . Hoger beroep . Websites. Rechtspraak.nl. Uitspraken . ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>.", actual.ElementAt(0).Snippets.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test Get Snippets with null search text.
        /// Expectation: Actual output should be null.
        /// </summary>
        [TestMethod]
        public void GetSnippetsWithNullSearchTextTest()
        {
            //Arrange 
            _target.SearchText = null;

            //Act
            var actual = _target.GetSnippets();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test GetSnippets with valid data.
        /// Expectation: Actual output should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetSnippetsWithValidDataTest()
        {
            //Arrange 
            _target.SearchText = "recht";
            _target.DocumentIds = new List<string> { "123" };
            _target.ExcludedFilters.Add("Sources:De\\ auto,\\ zakelijk\\ en\\ privé");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SnippetData);

            //Act
            var actual = _target.GetSnippets();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(2, actual.ElementAt(0).Snippets.Count);
            Assert.AreEqual("GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.", actual.ElementAt(0).Snippets.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test  method is verifying the process of document snippets .
        /// Expectation: Expected results should have contain snippets items.
        /// </summary>
        [TestMethod]
        public void GetDocumentSnippetsWithValidDataTest()
        {
            //Arrange 
            var request = new DocumentSnippetsRequest
            {
                SearchText = "recht",
                UserId = 1,
                CompanyId = 1
            };
            request.DocumentIds.AddRange(new List<string> { "4587954", "4587955" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentSnippets);

            //Act
            var actual = _target.GetDocumentSnippets(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(2, actual.ElementAt(0).Snippets.Count);
            Assert.AreEqual(2, actual.ElementAt(1).Snippets.Count);
            Assert.AreEqual("4587954", actual.ElementAt(0).DocumentId);
            Assert.AreEqual("4587955", actual.ElementAt(1).DocumentId);
        }

        /// <summary>
        /// Scenario: Test method is check to the eligibility for highlighting document.
        /// Expectation: Expected results should be true.
        /// </summary>
        [TestMethod]
        public void CheckEligibilityForHighlightingDocumentTest()
        {
            //Arrange 
            const string requestUrl = "https://professional.fiscaaltotaal.nl/Content/Pages/viewnieuws.aspx?id=6b32336e-3462-4f47-b1ab-21785b619ebb&token=745A54A16801AA946DC4A87B0796543E1D59BD63EEC1E098A9BD464FAE6C8EFCA93F097385976D48F5F03FA17701DF387A94A077A28798DBB3130408C8F7F4E7B071B82F73E1F0D50F4366092AE123D5F4DDAA690D135FA65227BA2CC89331F126D8B154B8B4FD7E5964821EFAB0370FA590D59CB0372C7EFE3672195AAAB9991746424398D04866B76FE0243D3CF071FF66689F48962C5A754BDBEC490548D929396CF4D924C53C75930146D866A3E6AD485201";
            _mockHighlightDocumentRepository.Setup(x=>x.GetHighlightingInformation(It.IsAny<string>())).Returns( new HighlightDocumentDTO { ID = 68});

            //Act
            var actual = _target.CheckEligibilityForHighlightingDocument(new Uri(requestUrl));

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method is check to the eligibility for highlighting document with invalid url extension.
        /// Expectation: Expected results should be false.
        /// </summary>
        [TestMethod]
        public void CheckEligibilityForHighlightingDocumentInvalidUrlExtensionTest()
        {
            //Arrange 
            const string requestUrl = "https://professional.fiscaaltotaal.nl/Content/Pages/viewnieuws.xyz?id=6b32336e-3462-4f47-b1ab-21785b619ebb&token=745A54A16801AA946DC4A87B0796543E1D59BD63EEC1E098A9BD464FAE6C8EFCA93F097385976D48F5F03FA17701DF387A94A077A28798DBB3130408C8F7F4E7B071B82F73E1F0D50F4366092AE123D5F4DDAA690D135FA65227BA2CC89331F126D8B154B8B4FD7E5964821EFAB0370FA590D59CB0372C7EFE3672195AAAB9991746424398D04866B76FE0243D3CF071FF66689F48962C5A754BDBEC490548D929396CF4D924C53C75930146D866A3E6AD485201";

            //Act
            var actual = _target.CheckEligibilityForHighlightingDocument(new Uri(requestUrl));

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method is check to the eligibility for highlighting document with null url.
        /// Expectation: Expected results should be false.
        /// </summary>
        [TestMethod]
        public void CheckEligibilityForHighlightingDocumentNullUrlTest()
        {
            //Act
            var actual = _target.CheckEligibilityForHighlightingDocument(null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Highlighting data.
        /// </summary>
        /// <returns>
        /// Returns Solr result for highlighting
        /// </returns>
        private static SolrResult HighlightingData()
        {
            return new SolrResult
            {
                NumberFound = 1,
                HighlightedDocuments = new[]
                {
                    new HighlightedDocument
                    {
                        Id = "123",
                        Fields = new Dictionary<string, ICollection<string>>
                        {
                            {
                                "Text_Text_2",
                                new List<string>
                                {
                                    "Parketnummer: 23-003315-15 Datum uitspraak: 23 augustus 2016 VERSTEK Verkort arrest van het gerechtshof Amsterdam gewezen op het hoger beroep, ingesteld tegen het vonnis van de politierechter in de rechtbank Amsterdam van 5 augustus 2015 in de gevoegde strafzaken onder de parketnummers 13/093758-15 en 13/126475-15 tegen [verdachte] , geboren te [geboorteplaats] (Suriname) op [geboortedag] 1964, adres: [adres]. Onderzoek van de zaak Dit arrest is gewezen naar aanleiding van het onderzoek ter terechtzitting in hoger beroep van 9 augustus 2016 en, overeenkomstig het bepaalde bij artikel 422, tweede lid, van het Wetboek van Strafvordering, het onderzoek op de terechtzitting in eerste aanleg. Het hof heeft kennisgenomen van de vordering van de advocaat-generaal. Tenlasteleggingen Aan de verdachte is ten laste gelegd dat: Zaak met parketnummer 13/093758-15: hij op of omstreeks 14 mei 2015 te Amsterdam met het oogmerk van wederrechtelijke toe-eigening heeft weggenomen een <em>fiets</em>, in elk geval enig goed, geheel of ten dele toebehorende aan een ander of anderen dan aan verdachte. Zaak met parketnummer 13/126475-15 (gevoegd): hij op of omstreeks 27 juni 2015 te Amsterdam, in elk geval in Nederland, ter uitvoering van het door verdachte voorgenomen misdrijf om met het oogmerk van wederrechtelijke toe-eigening weg te nemen een <em>fiets</em>, geheel of ten dele toebehorende aan een ander of anderen dan aan verdachte en die/dat weg te nemen <em>fiets</em> onder zijn bereik te brengen door middel van braak en/of verbreking, zich opzettelijk naar voornoemde <em>fiets</em> heeft begeven met een schaar, in elk geval een soortgelijk voorwerp, waarna hij, verdachte, met voornoemde schaar in het slot van voornoemde <em>fiets</em> heeft gewrikt, terwijl de uitvoering van dat voorgenomen misdrijf niet is voltooid. Voor zover in de tenlasteleggingen taal- en/of schrijffouten voorkomen, zal het hof deze verbeterd lezen. De verdachte wordt daardoor niet in de verdediging geschaad. Vonnis waarvan beroep Het vonnis waarvan beroep zal op grond van proceseconomische redenen worden vernietigd. Bewezenverklaring Het hof acht wettig en overtuigend bewezen dat de verdachte het in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 ten laste gelegde heeft begaan, met dien verstande dat: Zaak met parketnummer 13/093758-15: hij op 14 mei 2015 te Amsterdam met het oogmerk van wederrechtelijke toe-eigening heeft weggenomen een <em>fiets</em>, toebehorende aan ander of anderen dan aan verdachte. Zaak met parketnummer 13/126475-15 (gevoegd): hij op 27 juni 2015 te Amsterdam ter uitvoering van het door verdachte voorgenomen misdrijf om met het oogmerk van wederrechtelijke toe-eigening weg te nemen een <em>fiets</em>, toebehorende aan een ander of anderen dan aan verdachte en die weg te nemen <em>fiets</em> onder zijn bereik te brengen door middel van verbreking, zich opzettelijk naar voornoemde <em>fiets</em> heeft begeven met een schaar, waarna hij, verdachte, met voornoemde schaar in het slot van voornoemde <em>fiets</em> heeft gewrikt, terwijl de uitvoering van dat voorgenomen misdrijf niet is voltooid. Hetgeen in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 meer of anders is ten laste gelegd, is niet bewezen. De verdachte moet hiervan worden vrijgesproken. Het hof grondt zijn overtuiging dat de verdachte het bewezen verklaarde heeft begaan op de feiten en omstandigheden die in de volgende bewijsmiddelen zijn vervat. Strafbaarheid van het bewezen verklaarde Er is geen omstandigheid aannemelijk geworden die de strafbaarheid van het in de zaak met parketnummer 13-093758-15 en in de zaak met parketnummer 13-126475-15 bewezen verklaarde uitsluit, zodat dit strafbaar is. Het in de zaak met parketnummer 13-093758-15 bewezen verklaarde levert op: diefstal. Het in de zaak met parketnummer 13-126475-15 bewezen verklaarde levert op: <em>poging</em> tot diefstal waarbij de schuldige het weg te nemen goed onder zijn bereik heeft gebracht door middel van verbreking. Strafbaarheid van de verdachte Er is geen omstandigheid aannemelijk geworden die de strafbaarheid van de verdachte ten aanzien van het in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 bewezen verklaarde uitsluit, zodat de verdachte strafbaar is. Oplegging van straf De politierechter in de rechtbank Amsterdam heeft de verdachte voor het in eerste aanleg bewezen verklaarde veroordeeld tot een gevangenisstraf voor de duur van drie weken, met aftrek van de tijd die verdachte voor de tenuitvoerlegging van de uitspraak in verzekering heeft doorgebracht. Tegen voormeld vonnis is door de verdachte hoger beroep ingesteld. De advocaat-generaal heeft gevorderd dat de verdachte zal worden veroordeeld tot dezelfde straf als door de rechter in eerste aanleg opgelegd. Het hof heeft in hoger beroep de op te leggen straf bepaald op grond van de ernst van de feiten en de omstandigheden waaronder deze zijn begaan en gelet op de persoon van de verdachte. Het hof heeft daarbij in het bijzonder het volgende in beschouwing genomen. De verdachte heeft eenmaal een <em>fiets</em> gestolen en eenmaal geprobeerd dat te doen. Fietsendiefstal dan wel een <em>poging</em> daartoe is een vervelend strafbaar feit nu dit van weinig respect voor het eigendomsrecht van een ander getuigt, tot overlast kan leiden en tot gevolg kan hebben dat schade wordt toegebracht aan de eigenaar. Blijkens een de verdachte betreffend uittreksel uit de Justitiële Documentatie van 21 juli 2016 is hij eerder meermalen malen onherroepelijk veroordeeld voor diefstallen. Gelet op het voorgaande, zijn er naar het oordeel van het hof geen omstandigheden gebleken om af te wijken van de straf die de politierechter in eerste aanleg heeft opgelegd. Alles afwegende is naar het oordeel van het hof een onvoorwaardelijke gevangenisstraf van na te volgen duur passend en geboden. Toepasselijke wettelijke voorschriften De op te leggen straf is gegrond op de artikelen 45, 57, 63 en 310 van het Wetboek van Strafrecht. Deze wettelijke voorschriften worden toegepast zoals geldend ten tijde van het bewezen verklaarde. BESLISSING Het hof: Vernietigt het vonnis waarvan beroep en doet opnieuw recht: Verklaart zoals hiervoor overwogen bewezen dat de verdachte het in de zaak met parketnummer13/093758-15 en in de zaak met parketnummer 13/126475-15 ten laste gelegde heeft begaan. Verklaart niet bewezen hetgeen de verdachte meer of anders is ten laste gelegd dan hierboven is bewezen verklaard en spreekt de verdachte daarvan vrij. Verklaart het in de zaak met parketnummer 13/093758-15 en in de zaak met parketnummer 13/126475-15 bewezen verklaarde strafbaar, kwalificeert dit als hiervoor vermeld en verklaart de verdachte strafbaar. Veroordeelt de verdachte tot een gevangenisstraf voor de duur van 3 (drie) weken . Beveelt dat de tijd die door de verdachte vóór de tenuitvoerlegging van deze uitspraak in enige in artikel 27, eerste lid, of artikel 27a van het Wetboek van Strafrecht bedoelde vorm van voorarrest is doorgebracht, bij de uitvoering van de opgelegde gevangenisstraf in mindering zal worden gebracht, voor zover die tijd niet reeds op een andere straf in mindering is gebracht. Dit arrest is gewezen door de meervoudige strafkamer van het gerechtshof Amsterdam, waarin zitting hadden mr. A.D.R.M. Boumans, mr. F.M.D. Aardema en mr. G.M. Boekhoudt, in tegenwoordigheid van mr. C.J.J. Kwint, griffier, en is uitgesproken op de openbare terechtzitting van dit gerechtshof van 23 augustus 2016. [.......] [.......]. Diefstal en <em>poging</em> diefstal <em>fiets</em>. . ECLI:NL:GHAMS:2016:3414 . 23-003315-15 . Uitspraak . Strafrecht . Hoger beroep . Websites. Rechtspraak.nl. Uitspraken . ECLI:NL:GHAMS:2016:3414 . Strafrecht . Diefstal en <em>poging</em> diefstal <em>fiets</em>."
                                }
                            },
                            {
                                "Title_Text_2",
                                new List<string>
                                {
                                    "Diefstal en <em>poging</em> diefstal <em>fiets</em>."
                                }
                            }

                        }
                    }
                }
            };
        }

        /// <summary>
        /// Documents the snippets.
        /// </summary>
        /// <returns></returns>
        private static SolrResult DocumentSnippets()
        {
            return new SolrResult
            {
                NumberFound = 2,
                HighlightedDocuments = new[]
                {
                    new HighlightedDocument
                    {
                        Id = "4587954",
                        Fields = new Dictionary<string, ICollection<string>>
                        {
                            {
                                "Text_Text_2",
                                new List<string>
                                {
                                    "Text-1"
                                }
                            },
                            {
                                "Title_Text_2",
                                new List<string>
                                {
                                    "Text-2"
                                }
                            }

                        }
                    },
                    new HighlightedDocument
                    {
                        Id = "4587955",
                        Fields = new Dictionary<string, ICollection<string>>
                        {
                            {
                                "Text_Text_2",
                                new List<string>
                                {
                                    "Text-3"
                                }
                            },
                            {
                                "Title_Text_2",
                                new List<string>
                                {
                                    "Text-4"
                                }
                            }

                        }
                    }
                }
            };
        }

        /// <summary>
        /// Highlighting data.
        /// </summary>
        /// <returns>
        /// Returns Solr result for highlighting
        /// </returns>
        private static SolrResult SnippetData()
        {
            return new SolrResult
            {
                NumberFound = 1,
                HighlightedDocuments = new[]
                {
                    new HighlightedDocument
                    {
                        Id = "123",
                        Fields = new Dictionary<string, ICollection<string>>
                        {
                            {
                                "Text_Text_2",
                                new List<string>
                                {
                                    "GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.",
                                    "deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>."
                                }
                            }

                        }
                    }
                }
            };
        }

        #endregion
    }
}