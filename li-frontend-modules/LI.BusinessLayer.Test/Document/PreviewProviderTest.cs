using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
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
    /// Preview provider test class
    /// </summary>
    [TestClass]
    public class PreviewProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPreviewProvider _target;

        /// <summary>
        /// The mock solr index searcher
        /// </summary>
        private Mock<ISolrIndexSearcher> _mockSolrIndexSearcher;

        /// <summary>
        /// The mock preview generator
        /// </summary>
        private Mock<IPreviewGenerator> _mockPreviewGenerator;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock highlighting data provider
        /// </summary>
        private Mock<IHighlightingDataProvider> _mockHighlightingDataProvider;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockSolrIndexSearcher = new Mock<ISolrIndexSearcher>();
            _mockPreviewGenerator = new Mock<IPreviewGenerator>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockHighlightingDataProvider = new Mock<IHighlightingDataProvider>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new PreviewProvider(subSiteCode, _mockSolrIndexSearcher.Object, _mockPreviewGenerator.Object, _mockAppUserRepository.Object, _mockHighlightingDataProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockSolrIndexSearcher.SetupGet(x => x.FilterQueries).Returns(new List<ISolrQuery>());
            _mockSolrIndexSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockPreviewGenerator.SetupGet(x => x.MetaFields).Returns(new List<KeyValuePair<string, string>>());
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
        /// Scenario: Test "GetPreview" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewTest()
        {
            //Arrange
            var request = PreviewRequest;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2, Email = "user1@li.com", Department = "Coding", FullName = "User1" });
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = Documents
            });
            var response = PreviewResponse;
            _mockPreviewGenerator.Setup(x => x.Generate(It.IsAny<SolrDocument>())).Returns(response);

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Title, actual.Title);
            Assert.AreEqual(response.Summary, actual.Summary);
            Assert.AreEqual(response.WithoutHighlightingUrl, actual.WithoutHighlightingUrl);
            Assert.AreEqual(response.PermalinkUrl, actual.PermalinkUrl);
            Assert.AreEqual(response.DossierDocumentId, actual.DossierDocumentId);
            Assert.AreEqual(response.RelatedDossiers.Count, actual.RelatedDossiers.Count);
            Assert.AreEqual(response.Tags.Count, actual.Tags.Count);
            Assert.AreEqual(response.Metadata.Count, actual.Metadata.Count);
        }

        /// <summary>
        /// Scenario: Test "GetPreview" method when no document found in solr.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetPreviewWhenNoDocumentFoundInSolrTest()
        {
            //Arrange
            var request = new PreviewRequest
            {
                DocumentId = "8413030",
                DossierId = 342,
                SearchType = "basic search",
                UserId = 11109,
                DocumentIndexInResult = 2
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2, Email = "user1@li.com", Department = "Coding", FullName = "User1" });
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(new SolrResult
            {
                NumberFound = 0
            });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetPreview" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewWithSnippetsTest()
        {
            //Arrange
            var request = PreviewRequest;
            request.SearchText = "RECHT";
            request.ShowSnippet = true;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2, Email = "user1@li.com", Department = "Coding", FullName = "User1" });
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = Documents
            });
            _mockHighlightingDataProvider.Setup(x => x.GetSnippets()).Returns(new List<DocumentSnippet>
            {
                new DocumentSnippet
                {
                    DocumentId = "8413030", Snippets =
                    {
                        "GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.",
                        "deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>."
                    }
                }
            });
            _mockPreviewGenerator.Setup(x => x.Generate(It.IsAny<SolrDocument>())).Returns(PreviewResponse);

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Voorkeursresultaat AB 2000/180 - Met noot - Veen van der, J.H. - College van Beroep voor het bedrijfsleven - 11-01-2000", actual.Title);
            Assert.AreEqual("1 Bij de tot de AEX gerichte aanwijzing zijn de belangen van de persoon of rechtspersoon op wie die aanwijzing betrekking heeft, rechtstreeks betrokken, aangezien voor de AEX uit art. 11 lid 5 Wet toezicht effectenverkeer 1995 de verplichting voortvloeit aan de aanwijzing te voldoen. De aanwijzing heeft niet slechts betrekking op de effecteninstelling, maar evenzeer op de twee bestuurders. Ten aanzien van hen kan niet worden gesproken van een — volgens vaste rechtspraak tot niet-ontvankelijkheid leidende — situatie waarin niet meer dan een afgeleid belang aan de orde is. Appellant sub 2 (directeur) is weliswaar werknemer van de effecteninstelling, maar het besluit richt zich in dezelfde mate tot hem als tot zijn werkgever (appellante sub 1). Het bezwaar van appellant sub 2 is ten onrechte niet-ontvankelijk verklaard. 2 De aanwijzing is gericht op het treffen van maatregelen jegens een betrokkene en daardoor van onmiddellijke betekenis voor diens juridische positie. Aldus is sprake van een besluit in de zin van de Awb . 3 De AEX is niet te beschouwen als de bevoegde autoriteit in de zin van art. 22 Richtlijn 93/22/EEG (diensten beleggingen in effecten). De uiteindelijke verantwoordelijkheid voor de naleving van de regels bedoeld in art. 11 lid 3 Wte 1995 berust bij de STE. De AEX beoordeelt in eerste instantie of de door haar gegeven regels (het Algemeen reglement AEX) worden of zijn overtreden en welk optreden in verband daarmede noodzakelijk is. De eigen verantwoordelijkheid — in communautair en nationaal verband — van de STE maakt dat een toetsing door de STE in voorkomend geval niet marginaal kan zijn. De STE is terecht overgegaan tot een eigen beoordeling. Evenwel wordt uit de aanwijzing noch het bestreden besluit duidelijk op grond van welke elementen van de in de schikking tussen appellant sub 2 en de Securities and Futures Commission te Hong Kong vervatte berisping zou moeten worden geoordeeld dat een smet is geworpen op de deskundigheid dan wel de betrouwbaarheid van appellant sub 2. De STE heeft haar oordeel daaromtrent van een zo beperkte grondslag voorzien dat dit oordeel daarop niet kan steunen. 4 De vordering tot vergoeding van schade wordt afgewezen. Niet is komen vast te staan dat de handhaving van de aanwijzing niet alsnog met een deugdelijke motivering kan worden onderbouwd.", actual.Summary);
            Assert.AreEqual("documents/8413030?srcfrm=basic+search&hl=0", actual.WithoutHighlightingUrl);
            Assert.AreEqual("documents/8413030", actual.PermalinkUrl);
            Assert.AreEqual(7653, actual.DossierDocumentId);
            Assert.AreEqual(new List<RelatedDossier> { new RelatedDossier { Id = 322, Name = "dossier1" }, new RelatedDossier { Id = 542, Name = "dossier2" } }.Count, actual.RelatedDossiers.Count);
            Assert.AreEqual(new List<string> { "tag1", "tag2" }.Count, actual.Tags.Count);
            Assert.AreEqual(new List<PreviewMetadata>
            {
                new PreviewMetadata{Key = "Source", Label = "Bron", Value = "AB; Module Algemeen Bestuursrecht"}
            }.Count, actual.Metadata.Count);
            Assert.AreEqual(2, actual.Snippets.Count);
            Assert.AreEqual("GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.", actual.Snippets.ElementAt(0));
            Assert.AreEqual("deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>.", actual.Snippets.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetPreview" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewSnippetsWithNullDossierTest()
        {
            //Arrange
            var request = PreviewRequest;
            request.DossierId = null;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1, Email = "user2@li.com", Department = "LI", FullName = "User2" });
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = Documents
            });
            _mockHighlightingDataProvider.Setup(x => x.GetSnippets()).Returns(new List<DocumentSnippet>
            {
                new DocumentSnippet
                {
                    DocumentId = "8413030", Snippets =
                    {
                        "GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.",
                        "deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>."
                    }
                }
            });
            var response = PreviewResponse;
            response.Snippets.AddRange(new List<string>
            {
                "GEMEENTEBLAD Officiële uitgave van de gemeente Raalte BESTUUR & <em>RECHT</em> Uit onderzoek van de gemeente Raalte is gebleken dat onderstaande personen niet meer wonen op het adres waar zij volgens de Basisregistratie Personen (BRP) staan ingeschreven. Het adresonderzoek heeft geen resultaat opgeleverd. Het college van burgemeester en wethouders heeft het voornemen de bijhouding van de persoonslijsten van onderstaande personen op te schorten. Dit betekent dat zij daardoor niet meer als ingezetenen van.",
                "deze wijze worden gepubliceerd. BESTUUR & <em>RECHT</em> . Gemeenteblad. Overige overheidsinformatie . Websites. Overheid.nl - Lagere overheden . Gmb. 2018, 86382 . Gemeenteblad. Overige overheidsinformatie . Bestuur (Organisatie en beleid) . BESTUUR & <em>RECHT</em>."
            });
            _mockPreviewGenerator.Setup(x => x.Generate(It.IsAny<SolrDocument>())).Returns(response);

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Title, actual.Title);
            Assert.AreEqual(response.Summary, actual.Summary);
            Assert.AreEqual(response.WithoutHighlightingUrl, actual.WithoutHighlightingUrl);
            Assert.AreEqual(response.PermalinkUrl, actual.PermalinkUrl);
            Assert.AreEqual(response.RelatedDossiers.Count, actual.RelatedDossiers.Count);
            Assert.AreEqual(response.Metadata.Count, actual.Metadata.Count);
            Assert.AreEqual(response.Snippets.Count, actual.Snippets.Count);
            Assert.AreEqual(response.Snippets.ElementAt(0), actual.Snippets.ElementAt(0));
            Assert.AreEqual(response.Snippets.ElementAt(1), actual.Snippets.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "GetPreview" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewWithSpecialFeaturesTest()
        {
            //Arrange
            var specialFeatureSequence = new[] { SpecialFeatureLinkType.LawDelegated, SpecialFeatureLinkType.LawPolicy };
            var request = PreviewRequest;
            request.DossierId = null;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1, Email = "user2@li.com", Department = "LI", FullName = "User2" });
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = Documents
            });
            var response = PreviewResponse;
            response.SpecialFeatureLinks.Clear();
            response.SpecialFeatureLinks.AddRange(new List<SpecialFeatureLink>
            {
                new SpecialFeatureLink {Name = SpecialFeatureLinkType.LawDelegated, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Gedelegeerde regelgeving"},
                new SpecialFeatureLink {Name = SpecialFeatureLinkType.LawPolicy, Action = SpecialFeatureLinkAction.Search, DisplayLabel = "Beleidsregels"}
            });
            _mockPreviewGenerator.Setup(x => x.Generate(It.IsAny<SolrDocument>())).Returns(response);

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Title, actual.Title);
            Assert.AreEqual(response.Summary, actual.Summary);
            Assert.AreEqual(response.WithoutHighlightingUrl, actual.WithoutHighlightingUrl);
            Assert.AreEqual(response.PermalinkUrl, actual.PermalinkUrl);
            Assert.AreEqual(response.RelatedDossiers.Count, actual.RelatedDossiers.Count);
            Assert.AreEqual(response.Metadata.Count, actual.Metadata.Count);
            Assert.IsNotNull(actual.SpecialFeatureLinks);
            Assert.AreEqual(2, actual.SpecialFeatureLinks.Count);
            CollectionAssert.AreEqual(specialFeatureSequence, actual.SpecialFeatureLinks.Select(x => x.Name).ToArray());
        }

        /// <summary>
        /// Scenario: Test "GetPreview" method when IsGroupDocumentCall=true.
        /// Expectation: Result should be same as expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPreviewWhenIsGroupDocumentCallTrueTest()
        {
            //Arrange
            var request = PreviewRequest;
            request.IsGroupDocumentCall = true;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2, Email = "user1@li.com", Department = "Coding", FullName = "User1" });
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = Documents
            });
            var response = new PreviewResponse
            {
                Title = "Voorkeursresultaat AB 2000/180 - Met noot - Veen van der, J.H. - College van Beroep voor het bedrijfsleven - 11-01-2000",
                Summary = string.Empty,
                Metadata = new List<PreviewMetadata>
                {
                    new PreviewMetadata {Key = SearchIndex.JurisdictionHf, Label = PreviewMetadataKey.JurisdictionHf, Value = "Nederland > Rechtspraak > Hoger beroep"}
                }
            };
            _mockPreviewGenerator.Setup(x => x.Generate(It.IsAny<SolrDocument>())).Returns(response);

            //Act
            var actual = _target.GetPreview(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Title, actual.Title);
            Assert.AreEqual(response.Summary, actual.Summary);
            Assert.IsNull(actual.RelatedDossiers);
            Assert.IsNull(actual.Tags);
            Assert.AreEqual(response.Metadata.Count, actual.Metadata.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private static List<SolrDocument> Documents
        {
            get
            {
                return new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "8413030"),
                            new DocumentField(SearchIndex.TitleText, "Aanwijzing aan AEX inzake bestuurders effecteninstelling, aangesloten bij die effectenbeurs; eisen betrouwbaarheid en deskundigheid; geen versnelde behandeling; ontvankelijkheid effecteninstelling en bestuurder: belanghebbende?; besluit; oordeel AEX en eigen verantwoordelijkheid STE; motivering; vordering vergoeding schade."),
                            new DocumentField(SearchIndex.SummaryText, "1 Bij de tot de AEX gerichte aanwijzing zijn de belangen van de persoon of rechtspersoon op wie die aanwijzing betrekking heeft, rechtstreeks betrokken, aangezien voor de AEX uit art. 11 lid 5 Wet toezicht effectenverkeer 1995 de verplichting voortvloeit aan de aanwijzing te voldoen. De aanwijzing heeft niet slechts betrekking op de effecteninstelling, maar evenzeer op de twee bestuurders. Ten aanzien van hen kan niet worden gesproken van een — volgens vaste rechtspraak tot niet-ontvankelijkheid leidende — situatie waarin niet meer dan een afgeleid belang aan de orde is. Appellant sub 2 (directeur) is weliswaar werknemer van de effecteninstelling, maar het besluit richt zich in dezelfde mate tot hem als tot zijn werkgever (appellante sub 1). Het bezwaar van appellant sub 2 is ten onrechte niet-ontvankelijk verklaard. 2 De aanwijzing is gericht op het treffen van maatregelen jegens een betrokkene en daardoor van onmiddellijke betekenis voor diens juridische positie. Aldus is sprake van een besluit in de zin van de Awb . 3 De AEX is niet te beschouwen als de bevoegde autoriteit in de zin van art. 22 Richtlijn 93/22/EEG (diensten beleggingen in effecten). De uiteindelijke verantwoordelijkheid voor de naleving van de regels bedoeld in art. 11 lid 3 Wte 1995 berust bij de STE. De AEX beoordeelt in eerste instantie of de door haar gegeven regels (het Algemeen reglement AEX) worden of zijn overtreden en welk optreden in verband daarmede noodzakelijk is. De eigen verantwoordelijkheid — in communautair en nationaal verband — van de STE maakt dat een toetsing door de STE in voorkomend geval niet marginaal kan zijn. De STE is terecht overgegaan tot een eigen beoordeling. Evenwel wordt uit de aanwijzing noch het bestreden besluit duidelijk op grond van welke elementen van de in de schikking tussen appellant sub 2 en de Securities and Futures Commission te Hong Kong vervatte berisping zou moeten worden geoordeeld dat een smet is geworpen op de deskundigheid dan wel de betrouwbaarheid van appellant sub 2. De STE heeft haar oordeel daaromtrent van een zo beperkte grondslag voorzien dat dit oordeel daarop niet kan steunen. 4 De vordering tot vergoeding van schade wordt afgewezen. Niet is komen vast te staan dat de handhaving van de aanwijzing niet alsnog met een deugdelijke motivering kan worden onderbouwd."),
                            new DocumentField(SearchIndex.SearchNumber, "AB/2000/000180"),
                            new DocumentField(SearchIndex.PublicationNumber, "AB 2000/180"),
                            new DocumentField(SearchIndex.CaseNumber, "AWB97/1572"),
                            new DocumentField(SearchIndex.Source, new[] {"AB", "Module Algemeen Bestuursrecht"}),
                            new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                            new DocumentField(SearchIndex.LawDocumentType, ""),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Module Algemeen Bestuursrecht", "2|500_Naslagwerken|250_Module Algemeen Bestuursrecht|002_Jurisprudentie", "3|500_Naslagwerken|250_Module Algemeen Bestuursrecht|002_Jurisprudentie|014_2000", "4|500_Naslagwerken|250_Module Algemeen Bestuursrecht|002_Jurisprudentie|014_2000|019_College van Beroep voor het bedrijfsleven", "0|200_Tijdschriften", "1|200_Tijdschriften|250_AB", "2|200_Tijdschriften|250_AB|250_2000", "3|200_Tijdschriften|250_AB|250_2000|021_21"}),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak", "2|010_Nederland|010_Rechtspraak|250_Conclusie"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2000, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.LawArea, new[] {"Staats- en Bestuursrecht (o.m. Awb)"}),
                            new DocumentField(SearchIndex.IssuingInstitution, "College van Beroep voor het bedrijfsleven"),
                            new DocumentField(SearchIndex.Authors, new[] {"Veen van der, J.H."}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2000, 01, 11, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.IssueNumber, "AB 2000/180"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2012, 09, 18, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?))
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the preview response.
        /// </summary>
        /// <value>
        /// The preview response.
        /// </value>
        private static PreviewResponse PreviewResponse
        {
            get
            {
                return new PreviewResponse
                {
                    Title = "Voorkeursresultaat AB 2000/180 - Met noot - Veen van der, J.H. - College van Beroep voor het bedrijfsleven - 11-01-2000",
                    Summary = "1 Bij de tot de AEX gerichte aanwijzing zijn de belangen van de persoon of rechtspersoon op wie die aanwijzing betrekking heeft, rechtstreeks betrokken, aangezien voor de AEX uit art. 11 lid 5 Wet toezicht effectenverkeer 1995 de verplichting voortvloeit aan de aanwijzing te voldoen. De aanwijzing heeft niet slechts betrekking op de effecteninstelling, maar evenzeer op de twee bestuurders. Ten aanzien van hen kan niet worden gesproken van een — volgens vaste rechtspraak tot niet-ontvankelijkheid leidende — situatie waarin niet meer dan een afgeleid belang aan de orde is. Appellant sub 2 (directeur) is weliswaar werknemer van de effecteninstelling, maar het besluit richt zich in dezelfde mate tot hem als tot zijn werkgever (appellante sub 1). Het bezwaar van appellant sub 2 is ten onrechte niet-ontvankelijk verklaard. 2 De aanwijzing is gericht op het treffen van maatregelen jegens een betrokkene en daardoor van onmiddellijke betekenis voor diens juridische positie. Aldus is sprake van een besluit in de zin van de Awb . 3 De AEX is niet te beschouwen als de bevoegde autoriteit in de zin van art. 22 Richtlijn 93/22/EEG (diensten beleggingen in effecten). De uiteindelijke verantwoordelijkheid voor de naleving van de regels bedoeld in art. 11 lid 3 Wte 1995 berust bij de STE. De AEX beoordeelt in eerste instantie of de door haar gegeven regels (het Algemeen reglement AEX) worden of zijn overtreden en welk optreden in verband daarmede noodzakelijk is. De eigen verantwoordelijkheid — in communautair en nationaal verband — van de STE maakt dat een toetsing door de STE in voorkomend geval niet marginaal kan zijn. De STE is terecht overgegaan tot een eigen beoordeling. Evenwel wordt uit de aanwijzing noch het bestreden besluit duidelijk op grond van welke elementen van de in de schikking tussen appellant sub 2 en de Securities and Futures Commission te Hong Kong vervatte berisping zou moeten worden geoordeeld dat een smet is geworpen op de deskundigheid dan wel de betrouwbaarheid van appellant sub 2. De STE heeft haar oordeel daaromtrent van een zo beperkte grondslag voorzien dat dit oordeel daarop niet kan steunen. 4 De vordering tot vergoeding van schade wordt afgewezen. Niet is komen vast te staan dat de handhaving van de aanwijzing niet alsnog met een deugdelijke motivering kan worden onderbouwd.",
                    WithoutHighlightingUrl = "documents/8413030?srcfrm=basic+search&hl=0",
                    PermalinkUrl = "documents/8413030",
                    DossierDocumentId = 7653,
                    RelatedDossiers = new List<RelatedDossier> { new RelatedDossier { Id = 322, Name = "dossier1" }, new RelatedDossier { Id = 542, Name = "dossier2" } },
                    Tags = new List<string> { "tag1", "tag2" },
                    Metadata = new List<PreviewMetadata>
                        {
                            new PreviewMetadata{Key = "Source", Label = "Bron", Value = "AB; Module Algemeen Bestuursrecht"}
                        }
                };
            }
        }

        /// <summary>
        /// Gets the preview request.
        /// </summary>
        /// <value>
        /// The preview request.
        /// </value>
        private static PreviewRequest PreviewRequest
        {
            get
            {
                return new PreviewRequest
                {
                    DocumentId = "8413030",
                    DossierId = 342,
                    SearchType = "basic search",
                    UserId = 11109,
                    DocumentIndexInResult = 2
                };
            }
        }

        #endregion

    }
}
