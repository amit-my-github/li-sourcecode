using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Search Info Xml Generator Test Class
    /// </summary>
    [TestClass]
    public class SearchInfoXmlGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SearchInfoXmlGenerator _target;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>

        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SearchInfoXmlGenerator();
        }
        
        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of basic search. 
        /// Expectation: Expected xml search info for basic search should be same.
        /// </summary>
        [TestMethod]
        public void GenerateXmlForBasicSearchTest()
        {
            //Arrange 
            var expected = "<all><searchtext><![CDATA[NJ 2015,4]]></searchtext><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy><BreadCrumb><![CDATA[Alle resultaten > 2010-heden > Nederland/Rechtspraak]]></BreadCrumb></all>";
            _target.SearchText = "NJ 2015,4";
            _target.SortBy = TextSearchSortOrder.RelevanceDesc;
            _target.Breadcrumb = "Alle resultaten > 2010-heden > Nederland/Rechtspraak";

            //Act
            var actual = _target.Generate(SearchType.Basic);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of basic search. 
        /// Expectation: Expected xml search info for SourceAndCatalog should be same.
        /// </summary>
        [TestMethod]
        public void GenerateXmlForSourceAndCatalogTest()
        {
            //Arrange 
            var expected = "<all><SearchText><![CDATA[NJ 2015,4]]></SearchText><SortBy><![CDATA[PUBLICATIONDATE]]></SortBy><BreadCrumb><![CDATA[Alle resultaten > 2010-heden > Nederland/Rechtspraak]]></BreadCrumb></all>";
            _target.SearchText = "NJ 2015,4";
            _target.SortBy = SourceSortOrder.PublicationDate;
            _target.Breadcrumb = "Alle resultaten > 2010-heden > Nederland/Rechtspraak";

            //Act
            var actual = _target.Generate(SearchType.SourceAndCatalog);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of dossier. 
        /// Expectation: Expected xml search info string for dossier search should be same. 
        /// </summary>
        [TestMethod]
        public void GenerateXmlForDossierTest()
        {
            //Arrange 
            var expected = "<all><SearchText><![CDATA[Lokale bekendmakingen - Dordrecht - 2-4-2019]]></SearchText><DossierID>6339</DossierID><ClickedTagIDs><![CDATA[180]]></ClickedTagIDs><ExcludedTagIDs><![CDATA[91]]></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > test1606 > zoekterm:Lokale bekendmakingen - Dordrecht - 2-4-2019 > tag1 > -tag2 > Overheidspublicaties]]></BreadCrumb><SubDossierId>11</SubDossierId></all>";
            _target.SearchText = "Lokale bekendmakingen - Dordrecht - 2-4-2019";
            _target.SortBy = TextSearchSortOrder.RelevanceDesc;
            _target.Breadcrumb = "Alle dossiers > test1606 > zoekterm:Lokale bekendmakingen - Dordrecht - 2-4-2019 > tag1 > -tag2 > Overheidspublicaties";
            _target.DossierId = 6339;
            _target.IncludedTags = "180";
            _target.ExcludedTags = "91";
            _target.SubDossierId = 11;


            //Act
            var actual = _target.Generate(SearchType.Dossier);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of ParliamentHistory search.
        /// Expectation: Expected xml search info string for Parliament history search should be same. 
        /// </summary>
        [TestMethod]
        public void GenerateXmlForParliamentHistoryTest()
        {
            //Arrange 
            var expected = "<all><SearchText><![CDATA[reactie]]></SearchText><PHSearch><![CDATA[26643, nr. 627 - Kamerstukken - Bijlage - Tweede Kamer - 6-9-2019]]></PHSearch><DocID><![CDATA[18913954]]></DocID><SpecialFeatureName><![CDATA[xyz]]></SpecialFeatureName><BreadCrumb><![CDATA[Alle resultaten > Kamerstukken]]></BreadCrumb></all>";
            _target.SearchText = "reactie";
            _target.Breadcrumb = "Alle resultaten > Kamerstukken";
            _target.DocumentId = "18913954";
            _target.ParliamentHistorySearch = "26643, nr. 627 - Kamerstukken - Bijlage - Tweede Kamer - 6-9-2019";
            _target.SpecialFeatureName = "xyz";
            //Act
            var actual = _target.Generate(SearchType.ParliamentHistory);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of source DocumentBrowserWithBron search.
        /// Expectation: Expected xml search info string for source (DocumentBrowserWithBron)  should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bwb")]
        [TestMethod]
        public void GenerateXmlForSourceTest()
        {
            //Arrange 
            var expected = "<all><PBSelectedNodes><![CDATA[3816,3817,3295,3880,4010,1197,3458,2735,1404]]></PBSelectedNodes><PBBron><![CDATA[ñAccountantñAccountantAdviseurñActualiteiten BouwrechtñAJñAir and Space LawñAlgemene voorwaardenñAM MagazineñAntwoordenboek PensioenenñAR Updatesñ]]></PBBron><BreadCrumb><![CDATA[Alle resultaten > Nieuwsbrieven]]></BreadCrumb></all>";
            _target.PublicationTitleIds = "3816,3817,3295,3880,4010,1197,3458,2735,1404";
            _target.DisplayCode = "ñAccountantñAccountantAdviseurñActualiteiten BouwrechtñAJñAir and Space LawñAlgemene voorwaardenñAM MagazineñAntwoordenboek PensioenenñAR Updatesñ";
            _target.Breadcrumb = "Alle resultaten > Nieuwsbrieven";

            //Act
            var actual = _target.Generate(SearchType.DocumentBrowserWithBron);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of Comprehensive search
        /// Expectation: Expected xml search info string for comprehensive search should be same.
        /// </summary>
        [TestMethod]
        public void GenerateXmlForComprehensiveSearchTest()
        {
            //Arrange 
            var expected = "<all><ComprehensiveSearch><searchtext><![CDATA[HR AB]]></searchtext><BreadCrumb><![CDATA[Alle resultaten > Instantie: Hoge Raad > Bron: AB]]></BreadCrumb><SortBy><![CDATA[PUBLICATION_DATE_DESC]]></SortBy></ComprehensiveSearch></all>";
            _target.SearchText = "HR AB";
            _target.Breadcrumb = "Alle resultaten > Instantie: Hoge Raad > Bron: AB";
            _target.SortBy = TextSearchSortOrder.PublicationDateDesc;

            //Act
            var actual = _target.Generate(SearchType.Comprehensive);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of Comprehensive search
        /// Expectation: Expected xml search info string for comprehensive search should be same.
        /// </summary>
        [TestMethod]
        public void GenerateXmlForComprehensiveSearchWithBooleanWildcardTest()
        {
            //Arrange 
            var expected = "<all><ComprehensiveSearch><searchtext><![CDATA[kabel fiets*]]></searchtext><IsBooleanWildCard>True</IsBooleanWildCard><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy></ComprehensiveSearch></all>";
            _target.SearchText = "kabel fiets*";
            _target.SortBy = TextSearchSortOrder.RelevanceDesc;
            _target.IsBooleanWildcard = true;

            //Act
            var actual = _target.Generate(SearchType.Comprehensive);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of Comprehensive search with breadcrumb
        /// Expectation: Expected xml search info string for comprehensive search with breadcrumb should be same 
        /// </summary>
        [TestMethod]
        public void GenerateXmlComprehensiveSearchBreadcrumbTest()
        {
            //Arrange 
            var expected = "<all><ComprehensiveSearch><searchtext><![CDATA[Fiscaal]]></searchtext><IsExtended>False</IsExtended><SortBy><![CDATA[RELEVANCE_DESC]]></SortBy><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF:1|011_Lokaal|000_Officiële publicaties\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
            _target.SearchText = "Fiscaal";
            _target.IsExtended = false;
            _target.SortBy = TextSearchSortOrder.RelevanceDesc;
            _target.ComprehensiveSearchBreadcrumb = "[{\"Filters\":[\"Jurisdiction_HF:1|011_Lokaal|000_Officiële publicaties\"]}]";

            //Act
            var actual = _target.Generate(SearchType.Comprehensive);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying xml node creation of Comprehensive search with publication date
        /// Expectation: Expected xml search info string for comprehensive search with publication date should be same 
        /// </summary>
        [TestMethod]
        public void GenerateXmlComprehensiveSearchPublicationDateTest()
        {
            //Arrange 
            var expected = "<all><ComprehensiveSearch><DatumPublicatie><![CDATA[PublicationDate]]></DatumPublicatie><CSFromDate>03-05-2012</CSFromDate><CSToDate>25-05-2017</CSToDate><Nottext><![CDATA[fiets]]></Nottext><TitleText><![CDATA[fiets]]></TitleText><CSAuthorText><![CDATA[tin]]></CSAuthorText><IsExtended>False</IsExtended><CSToDateChecked>1</CSToDateChecked></ComprehensiveSearch></all>";
            _target.PublicationDate = "PublicationDate";
            _target.ComprehensiveSearchFromDate = new DateTime(2012, 05, 03);
            _target.ComprehensiveSearchToDate = new DateTime(2017, 05, 25);
            _target.NotSearchText = "fiets";
            _target.ComprehensiveSearchTitleText = "fiets";
            _target.ComprehensiveSearchAuthorText = "tin";
            _target.IsExtended = false;
            _target.ComprehensiveSearchToDateChecked = 1;

            //Act
            var actual = _target.Generate(SearchType.Comprehensive);

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Xml node should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying public properties reset to default value.
        /// Expectation: Expected result should be same 
        /// </summary>
        [TestMethod]
        public void ResetTest()
        {
            //Act
            _target.Reset();

            //Assert 
            Assert.IsNull(_target.DossierId);
            Assert.IsNull(_target.SubDossierId);
        }

        #endregion
    }
}