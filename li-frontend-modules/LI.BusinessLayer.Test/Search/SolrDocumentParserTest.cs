using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Solr document parser test class
    /// </summary>
    [TestClass]
    public class SolrDocumentParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISolrDocumentParser _target;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The mock special feature reader
        /// </summary>
        private Mock<ISpecialFeatureReader> _mockSpecialFeatureReader;

        /// <summary>
        /// The mock ecli primary document finder
        /// </summary>
        private Mock<IEcliPrimaryDocumentFinder> _mockEcliPrimaryDocumentFinder;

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
            _mockSpecialFeatureReader = new Mock<ISpecialFeatureReader>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockEcliPrimaryDocumentFinder = new Mock<IEcliPrimaryDocumentFinder>();
            _target = new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object)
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
        /// Scenario: Test "Parse" method with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithNullListTest()
        {
            //Act
            var actual = _target.Parse(null as ICollection<SolrDocument>) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithNullTest()
        {
            //Act
            var actual = _target.Parse(null as SolrDocument);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "Parse" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseTest()
        {
            //Arrange 
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.TopResults.Clear();
            _target.TopResults.Add(new BusinessLayer.Search.Data.TopResult("SearchNumber:ECLI:NL:RBGEL:2016:3037"));

            //Act
            var actual = _target.Parse(SolrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("14340721", actual[0].Id);
            Assert.AreEqual("13651982", actual[1].Id);
            Assert.AreEqual("13745137", actual[2].Id);
            Assert.AreEqual("2012/06", actual[1].FormattedIssueNumber);
            Assert.AreEqual("documents/14340721?srcfrm=basic+search", actual[0].Url);
            Assert.AreEqual("documents/13651982?srcfrm=basic+search", actual[1].Url);
            Assert.AreEqual("documents/13745137?srcfrm=basic+search", actual[2].Url);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037", actual[0].OriginalUrl);
            Assert.IsNull(actual[1].OriginalUrl);
            Assert.AreEqual("http://wetten.overheid.nl/BWBR0001840", actual[2].OriginalUrl);
            Assert.AreEqual(ResultDocumentType.Default, actual[0].ResultDocumentType);
            Assert.IsNull(actual[0].GroupInformation);
            Assert.AreEqual(ResultDocumentType.Default, actual[1].ResultDocumentType);
            Assert.IsNull(actual[1].GroupInformation);
            Assert.AreEqual(ResultDocumentType.Default, actual[2].ResultDocumentType);
            Assert.IsNull(actual[2].GroupInformation);
            Assert.AreEqual(true, actual[0].IsPreferred.HasValue && actual[0].IsPreferred.Value);
            Assert.AreEqual(false, actual[1].IsPreferred.HasValue);
            Assert.AreEqual(false, actual[2].IsPreferred.HasValue);
            Assert.AreEqual(0, actual[0].TextQueryWeight);
            Assert.AreEqual(0, actual[0].DateBoostWeight);
            Assert.AreEqual(0, actual[0].BibliometricBoostWeight);
            Assert.AreEqual(48, actual[1].TextQueryWeight);
            Assert.AreEqual(24, actual[1].DateBoostWeight);
            Assert.AreEqual(28, actual[1].BibliometricBoostWeight);
            Assert.AreEqual(1, actual[0].Topics.Count);
            Assert.IsTrue(actual[0].Topics.Contains("Subsidies, uitkeringen en toeslagen"));
            Assert.AreEqual("Onbekend", actual[0].AuthorText);
            Assert.AreEqual("2016", actual[0].PublicationYear);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "14340721"),
                        new DocumentField(SearchIndex.Url, "https://test.legalintelligence.com/tst-book-001-0005"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "Diversen"),
                        new DocumentField(SearchIndex.Source, new[] {"Lord of the Flies"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "Chapter 5: Beast From Water."),
                        new DocumentField(SearchIndex.SummaryText, "5 Etiam tristique iaculis sodales. Fusce ac lobortis turpis."),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                        new DocumentField(SearchIndex.Search2Fc, "Lord of the Flies"),
                        new DocumentField(SearchIndex.SourceId, 564, typeof (int?))
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "13651982"),
                        new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "SDU"),
                        new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                        new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                        new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                        new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                        new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                        new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                        new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                        new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "Lord of the Flies",
                    NumberFound = 5,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "14340723"),
                                new DocumentField(SearchIndex.Url, "https://test.legalintelligence.com/tst-book-001-0006"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Diversen"),
                                new DocumentField(SearchIndex.Source, new[] {"Lord of the Flies"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Chapter 6: Beast From Water."),
                                new DocumentField(SearchIndex.SummaryText, "6 Etiam tristique iaculis sodales. Fusce ac lobortis turpis."),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "Lord of the Flies"),
                                new DocumentField(SearchIndex.SourceId, 564, typeof (int?))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "14340729"),
                                new DocumentField(SearchIndex.Url, "https://test.legalintelligence.com/tst-book-001-0007"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Diversen"),
                                new DocumentField(SearchIndex.Source, new[] {"Lord of the Flies"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Chapter 7: Beast From Water."),
                                new DocumentField(SearchIndex.SummaryText, "7 Etiam tristique iaculis sodales. Fusce ac lobortis turpis."),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "Lord of the Flies"),
                                new DocumentField(SearchIndex.SourceId, 564, typeof (int?)),
                                new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
                            }
                        }
                    }
                }
            });

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("Lord of the Flies", actual[0].DisplayTitle);
            Assert.AreEqual("Diversen", actual[0].DisplaySubtitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(6, actual[0].GroupInformation.Count);
            Assert.AreEqual("Lord of the Flies", actual[0].GroupInformation.Source);
            Assert.AreEqual(564, actual[0].GroupInformation.SourceId);
            Assert.AreEqual(true, actual[0].IsPreferred);
            Assert.AreEqual("Search2_FC:Lord of the Flies", actual[0].GroupInformation.Filter);
            Assert.AreEqual(3, actual[0].GroupInformation.GroupItems.Count);
            Assert.AreEqual("13651982", actual[1].Id);
            Assert.AreEqual("2012/06", actual[1].FormattedIssueNumber);
            Assert.AreEqual("documents/13651982?srcfrm=basic+search", actual[1].Url);
            Assert.AreEqual(ResultDocumentType.Default, actual[1].ResultDocumentType);
            Assert.IsNull(actual[1].GroupInformation);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results and Search2_FC new format
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsAndSearchFcNewFormatTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17992487"),
                        new DocumentField(SearchIndex.Url, "https://www.navigator.nl/#/document/idpass36e2506e46a54d57b98bfc9ccdf98a48"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "Kluwer"),
                        new DocumentField(SearchIndex.Source, new[] {"Asser (bzo) 7-XI Pensioen Archief", "Asser (bzo) 7-XI Pensioen"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "Asser 7-XI Pensioen, Productinformatie"),
                        new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                        new DocumentField(SearchIndex.Search2Fc, "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen"),
                        new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen",
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992835"),
                                new DocumentField(SearchIndex.Url, "https://www.navigator.nl/#/document/idpass115d561d81d14c81899dc005ff8f8f94"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.Source, new[] { "Asser (bzo) 7-XI Pensioen Archief", "Asser (bzo) 7-XI Pensioen" }),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Asser 7-XI Pensioen, 415 Toerekening betaling"),
                                new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992832"),
                                new DocumentField(SearchIndex.Url, "https://www.navigator.nl/#/document/idpass40b5d910ae6d478199310967299b53dd"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.Source, new[] {"Asser (bzo) 7-XI Pensioen"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Asser 7-XI Pensioen, 409 Invorderen bij dwangbevel"),
                                new DocumentField(SearchIndex.SummaryText, "Prof. dr. E. Lutjens. art. 21 Wet Bpf 2000 Een verplicht bedrijfstakpensioenfonds kan volgens art."),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                            }
                        }
                    }
                }
            });

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("Asser (bzo) 7-XI Pensioen", actual[0].DisplayTitle);
            Assert.AreEqual("Boeken - Kluwer", actual[0].DisplaySubtitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(3, actual[0].GroupInformation.Count);
            Assert.AreEqual("Asser (bzo) 7-XI Pensioen", actual[0].GroupInformation.Source);
            Assert.AreEqual(3911, actual[0].GroupInformation.SourceId);
            Assert.AreEqual("Search2_FC:BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen", actual[0].GroupInformation.Filter);
            Assert.AreEqual(3, actual[0].GroupInformation.GroupItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results and source not match with Search2Fc
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsAndSourceNotMatchTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17992487"),
                        new DocumentField(SearchIndex.Url, "https://www.navigator.nl/#/document/idpass36e2506e46a54d57b98bfc9ccdf98a48"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "Kluwer"),
                        new DocumentField(SearchIndex.Source, new[] {"Asser (bzo) 7-XI Pensioen Archief", "Asser (bzo) 7-XI Pensioen x"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "Asser 7-XI Pensioen, Productinformatie"),
                        new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                        new DocumentField(SearchIndex.Search2Fc, "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen"),
                        new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen",
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992835"),
                                new DocumentField(SearchIndex.Url, "https://www.navigator.nl/#/document/idpass115d561d81d14c81899dc005ff8f8f94"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.Source, new[] { "Asser (bzo) 7-XI Pensioen Archief", "Asser (bzo) 7-XI Pensioen" }),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Asser 7-XI Pensioen, 415 Toerekening betaling"),
                                new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992832"),
                                new DocumentField(SearchIndex.Url, "https://www.navigator.nl/#/document/idpass40b5d910ae6d478199310967299b53dd"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.Source, new[] {"Asser (bzo) 7-XI Pensioen"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Asser 7-XI Pensioen, 409 Invorderen bij dwangbevel"),
                                new DocumentField(SearchIndex.SummaryText, "Prof. dr. E. Lutjens. art. 21 Wet Bpf 2000 Een verplicht bedrijfstakpensioenfonds kan volgens art."),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                            }
                        }
                    }
                }
            });

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("Asser (bzo) 7-XI Pensioen", actual[0].DisplayTitle);
            Assert.AreEqual("Boeken - Kluwer", actual[0].DisplaySubtitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(3, actual[0].GroupInformation.Count);
            Assert.AreEqual("Asser (bzo) 7-XI Pensioen Archief", actual[0].GroupInformation.Source);
            Assert.AreEqual(3911, actual[0].GroupInformation.SourceId);
            Assert.AreEqual("Search2_FC:BOOK#1|550_Boeken|250_Asser (bzo) 7-XI Pensioen", actual[0].GroupInformation.Filter);
            Assert.AreEqual(3, actual[0].GroupInformation.GroupItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method when primary and secondary title is available within document.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseForPrimarySecondaryTitleFeatureTest()
        {
            //Arrange 

            var soleDocument = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "20337785"),
                        new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/local?publisher=SDU&extId=j-JB-1998-127"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2018, 07, 22, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "SDU"),
                        new DocumentField(SearchIndex.Source, new[] {"JB"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Staats- en Bestuursrecht (o.m. Awb)"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1998, 04, 03, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1998, 06, 04, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.PublicationNumber, "JB 1998/127"),
                        new DocumentField(SearchIndex.SearchNumber, "JB/1998/000127"),
                        new DocumentField(SearchIndex.CaseNumber, "16.537"),
                        new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                        new DocumentField(SearchIndex.TitleText, "JB 1998/127, Hoge Raad 's-Gravenhage 03-04-1998,, 16.537 (met annotatie van R.J.N.S.)"),
                        new DocumentField(SearchIndex.SummaryText, "Onrechtmatig algemeen verbindend voorschrift, Nadeelcompensatie, Normaal bedrijfsrisico, Draagkrachtbeginsel"),
                        new DocumentField(SearchIndex.Authors, new[] {"SchlÃ¶ssels, R.J.N."}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.PrimaryTitle, "JB 1998/127 - Met noot - SchlÃ¶ssels, R.J.N. - Hoge Raad - 03-04-1998"),
                        new DocumentField(SearchIndex.SecondaryTitle, "JB 1998/127, Hoge Raad 's-Gravenhage 03-04-1998,, 16.537 (met annotatie van R.J.N.S.)")
                    }
                }
            };

            //Act
            var actual = _target.Parse(soleDocument) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("20337785", actual[0].Id);
            Assert.AreEqual("JB 1998/127 - Met noot - SchlÃ¶ssels, R.J.N. - Hoge Raad - 03-04-1998", actual[0].DisplayTitle);
            Assert.AreEqual("JB 1998/127, Hoge Raad 's-Gravenhage 03-04-1998,, 16.537 (met annotatie van R.J.N.S.)", actual[0].DisplaySubtitle);

        }

        /// <summary>
        /// Scenario: Test "Parse" method when no primary and secondary title is available within document.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWhenNoPrimaryAndSecondaryTitleTest()
        {
            //Arrange 
            var soleDocument = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17606576"),
                        new DocumentField(SearchIndex.Url, "/ProtectedContent/Repository/View.aspx?publisher=SDU&extId=g-IMPRWPNR-199901692"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2018, 03, 02, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "Publisher"),
                        new DocumentField(SearchIndex.Source, new[] {"WPNR"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Burgerlijk recht"}),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1999, 01, 30, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.PublicationNumber, "WPNR 1999/6343"),
                        new DocumentField(SearchIndex.SearchNumber, "WPNR/1999/006343"),
                        new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                        new DocumentField(SearchIndex.TitleText, "Privaatrecht Actueel. Juridische notities bij de opkomst en de ondergang van het landhuis ‘Kareol’."),
                        new DocumentField(SearchIndex.SummaryText, "Onrechtmatig algemeen verbindend voorschrift, Nadeelcompensatie, Normaal bedrijfsrisico, Draagkrachtbeginsel"),
                        new DocumentField(SearchIndex.Authors, new[] {"Velten van, A.A."}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.PrimaryTitle, "Privaatrecht Actueel. Juridische notities bij de opkomst en de ondergang van het landhuis ‘Kareol’."),
                        new DocumentField(SearchIndex.SecondaryTitle,"WPNR - Velten van, A.A. - 30-01-1999")
                    }
                }
            };

            //Act
            var actual = _target.Parse(soleDocument) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("17606576", actual[0].Id);
            Assert.AreEqual("Privaatrecht Actueel. Juridische notities bij de opkomst en de ondergang van het landhuis ‘Kareol’.", actual[0].DisplayTitle);
            Assert.AreEqual("WPNR - Velten van, A.A. - 30-01-1999", actual[0].DisplaySubtitle);

        }

        /// <summary>
        /// Scenario: Test "Parse" method when dossier document or sources need to be shown.
        /// Expectation: Result should not be null and returns the required data after parsing.
        ///</summary>
        [TestMethod]
        public void ParseDataForDossier()
        {
            //Arrange 
            _target.DossierId = 4524;

            //Act
            var actual = _target.Parse(SolrDocumentsForDossier) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("14340721", actual[0].Id);
            Assert.AreEqual(ResultDocumentType.Default, actual[0].ResultDocumentType);
            Assert.IsNotNull(actual[0].DossierSearchInformation);
            Assert.AreEqual(DocumentVisibility.Default, actual[0].DossierSearchInformation.DocumentVisibility);
            Assert.AreEqual("13651982", actual[1].Id);
            Assert.AreEqual(ResultDocumentType.Source, actual[1].ResultDocumentType);
            Assert.IsNotNull(actual[1].DossierSearchInformation);
            Assert.AreEqual("13651982", actual[1].DossierSearchInformation.SourceId);
            Assert.AreEqual("13745137", actual[2].Id);
            Assert.AreEqual(ResultDocumentType.DossierNote, actual[2].ResultDocumentType);
            Assert.IsNotNull(actual[2].DossierSearchInformation);
            Assert.AreEqual(false, actual[2].DossierSearchInformation.IsPendingNote);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with single document for special features
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ParseSingleDocumentsWithSpecialFeatureTest()
        {
            //Arrange 
            const string expectedVersionLinkDisplayLabel = "Versie 1-5-2017";
            var versionDate = new DateTime(2017, 05, 01, 0, 0, 0, DateTimeKind.Unspecified);
            var versionLinkSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.NederlandVersionLink, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands);
            versionLinkSpecialFeature.LabelOnSearchResultPage = string.Format(CultureInfo.InvariantCulture, versionLinkSpecialFeature.LabelOnSearchResultPage, CultureHelper.GetShortDate(CultureCode.DutchNetherlands, versionDate));
            var versionLinkSpecialFeatureResponse = new Dictionary<string, ICollection<SpecialFeatureLink>> { { "10001", new List<SpecialFeatureLink> { versionLinkSpecialFeature } } };

            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            _target.ExtendedResult.QueryTerms.First().Id = "DD_DATE";
            _target.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "DD_DATE/1", Term = "01-05-2017"}
            });
            _target.PreventDocumentLinks = false;
            _mockSpecialFeatureProvider.Setup(x => x.GetVersionLinkSpecialFeatures()).Returns(versionLinkSpecialFeatureResponse);

            //Act
            var actual = _target.Parse(SolrDocumentsForSpecialFeature.FirstOrDefault());

            //Assert
            Assert.IsNotNull(actual);
            var firstDocument = actual;
            Assert.AreEqual("10001", firstDocument.Id);
            Assert.IsNotNull(firstDocument.SpecialFeatureLinks);
            Assert.AreEqual(1, firstDocument.SpecialFeatureLinks.Count);
            var actualVersionLinkSpecialFeature = firstDocument.SpecialFeatureLinks.FirstOrDefault();
            Assert.IsNotNull(actualVersionLinkSpecialFeature);
            Assert.AreEqual(SpecialFeatureLinkType.NederlandVersionLink, actualVersionLinkSpecialFeature.Name);
            Assert.AreEqual(expectedVersionLinkDisplayLabel, actualVersionLinkSpecialFeature.DisplayLabel);
            CollectionAssert.AreEqual(new[] { "2015/127228" }, firstDocument.SearchNumbers.ToArray());
            _mockSpecialFeatureReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Parse" method for special features
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ParseForDocumentsWithSpecialFeatureTest()
        {
            //Arrange 
            const string expectedVersionLinkDisplayLabel = "Versie 1-5-2017";
            var versionDate = new DateTime(2017, 05, 01, 0, 0, 0, DateTimeKind.Unspecified);
            var versionLinkSpecialFeature = SpecialFeatureLinkGenerator.Get(SpecialFeatureLinkType.NederlandVersionLink, DocumentLinkDisplayType.Result, CultureCode.DutchNetherlands);
            versionLinkSpecialFeature.LabelOnSearchResultPage = string.Format(CultureInfo.InvariantCulture, versionLinkSpecialFeature.LabelOnSearchResultPage, CultureHelper.GetShortDate(CultureCode.DutchNetherlands, versionDate));
            var versionLinkSpecialFeatureResponse = new Dictionary<string, ICollection<SpecialFeatureLink>> { { "10001", new List<SpecialFeatureLink> { versionLinkSpecialFeature } } };

            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExtendedResult = new ExtendedResult();
            _target.ExtendedResult.TopResults.AddRange(new List<SolrClient.Results.TopResult>
            {
                new SolrClient.Results.TopResult {Id = "term", Value = "ECLI:NL:RBGEL:2016:3037", Filter = "SearchNumber:2015/127228"}
            });
            _target.ExtendedResult.QueryTerms.AddRange(new List<QueryTerm> { new QueryTerm() });
            _target.ExtendedResult.QueryTerms.First().Id = "DD_DATE";
            _target.ExtendedResult.QueryTerms.First().Concepts.AddRange(new List<Concept>
            {
                new Concept {Id = "DD_DATE/1", Term = "01-05-2017"}
            });
            _target.PreventDocumentLinks = false;
            _mockSpecialFeatureProvider.Setup(x => x.GetVersionLinkSpecialFeatures()).Returns(versionLinkSpecialFeatureResponse);

            //Act
            var actual = _target.Parse(SolrDocumentsForSpecialFeature) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            var firstDocument = actual[0];
            Assert.AreEqual("10001", firstDocument.Id);
            Assert.IsNotNull(firstDocument.SpecialFeatureLinks);
            Assert.AreEqual(1, firstDocument.SpecialFeatureLinks.Count);
            var actualVersionLinkSpecialFeature = firstDocument.SpecialFeatureLinks.FirstOrDefault();
            Assert.IsNotNull(actualVersionLinkSpecialFeature);
            Assert.AreEqual(SpecialFeatureLinkType.NederlandVersionLink, actualVersionLinkSpecialFeature.Name);
            Assert.AreEqual(expectedVersionLinkDisplayLabel, actualVersionLinkSpecialFeature.DisplayLabel);
            _mockSpecialFeatureReader.Verify(x => x.DownloadData(It.IsAny<string>(), It.IsAny<SpecialFeatureLookupContent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results - ECLI group
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsEcliGroupTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17992487"),
                        new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOM-2015-369"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "SDU"),
                        new DocumentField(SearchIndex.Source, new[] {"JOM"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "Besluiten tot vaststelling bestemmingsplan Hoek Sint Jacobsstraat-Lange Viestraat, Binnenstad gemeente Utrecht en verlening omgevingsvergunning voor veranderen winkelcentrum La Vie"),
                        new DocumentField(SearchIndex.PrimaryTitle, "JOM 2015/369 - Raad van State - 8-4-2015"),
                        new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                        new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                        new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "ECLI#ECLI:NL:RVS:2015:1115",
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992835"),
                                new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2019:9861"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Diversen"),
                                new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht"),
                                new DocumentField(SearchIndex.PrimaryTitle, "ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht"),
                                new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof (int?)),
                                new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
                            }
                        }
                    }
                }
            });

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht", actual[0].DisplayTitle);
            Assert.AreEqual("prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze", actual[0].DisplaySubtitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(2, actual[0].GroupInformation.Count);
            Assert.AreEqual(true, actual[0].IsPreferred);
            Assert.AreEqual(DocumentGroupType.Ecli, actual[0].GroupInformation.GroupType);
            Assert.AreEqual("ECLI#ECLI:NL:RVS:2015:1115", actual[0].GroupInformation.GroupValue);
            Assert.AreEqual("17992835", actual[0].GroupInformation.PrimaryDocumentId);
            Assert.AreEqual("Search2_FC:ECLI#ECLI\\:NL\\:RVS\\:2015\\:1115", actual[0].GroupInformation.Filter);
            Assert.AreEqual(2, actual[0].GroupInformation.GroupItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results - ECLI group
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsEcliGroupWithoutSummaryTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17992487"),
                        new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOM-2015-369"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "SDU"),
                        new DocumentField(SearchIndex.Source, new[] {"JOM"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "Besluiten tot vaststelling bestemmingsplan Hoek Sint Jacobsstraat-Lange Viestraat, Binnenstad gemeente Utrecht en verlening omgevingsvergunning voor veranderen winkelcentrum La Vie"),
                        new DocumentField(SearchIndex.PrimaryTitle, "JOM 2015/369 - Raad van State - 8-4-2015"),
                        new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                        new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                        new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "ECLI#ECLI:NL:RVS:2015:1115",
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992835"),
                                new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2019:9861"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Diversen"),
                                new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht"),
                                new DocumentField(SearchIndex.PrimaryTitle, "ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht"),
                                new DocumentField(SearchIndex.SecondaryTitle, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                                new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                            }
                        }
                    }
                }
            });

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht", actual[0].DisplayTitle);
            Assert.AreEqual("prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze", actual[0].DisplaySubtitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(2, actual[0].GroupInformation.Count);
            Assert.AreEqual(DocumentGroupType.Ecli, actual[0].GroupInformation.GroupType);
            Assert.AreEqual("ECLI#ECLI:NL:RVS:2015:1115", actual[0].GroupInformation.GroupValue);
            Assert.AreEqual("17992835", actual[0].GroupInformation.PrimaryDocumentId);
            Assert.AreEqual("Search2_FC:ECLI#ECLI\\:NL\\:RVS\\:2015\\:1115", actual[0].GroupInformation.Filter);
            Assert.AreEqual(2, actual[0].GroupInformation.GroupItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results - ECLI group when first document's source is Rechtspraak.nl
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsEcliGroupFirstRechtspraakDocumentTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17992835"),
                        new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2019:9861"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "Diversen"),
                        new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht"),
                        new DocumentField(SearchIndex.PrimaryTitle, "ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht"),
                        new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof(float?)),
                        new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                        new DocumentField(SearchIndex.SourceId, 3911, typeof(int?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "ECLI#ECLI:NL:RVS:2015:1115",
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992487"),
                                new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOM-2015-369"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "SDU"),
                                new DocumentField(SearchIndex.Source, new[] {"JOM"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Besluiten tot vaststelling bestemmingsplan Hoek Sint Jacobsstraat-Lange Viestraat, Binnenstad gemeente Utrecht en verlening omgevingsvergunning voor veranderen winkelcentrum La Vie"),
                                new DocumentField(SearchIndex.PrimaryTitle, "JOM 2015/369 - Raad van State - 8-4-2015"),
                                new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof(float?)),
                                new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof(int?))
                            }
                        }
                    }
                }
            });

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("ECLI:NL:GHARL:2019:9861 - Gerechtshof Arnhem-Leeuwarden - 19-11-2019 - Hoger beroep - Bestuursrecht; Belastingrecht", actual[0].DisplayTitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(2, actual[0].GroupInformation.Count);
            Assert.AreEqual(DocumentGroupType.Ecli, actual[0].GroupInformation.GroupType);
            Assert.AreEqual("ECLI#ECLI:NL:RVS:2015:1115", actual[0].GroupInformation.GroupValue);
            Assert.AreEqual("17992835", actual[0].GroupInformation.PrimaryDocumentId);
            Assert.AreEqual("Search2_FC:ECLI#ECLI\\:NL\\:RVS\\:2015\\:1115", actual[0].GroupInformation.Filter);
            Assert.AreEqual(2, actual[0].GroupInformation.GroupItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results - ECLI group without Rechtspraak document when primary document is not available.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsEcliGroupWithoutRechtspraakDocumentWhenPrimaryDocumentIsNotAvailableTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17992487"),
                        new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOM-2015-369"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "SDU"),
                        new DocumentField(SearchIndex.Source, new[] {"JOM"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "Besluiten tot vaststelling bestemmingsplan Hoek Sint Jacobsstraat-Lange Viestraat, Binnenstad gemeente Utrecht en verlening omgevingsvergunning voor veranderen winkelcentrum La Vie"),
                        new DocumentField(SearchIndex.PrimaryTitle, "JOM 2015/369 - Raad van State - 8-4-2015"),
                        new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                        new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                        new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "ECLI#ECLI:NL:RVS:2015:1115",
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992488"),
                                new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOM-2015-367"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "SDU"),
                                new DocumentField(SearchIndex.Source, new[] {"JOM"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Besluiten tot vaststelling bestemmingsplan Hoek Sint Jacobsstraat-Lange Viestraat, Binnenstad gemeente Utrecht en verlening omgevingsvergunning voor veranderen winkelcentrum La Vie"),
                                new DocumentField(SearchIndex.PrimaryTitle, "JOM 2015/367 - Raad van State - 8-4-2015"),
                                new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof(float?)),
                                new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof(int?))
                            }
                        }
                    }
                }
            });
            _mockEcliPrimaryDocumentFinder.Setup(x => x.Find(It.IsAny<ICollection<string>>())).Returns((ICollection<GroupMetadata>)null);

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("ECLI:NL:RVS:2015:1115", actual[0].DisplayTitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(2, actual[0].GroupInformation.Count);
            Assert.AreEqual(DocumentGroupType.Ecli, actual[0].GroupInformation.GroupType);
            Assert.AreEqual("ECLI#ECLI:NL:RVS:2015:1115", actual[0].GroupInformation.GroupValue);
            Assert.AreEqual("17992487", actual[0].GroupInformation.PrimaryDocumentId);
            Assert.AreEqual("Search2_FC:ECLI#ECLI\\:NL\\:RVS\\:2015\\:1115", actual[0].GroupInformation.Filter);
            Assert.AreEqual(2, actual[0].GroupInformation.GroupItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method with expanded results - ECLI group without Rechtspraak document when primary document is available.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ParseWithExpandedResultsEcliGroupWithoutRechtspraakDocumentWhenPrimaryDocumentIsAvailableTest()
        {
            //Arrange 
            ICollection<SolrDocument> solrDocuments = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "17992487"),
                        new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOM-2015-369"),
                        new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                        new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                        new DocumentField(SearchIndex.Publisher, "SDU"),
                        new DocumentField(SearchIndex.Source, new[] {"JOM"}),
                        new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        new DocumentField(SearchIndex.TitleText, "Besluiten tot vaststelling bestemmingsplan Hoek Sint Jacobsstraat-Lange Viestraat, Binnenstad gemeente Utrecht en verlening omgevingsvergunning voor veranderen winkelcentrum La Vie"),
                        new DocumentField(SearchIndex.PrimaryTitle, "JOM 2015/369 - Raad van State - 8-4-2015"),
                        new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                        new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                        new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                        new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                        new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                        new DocumentField(SearchIndex.SourceId, 3911, typeof (int?))
                    }
                }
            };
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.ExpandedResults.Clear();
            _target.ExpandedResults.AddRange(new List<ExpandedResult>
            {
                new ExpandedResult
                {
                    Name = "ECLI#ECLI:NL:RVS:2015:1115",
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "17992488"),
                                new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=j-JOM-2015-367"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "SDU"),
                                new DocumentField(SearchIndex.Source, new[] {"JOM"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.TitleText, "Besluiten tot vaststelling bestemmingsplan Hoek Sint Jacobsstraat-Lange Viestraat, Binnenstad gemeente Utrecht en verlening omgevingsvergunning voor veranderen winkelcentrum La Vie"),
                                new DocumentField(SearchIndex.PrimaryTitle, "JOM 2015/367 - Raad van State - 8-4-2015"),
                                new DocumentField(SearchIndex.SummaryText, "prof. dr. E. Lutjens Publicatiejaar: 2016 ISBN: 9789013137545 Verkorte citeerwijze"),
                                new DocumentField(SearchIndex.Authors, new[] {"William Golding"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.Score, 3.0869288, typeof(float?)),
                                new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:RVS:2015:1115"),
                                new DocumentField(SearchIndex.SourceId, 3911, typeof(int?))
                            }
                        }
                    }
                }
            });
            _mockEcliPrimaryDocumentFinder.Setup(x => x.Find(It.IsAny<ICollection<string>>())).Returns(new List<GroupMetadata>
            {
                new GroupMetadata
                {
                    GroupKey = "ECLI#ECLI:NL:RVS:2015:1115",
                    PrimaryDocumentId = "5643456",
                    Title = "ECLI:NL:RVS:2015:1115 - Gerechtshof Arnhem-Leeuwarden - 3-12-2013 - Hoger beroep - Bestuursrecht; Belastingrecht",
                    Subtitle = "Omzetbelasting. Horecagelegenheid. Tijdigheid naheffingsaanslag. Ondeugdelijke administratie. Omkering en verzwaring bewijslast. Vergrijpboete."
                }
            });

            //Act
            var actual = _target.Parse(solrDocuments) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(ResultDocumentType.Group, actual[0].ResultDocumentType);
            Assert.AreEqual("ECLI:NL:RVS:2015:1115 - Gerechtshof Arnhem-Leeuwarden - 3-12-2013 - Hoger beroep - Bestuursrecht; Belastingrecht", actual[0].DisplayTitle);
            Assert.IsNotNull(actual[0].GroupInformation);
            Assert.AreEqual(2, actual[0].GroupInformation.Count);
            Assert.AreEqual(DocumentGroupType.Ecli, actual[0].GroupInformation.GroupType);
            Assert.AreEqual("ECLI#ECLI:NL:RVS:2015:1115", actual[0].GroupInformation.GroupValue);
            Assert.AreEqual("5643456", actual[0].GroupInformation.PrimaryDocumentId);
            Assert.AreEqual("Search2_FC:ECLI#ECLI\\:NL\\:RVS\\:2015\\:1115", actual[0].GroupInformation.Filter);
            Assert.AreEqual(2, actual[0].GroupInformation.GroupItems.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseTestForHundredPercentageRelevance()
        {
            //Arrange 
            _target.IncludeSearchTypeInUrl = true;
            _target.SearchType = "basic search";
            _target.TopResults.Clear();
            _target.TopResults.Add(new BusinessLayer.Search.Data.TopResult("SearchNumber:ECLI:NL:RBGEL:2016:3037"));

            //Act
            var actual = _target.Parse(SolrDocumentsForRelevanceProfile) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
            Assert.AreEqual(47, actual[0].TextQueryWeight);
            Assert.AreEqual(11, actual[0].DateBoostWeight);
            Assert.AreEqual(42, actual[0].BibliometricBoostWeight);
            Assert.AreEqual(70, actual[1].TextQueryWeight);
            Assert.AreEqual(10, actual[1].DateBoostWeight);
            Assert.AreEqual(20, actual[1].BibliometricBoostWeight);
            Assert.AreEqual(41, actual[2].TextQueryWeight);
            Assert.AreEqual(12, actual[2].DateBoostWeight);
            Assert.AreEqual(47, actual[2].BibliometricBoostWeight);
        }

        /// <summary>
        /// Scenario: This test method is parsing the source and catalog search type.
        /// Expectation: Expected result should not be null and resulted document type should be of source type.
        ///</summary>
        [TestMethod]
        public void ParseSourceAndCatalogTest()
        {
            //Arrange 
            _target.SearchType = SearchType.SourceAndCatalog;

            //Act
            var actual = _target.Parse(SolrSourceAndCatalog) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("source-1", actual[0].Id);
            Assert.AreEqual(ResultDocumentType.Source, actual[0].ResultDocumentType);
        }

        /// <summary>
        /// Scenario: This test method is parsing the source and catalog search type.
        /// Expectation: Expected result should not be null and resulted document type should be of source type.
        ///</summary>
        [TestMethod]
        public void ParseSourceAndCatalogDocumentTest()
        {
            //Arrange 
            _target.SearchType = SearchType.SourceAndCatalog;

            //Act
            var actual = _target.Parse(SolrSourceAndCatalogDocument) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("8730045", actual[0].Id);
            Assert.AreEqual(ResultDocumentType.Catalog, actual[0].ResultDocumentType);
        }

        /// <summary>
        /// Scenario: This test method is parsing the catalog document.
        /// Expectation: Expected result should not be null and resulted document type should be of catalog type.
        ///</summary>
        [TestMethod]
        public void ParseCatalogDocumentTest()
        {
            //Arrange 
            _target.SearchType = SearchType.SourceAndCatalog;

            //Act
            var actual = _target.Parse(SolrCatalog) as List<Model.BusinessModel.SearchV2.Document>;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("8730045", actual[0].Id);
            Assert.AreEqual(ResultDocumentType.Catalog, actual[0].ResultDocumentType);
        }


        #endregion

        #region TestData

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
                    new DocumentField(SearchIndex.Id, "14340721"),
                    new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "Diversen"),
                    new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                    new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                    new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                    new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                    new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Score, 70.0869288, typeof (float?)),
                    new DocumentField(SearchIndex.TopResult, true, typeof (bool?)),
                    new DocumentField(SearchIndex.Topic, new[]{"Subsidies, uitkeringen en toeslagen"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13651982"),
                    new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "SDU"),
                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                    new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                    new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                    new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                    new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                    new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.TextQueryWeightFunction, 17.49126F, typeof(float?)),
                    new DocumentField(SearchIndex.DateBoostFunction, 8.668525F, typeof(float?)),
                    new DocumentField(SearchIndex.BibliometricBoostFunction, 10F, typeof(float?)),
                    new DocumentField(SearchIndex.Score, 62.80088F, typeof (float?)),
                    new DocumentField(SearchIndex.Topic, new[]{"Overheid, bestuur en koninkrijk"})
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13745137"),
                    new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Wet- en regelgeving"}),
                    new DocumentField(SearchIndex.Publisher, "Diversen"),
                    new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                    new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                    new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                    new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "Grondwet"),
                    new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Score, 15.255177, typeof (float?)),
                    new DocumentField(SearchIndex.Topic, new[]{"Gezondheid en zorg"})
                }
            }
        };

        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <value>
        /// The solr documents. 
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForRelevanceProfile => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13651982"),
                    new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "SDU"),
                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                    new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                    new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                    new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                    new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                    new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.TextQueryWeightFunction, 21.86833F, typeof(float?)),
                    new DocumentField(SearchIndex.DateBoostFunction, 5.23405552F, typeof(float?)),
                    new DocumentField(SearchIndex.BibliometricBoostFunction, 19.9644566F, typeof(float?)),
                    new DocumentField(SearchIndex.Score, 62.80088F, typeof (float?))
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13651982"),
                    new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "SDU"),
                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                    new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                    new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                    new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                    new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                    new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.TextQueryWeightFunction, 35F, typeof(float?)),
                    new DocumentField(SearchIndex.DateBoostFunction, 5.088495F, typeof(float?)),
                    new DocumentField(SearchIndex.BibliometricBoostFunction, 10F, typeof(float?)),
                    new DocumentField(SearchIndex.Score, 62.80088F, typeof (float?))
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13651982"),
                    new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "SDU"),
                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                    new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                    new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                    new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                    new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                    new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.TextQueryWeightFunction, 17.491106F, typeof(float?)),
                    new DocumentField(SearchIndex.DateBoostFunction, 5.30013657F, typeof(float?)),
                    new DocumentField(SearchIndex.BibliometricBoostFunction, 19.953083F, typeof(float?)),
                    new DocumentField(SearchIndex.Score, 62.80088F, typeof (float?))
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13651982"),
                    new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "SDU"),
                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                    new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                    new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                    new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                    new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                    new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.TextQueryWeightFunction, 35F, typeof(float?)),
                    new DocumentField(SearchIndex.DateBoostFunction, 0F, typeof(float?)),
                    new DocumentField(SearchIndex.BibliometricBoostFunction, 20.70684F, typeof(float?)),
                    new DocumentField(SearchIndex.Score, 78.71646F, typeof (float?))
                }
            }
        };

        /// <summary>
        /// Gets the solr documents for dossier.
        /// </summary>
        /// <value>
        /// The solr documents for dossier.
        /// </value>
        private static ICollection<SolrDocument> SolrDocumentsForDossier => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "14340721"),
                    new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "Diversen"),
                    new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                    new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                    new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                    new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                    new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                    new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?)),
                    new DocumentField(SearchIndex.TopResult, true, typeof (bool?))
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13651982"),
                    new DocumentField(SearchIndex.Url, "/documents/13651982"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility, new[] {ResultDocumentType.Source}),
                    new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                    new DocumentField(SearchIndex.Publisher, "SDU"),
                    new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                    new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                    new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                    new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                    new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                    new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                    new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                    new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                    new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                    new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?))
                }
            },
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "13745137"),
                    new DocumentField(SearchIndex.Url, "https://localhost/LIWeb/Permalink.aspx?dnid=fbae7e4c-637b-45bc-8415-83400e0b9504"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility,  new[] {DocumentVisibility.DossierNote}),
                    new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                    new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                    new DocumentField(SearchIndex.TitleText, "Dossier Note 1")
                }
            }
        };

        /// <summary>
        /// Gets the solr document for special feature.
        /// </summary>
        /// <value>
        /// The solr document for special feature.
        /// </value>
        private static List<SolrDocument> SolrDocumentsForSpecialFeature
        {
            get
            {
                var solrDocuments = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10001"),
                            new DocumentField(SearchIndex.SpecialFeatures, new[]
                            {
                                "LAW_REFERENCE|SearchNumbers"
                            }),
                            new DocumentField(SearchIndex.SearchNumbers, new[] {"2015/127228"})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10003"),
                            new DocumentField(SearchIndex.SpecialFeatures, new[]
                            {
                                "LAW_REFERENCE|SearchNumbers"
                            }),
                            new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0041876/C36625233"})
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "10004"),
                            new DocumentField(SearchIndex.SearchNumbers, new[] {"BWBR0041877/C36625234"})
                        }
                    }
                };
                return solrDocuments;
            }
        }

        /// <summary>
        /// Gets the solr source and catalog.
        /// </summary>
        /// <value>
        /// The solr source and catalog.
        /// </value>
        private static ICollection<SolrDocument> SolrSourceAndCatalog => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "source-1"),
                    new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/documents/digibieb/Uitgever_BoomDenHaag_QA/9789462126664/9789462126664.pdf"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility,  new[] {DocumentVisibility.Source}),
                    new DocumentField(SearchIndex.TitleText, "Juridische Verkenning van het Recht op Voorzieningen en Verblijf voor Oudere Ongedocumenteerden - druk: 1 - 2022"),
                    new DocumentField(SearchIndex.SourceId, 1),
                    new DocumentField(SearchIndex.Source, new[] {"NJ"})
                }
            }
        };

        /// <summary>
        /// Gets the solr source and catalog.
        /// </summary>
        /// <value>
        /// The solr source and catalog.
        /// </value>
        private static ICollection<SolrDocument> SolrSourceAndCatalogDocument => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "8730045"),
                    new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/documents/digibieb/Uitgever_BoomDenHaag_QA/9789462126664/9789462126664.pdf"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility,  new[] {DocumentVisibility.Catalog}),
                    new DocumentField(SearchIndex.TitleText, "Juridische Verkenning van het Recht op Voorzieningen en Verblijf voor Oudere Ongedocumenteerden - druk: 1 - 2022"),
                }
            }
        };

        /// <summary>
        /// Gets the solr catalog.
        /// </summary>
        /// <value>
        /// The solr catalog.
        /// </value>
        private static ICollection<SolrDocument> SolrCatalog => new List<SolrDocument>
        {
            new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Id, "8730045"),
                    new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/documents/digibieb/Uitgever_BoomDenHaag_QA/9789462126664/9789462126664.pdf"),
                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                    new DocumentField(SearchIndex.DocumentVisibility,  new[] {DocumentVisibility.Catalog}),
                    new DocumentField(SearchIndex.TitleText, "Juridische Verkenning van het Recht op Voorzieningen en Verblijf voor Oudere Ongedocumenteerden - druk: 1 - 2022"),
                }
            }
        };

        #endregion
    }
}
