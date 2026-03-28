using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Navigation
{
    /// <summary>
    /// Navigation selection parser test class
    /// </summary>
    [TestClass]
    public class NavigationSelectionParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INavigationSelectionParser _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock collection filter provider
        /// </summary>
        private Mock<ICollectionFilterProvider> _mockCollectionFilterProvider;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCollectionFilterProvider = new Mock<ICollectionFilterProvider>();
            _target = new NavigationSelectionParser("LI", _mockAppUserRepository.Object, _mockCollectionFilterProvider.Object)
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
        /// Scenario: Test method for "Parse".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseTest()
        {
            //Arrange
            _target.UserId = 11109;
            _target.CalculateBreadcrumb = true;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Parse();

            //Assert
            Assert.AreEqual(0, _target.Filters.Count);
            Assert.AreEqual(0, _target.Breadcrumbs.Count);
            Assert.AreEqual(0, _target.HierarchicalFacets.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithFilterTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Source_HF:0|500_Naslagwerken$$0|600_Boeken@@Publisher:Diversen$$Kluwer",
                "-Source_HF:1|500_Naslagwerken|250_Asser Serie",
                "Source_FC:1|500_Naslagwerken|250_Asser Procesrecht",
                "SOURCE_COLLECTION:123$$456",
                "SOURCE_COLLECTION:789@@Source_HF:0|500_Naslagwerken$$0|550_Boeken"
            });
            _target.UserId = 11109;
            _target.CalculateBreadcrumb = true;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockCollectionFilterProvider.Setup(x => x.GenerateNavigationFilter(It.IsAny<List<long>>())).Returns(new SolrMultipleValueFieldQuery(SearchIndex.Id, new List<string> { "abc", "pqr" }));

            //Act
            _target.Parse();

            //Assert
            Assert.AreEqual(5, _target.Filters.Count);
            Assert.AreEqual(5, _target.Breadcrumbs.Count);
            Assert.AreEqual(1, _target.HierarchicalFacets.Count);
            Assert.AreEqual("Naslagwerken, Boeken, Diversen, Kluwer", _target.Breadcrumbs[1].Text);
            Assert.AreEqual(false, _target.Breadcrumbs[1].IsNegative);
            Assert.AreEqual("Asser Serie", _target.Breadcrumbs[2].Text);
            Assert.AreEqual(true, _target.Breadcrumbs[2].IsNegative);
            Assert.AreEqual("Asser Procesrecht", _target.Breadcrumbs[3].Text);
            Assert.AreEqual(false, _target.Breadcrumbs[3].IsNegative);
            Assert.IsNotNull(_target.FilteredCollectionId);
            Assert.AreEqual(3, _target.FilteredCollectionId.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with search page filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithSearchPageFilterTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak$$1|015_Europa|000_Internationaal",
                "Source_HF:0|500_Naslagwerken",
                "Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Prejudiciële spoedprocedure (PPU)",
                "IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad"
            });
            _target.UserId = 11109;
            _target.AutoClickNavigations.Clear();
            _target.AutoClickNavigations.AddRange(new List<string>
            {
                "Source_HF:1|500_Naslagwerken|250_Aansprakelijkheid"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Parse();

            //Assert
            Assert.AreEqual(4, _target.Filters.Count);
            Assert.AreEqual(0, _target.Breadcrumbs.Count);
            Assert.AreEqual(3, _target.HierarchicalFacets.Count);
            Assert.AreEqual(1, _target.HierarchicalFacets.FirstOrDefault(x => string.Equals(x.Field, SearchIndex.JurisdictionHf, StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(1, _target.HierarchicalFacets.FirstOrDefault(x => string.Equals(x.Field, SearchIndex.SourceHf, StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual("2|010_Nederland|010_Rechtspraak|250_Prejudiciële spoedprocedure (PPU)", _target.HierarchicalFacets.FirstOrDefault(x => string.Equals(x.Field, SearchIndex.JurisdictionHf, StringComparison.Ordinal))?.Values?.FirstOrDefault());
            Assert.AreEqual("1|500_Naslagwerken|250_Aansprakelijkheid", _target.HierarchicalFacets.FirstOrDefault(x => string.Equals(x.Field, SearchIndex.SourceHf, StringComparison.Ordinal))?.Values?.FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with invalid filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseInvalidFilterTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "ABddsf:5464",
                "ID:45589222",
                "CustomFilters:2"
            });
            _target.UserId = 11109;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Parse();

            //Assert
            Assert.AreEqual(2, _target.Filters.Count);
            Assert.AreEqual(0, _target.Breadcrumbs.Count);
            Assert.AreEqual(0, _target.HierarchicalFacets.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with complex filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithComplexFilterTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "/*2010*/DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z] OR DateEnactment:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]",
                "Source:AB OR ID:9987544",
                "/*Tag 1, Tag2*/Tags:201,202"
            });
            _target.UserId = 11109;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Parse();

            //Assert
            Assert.AreEqual(2, _target.Filters.Count);
            Assert.AreEqual(0, _target.Breadcrumbs.Count);
            Assert.AreEqual(0, _target.HierarchicalFacets.Count);
            Assert.AreEqual(0, _target.FilteredCollectionId.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method to validate single selection scenario.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseToValidateSingleSelectionScenarioTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak",
                "LawArea:Algemeen$$Arbeids/Sociaal Recht (o.m. BW 7.10)$$Bank- en effectenrecht",
                "Annotated:/*Geannoteerd*/True$$/*Niet geannoteerd*/False",
                "Annotated:/*Geannoteerd*/True",
                "LawArea:Algemeen",
                "PublicationYearGroup:2010-heden"
            });
            _target.UserId = 11109;
            _target.AutoClickNavigations.Clear();
            _target.AutoClickNavigations.AddRange(new List<string>
            {
                "Source_HF:1|500_Naslagwerken|250_Aansprakelijkheid"
            });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Parse();

            //Assert
            Assert.AreEqual(6, _target.Filters.Count);
            Assert.AreEqual(0, _target.Breadcrumbs.Count);
            Assert.AreEqual(2, _target.HierarchicalFacets.Count);
            Assert.AreEqual(5, _target.SingleSelectionFields.Count);
        }

        /// <summary>
        /// Scenario: Test "Parse" method to parse negative filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseNegativeFilterTest()
        {
            //Arrange
            _target.Navigations.Clear();
            _target.Navigations.AddRange(new List<string>
            {
                "-Jurisdiction_HF:1|010_Nederland|010_Rechtspraak",
                "-LawArea:Algemeen$$Arbeids/Sociaal Recht (o.m. BW 7.10)$$Bank- en effectenrecht",
                "-Annotated:/*Geannoteerd*/True",
                "-PublicationYearGroup:2010-heden"
            });
            _target.UserId = 11109;
            _target.AutoClickNavigations.Clear();
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.Parse();

            //Assert
            Assert.AreEqual(4, _target.Filters.Count);
            Assert.AreEqual(1, _target.HierarchicalFacets.Count);
            Assert.AreEqual(0, _target.SingleSelectionFields.Count);
        }

        #endregion
    }
}
