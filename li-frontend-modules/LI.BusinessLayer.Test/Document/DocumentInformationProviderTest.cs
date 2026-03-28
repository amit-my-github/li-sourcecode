using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Document.ILogger;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document information provider test class
    /// </summary>
    [TestClass]
    public class DocumentInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentInformationProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock logger 
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock document URL helper
        /// </summary>
        private Mock<IDocumentUrlHelper> _mockDocumentUrlHelper;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockDocumentUrlHelper = new Mock<IDocumentUrlHelper>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _target = new DocumentInformationProvider(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockAccessCodeFilterProvider.Object, _mockDocumentUrlHelper.Object)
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
        /// Scenario: Test get law detail.
        /// Expectation: It should return law detail.
        /// </summary>
        [TestMethod]
        public void GetLawDetailTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                            new DocumentField(SearchIndex.TitleText, "Regeling tarief notificatie medische hulpmiddelen"),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DateWithdrawal, DateTime.SpecifyKind(new DateTime(2016, 08, 23, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.Id, "13399756")
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetLawDetail(new LawDetailRequest { DocumentId = "13399756", UserId = 1, CompanyId = 1 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("BWBR0037561", actual.LawId);
            Assert.AreEqual("Regeling tarief notificatie medische hulpmiddelen", actual.LawName);
            Assert.AreEqual(Convert.ToDateTime("2016-01-23", CultureInfo.InvariantCulture), actual.EnactmentDate);
            Assert.AreEqual(Convert.ToDateTime("2016-08-23", CultureInfo.InvariantCulture), actual.WithdrawalDate);
        }

        /// <summary>
        /// Scenario: Test get law detail from alert.
        /// Expectation: It should return law detail and log alert usage.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetLawDetailFromAlertTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = GetDocuments()
            });
            _mockLogger.Setup(x => x.ApplicationUsageLog(It.IsAny<ApplicationUsageLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.GetLawDetail(new LawDetailRequest { DocumentId = "13399756", UserId = 1, CompanyId = 1, IsFromAwareness = true, Department = "Admin", FunctionArea = "Test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("BWBR0037561", actual.LawId);
            Assert.AreEqual("Regeling tarief notificatie medische hulpmiddelen", actual.LawName);
            Assert.AreEqual(Convert.ToDateTime("2016-01-23", CultureInfo.InvariantCulture), actual.EnactmentDate);
        }

        /// <summary>
        /// Scenario: Test get law detail with document index.
        /// Expectation: It should return law detail and log document open event.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetLawDetailForDocumentTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                            new DocumentField(SearchIndex.TitleText, "Regeling tarief notificatie medische hulpmiddelen"),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.Id, "13399756")
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetLawDetail(new LawDetailRequest { DocumentId = "13399756", UserId = 1, CompanyId = 1, DocumentIndex = 1 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("BWBR0037561", actual.LawId);
            Assert.AreEqual("Regeling tarief notificatie medische hulpmiddelen", actual.LawName);
            Assert.AreEqual(Convert.ToDateTime("2016-01-23", CultureInfo.InvariantCulture), actual.EnactmentDate);
        }

        /// <summary>
        /// Scenario: Test get law detail for article.
        /// Expectation: It should return law detail and log document open event.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetLawDetailForArticleTest()
        {
            //Arrange
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.LawId, "BWBR0038375"),
                            new DocumentField(SearchIndex.TitleText, "Regeling informatieverstrekking ziektekostenverzekeraars aan consumenten - 29 Typering polissen"),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.LawDocumentType, ""),
                            new DocumentField(SearchIndex.Id, "15853161"),
                        }
                    }
                }
            }).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.LawId, "BWBR0038375"),
                            new DocumentField(SearchIndex.TitleText, "Regeling informatieverstrekking ziektekostenverzekeraars aan consumenten"),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.Id, "15853100")
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetLawDetail(new LawDetailRequest { DocumentId = "15853161", UserId = 1, CompanyId = 1, DocumentIndex = 1 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("BWBR0038375", actual.LawId);
            Assert.AreEqual("Regeling informatieverstrekking ziektekostenverzekeraars aan consumenten", actual.LawName);
            Assert.AreEqual(Convert.ToDateTime("2016-01-23", CultureInfo.InvariantCulture), actual.EnactmentDate);
            Assert.AreEqual("15853100", actual.LawDocumentId);
        }

        /// <summary>
        /// Expectation: It should return document id.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdWithUrlTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "1234")
                                        }
                                }
                        }
            });

            //Act
            var actual = _target.GetDocumentIdByUrl("https://staging.navigator.nl/#/document/id1bec46bb8bfa4a8490048c290b140dbf");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("1234", actual);
        }

        /// <summary>
        /// Scenario: Test get document id with url where no document found.
        /// Expectation: It should return document id.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdWithUrlNoRecordTest()
        {
            //Arrange
            const string responseStatus = "";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()

            });

            //Act
            var actual = _target.GetDocumentIdByUrl("https://staging.navigate.nl/#/document/id1bec46bb8bfa4a8490048c290");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(responseStatus, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentById for get the document from document table.
        /// Expectation: Document url and date added must exist in database.
        /// </summary>
        [TestMethod]
        public void GetDocumentByIdTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Url, "http://www.rechtbank.nu/frontoffice/document/viewDocument.do?source=ext&docid=%s"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2012, 06, 15, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?))
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetDocumentById("7986184");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("http://www.rechtbank.nu/frontoffice/document/viewDocument.do?source=ext&docid=%s", actual.Url);
            Assert.AreEqual(DateTime.SpecifyKind(new DateTime(2012, 06, 15, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), actual.DateAdded);
        }

        /// <summary>
        /// Scenario: Test GetDocumentById method for getting the document when no record exist.
        /// Expectation: Expected result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentByIdWithNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetDocumentById("7986184");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentData" method to get document data.
        /// Expectation: It should return document id.
        /// </summary>
        [TestMethod]
        public void GetDocumentDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "1234"),
                                            new DocumentField(SearchIndex.TitleText,"Het Nederlands strafprocesrecht DIGIBIEB"),
                                             new DocumentField(SearchIndex.Source, new []{"Het Nederlands strafprocesrecht DIGIBIEB"})
                                        }
                                }
                        }
            });

            //Act
            var actual = _target.GetDocumentData("http://test.legalintelligence.com/documents/digibieb/Kluwer/OverH.J.Doedens", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("1234", actual.DocumentId);
            Assert.AreEqual("Het Nederlands strafprocesrecht DIGIBIEB", actual.TitleText);
            Assert.AreEqual("Het Nederlands strafprocesrecht DIGIBIEB", actual.Source);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentData" method to get document data where no document found.
        /// Expectation: It should return document id.
        /// </summary>
        [TestMethod]
        public void GetDocumentDataWithNoRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()

            });

            //Act
            var actual = _target.GetDocumentData("http://test.legalintelligence.com/documents/digibieb/Kluwer/OverH.J.Doedens", 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentIdBySource" method to get document id by source.
        /// Expectation: It should return document id.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySourceTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "1234")
                                        }
                                }
                        }
            });

            //Act
            var actual = _target.GetDocumentIdBySource("Sociaal Memo juli 2018 DIGIBIEB");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("1234", actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentIdBySource" method to get document id by source where no document found.
        /// Expectation: It should return empty result.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySourceWithNoRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()

            });

            //Act
            var actual = _target.GetDocumentIdBySource("Sociaal Memo juli 2018 DIGIBIEB");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentUrlById" method to get document url by document-id.
        /// Expectation: It should return document url.
        /// </summary>
        [TestMethod]
        public void GetDocumentUrlByIdTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/OverH.J.Doedens?Page=16")
                                        }
                                }
                        }
            });

            //Act
            var actual = _target.GetDocumentUrlById("1", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("http://test.legalintelligence.com/documents/digibieb/Kluwer/OverH.J.Doedens?Page=16", actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentUrlById" method to get document url by document id where no document found.
        /// Expectation: It should return empty result.
        /// </summary>
        [TestMethod]
        public void GetDocumentUrlByIdWithNoRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()

            });

            //Act
            var actual = _target.GetDocumentUrlById("1", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }
        
        /// <summary>
        /// Scenario: Test "GetDocumentUrlById" method to get document url.
        /// Expectation: It should return document url.
        /// </summary>
        [TestMethod]
        public void GetDocumentUrlByIdFromServiceTest()
        {
            //Arrange
            var expectedUrl = "https://uitspraken.rechtspraak.nl/inziendocument?id=ECLI:NL:HR:2020:166";            
            _mockDocumentUrlHelper.Setup(x => x.GetContentViewerRedirectUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(expectedUrl);

            //Act
            var actual = _target.GetDocumentUrlById("1", "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RVS:2020:283");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentFromSolr" method to get document from solr where no document found.
        /// Expectation: It should return empty result.
        /// </summary>
        [TestMethod]
        public void GetDocumentFromSolrWithNoRecordTest()
        {
            //Arrange
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("Source:(\"Bouwrecht in kort bestek - druk: 9 - 2016\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()

            });

            //Act
            var actual = _target.GetDocumentIdBySource("Sociaal Memo juli 2018 DIGIBIEB");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentMetadata method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentMetadataWithNullTest()
        {
            //Act
            var actual = _target.GetDocumentMetadata(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetDocumentMetadata method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetDocumentMetadataTest()
        {
            //Arrange
            var request = new DocumentMetadataRequest
            {
                DocumentId = "23453456",
                UserId = 1
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340721"),
                            new DocumentField(SearchIndex.PrimaryTitle, "32820, nr. 354 - Kamerstukken - Advies en nader rapport - Tweede Kamer - 2-7-2020"),
                            new DocumentField(SearchIndex.SecondaryTitle, "Adviezen per instelling"),
                            new DocumentField(SearchIndex.TitleText, "Adviezen per instelling"),
                            new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                            new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                            new DocumentField(SearchIndex.Publisher, "Diversen"),
                            new DocumentField(SearchIndex.IssuingInstitution, "Tweede Kamer"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.DocumentTypes, new[] {"Rechtspraak"}),
                            new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                            new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.IssueNumber, "ECLI:NL:RBGEL:2016:3037"),
                            new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.DateModification, DateTime.SpecifyKind(new DateTime(2016, 07, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Authors, new[] {"Breemhaar, W.", "Wolf van der, M.J.F."}),
                            new DocumentField(SearchIndex.Text2, "ADE Geadviseerd subsidiebedrag: € 0 Gevraagd subsidiebedrag: € 285.000 Over de instelling Stichting Amsterdam Dance Event"),
                            new DocumentField(SearchIndex.SourceHf, new[] { "0|200_Tijdschriften", "1|200_Tijdschriften|250_NIPR", "2|200_Tijdschriften|250_NIPR|190_2010-2020"}),
                            new DocumentField(SearchIndex.SearchNumbers, new[] {  "JOR/2013/000005", "JOR/2013/000129", "208812", "ECLI:NL:RBONE:2013:BZ0403" })
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetDocumentMetadata(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("14340721", actual.Id);
            Assert.AreEqual("documents/14340721", actual.Url);
            Assert.AreEqual("Nederland", actual.Jurisdiction);
            Assert.AreEqual(1, actual.DocumentTypes.Count);
            Assert.AreEqual("Diversen", actual.Publisher);
            Assert.AreEqual(2, actual.Authors.Count);
            Assert.AreEqual(20160607, actual.DateAdded);
            Assert.AreEqual(DateTime.SpecifyKind(new DateTime(2016, 07, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), actual.DateModification);
            Assert.AreEqual("Tijdschriften", actual.SourceType);
            Assert.AreEqual(4, actual.SearchNumbers.Count);
        }

        /// <summary>
        /// Scenario: Test get document id by search number.
        /// Expectation: It should return document id.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySearchNumberTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "4693809")
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetDocumentIdBySearchNumber("32011R0492");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("4693809", actual);
        }

        /// <summary>
        /// Scenario: Test get document id by empty search number.
        /// Expectation: It should return empty document id.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdByEmptySearchNumberTest()
        {
            //Act
            var actual = _target.GetDocumentIdBySearchNumber("");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("", actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentChapterDetailBySource" method to get the document chapter detail by source.
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GetDocumentChapterDetailBySourceTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument> {  new SolrDocument { Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.Id, "1234"),
                                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/OverH.J.Doedens?Page=16")
                                        }
                                }
                        }
            });

            //Act
            var actual = _target.GetDocumentChapterDetailBySource("Sociaal Memo juli 2018 DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("1234", actual.ElementAt(0).DocumentId);
            Assert.AreEqual(16, actual.ElementAt(0).PageNo);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentChapterDetailBySource" method to get the document chapter detail by source where no document found.
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GetDocumentChapterDetailBySourceWithNoRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 0,
                Documents = new List<SolrDocument>()

            });

            //Act
            var actual = _target.GetDocumentChapterDetailBySource("Sociaal Memo juli 2018 DIGIBIEB", 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdBySource" method to get source id by source.
        /// Expectation: It should return source id.
        /// </summary>
        [TestMethod]
        public void GetSourceIdBySourceTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 107045)
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetSourceIdBySource("Sociaal Memo juli 2018 DIGIBIEB");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(107045, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSourceIdBySource" method to get source id by source where no source found.
        /// Expectation: It should be null.
        /// </summary>
        [TestMethod]
        public void GetSourceIdBySourceWithNoRecordTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()
            });

            //Act
            var actual = _target.GetSourceIdBySource("Sociaal Memo juli 2018 DIGIBIEB");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentBySource" method to get document details by source.
        /// Expectation: It should return document details.
        /// </summary>
        [TestMethod]
        public void GetDocumentBySourceTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 107045),
                            new DocumentField(SearchIndex.Id, "20354280"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?))
                        }
                    }
                }
            });

            //Act
            var actual = _target.GetDocumentBySource("Sociaal Memo juli 2018 DIGIBIEB");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(107045, actual.SourceId);
            Assert.AreEqual("20354280", actual.DocumentId);
            Assert.AreEqual("Wolters Kluwer", actual.Publisher);
            Assert.AreEqual("2019", actual.PublicationYear);
            Assert.AreEqual("Thomas, R.L.", actual.Authors.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "GetDocumentBySource" method to get document details by source where no source found.
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GetDocumentBySourceWithNoDataFoundTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()
            });

            //Act
            var actual = _target.GetDocumentBySource("Sociaal Memo juli 2018 DIGIBIEB");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.SourceId);
            Assert.IsNull(actual.DocumentId);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentBySource" method with null request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetDocumentBySourceNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>()
            });

            //Act
            var actual = _target.GetDocumentBySource(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.SourceId);
            Assert.IsNull(actual.DocumentId);
        }

        /// <summary>
        /// Scenario: Test "IsEcliNumberExist" method when requested number is not valid.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IsEcliNumberExistWithEmptyNumberTest()
        {
            //Act
            var actual = _target.IsEcliNumberExist(string.Empty);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEcliNumberExist" method when requested number not exist in SOLR.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IsEcliNumberNotExistTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 0 });

            //Act
            var actual = _target.IsEcliNumberExist("ECLI:NL:RVS:2020:3046");

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEcliNumberExist" method when requested number exist in SOLR.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void IsEcliNumberExistTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 1 });

            //Act
            var actual = _target.IsEcliNumberExist("ECLI:NL:RVS:2020:3045");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatureUrlTest" method to get document associated URL from specific special feature.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureUrlTest()
        {
            //Arrange
            _mockDocumentUrlHelper.Setup(x => x.GetSpecialFeatureUrl("1125236", SpecialFeatureLinkType.LawNavigator)).Returns("https://navigator.nl/bwb/BWBR0041875?artikel=C36625231");

            //Act
            var actual = _target.GetSpecialFeatureUrl("1125236", SpecialFeatureLinkType.LawNavigator);

            //Assert            
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            _mockDocumentUrlHelper.Verify(x => x.GetSpecialFeatureUrl("1125236", SpecialFeatureLinkType.LawNavigator), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetSpecialFeatureUrlTest" method to get document associated URL from specific special feature doesn't exist.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSpecialFeatureUrlWhenNotFoundTest()
        {
            //Arrange
            _mockDocumentUrlHelper.Setup(x => x.GetSpecialFeatureUrl("1125236", SpecialFeatureLinkType.LawNavigator)).Returns((string)null);

            //Act
            var actual = _target.GetSpecialFeatureUrl("1125236", SpecialFeatureLinkType.LawNavigator);

            //Assert            
            Assert.IsNull(actual);
            _mockDocumentUrlHelper.Verify(x => x.GetSpecialFeatureUrl("1125236", SpecialFeatureLinkType.LawNavigator), Times.Once);
        }

        #endregion

        #region Test Data


        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<SolrDocument> GetDocuments()
        {
            return new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.LawId, "BWBR0037561"),
                        new DocumentField(SearchIndex.TitleText, "Regeling tarief notificatie medische hulpmiddelen"),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 01, 23, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                        new DocumentField(SearchIndex.Id, "13399756")
                    }
                }
            };
        }

        #endregion
    }
}
