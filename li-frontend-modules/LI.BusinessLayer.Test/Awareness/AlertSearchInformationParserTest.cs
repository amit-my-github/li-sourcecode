using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert search information parser test class
    /// </summary>
    [TestClass]
    public class AlertSearchInformationParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertSearchInformationParser _target;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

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
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _target = new AlertSearchInformationParser(SubSiteCode.LegalIntelligence, _mockDossierRepository.Object, _mockPublicationTitlesRepository.Object)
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
        /// Scenario: Test parse method for comprehensive search.
        /// Expectation: Result should not be null and contains comprehensive search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForComprehensiveSearchTest()
        {
            //Arrange
            const string searchInformation = "<all><ComprehensiveSearch><searchtext><![CDATA[recht]]></searchtext><DatumPublicatie>EnactmentDate</DatumPublicatie><CSFromDate>03-05-2017</CSFromDate><CSToDate>11-08-2017</CSToDate><Nottext><![CDATA[test]]></Nottext><TitleText><![CDATA[test]]></TitleText><CSAuthorText><![CDATA[TestAuthor]]></CSAuthorText><IsExtended>True</IsExtended><SortBy>score</SortBy><CSToDateChecked>1</CSToDateChecked><CSBreadcrumb><![CDATA[[{\"Filters\":[\"Jurisdiction_HF: 1 | 010_Nederland | 010_Rechtspraak\"]}]]]></CSBreadcrumb></ComprehensiveSearch></all>";
            const string searchType = SearchType.Comprehensive;

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.SearchFor));
            Assert.AreEqual("recht", actual[AlertSearchInformation.SearchFor].ElementAt(0));
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Criteria));
            Assert.AreEqual("Search has been done with comprehensive search", actual[AlertSearchInformation.Criteria].ElementAt(0));
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.SearchInTitles));
            Assert.AreEqual("test", actual[AlertSearchInformation.SearchInTitles].ElementAt(0));
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.WithoutWords));
            Assert.AreEqual("test", actual[AlertSearchInformation.WithoutWords].ElementAt(0));
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Author));
            Assert.AreEqual("TestAuthor", actual[AlertSearchInformation.Author].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test parse method for current content search.
        /// Expectation: Result should not be null and contains current content search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForCurrentContentSearchTest()
        {
            //Arrange
            const string searchInformation = "<all><PublicationId>1,4,5</PublicationId><SelectedCC>NJ - Nederlandse Jurisprudentie (2007/09)|FED Fiscaal Weekblad|NJF - NJ Feitenrechtspraak (2007/09)</SelectedCC><IsExtended>False</IsExtended><IsFPChanged>False</IsFPChanged><SortBy>pubdatedesc</SortBy></all>";
            const string searchType = SearchType.CurrentContent;
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationNames(It.IsAny<ICollection<int>>())).Returns(new List<string> { "Ned. Jurisprudentie", "FED Fiscaal Weekblad", "NJ Feitenrechtspraak" });

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Sources));
            Assert.AreEqual("Ned. Jurisprudentie", actual[AlertSearchInformation.Sources].ElementAt(0));
            Assert.IsTrue(actual[AlertSearchInformation.Sources].Count == 3);
        }

        /// <summary>
        /// Scenario: Test parse method for basic search.
        /// Expectation: Result should not be null and contains basic search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForBasicSearchTest()
        {
            //Arrange
            const string searchInformation = "<all><searchtext>recht</searchtext><IsExtended>False</IsExtended><SortBy>rank</SortBy></all>";
            const string searchType = SearchType.Basic;

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.SearchFor));
            Assert.AreEqual("recht", actual[AlertSearchInformation.SearchFor].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test parse method for basic search with sources.
        /// Expectation: Result should not be null and contains basic search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForBasicSearchWithSourcesTest()
        {
            //Arrange
            const string searchInformation = "<all><searchtext><![CDATA[recht]]></searchtext><IsExtended>False</IsExtended><SortBy>score</SortBy></all>";
            const string searchType = SearchType.Basic;

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.SearchFor));
            Assert.AreEqual("recht", actual[AlertSearchInformation.SearchFor].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test parse method for dossier search.
        /// Expectation: Result should not be null and contains dossier search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForDossierSearchTest()
        {
            //Arrange
            const string searchInformation = "<all><SearchText></SearchText><DossierID>1</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Test]]></BreadCrumb></all>";
            const string searchType = SearchType.Dossier;
            _mockDossierRepository.Setup(x => x.GetDossierName(It.IsAny<long>())).Returns("Test");

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Dossier));
            Assert.AreEqual("Test", actual[AlertSearchInformation.Dossier].ElementAt(0));
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Filters));
            Assert.AreEqual("Alle dossiers > Test", actual[AlertSearchInformation.Filters].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test parse method for dossier search when dossier not found.
        /// Expectation: Result should not be null and not contains dossier information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForDossierSearchForNotFoundTest()
        {
            //Arrange
            const string searchInformation = "<all><SearchText></SearchText><DossierID>1</DossierID><ClickedTagIDs></ClickedTagIDs><ExcludedTagIDs></ExcludedTagIDs><BreadCrumb><![CDATA[Alle dossiers > Test]]></BreadCrumb><SubDossierId>47705</SubDossierId></all>";
            const string searchType = SearchType.Dossier;
            _mockDossierRepository.Setup(x => x.GetDossierName(It.IsAny<long>())).Returns(string.Empty);

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test parse method for parliament history search with special feature.
        /// Expectation: Result should not be null and contains current content search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForParliamentHistorySearchWithSpecialFeatureTest()
        {
            //Arrange
            const string searchInformation = "<all><SearchText></SearchText><PHSearch><![CDATA[Auteurswet]]></PHSearch><DocID>20674215</DocID><SpecialFeatureName>LAW_HISTORY</SpecialFeatureName><BreadCrumb><![CDATA[Alle resultaten > Geschiedenis]]></BreadCrumb></all>";
            const string searchType = SearchType.ParliamentHistory;

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.SearchFor));
            Assert.AreEqual("Auteurswet", actual[AlertSearchInformation.SearchFor].ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test parse method for source search.
        /// Expectation: Result should not be null and contains source search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForSourceSearchTest()
        {
            //Arrange
            const string searchInformation = "<all><PBSelectedNodes><![CDATA[1,110]]></PBSelectedNodes><PBBron><![CDATA[ñRecht.nlñAsser Serieñ]]></PBBron></all>";
            const string searchType = SearchType.DocumentBrowserWithBron;
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationNames(It.IsAny<ICollection<int>>())).Returns(TestData.PublicationTitleNames);

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Sources));
            Assert.AreEqual("Asser (ad) Algemeen deel*", actual[AlertSearchInformation.Sources].ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test parse method for source search for ids with space.
        /// Expectation: Result should not be null and contains source search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForSourceSearchForIdsWithSpaceTest()
        {
            //Arrange
            const string searchInformation = "<all><PBSelectedNodes><![CDATA[ 1, 2, 3 , ]]></PBSelectedNodes><PBBron><![CDATA[ñRecht.nlñAsser Serieñ]]></PBBron></all>";
            const string searchType = SearchType.DocumentBrowserWithBron;
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationNames(It.IsAny<ICollection<int>>())).Returns(TestData.PublicationTitleNames);

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Sources));
            Assert.AreEqual("Asser (ad) Algemeen deel*", actual[AlertSearchInformation.Sources].ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test parse method for source search for group ids.
        /// Expectation: Result should not be null and contains source search information.
        /// </summary>
        [TestMethod]
        public void SearchInformationParsingForSourceSearchForGroupIdsTest()
        {
            //Arrange
            const string searchInformation = "<all><PBSelectedNodes><![CDATA[,47|28_102,10|279,10|101,1, ]]></PBSelectedNodes><PBBron><![CDATA[ñRecht.nlñAsser Serieñ]]></PBBron></all>";
            const string searchType = SearchType.DocumentBrowserWithBron;
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationNames(It.IsAny<ICollection<int>>())).Returns(TestData.PublicationTitleNames);

            //Act
            var actual = _target.Parse(searchInformation, searchType);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.ContainsKey(AlertSearchInformation.Sources));
            Assert.AreEqual("Asser (ad) Algemeen deel*", actual[AlertSearchInformation.Sources].ElementAt(1));
        }

        #endregion

    }
}