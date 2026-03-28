using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Result parser test class
    /// </summary>
    [TestClass]
    public class ResultParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IResultParser _target;

        /// <summary>
        /// The mock navigation parser
        /// </summary>
        private Mock<INavigationParser> _mockNavigationParser;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The user identifier
        /// </summary>
        private const int UserId = 11109;

        /// <summary>
        /// The mock source provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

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
            _mockNavigationParser = new Mock<INavigationParser>();
            _mockNavigationParser.SetupAllProperties();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockSourceProvider = new Mock<ISourceProvider>();
            _target = new ResultParser("LI", _mockNavigationParser.Object, _mockFeatureAccessProvider.Object, _mockSourceProvider.Object)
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
        /// Scenario: Test method for "Parse" with null result.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithNullResultTest()
        {
            //Act
            _target.Parse(null, UserId);

            //Assert
            Assert.AreEqual(0, _target.Navigation.Count);
            Assert.AreEqual(0, _target.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with null documents.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithNullDocumentsTest()
        {
            //Arrange
            var result = new SolrResult();
            _mockNavigationParser.SetupGet(x => x.GroupSortingPriority).Returns(new Dictionary<string, int>());

            //Act
            _target.Parse(result, UserId);

            //Assert
            Assert.AreEqual(0, _target.Navigation.Count);
            Assert.AreEqual(0, _target.Sources.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        [SuppressMessage("ReSharper", "PossibleInvalidOperationException", Justification = "ReSharper doesn't consider HasValue check.")]
        public void ParseTest()
        {
            //Arrange
            var result = ResultTestData();
            AddSeriesFacetFieldResult(result);
            _mockNavigationParser.SetupGet(x => x.GroupSortingPriority).Returns(new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns(GetNavigationParseResult());
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.ShowDocumentHighlightedAnnotation)).Returns(false);

            //Act
            _target.Parse(result, UserId);

            //Assert
            Assert.AreEqual(500, _target.Count);
            Assert.AreEqual(3, _target.Navigation.Count);
            Assert.AreEqual(7, _target.Sources.Count);
            Assert.AreEqual(28, _target.Sources.ElementAt(0).Id);
            Assert.AreEqual("AA", _target.Sources.ElementAt(0).DisplayCode);
            Assert.AreEqual("Ars Aequi Maandblad - AA", _target.Sources.ElementAt(0).Title);
            Assert.AreEqual("Ars Aequi", _target.Sources.ElementAt(0).PublisherName);
            Assert.AreEqual("2013/13", _target.Sources.ElementAt(0).FormattedIssueNumber);
            Assert.AreEqual("AA/2013/000013", _target.Sources.ElementAt(0).IssueNumber);
            Assert.AreEqual("20-12-2013", _target.Sources.ElementAt(0).FormattedPublicationDate);
            Assert.AreEqual(1, _target.Sources.ElementAt(0).SourceTypes.Count);
            Assert.AreEqual(false, _target.Sources.ElementAt(0).ShowDocument.HasValue && _target.Sources.ElementAt(0).ShowDocument.Value);
            Assert.AreEqual(true, _target.Sources.ElementAt(0).AllowSearch.HasValue && _target.Sources.ElementAt(0).AllowSearch.Value);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.", _target.Sources.ElementAt(0).AuthorText);

            Assert.AreEqual("Rechtspraak & Regelgeving - Aanbestedingsrecht", _target.Sources.ElementAt(1).DisplayCode);
            Assert.AreEqual("Rechtspraak & Regelgeving - Aanbestedingsrecht", _target.Sources.ElementAt(1).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(1).ShowDocument.HasValue && _target.Sources.ElementAt(1).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(1).AllowSearch.HasValue && _target.Sources.ElementAt(1).AllowSearch.Value);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.", _target.Sources.ElementAt(1).AuthorText);

            Assert.AreEqual("Koersen door de Wet op het financieel toezicht", _target.Sources.ElementAt(2).DisplayCode);
            Assert.AreEqual(true, _target.Sources.ElementAt(2).ShowDocument.HasValue && _target.Sources.ElementAt(2).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(2).AllowSearch.HasValue && _target.Sources.ElementAt(2).AllowSearch.Value);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.", _target.Sources.ElementAt(2).AuthorText);

            Assert.AreEqual("Algemene voorwaarden", _target.Sources.ElementAt(3).DisplayCode);
            Assert.AreEqual("Algemene voorwaarden", _target.Sources.ElementAt(3).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(3).ShowDocument.HasValue && _target.Sources.ElementAt(3).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(3).AllowSearch.HasValue && _target.Sources.ElementAt(3).AllowSearch.Value);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.", _target.Sources.ElementAt(3).AuthorText);

            Assert.AreEqual("Asser (ad) Algemeen deel*", _target.Sources.ElementAt(4).DisplayCode);
            Assert.AreEqual("Asser (ad) Algemeen deel*", _target.Sources.ElementAt(4).Title);
            Assert.AreEqual(false, _target.Sources.ElementAt(4).ShowDocument.HasValue && _target.Sources.ElementAt(4).ShowDocument.Value);
            Assert.AreEqual(true, _target.Sources.ElementAt(4).AllowSearch.HasValue && _target.Sources.ElementAt(4).AllowSearch.Value);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.", _target.Sources.ElementAt(4).AuthorText);

            Assert.AreEqual("ARBAC", _target.Sources.ElementAt(5).DisplayCode);
            Assert.AreEqual("Academie voor Arbeidsrecht - ARBAC", _target.Sources.ElementAt(5).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(5).ShowDocument.HasValue && _target.Sources.ElementAt(5).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(5).AllowSearch.HasValue && _target.Sources.ElementAt(5).AllowSearch.Value);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.", _target.Sources.ElementAt(5).AuthorText);

            Assert.AreEqual("Sociaal Memo juli 2018", _target.Sources.ElementAt(6).DisplayCode);
            Assert.AreEqual("Sociaal Memo juli 2018", _target.Sources.ElementAt(6).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(6).ShowDocument.HasValue && _target.Sources.ElementAt(6).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(6).AllowSearch.HasValue && _target.Sources.ElementAt(6).AllowSearch.Value);
            Assert.AreEqual("Barkhuysen, T.; Marseille, A.T.", _target.Sources.ElementAt(6).AuthorText);

            Assert.AreEqual(LanguageField.GetSourceHfField(CultureCode.DutchNetherlands), _target.Navigation.ElementAt(0).Field);
            Assert.AreEqual(SearchIndex.Series, _target.Navigation.ElementAt(1).Field);
            Assert.AreEqual(SearchIndex.LawArea, _target.Navigation.ElementAt(2).Field);

            var actualGroupSortingPriority = _mockNavigationParser.Object.GroupSortingPriority;
            Assert.IsNotNull(actualGroupSortingPriority);
            Assert.AreEqual(10, actualGroupSortingPriority.Count);
            var seriesGroupPriority = actualGroupSortingPriority[SearchIndex.Series];
            Assert.IsNotNull(seriesGroupPriority);
            Assert.AreEqual(3, seriesGroupPriority);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with source highlight annotation test.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        [SuppressMessage("ReSharper", "PossibleInvalidOperationException", Justification = "ReSharper doesn't consider HasValue check.")]
        public void ParseWithSourceHighlightAnnotationTest()
        {
            //Arrange
            var result = ResultTestForDocumentHighlightedAnnotationData();
            AddSeriesFacetFieldResult(result);
            _mockNavigationParser.SetupGet(x => x.GroupSortingPriority).Returns(new Dictionary<string, int>());
            _mockNavigationParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<int>())).Returns(GetNavigationParseResultForDocumentHighlightedAnnotation());
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(It.IsAny<int>(), FeatureCode.ShowDocumentHighlightedAnnotation)).Returns(true);
            _mockSourceProvider.Setup(x => x.GetSourceDetails(It.IsAny<List<int>>())).Returns(SolrDocuments);

            //Act
            _target.Parse(result, UserId);

            //Assert
            Assert.AreEqual(500, _target.Count);
            Assert.AreEqual(5, _target.Navigation.Count);
            Assert.AreEqual(7, _target.Sources.Count);
            Assert.AreEqual(28, _target.Sources.ElementAt(0).Id);
            Assert.AreEqual("AA", _target.Sources.ElementAt(0).DisplayCode);
            Assert.AreEqual("Ars Aequi Maandblad - AA", _target.Sources.ElementAt(0).Title);
            Assert.AreEqual("Ars Aequi", _target.Sources.ElementAt(0).PublisherName);
            Assert.AreEqual("2013/13", _target.Sources.ElementAt(0).FormattedIssueNumber);
            Assert.AreEqual("AA/2013/000013", _target.Sources.ElementAt(0).IssueNumber);
            Assert.AreEqual("20-12-2013", _target.Sources.ElementAt(0).FormattedPublicationDate);
            Assert.AreEqual(1, _target.Sources.ElementAt(0).SourceTypes.Count);
            Assert.AreEqual(false, _target.Sources.ElementAt(0).ShowDocument.HasValue && _target.Sources.ElementAt(0).ShowDocument.Value);
            Assert.AreEqual(true, _target.Sources.ElementAt(0).AllowSearch.HasValue && _target.Sources.ElementAt(0).AllowSearch.Value);

            Assert.AreEqual("Rechtspraak & Regelgeving - Aanbestedingsrecht", _target.Sources.ElementAt(1).DisplayCode);
            Assert.AreEqual("Rechtspraak & Regelgeving - Aanbestedingsrecht", _target.Sources.ElementAt(1).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(1).ShowDocument.HasValue && _target.Sources.ElementAt(1).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(1).AllowSearch.HasValue && _target.Sources.ElementAt(1).AllowSearch.Value);

            Assert.AreEqual("Koersen door de Wet op het financieel toezicht", _target.Sources.ElementAt(2).DisplayCode);
            Assert.AreEqual(true, _target.Sources.ElementAt(2).ShowDocument.HasValue && _target.Sources.ElementAt(2).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(2).AllowSearch.HasValue && _target.Sources.ElementAt(2).AllowSearch.Value);

            Assert.AreEqual("Algemene voorwaarden", _target.Sources.ElementAt(3).DisplayCode);
            Assert.AreEqual("Algemene voorwaarden", _target.Sources.ElementAt(3).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(3).ShowDocument.HasValue && _target.Sources.ElementAt(3).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(3).AllowSearch.HasValue && _target.Sources.ElementAt(3).AllowSearch.Value);

            Assert.AreEqual("Asser (ad) Algemeen deel*", _target.Sources.ElementAt(4).DisplayCode);
            Assert.AreEqual("Asser (ad) Algemeen deel*", _target.Sources.ElementAt(4).Title);
            Assert.AreEqual(false, _target.Sources.ElementAt(4).ShowDocument.HasValue && _target.Sources.ElementAt(4).ShowDocument.Value);
            Assert.AreEqual(true, _target.Sources.ElementAt(4).AllowSearch.HasValue && _target.Sources.ElementAt(4).AllowSearch.Value);

            Assert.AreEqual("ARBAC", _target.Sources.ElementAt(5).DisplayCode);
            Assert.AreEqual("Academie voor Arbeidsrecht - ARBAC", _target.Sources.ElementAt(5).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(5).ShowDocument.HasValue && _target.Sources.ElementAt(5).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(5).AllowSearch.HasValue && _target.Sources.ElementAt(5).AllowSearch.Value);

            Assert.AreEqual("Sociaal Memo juli 2018", _target.Sources.ElementAt(6).DisplayCode);
            Assert.AreEqual("Sociaal Memo juli 2018", _target.Sources.ElementAt(6).Title);
            Assert.AreEqual(true, _target.Sources.ElementAt(6).ShowDocument.HasValue && _target.Sources.ElementAt(6).ShowDocument.Value);
            Assert.AreEqual(false, _target.Sources.ElementAt(6).AllowSearch.HasValue && _target.Sources.ElementAt(6).AllowSearch.Value);

            Assert.AreEqual(LanguageField.GetSourceHfField(CultureCode.DutchNetherlands), _target.Navigation.ElementAt(0).Field);
            Assert.AreEqual(SearchIndex.Series, _target.Navigation.ElementAt(1).Field);
            Assert.AreEqual(SearchIndex.LawArea, _target.Navigation.ElementAt(2).Field);
            Assert.AreEqual(CustomNavigations.SourceHighlightAnnotation, _target.Navigation.ElementAt(3).Field);

            var navigationItems = _target.Navigation.ElementAt(3).NavigationItems;
            Assert.AreEqual(8, navigationItems.Count);
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", navigationItems.ElementAt(0).DisplayText);
            Assert.AreEqual("11639", navigationItems.ElementAt(0).Value);

            var actualGroupSortingPriority = _mockNavigationParser.Object.GroupSortingPriority;
            Assert.IsNotNull(actualGroupSortingPriority);
            Assert.AreEqual(10, actualGroupSortingPriority.Count);
            var sourceHighlightAnnotationGroupPriority = actualGroupSortingPriority[CustomNavigations.SourceHighlightAnnotation];
            Assert.IsNotNull(sourceHighlightAnnotationGroupPriority);
            Assert.AreEqual(0, sourceHighlightAnnotationGroupPriority);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestData()
        {
            return new SolrResult
            {
                NumberFound = 500,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Publisher",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("SDU", 500)
                        }
                    },
                    {
                        "LawArea",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Arbeids/Sociaal Recht (o.m. BW 7.10)", 200),
                            new KeyValuePair<string, int>("Algemeen", 100),
                            new KeyValuePair<string, int>("Bouwrecht", 100),
                            new KeyValuePair<string, int>("Mededinging", 50)
                        }
                    },
                    {
                        "Source_HF",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("0|500_Naslagwerken", 200),
                            new KeyValuePair<string, int>("0|200_Tijdschriften", 150),
                            new KeyValuePair<string, int>("0|600_Boeken", 150)
                        }
                    }
                },
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.PrimaryTitle, "Ars Aequi Maandblad - AA"),
                            new DocumentField(SearchIndex.Source, new[] {"AA"}),
                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_AA"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|200_Tijdschriften|250_AA"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2013, 12, 22, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T."})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 1393),
                            new DocumentField(SearchIndex.PrimaryTitle, "Rechtspraak & Regelgeving - Aanbestedingsrecht"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                            new DocumentField(SearchIndex.Publisher, "Berghauser Pont"),
                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                            new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/ProtectedContent/Literature/BerghauserPont/Wettenbundels/Rechtspraak & Regelgeving Aanbestedingsrecht.pdf"),
                            new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T."})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 3268),
                            new DocumentField(SearchIndex.PrimaryTitle, "Koersen door de Wet op het financieel toezicht"),
                            new DocumentField(SearchIndex.Source, new[] {"Koersen door de Wet op het financieel toezicht"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_BJu boeken - Financieel recht"}),
                            new DocumentField(SearchIndex.Url, "http://bju.bibliotheek.budh.nl/boek/9789089745965"),
                            new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T."})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2008),
                            new DocumentField(SearchIndex.PrimaryTitle, "Algemene voorwaarden"),
                            new DocumentField(SearchIndex.Source, new[] {"Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Publisher, "Berkeley Bridge"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Url, "https://bridge-to-knowledge.nl/li/inlog.html"),
                            new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T."})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2008),
                            new DocumentField(SearchIndex.PrimaryTitle, "Asser (ad) Algemeen deel*"),
                            new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel*"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Asser%20Serie%7C250_Asser%20%28ad%29%20Algemeen%20deel*"),
                            new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T."})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2264),
                            new DocumentField(SearchIndex.PrimaryTitle, "Academie voor Arbeidsrecht - ARBAC"),
                            new DocumentField(SearchIndex.Source, new[] {"ARBAC"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_ARBAC"}),
                            new DocumentField(SearchIndex.Url, "/documents/12147772"),
                            new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T."})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2269),
                            new DocumentField(SearchIndex.PrimaryTitle, "Sociaal Memo juli 2018"),
                            new DocumentField(SearchIndex.Source, new[] {"Sociaal Memo juli 2018"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "Kluwer"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013149432"),
                            new DocumentField(SearchIndex.Authors, new[] {"Barkhuysen, T.", "Marseille, A.T."})
                        }
                    },
                },
                ExpandedResults = new List<ExpandedResult>
                {
                    new ExpandedResult
                    {
                        Name = "1|500_Naslagwerken|250_Asser Serie",
                        NumberFound = 50,
                        Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                            {
                                Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.SourceId, 20085),
                                    new DocumentField(SearchIndex.PrimaryTitle, "Asser (ad) Algemeen deel**"),
                                    new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel**"}),
                                    new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                    new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                                    new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                                    new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Asser%20Serie%7C250_Asser%20%28ad%29%20Algemeen%20deel**"),
                                }
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Results the test data for source usage report.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestDataForSourceUsageReport()
        {
            return new SolrResult
            {
                NumberFound = 500,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 28),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Ars Aequi Maandblad - AA"),
                                            new DocumentField(SearchIndex.Source, new[] {"AA"}),
                                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_AA"}),
                                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|200_Tijdschriften|250_AA")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 1393),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Rechtspraak & Regelgeving - Aanbestedingsrecht"),
                                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                                            new DocumentField(SearchIndex.Publisher, "Berghauser Pont"),
                                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                                            new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/ProtectedContent/Literature/BerghauserPont/Wettenbundels/Rechtspraak & Regelgeving Aanbestedingsrecht.pdf")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 3268),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Koersen door de Wet op het financieel toezicht"),
                                            new DocumentField(SearchIndex.Source, new[] {"Koersen door de Wet op het financieel toezicht"}),
                                            new DocumentField(SearchIndex.Publisher, "BJu"),
                                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_BJu boeken - Financieel recht"}),
                                            new DocumentField(SearchIndex.Url, "http://bju.bibliotheek.budh.nl/boek/9789089745965"),
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 2008),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Algemene voorwaarden"),
                                            new DocumentField(SearchIndex.Source, new[] {"Algemene voorwaarden"}),
                                            new DocumentField(SearchIndex.Publisher, "Berkeley Bridge"),
                                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Algemene voorwaarden"}),
                                            new DocumentField(SearchIndex.Url, "https://bridge-to-knowledge.nl/li/inlog.html")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 2008),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Asser (ad) Algemeen deel*"),
                                            new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel*"}),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Asser%20Serie%7C250_Asser%20%28ad%29%20Algemeen%20deel*"),
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 2264),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Academie voor Arbeidsrecht - ARBAC"),
                                            new DocumentField(SearchIndex.Source, new[] {"ARBAC"}),
                                            new DocumentField(SearchIndex.Publisher, "BJu"),
                                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_ARBAC"}),
                                            new DocumentField(SearchIndex.Url, "/documents/12147772")
                                        }
                                }
                        }
            };
        }

        /// <summary>
        /// Results the test for second page data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestForSecondPageData()
        {
            return new SolrResult
            {
                NumberFound = 500,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                        {
                            {
                                "Publisher",
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("SDU", 500)
                                    }
                            },
                            {
                                "LawArea",
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("Arbeids/Sociaal Recht (o.m. BW 7.10)", 200),
                                        new KeyValuePair<string, int>("Algemeen", 100),
                                        new KeyValuePair<string, int>("Bouwrecht", 100),
                                        new KeyValuePair<string, int>("Mededinging", 50)
                                    }
                            },
                            {
                                "Source_HF",
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("0|500_Naslagwerken", 200),
                                        new KeyValuePair<string, int>("0|200_Tijdschriften", 150),
                                        new KeyValuePair<string, int>("0|600_Boeken", 150)
                                    }
                            }
                        },
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 2658),
                                            new DocumentField(SearchIndex.PrimaryTitle, " Asser (erf) 4 Erfrecht en schenking"),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "Naslagwerken"),
                                            new DocumentField(SearchIndex.Source, new[] {"Asser (erf) 4 Erfrecht en schenking"}),
                                            new DocumentField(SearchIndex.Authors, new[] {"turyj, sood"})
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 3553),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Asser (bzo) 7-X Onbenoemde overeenkomsten"),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "Naslagwerken"),
                                            new DocumentField(SearchIndex.Source, new[] {"Asser (bzo) 7-X Onbenoemde overeenkomsten"}),
                                            new DocumentField(SearchIndex.Authors, new[] {"turyjss, soolopd"})
                                        }
                                },
                        }
            };
        }

        /// <summary>
        /// Results the test for sorted data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestForSortedData()
        {
            return new SolrResult
            {
                NumberFound = 500,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                        {
                            {
                                "Publisher",
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("SDU", 500)
                                    }
                            },
                            {
                                "LawArea",
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("Arbeids/Sociaal Recht (o.m. BW 7.10)", 200),
                                        new KeyValuePair<string, int>("Algemeen", 100),
                                        new KeyValuePair<string, int>("Bouwrecht", 100),
                                        new KeyValuePair<string, int>("Mededinging", 50)
                                    }
                            },
                            {
                                "Source_HF",
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("0|500_Naslagwerken", 200),
                                        new KeyValuePair<string, int>("0|200_Tijdschriften", 150),
                                        new KeyValuePair<string, int>("0|600_Boeken", 150)
                                    }
                            }
                        },
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 3553),
                                            new DocumentField(SearchIndex.PrimaryTitle, "Asser (bzo) 7-X Onbenoemde overeenkomsten"),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "Naslagwerken"),
                                            new DocumentField(SearchIndex.Source, new[] {"Asser (bzo) 7-X Onbenoemde overeenkomsten"}),
                                            new DocumentField(SearchIndex.IsbnIssn, "9789013152944")
                                        }
                                },
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 2658),
                                            new DocumentField(SearchIndex.PrimaryTitle, " Asser (erf) 4 Erfrecht en schenking"),
                                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                            new DocumentField(SearchIndex.SourceType, "Naslagwerken"),
                                            new DocumentField(SearchIndex.Source, new[] {"ARBAC"}),
                                            new DocumentField(SearchIndex.Source, new[] {"Asser (erf) 4 Erfrecht en schenking"}),
                                            new DocumentField(SearchIndex.IsbnIssn, "9789462908529")
                                        }
                                },
                        }
            };
        }

        /// <summary>
        /// result test data for Reference book.
        /// </summary>
        /// <returns>
        /// Returns Reference book list
        /// </returns>
        public static SolrResult ReferenceBookResultTestData()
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
                            new DocumentField(SearchIndex.SourceId, 3722),
                            new DocumentField(SearchIndex.PrimaryTitle, "Artikelsgewijs commentaar omgevingsrecht"),
                            new DocumentField(SearchIndex.Source, new[] {"Artikelsgewijs commentaar omgevingsrecht"}),
                            new DocumentField(SearchIndex.Publisher, "Reed Business"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 3721),
                            new DocumentField(SearchIndex.PrimaryTitle, "Thematisch commentaar Omgevingsrecht"),
                            new DocumentField(SearchIndex.Source, new[] {"Thematisch commentaar Omgevingsrecht"}),
                            new DocumentField(SearchIndex.Publisher, "Reed Business"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2110),
                            new DocumentField(SearchIndex.PrimaryTitle, "(Internationale) Burgerlijke Stand"),
                            new DocumentField(SearchIndex.Source, new[] {"(Internationale) Burgerlijke Stand"}),
                            new DocumentField(SearchIndex.Publisher, "Reed Business"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE")
                        }
                    },
                }
            };
        }

        /// <summary>
        /// Libraries the catalog result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult LibraryCatalogResultTestData => new SolrResult
        {
            NumberFound = 2,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "114907"),
                        new DocumentField(SearchIndex.SourceId, 666),
                        new DocumentField(SearchIndex.PrimaryTitle, "Fiscaal Memo juli 2019 - Druk:3 - 2000 - LI Catalogus Legal Intelligence"),
                        new DocumentField(SearchIndex.SecondaryTitle, "Boek - Kluwer"),
                        new DocumentField(SearchIndex.Source, new[] {"LI Catalogus"}),
                        new DocumentField(SearchIndex.Publisher, "Kluwer"),
                        new DocumentField(SearchIndex.SourceType, "INTERNAL"),
                        new DocumentField(SearchIndex.DocumentVisibility, new[]{"CATALOGUS"}),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.SourceHf, new[] {"0|100_Intern", "1|100_Intern|250_LI Catalogus", "2|100_Intern|250_LI Catalogus|250_Boek"}),
                        new DocumentField(SearchIndex.Url, "http://legal-intelligence.comx/calalogs/1234567"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2013, 12, 22, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.SummaryText, "Dit memo voorziet u van alle voornaamste feitelijke gegevens (bedragen, forfaits, drempels, percentages e.d.) die u dagelijks nodig heeft als deskundige op fiscaal, juridisch, sociaal-arbeidsrechtelijk of financieel gebied.")
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "114908"),
                        new DocumentField(SearchIndex.SourceId, 666),
                        new DocumentField(SearchIndex.PrimaryTitle, "(LI Catalogus)"),
                        new DocumentField(SearchIndex.Source, new[] {"LI Catalogus"}),
                        new DocumentField(SearchIndex.Publisher, "Diversen"),
                        new DocumentField(SearchIndex.SourceType, "INTERNAL"),
                        new DocumentField(SearchIndex.DocumentVisibility, new[]{"SOURCE"}),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 19, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.SourceHf, new[] {"0|100_Intern", "1|100_Intern|250_LI Catalogus"}),
                        new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A0%7C250_LI%20Catalogus"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2019, 12, 19, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?))
                    }
                }
            }
        };

        /// <summary>
        /// Gets the navigation parse result.
        /// </summary>
        /// <returns>
        /// Returns Navigation parse result
        /// </returns>
        private static NavigationParseResult GetNavigationParseResult()
        {
            var navigationGroupResult = new NavigationParseResult();
            navigationGroupResult.NavigationGroups.Add(new NavigationGroup
            {
                Field = LanguageField.GetSourceHfField(CultureCode.DutchNetherlands),
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem{DisplayText = "Tijdschriften", Value = "0|200_Tijdschriften", Count = 150 },
                    new NavigationItem{DisplayText = "Naslagwerken", Value = "0|500_Naslagwerken", Count = 200 },
                    new NavigationItem{DisplayText = "Boeken", Value = "0|600_Boeken", Count = 150 }
                }
            });
            navigationGroupResult.NavigationGroups.Add(new NavigationGroup
            {
                Field = SearchIndex.Series,
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem{DisplayText = "Tuchtrecht Serie", Value = "0_Tuchtrecht Serie", Count = 5 },
                    new NavigationItem{DisplayText = "Politiekunde", Value = "1_Politiekunde", Count = 6 },
                    new NavigationItem{DisplayText = "Asser Serie", Value = "2_Asser Serie", Count = 9 },
                    new NavigationItem{DisplayText = "Groene Serie", Value = "2_Groene Serie", Count = 10 },
                    new NavigationItem{DisplayText = "Tekst & Commentaar", Value = "3_Tekst & Commentaar", Count = 16 },
                    new NavigationItem{DisplayText = "Arbeidswetgeving", Value = "100_Arbeidswetgeving", Count = 5 },
                    new NavigationItem{DisplayText = "Aviation Law and Policy Series", Value = "Aviation Law and Policy Series", Count = 7 },
                    new NavigationItem{DisplayText = "Fed fiscale studie serie", Value = "100_Fed fiscale studieserie", Count = 2 },
                    new NavigationItem{DisplayText = "Maastricht Law Series", Value = "_Maastricht Law Series", Count = 6 },
                    new NavigationItem{DisplayText = "Parlementaire geschiedenis van het Nieuwe Burgerlijk Wetboek", Value = "100_Parlementaire geschiedenis van het Nieuwe Burgerlijk Wetboek", Count = 4 },
                    new NavigationItem{DisplayText = "Zakboek Strafvordering Hulpofficier", Value = "100_Zakboek Strafvordering Hulpofficier", Count = 26 },
                    new NavigationItem{DisplayText = "Nieuwe Burgerlijk Wetboek", Value = "101_Nieuwe Burgerlijk Wetboek", Count = 50 }
                }
            });
            navigationGroupResult.NavigationGroups.Add(new NavigationGroup
            {
                Field = SearchIndex.LawArea,
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem{DisplayText = "Algemeen", Value = "Algemeen", Count = 100 },
                    new NavigationItem{DisplayText = "Arbeids/Sociaal Recht (o.m. BW 7.10)", Value = "Arbeids/Sociaal Recht (o.m. BW 7.10)", Count = 200 },
                    new NavigationItem{DisplayText = "Bouwrecht", Value = "Bouwrecht", Count = 100 },
                    new NavigationItem{DisplayText = "Mededinging", Value = "Mededinging", Count = 50 }
                }
            });
            return navigationGroupResult;
        }

        /// <summary>
        /// Adds the series facet field result.
        /// </summary>
        /// <param name="result">The result.</param>
        private static void AddSeriesFacetFieldResult(SolrResult result)
        {
            result.FacetFields.Add("Series",
                                    new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("100_Zakboek Strafvordering Hulpofficier", 26),
                                        new KeyValuePair<string, int>("101_Nieuwe Burgerlijk Wetboek", 50),
                                        new KeyValuePair<string, int>("100_Fed fiscale studieserie", 2),
                                        new KeyValuePair<string, int>("100_Arbeidswetgeving", 5),
                                        new KeyValuePair<string, int>("100_Parlementaire geschiedenis van het Nieuwe Burgerlijk Wetboek", 4),
                                        new KeyValuePair<string, int>("2_Groene Serie", 10),
                                        new KeyValuePair<string, int>("2_Asser Serie", 9),
                                        new KeyValuePair<string, int>("3_Tekst & Commentaar", 16),
                                        new KeyValuePair<string, int>("1_Politiekunde", 6),
                                        new KeyValuePair<string, int>("0_Tuchtrecht Serie", 5),
                                        new KeyValuePair<string, int>("_Maastricht Law Series", 6),
                                        new KeyValuePair<string, int>("Aviation Law and Policy Series", 7)
                                    });
        }

        /// <summary>
        /// Results the test for document highlighted annotation data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestForDocumentHighlightedAnnotationData()
        {
            return new SolrResult
            {
                NumberFound = 500,
                FacetQueries = new Dictionary<string, int>
                {
                    { "SOURCE_HIGHLIGHT_ANNOTATION|11639", 1 },
                    { "SOURCE_HIGHLIGHT_ANNOTATION|14424", 1 },
                    { "SOURCE_HIGHLIGHT_ANNOTATION|100173", 1 },
                    { "SOURCE_HIGHLIGHT_ANNOTATION|106809", 1 },
                    { "SOURCE_HIGHLIGHT_ANNOTATION|11018", 1 },
                    { "SOURCE_HIGHLIGHT_ANNOTATION|11165", 1 },
                    { "SOURCE_HIGHLIGHT_ANNOTATION|11658", 1 },
                    { "SOURCE_HIGHLIGHT_ANNOTATION|10704", 1 }
                },
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "Publisher",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("SDU", 500)
                        }
                    },
                    {
                        "LawArea",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Arbeids/Sociaal Recht (o.m. BW 7.10)", 200),
                            new KeyValuePair<string, int>("Algemeen", 100),
                            new KeyValuePair<string, int>("Bouwrecht", 100),
                            new KeyValuePair<string, int>("Mededinging", 50)
                        }
                    },
                    {
                        "Source_HF",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("0|500_Naslagwerken", 200),
                            new KeyValuePair<string, int>("0|200_Tijdschriften", 150),
                            new KeyValuePair<string, int>("0|600_Boeken", 150)
                        }
                    }
                },
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.PrimaryTitle, "Ars Aequi Maandblad - AA"),
                            new DocumentField(SearchIndex.Source, new[] {"AA"}),
                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_AA"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|200_Tijdschriften|250_AA"),
                            new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2013, 12, 22, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?))
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 1393),
                            new DocumentField(SearchIndex.PrimaryTitle, "Rechtspraak & Regelgeving - Aanbestedingsrecht"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                            new DocumentField(SearchIndex.Publisher, "Berghauser Pont"),
                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                            new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/ProtectedContent/Literature/BerghauserPont/Wettenbundels/Rechtspraak & Regelgeving Aanbestedingsrecht.pdf")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 3268),
                            new DocumentField(SearchIndex.PrimaryTitle, "Koersen door de Wet op het financieel toezicht"),
                            new DocumentField(SearchIndex.Source, new[] {"Koersen door de Wet op het financieel toezicht"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_BJu boeken - Financieel recht"}),
                            new DocumentField(SearchIndex.Url, "http://bju.bibliotheek.budh.nl/boek/9789089745965"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2008),
                            new DocumentField(SearchIndex.PrimaryTitle, "Algemene voorwaarden"),
                            new DocumentField(SearchIndex.Source, new[] {"Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Publisher, "Berkeley Bridge"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Url, "https://bridge-to-knowledge.nl/li/inlog.html")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2008),
                            new DocumentField(SearchIndex.PrimaryTitle, "Asser (ad) Algemeen deel*"),
                            new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel*"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Asser%20Serie%7C250_Asser%20%28ad%29%20Algemeen%20deel*"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2264),
                            new DocumentField(SearchIndex.PrimaryTitle, "Academie voor Arbeidsrecht - ARBAC"),
                            new DocumentField(SearchIndex.Source, new[] {"ARBAC"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_ARBAC"}),
                            new DocumentField(SearchIndex.Url, "/documents/12147772"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2269),
                            new DocumentField(SearchIndex.PrimaryTitle, "Sociaal Memo juli 2018"),
                            new DocumentField(SearchIndex.Source, new[] {"Sociaal Memo juli 2018"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "Kluwer"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013149432")
                        }
                    },
                },
                ExpandedResults = new List<ExpandedResult>
                {
                    new ExpandedResult
                    {
                        Name = "1|500_Naslagwerken|250_Asser Serie",
                        NumberFound = 50,
                        Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                            {
                                Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.SourceId, 20085),
                                    new DocumentField(SearchIndex.PrimaryTitle, "Asser (ad) Algemeen deel**"),
                                    new DocumentField(SearchIndex.Source, new[] {"Asser (ad) Algemeen deel**"}),
                                    new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                    new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                                    new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Asser Serie"}),
                                    new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C500_Naslagwerken%7C250_Asser%20Serie%7C250_Asser%20%28ad%29%20Algemeen%20deel**"),
                                }
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// Gets the navigation parse result for document highlighted annotation.
        /// </summary>
        /// <returns>
        /// Returns Navigation parse result
        /// </returns>
        private static NavigationParseResult GetNavigationParseResultForDocumentHighlightedAnnotation()
        {
            var navigationGroupResult = new NavigationParseResult();
            navigationGroupResult.NavigationGroups.Add(new NavigationGroup
            {
                Field = LanguageField.GetSourceHfField(CultureCode.DutchNetherlands),
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem{DisplayText = "Tijdschriften", Value = "0|200_Tijdschriften", Count = 150 },
                    new NavigationItem{DisplayText = "Naslagwerken", Value = "0|500_Naslagwerken", Count = 200 },
                    new NavigationItem{DisplayText = "Boeken", Value = "0|600_Boeken", Count = 150 }
                }
            });
            navigationGroupResult.NavigationGroups.Add(new NavigationGroup
            {
                Field = SearchIndex.Series,
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem{DisplayText = "Tuchtrecht Serie", Value = "0_Tuchtrecht Serie", Count = 5 },
                    new NavigationItem{DisplayText = "Politiekunde", Value = "1_Politiekunde", Count = 6 },
                    new NavigationItem{DisplayText = "Asser Serie", Value = "2_Asser Serie", Count = 9 },
                    new NavigationItem{DisplayText = "Groene Serie", Value = "2_Groene Serie", Count = 10 },
                    new NavigationItem{DisplayText = "Tekst & Commentaar", Value = "3_Tekst & Commentaar", Count = 16 },
                    new NavigationItem{DisplayText = "Arbeidswetgeving", Value = "100_Arbeidswetgeving", Count = 5 },
                    new NavigationItem{DisplayText = "Aviation Law and Policy Series", Value = "Aviation Law and Policy Series", Count = 7 },
                    new NavigationItem{DisplayText = "Fed fiscale studie serie", Value = "100_Fed fiscale studieserie", Count = 2 },
                    new NavigationItem{DisplayText = "Maastricht Law Series", Value = "_Maastricht Law Series", Count = 6 },
                    new NavigationItem{DisplayText = "Parlementaire geschiedenis van het Nieuwe Burgerlijk Wetboek", Value = "100_Parlementaire geschiedenis van het Nieuwe Burgerlijk Wetboek", Count = 4 },
                    new NavigationItem{DisplayText = "Zakboek Strafvordering Hulpofficier", Value = "100_Zakboek Strafvordering Hulpofficier", Count = 26 },
                    new NavigationItem{DisplayText = "Nieuwe Burgerlijk Wetboek", Value = "101_Nieuwe Burgerlijk Wetboek", Count = 50 }
                }
            });
            navigationGroupResult.NavigationGroups.Add(new NavigationGroup
            {
                Field = SearchIndex.LawArea,
                NavigationItems = new List<NavigationItem>
                {
                    new NavigationItem{DisplayText = "Algemeen", Value = "Algemeen", Count = 100 },
                    new NavigationItem{DisplayText = "Arbeids/Sociaal Recht (o.m. BW 7.10)", Value = "Arbeids/Sociaal Recht (o.m. BW 7.10)", Count = 200 },
                    new NavigationItem{DisplayText = "Bouwrecht", Value = "Bouwrecht", Count = 100 },
                    new NavigationItem{DisplayText = "Mededinging", Value = "Mededinging", Count = 50 }
                }
            });
            navigationGroupResult.NavigationGroups.Add(new NavigationGroup
            {
                Field = CustomNavigations.SourceHighlightAnnotation,
                NavigationItems = new List<NavigationItem>
                {
                   new NavigationItem{DisplayText = "11639", Value = "11639", Count = 1 },
                   new NavigationItem{DisplayText = "14424", Value = "14424", Count = 1 },
                   new NavigationItem{DisplayText = "100173", Value = "100173", Count = 1 },
                   new NavigationItem{DisplayText = "106809", Value = "106809", Count = 1 },
                   new NavigationItem{DisplayText = "11018", Value = "11018", Count = 1 },
                   new NavigationItem{DisplayText = "11165", Value = "11165", Count = 1 },
                   new NavigationItem{DisplayText = "11658", Value = "11658", Count = 1 },
                   new NavigationItem{DisplayText = "10704", Value = "10704", Count = 1 }
                }
            });
            return navigationGroupResult;
        }

        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <value>
        /// The solr documents.
        /// </value>
        private static ICollection<SolrDocument> SolrDocuments => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 10704),
                    new DocumentField(SearchIndex.Source, new[] {"Verzekerd van toezicht - druk: 2 - 2010"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11018),
                    new DocumentField(SearchIndex.Source, new[] {"Klantbelang Centraal - druk: 1 - 2012"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11165),
                    new DocumentField(SearchIndex.Source, new[] {"25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11639),
                    new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 11658),
                    new DocumentField(SearchIndex.Source, new[] {"De Koning in het Nederlandse staatsrecht - druk: 1 - 2005"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 14424),
                    new DocumentField(SearchIndex.Source, new[] {"Uniform Aanbestedingsreglement (UAR) - druk: onbekend - 2002"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 100173),
                    new DocumentField(SearchIndex.Source, new[] {"2030: Het juridische instrumentarium voor mitigatie van klimaatverandering, energietransitie en adaptatie in Nederland - druk: 1 - 2020"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 106809),
                    new DocumentField(SearchIndex.Source, new[] {"Goederenrecht - druk: 7 - 2022"})
                }
            }
        };

        #endregion
    }
}
