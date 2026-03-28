using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Ecli primary document finder test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class EcliPrimaryDocumentFinderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEcliPrimaryDocumentFinder _target;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new EcliPrimaryDocumentFinder(subSiteCode, _mockAccessCodeFilterProvider.Object, _mockSolrSearcher.Object)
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
        /// Scenario: Test "Find" method with null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void FindWithNullTest()
        {
            //Arrange
            _target.UserId = 1;
            _target.CompanyId = 1;

            //Act
            var actual = _target.Find(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "Find" method.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void FindTest()
        {
            //Arrange
            var groupValues = new List<string> { "ECLI#ECLI:NL:GHARL:2013:9201" };
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3370419"),
                            new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:GHARL:2013:9201"),
                            new DocumentField(SearchIndex.PrimaryTitle, "ECLI:NL:GHARL:2013:9201 - Gerechtshof Arnhem-Leeuwarden - 3-12-2013 - Hoger beroep - Bestuursrecht; Belastingrecht"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                            new DocumentField(SearchIndex.SourceId, 10),
                            new DocumentField(SearchIndex.SecondaryTitle, "Omzetbelasting."),
                            new DocumentField(SearchIndex.SummaryText, "Omzetbelasting. Horecagelegenheid. Tijdigheid naheffingsaanslag. Ondeugdelijke administratie. Omkering en verzwaring bewijslast. Vergrijpboete.")
                        }
                    }
                }
            });
            _target.UserId = 1;
            _target.CompanyId = 1;

            //Act
            var actual = _target.Find(groupValues);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("3370419", actual.ElementAt(0).PrimaryDocumentId);
            Assert.AreEqual("ECLI#ECLI:NL:GHARL:2013:9201", actual.ElementAt(0).GroupKey);
            Assert.AreEqual("ECLI:NL:GHARL:2013:9201 - Gerechtshof Arnhem-Leeuwarden - 3-12-2013 - Hoger beroep - Bestuursrecht; Belastingrecht", actual.ElementAt(0).Title);
            Assert.AreEqual("Omzetbelasting. Horecagelegenheid. Tijdigheid naheffingsaanslag. Ondeugdelijke administratie. Omkering en verzwaring bewijslast. Vergrijpboete.", actual.ElementAt(0).Subtitle);
        }

        /// <summary>
        /// Scenario: Test "Find" method when Rechtspraak document is not available.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void FindWhenRechtspraakDocumentNotAvailableTest()
        {
            //Arrange
            var groupValues = new List<string> { "ECLI#ECLI:NL:HR:1962:101" };
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "1406098"),
                            new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:HR:1962:101"),
                            new DocumentField(SearchIndex.PrimaryTitle, "NJ 1962, 157 - Met noot - Redactie - Hoge Raad - 20-2-1962"),
                            new DocumentField(SearchIndex.Source, new[] {"Miscellaneous (saneringsplan)", "NJ"}),
                            new DocumentField(SearchIndex.SourceId, 11),
                            new DocumentField(SearchIndex.SecondaryTitle, "Bij beraadslaging en bewezenverklaring grondslag der t.l.l. verlaten. Vrijspraak (doelmatigheidshalve door HR zelf)."),
                            new DocumentField(SearchIndex.SummaryText, "De Rb. heeft bewezenverklaard dat req. het hem telastegelegde heeft begaan, met dien verstande — voorzover te dezen van belang — ‘dat hij … op een gegeven moment onvoorzichtelijk is aangereden tegen een zich in de berm van die weg (de Brasserskade te Pijnacker) bevindende boom…’. In de dagv. was echter gesteld, dat het door req. bestuurde motorrijtuig ten gevolge van diens laakbare gedrag in aanraking was gekomen met ‘een zich in de linkerberm van die weg bevindende boom’ — zijnde met ‘linkerberm’ kennelijk bedoeld de linkerberm gezien in de bewegingsrichting van req. —, waardoor de plaats waarop evenbedoeld gebeuren zich zou hebben voorgedaan nader was aangegeven en beperkt. De Rb. heeft aldus bij haar beraadslaging en bewezenverklaring den grondslag der t.l.l. verlaten en dienvolgens in strijd gehandeld met het bepaalde bij de artt. 350 en 358 i.v.m. 398, 415 en 425 Sv., weshalve de aangevallen uitspraak niet in stand kan blijven. Verwijzing der zaak — hoewel formeel op haar plaats — zou indruisen tegen de eisen ener doelmatige rechtspleging en de HR zal ten principale rechtdoen. Vrijspraak. Zie de noot onder het arrest (Red.) .")
                        }
                    }
                }
            });
            _target.UserId = 1;
            _target.CompanyId = 1;

            //Act
            var actual = _target.Find(groupValues);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("1406098", actual.ElementAt(0).PrimaryDocumentId);
            Assert.AreEqual("ECLI#ECLI:NL:HR:1962:101", actual.ElementAt(0).GroupKey);
            Assert.AreEqual("ECLI:NL:HR:1962:101", actual.ElementAt(0).Title);
            Assert.AreEqual("Bij beraadslaging en bewezenverklaring grondslag der t.l.l. verlaten. Vrijspraak (doelmatigheidshalve door HR zelf).", actual.ElementAt(0).Subtitle);
        }

        #endregion
    }
}