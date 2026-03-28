using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Navigation
{
    /// <summary>
    /// Navigation utility test class
    /// </summary>
    [TestClass]
    public class NavigationUtilityTest : TestBase
    {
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
        /// Scenario: Test method for "EscapeFieldValueSeparator".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void EscapeFieldValueSeparatorTest()
        {
            //Arrange
            const string value = "1|200_Tijdschriften:Test|250_AA:Test";
            const string expected = "1|200_Tijdschriften\\:Test|250_AA\\:Test";

            //Act
            var actual = NavigationUtility.EscapeFieldValueSeparator(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "EscapeFieldValueSeparator" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void EscapeFieldValueSeparatorWithNullTest()
        {
            //Arrange
            const string value = null;
            const string expected = null;

            //Act
            var actual = NavigationUtility.EscapeFieldValueSeparator(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "UnescapeFieldValueSeparator".
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void UnescapeFieldValueSeparatorTest()
        {
            //Arrange
            const string value = "1|200_Tijdschriften\\:Test|250_AA\\:Test";
            const string expected = "1|200_Tijdschriften:Test|250_AA:Test";

            //Act
            var actual = NavigationUtility.UnescapeFieldValueSeparator(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "UnescapeFieldValueSeparator" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void UnescapeFieldValueSeparatorWithNullTest()
        {
            //Arrange
            const string value = null;
            const string expected = null;

            //Act
            var actual = NavigationUtility.UnescapeFieldValueSeparator(value);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "ParseNavigation" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void ParseNavigationWithNullTest()
        {
            //Act
            var actual = NavigationUtility.ParseNavigation(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "ParseNavigation".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        [TestMethod]
        public void ParseNavigationTest()
        {
            //Arrange
            var value = new List<string>
                {
                    "Source_HF:2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*$$2|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting",
                    "LawArea:Ruimtelijk Bestuursrecht/Milieurecht/Energierecht$$Vervoer\\:Verkeersrecht (o.m. BW 8)@@Publisher:Diversen$$Kluwer",
                    "Source_HF:1|200_Tijdschriften|250_AA@@Source_HF:1|200_Tijdschriften|250_AB",
                    "",
                    "Publisher:",
                    "-Publisher:Diversen",
                    "xyz:abc"
                };

            //Act
            var actual = NavigationUtility.ParseNavigation(value);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            Assert.AreEqual(true, actual[1].Count(x => string.Equals(x.Field, "Source_HF", StringComparison.Ordinal)) > 0);
            Assert.AreEqual(true, actual[2].Count(x => string.Equals(x.Field, "LawArea", StringComparison.Ordinal)) > 0);
            Assert.AreEqual(true, actual[2].Count(x => string.Equals(x.Field, "Publisher", StringComparison.Ordinal)) > 0);
            Assert.AreEqual(true, actual[3].Count(x => string.Equals(x.Field, "Source_HF", StringComparison.Ordinal)) > 0);
            Assert.AreEqual(true, actual[4].Count(x => string.Equals(x.Field, "Publisher", StringComparison.Ordinal)) > 0);
            Assert.AreEqual(2, actual[1].FirstOrDefault(x => string.Equals(x.Field, "Source_HF", StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(2, actual[2].FirstOrDefault(x => string.Equals(x.Field, "LawArea", StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(2, actual[2].FirstOrDefault(x => string.Equals(x.Field, "Publisher", StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(2, actual[3].FirstOrDefault(x => string.Equals(x.Field, "Source_HF", StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(1, actual[4].FirstOrDefault(x => string.Equals(x.Field, "Publisher", StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(true, actual[4].FirstOrDefault(x => string.Equals(x.Field, "Publisher", StringComparison.Ordinal))?.IsNegative);
            Assert.AreEqual(true, actual[2].FirstOrDefault(x => string.Equals(x.Field, "LawArea", StringComparison.Ordinal))?.Values?.Contains("Vervoer:Verkeersrecht (o.m. BW 8)"));
        }

        /// <summary>
        /// Scenario: Test method for "ParseFilterValue" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void ParseFilterValueWithNullTest()
        {
            //Act
            var actual = NavigationUtility.ParseFilterValue(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "ParseFilterValue".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseFilterValueTest()
        {
            //Arrange
            const string value = "0|500_Naslagwerken";

            //Act
            var actual = NavigationUtility.ParseFilterValue(value);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(0, actual.Level);
            Assert.AreEqual(500, actual.SortingPriority);
            Assert.AreEqual("Naslagwerken", actual.Value);
            Assert.AreEqual(null, actual.ParentValue);
            Assert.AreEqual(0, actual.ParentSortingPriority);
        }

        /// <summary>
        /// Scenario: Test method for "ParseFilterValue" with multi level value.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseFilterValueWithMultilevelValueTest()
        {
            //Arrange
            const string value = "2|300_Nieuwsbrieven|20_SDU Nieuws|250_Nieuws Verzekeringsrecht en aansprakelijkheid";

            //Act
            var actual = NavigationUtility.ParseFilterValue(value);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(2, actual.Level);
            Assert.AreEqual(250, actual.SortingPriority);
            Assert.AreEqual("Nieuws Verzekeringsrecht en aansprakelijkheid", actual.Value);
            Assert.AreEqual("SDU Nieuws", actual.ParentValue);
            Assert.AreEqual(20, actual.ParentSortingPriority);
        }

        /// <summary>
        /// Scenario: Test method for "ParseFilterValue" with boolean search.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseFilterValueWithBooleanSearchTest()
        {
            //Arrange
            const string value = "2|300_Nieuwsbrieven|20_SDU Nieuws|250_Nieuws Verzekeringsrecht en aansprakelijkheid|*";

            //Act
            var actual = NavigationUtility.ParseFilterValue(value);

            //Assert
            Assert.AreNotEqual(null, actual);
            Assert.AreEqual(2, actual.Level);
            Assert.AreEqual(250, actual.SortingPriority);
            Assert.AreEqual("Nieuws Verzekeringsrecht en aansprakelijkheid", actual.Value);
            Assert.AreEqual("SDU Nieuws", actual.ParentValue);
            Assert.AreEqual(20, actual.ParentSortingPriority);
        }

        /// <summary>
        /// Scenario: Test method for "ParseFilterValue" with invalid format.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseFilterValueWithInvalidFormatTest()
        {
            //Arrange
            const string value = "0|Naslagwerken";

            //Act
            var actual = NavigationUtility.ParseFilterValue(value);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsHierarchicalFacet".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsHierarchicalFacetTest()
        {
            //Arrange
            const string value = "Source_HF";

            //Act
            var actual = NavigationUtility.IsHierarchicalFacet(value);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsHierarchicalFacet" non hierarchical field.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void IsHierarchicalFacetForHierarchicalFieldTest()
        {
            //Arrange
            const string value = "Source";

            //Act
            var actual = NavigationUtility.IsHierarchicalFacet(value);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetFilterWithNullTest()
        {
            //Act
            var actual = NavigationUtility.GetFilter(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterTest()
        {
            //Arrange
            var rawFilters = new List<RawFilter>
            {
                CreateFilter(SearchIndex.SourceHf, new List<string>
                {
                    "2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*",
                    "2|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting"
                }, false),
                CreateFilter(SearchIndex.LawArea, new List<string>
                {
                    "Ruimtelijk Bestuursrecht/Milieurecht/Energierecht",
                    "Vervoer:Verkeersrecht (o.m. BW 8)"
                }, false),
                CreateFilter(SearchIndex.Publisher, new List<string>
                {
                    "Diversen"
                }, false),
                CreateFilter(CustomNavigations.PublicationYearGroup, new List<string>
                {
                    "2010-heden",
                    "2000-2009"
                }, false),
                CreateFilter(CustomNavigations.PublicationDateYear, new List<string>
                {
                    "2010"
                }, false),
                CreateFilter(CustomNavigations.SourceCollection, new List<string>
                {
                    "123",
                    "456"
                }, false)
            };
            const string expected = "(Source_HF:(2|500_Naslagwerken|250_Aanbestedingswet\\ 2012,\\ Tekst\\ en\\ Toelichting|* OR \"2|500_Naslagwerken|250_BW\\-2.nl|250_Flex\\-B.V. Tekst & Toelichting\") AND LawArea:(\"Ruimtelijk Bestuursrecht\\/Milieurecht\\/Energierecht\" OR \"Vervoer\\:Verkeersrecht \\(o.m. BW 8\\)\") AND Publisher:(\"Diversen\") AND (DatePublication:[2010-01-01T00:00:00.000Z TO *] OR DatePublication:[2000-01-01T00:00:00.000Z TO 2009-12-31T00:00:00.000Z]) AND DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z])";

            //Act
            var query = NavigationUtility.GetFilter(rawFilters);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFilter" with negative filter.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFilterWithNegativeTest()
        {
            //Arrange
            var rawFilters = new List<RawFilter>
            {
                CreateFilter(SearchIndex.SourceHf, new List<string>
                {
                    "2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*",
                    "2|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting"
                }, true),
                CreateFilter(SearchIndex.LawArea, new List<string>
                {
                    "Ruimtelijk Bestuursrecht/Milieurecht/Energierecht",
                    "Vervoer:Verkeersrecht (o.m. BW 8)"
                }, true),
                CreateFilter(SearchIndex.Publisher, new List<string>
                {
                    "Diversen"
                }, true),
                CreateFilter(CustomNavigations.PublicationYearGroup, new List<string>
                {
                    "2010-heden",
                    "2000-2009"
                }, true),
                CreateFilter(CustomNavigations.PublicationDateYear, new List<string>
                {
                    "2010"
                }, true),
                CreateFilter(CustomNavigations.SourceCollection, new List<string>
                {
                    "123",
                    "456"
                }, false)
            };
            const string expected = "((*:* AND NOT Source_HF:(2|500_Naslagwerken|250_Aanbestedingswet\\ 2012,\\ Tekst\\ en\\ Toelichting|* OR \"2|500_Naslagwerken|250_BW\\-2.nl|250_Flex\\-B.V. Tekst & Toelichting\")) AND (*:* AND NOT LawArea:(\"Ruimtelijk Bestuursrecht\\/Milieurecht\\/Energierecht\" OR \"Vervoer\\:Verkeersrecht \\(o.m. BW 8\\)\")) AND (*:* AND NOT Publisher:(\"Diversen\")) AND ((*:* AND NOT DatePublication:[2010-01-01T00:00:00.000Z TO *]) OR (*:* AND NOT DatePublication:[2000-01-01T00:00:00.000Z TO 2009-12-31T00:00:00.000Z])) AND (*:* AND NOT DatePublication:[2010-01-01T00:00:00.000Z TO 2010-12-31T00:00:00.000Z]))";

            //Act
            var query = NavigationUtility.GetFilter(rawFilters);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumb" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbWithNullTest()
        {
            //Act
            var actual = NavigationUtility.GetBreadcrumb(null, "Intern", "Test Company");

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBreadcrumb".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetBreadcrumbTest()
        {
            //Arrange
            var rawFilters = new List<RawFilter>
            {
                CreateFilter("Source_HF", new List<string>
                {
                    "2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*",
                    "2|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting",
                    "",
                    "0|600_Intern"
                }, false),
                CreateFilter("LawArea", new List<string>
                {
                    "Ruimtelijk Bestuursrecht/Milieurecht/Energierecht",
                    "Vervoer:Verkeersrecht (o.m. BW 8)"
                }, false),
                CreateFilter("Publisher", new List<string>
                {
                    "Diversen"
                }, false),
                CreateFilter("Test", new List<string>
                {
                    ""
                }, false),
                CreateFilter("Source_FC", new List<string>
                {
                    "1|500_Naslagwerken|250_Asser Serie"
                }, false),
                CreateFilter("SOURCE_COLLECTION", new List<string>
                {
                    "123",
                    "456"
                }, false),
                CreateFilter(SearchIndex.Series, new List<string>
                {
                    "Boom Series"
                }, false)
            };
            const string expected = "Aanbestedingswet 2012, Tekst en Toelichting, Flex-B.V. Tekst & Toelichting, Test Company, Ruimtelijk Bestuursrecht/Milieurecht/Energierecht, Vervoer:Verkeersrecht (o.m. BW 8), Diversen, Asser Serie, Boom Series";

            //Act
            var actual = NavigationUtility.GetBreadcrumb(rawFilters, "Intern", "Test Company");

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetLastHierarchicalFacetSelection" with null.
        /// Expectation: Result should be 0.
        ///</summary>
        [TestMethod]
        public void GetLastHierarchicalFacetSelectionWithNullTest()
        {
            //Act
            var actual = NavigationUtility.GetLastHierarchicalFacetSelection(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetLastHierarchicalFacetSelection".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetLastHierarchicalFacetSelectionTest()
        {
            //Arrange
            var rawFilters = new Dictionary<int, ICollection<RawFilter>>
            {
                {
                    0,
                    new List<RawFilter>
                    {
                        CreateFilter("Source_HF", new List<string>
                        {
                            "2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*",
                            "2|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting"
                        }, false),
                        CreateFilter("LawArea", new List<string>
                        {
                            "Ruimtelijk Bestuursrecht/Milieurecht/Energierecht",
                            "Vervoer:Verkeersrecht (o.m. BW 8)"
                        }, false),
                        CreateFilter("Publisher", new List<string>
                        {
                            "Diversen"
                        }, false)
                    }
                },
                {
                    1,
                    new List<RawFilter>
                    {
                        CreateFilter("Source_HF", new List<string>
                        {
                            "3|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting"
                        }, false),
                        CreateFilter("Test_HF", new List<string>
                        {
                            "Ruimtelijk Bestuursrecht/Milieurecht/Energierecht"
                        }, false)
                    }
                }
            };

            //Act
            var actual = NavigationUtility.GetLastHierarchicalFacetSelection(rawFilters);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual(true, actual.Count(x => string.Equals(x.Field, "Source_HF", StringComparison.Ordinal)) > 0);
            Assert.AreEqual(true, actual.Count(x => string.Equals(x.Field, "Test_HF", StringComparison.Ordinal)) > 0);
            Assert.AreEqual(1, actual.FirstOrDefault(x => string.Equals(x.Field, "Source_HF", StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(1, actual.FirstOrDefault(x => string.Equals(x.Field, "Test_HF", StringComparison.Ordinal))?.Values?.Count);
            Assert.AreEqual(true, actual.FirstOrDefault(x => string.Equals(x.Field, "Source_HF", StringComparison.Ordinal))?.Values?.Contains("3|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting"));
        }

        /// <summary>
        /// Scenario: Test method for "GetFacetPrefixes" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetFacetPrefixesWithNullTest()
        {
            //Act
            var actual = NavigationUtility.GetFacetPrefixes(SearchIndex.SourceHf, null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetFacetPrefixes".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GetFacetPrefixesTest()
        {
            //Arrange
            var rawFilters = new List<RawFilter>
            {
                CreateFilter(SearchIndex.SourceHf, new List<string>
                {
                    "1|500_Naslagwerken|Aansprakelijkheid",
                    "1|500_Naslagwerken|250_Asser Serie",
                    "2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*",
                    "Test dummy"
                }, false),
                CreateFilter(SearchIndex.JurisdictionHf, new List<string>
                {
                    "1|010_Nederland|010_Rechtspraak",
                    "1|010_Nederland|020_Verdragen"
                }, false),
                CreateFilter(SearchIndex.IssuingInstitutionHf, new List<string>
                {
                    "0|001_Centrale Nederlandse rechtscolleges"
                }, false)
            };

            //Act
            var actual1 = NavigationUtility.GetFacetPrefixes(SearchIndex.SourceHf, rawFilters) as List<string>;
            var actual2 = NavigationUtility.GetFacetPrefixes(SearchIndex.JurisdictionHf, rawFilters) as List<string>;
            var actual3 = NavigationUtility.GetFacetPrefixes(SearchIndex.IssuingInstitutionHf, rawFilters) as List<string>;

            //Assert
            Assert.IsNotNull(actual1);
            Assert.AreEqual(2, actual1.Count);
            Assert.AreEqual("1|500_Naslagwerken|", actual1[0]);
            Assert.AreEqual("2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|", actual1[1]);
            Assert.IsNotNull(actual2);
            Assert.AreEqual(0, actual2.Count);
            Assert.IsNotNull(actual3);
            Assert.AreEqual(1, actual3.Count);
            Assert.AreEqual("1|001_Centrale Nederlandse rechtscolleges|", actual3[0]);
        }

        /// <summary>
        /// Scenario: Test method for "GetAutoClickFilters" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetAutoClickFiltersWithNullTest()
        {
            //Arrange
            const int totalResult = 10;

            //Act
            var actual = NavigationUtility.GetAutoClickFilters(null, totalResult, out var autoClickFields);

            //Assert
            Assert.AreEqual(0, actual.Count);
            Assert.AreEqual(0, autoClickFields.Count);
        }

        /// <summary>
        /// Scenario: Test method for "GetAutoClickFilters"
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetAutoClickFiltersTest()
        {
            //Arrange
            var navigationGroups = new List<NavigationGroup>
                {
                    new NavigationGroup
                        {
                            Field = SearchIndex.JurisdictionHf,
                            NavigationItems = new List<NavigationItem>
                                {
                                    new NavigationItem
                                        {
                                            Count = 10,
                                            DisplayText = "Nederland/Rechtspraak",
                                            Value = "1|010_Nederland|010_Rechtspraak",
                                            SortingPriority = 10
                                        }
                                }
                        },
                    new NavigationGroup
                        {
                            Field = SearchIndex.SourceHf,
                            NavigationItems = new List<NavigationItem>
                                {
                                    new NavigationItem
                                        {
                                            Count = 10,
                                            DisplayText = "Tijdschriften",
                                            Value = "0|200_Tijdschriften",
                                            SortingPriority = 10
                                        }
                                }
                        }
                };
            const int totalResult = 10;

            //Act
            var actual = NavigationUtility.GetAutoClickFilters(navigationGroups, totalResult, out var autoClickFields);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("Jurisdiction_HF:1|010_Nederland|010_Rechtspraak", actual.ElementAt(0));
            Assert.AreEqual("Source_HF:0|200_Tijdschriften", actual.ElementAt(1));
            Assert.AreEqual(2, autoClickFields.Count);
            Assert.AreEqual("Jurisdiction_HF", autoClickFields.ElementAt(0));
            Assert.AreEqual("Source_HF", autoClickFields.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test method for "IsValidFilter" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void IsValidFilterWithNullTest()
        {
            //Arrange
            const string filter = null;
            const bool expected = false;

            //Act
            var actual = NavigationUtility.IsValidFilter(filter);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsValidFilter"
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void IsValidFilterTest()
        {
            //Arrange
            const string filter = "Source:NJ";
            const bool expected = true;

            //Act
            var actual = NavigationUtility.IsValidFilter(filter);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetGroupSortingPriority"
        /// Expectation: Result should be 5.
        ///</summary>
        [TestMethod]
        public void GetGroupSortingPriorityTest()
        {
            //Arrange
            const int expected = 27;

            //Act
            var actual = NavigationUtility.GetGroupSortingPriority();

            //Assert
            Assert.AreEqual(expected, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for "IsNegativeFilter" with null.
        /// Expectation: Result should be false.
        ///</summary>
        [TestMethod]
        public void IsNegativeFilterWithNullTest()
        {
            //Arrange
            const bool expected = false;

            //Act
            var actual = NavigationUtility.IsNegativeFilter(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsNegativeFilter" with negative operator.
        /// Expectation: Result should be true.
        ///</summary>
        [TestMethod]
        public void IsNegativeFilterWithNegativeOperatorTest()
        {
            //Arrange
            const string filter = "-Jurisdiction_HF:1|010_Nederland|010_Rechtspraak";
            const bool expected = true;

            //Act
            var actual = NavigationUtility.IsNegativeFilter(filter);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "IsNegativeFilter".
        /// Expectation: Result should be false.
        ///</summary>
        [TestMethod]
        public void IsNegativeFilterTest()
        {
            //Arrange
            const string filter = "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak";
            const bool expected = false;

            //Act
            var actual = NavigationUtility.IsNegativeFilter(filter);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "RemoveNegativeOperator" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void RemoveNegativeOperatorWithNullTest()
        {
            //Act
            var actual = NavigationUtility.RemoveNegativeOperator(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "RemoveNegativeOperator" with negative operator.
        /// Expectation: Result should not contain negative operator.
        ///</summary>
        [TestMethod]
        public void RemoveNegativeOperatorWithNegativeOperatorTest()
        {
            //Arrange
            const string filter = "-Jurisdiction_HF:1|010_Nederland|010_Rechtspraak";
            const string expected = "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak";

            //Act
            var actual = NavigationUtility.RemoveNegativeOperator(filter);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetInternalContentValue".
        /// Expectation: Result should be 0|100_Intern.
        ///</summary>
        [TestMethod]
        public void GetInternalContentValueTest()
        {
            //Arrange
            const int level = 0;
            const string expected = "0|100_Intern";

            //Act
            var actual = NavigationUtility.GetInternalContentValue(level);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetBookInformationFromSearchFc".
        /// Expectation: Result should be Source=De patronaatsverklaring and SourceType=Boeken.
        ///</summary>
        [TestMethod]
        public void GetBookInformationFromSearchFcTest()
        {
            //Arrange
            const string searchFc = "2|550_Boeken|250_Recht & Praktijk - Contracten- en aansprakelijkheidsrecht|250_De patronaatsverklaring";

            //Act
            var actual = NavigationUtility.GetBookInformationFromSearchFc(searchFc);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("De patronaatsverklaring", actual.Title);
            Assert.AreEqual("Boeken", actual.SourceType);
        }

        /// <summary>
        /// Scenario: Test method for "GetBookInformationFromSearchFc" with level 1.
        /// Expectation: Result should be Source=De patronaatsverklaring and SourceType=null.
        ///</summary>
        [TestMethod]
        public void GetBookInformationFromSearchFcWithLevel1Test()
        {
            //Arrange
            const string searchFc = "1|250_De patronaatsverklaring";

            //Act
            var actual = NavigationUtility.GetBookInformationFromSearchFc(searchFc);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("De patronaatsverklaring", actual.Title);
            Assert.IsNull(actual.SourceType);
        }

        /// <summary>
        /// Scenario: Test method for "GetBookInformationFromSearchFc" with null.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetBookInformationFromSearchFcWithNullTest()
        {
            //Act
            var actual = NavigationUtility.GetBookInformationFromSearchFc(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetParliamentDossierNumberText".
        /// Expectation: Result should be "24716 - Internationale Graanovereenkomst, 1995".
        ///</summary>
        [TestMethod]
        public void GetParliamentDossierNumberTextTest()
        {
            //Arrange
            const string fullNumber = "24716";
            const string name = "Internationale Graanovereenkomst, 1995";
            const string expected = "24716 - Internationale Graanovereenkomst, 1995";

            //Act
            var actual = NavigationUtility.GetParliamentDossierNumberText(fullNumber, name);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "GetParliamentDossierNumberText".
        /// Expectation: Result should be "24716".
        ///</summary>
        [TestMethod]
        public void GetParliamentDossierNumberTextWithNullNameTest()
        {
            //Arrange
            const string fullNumber = "24716";
            const string expected = "24716";

            //Act
            var actual = NavigationUtility.GetParliamentDossierNumberText(fullNumber, null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "HasFilter".
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void HasFilterTest()
        {
            //Arrange
            var value = new List<string>
                {
                    "Source_HF:2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*$$2|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting",
                    "LawArea:Ruimtelijk Bestuursrecht/Milieurecht/Energierecht$$Vervoer\\:Verkeersrecht (o.m. BW 8)@@Publisher:Diversen$$Kluwer",
                    "Source_HF:1|200_Tijdschriften|250_AA@@Source_HF:1|200_Tijdschriften|250_AB",
                    "-Publisher:Diversen"
                };

            //Act
            var actual = NavigationUtility.HasFilter(value, SearchIndex.SourceHf);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method for "HasFilter" when requested filter not exist in filter collection.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void HasFilterWhenFilterNotExistTest()
        {
            //Arrange
            var value = new List<string>
                {
                    "Source_HF:2|500_Naslagwerken|250_Aanbestedingswet 2012, Tekst en Toelichting|*$$2|500_Naslagwerken|250_BW-2.nl|250_Flex-B.V. Tekst & Toelichting",
                    "LawArea:Ruimtelijk Bestuursrecht/Milieurecht/Energierecht$$Vervoer\\:Verkeersrecht (o.m. BW 8)@@Publisher:Diversen$$Kluwer",
                    "Source_HF:1|200_Tijdschriften|250_AA@@Source_HF:1|200_Tijdschriften|250_AB",
                    "-Publisher:Diversen"
                };

            //Act
            var actual = NavigationUtility.HasFilter(value, SearchIndex.Series);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method for "HasFilter" with null.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void HasFilterWithNullTest()
        {
            //Act
            var actual = NavigationUtility.HasFilter(null, SearchIndex.SourceHf);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to parse series filter when requested value is invalid
        /// Expectation: Result should match with all expectations. 
        ///</summary>
        [TestMethod]
        public void ParseSeriesFilterValueWithEmptyValueTest()
        {
            //Act
            var actual = NavigationUtility.ParseSeriesFilterValue(" ");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to parse series filter with default sorting priority
        /// Expectation: Result should match with all expectations. 
        ///</summary>
        [TestMethod]
        public void ParseSeriesFilterValueWithDefaultSortingOrderTest()
        {
            //Act
            var actual = NavigationUtility.ParseSeriesFilterValue("100_Politiekunde");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Politiekunde", actual.Value);
            Assert.AreEqual(100, actual.SortingPriority);
        }

        /// <summary>
        /// Scenario: Test method to parse series filter with specified sorting order
        /// Expectation: Result should match with all expectations. 
        ///</summary>
        [TestMethod]
        public void ParseSeriesFilterValueWithSpecifiedSortingOrderTest()
        {
            //Act
            var actual = NavigationUtility.ParseSeriesFilterValue("1_Politiekunde");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Politiekunde", actual.Value);
            Assert.AreEqual(1, actual.SortingPriority);
        }

        /// <summary>
        /// Scenario: Test method to parse series filter with invalid sorting priority
        /// Expectation: Result should match with all expectations. 
        ///</summary>
        [TestMethod]
        public void ParseSeriesFilterValueWithInvalidSortingPriorityTest()
        {
            //Act
            var actual = NavigationUtility.ParseSeriesFilterValue("_Politiekunde");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Politiekunde", actual.Value);
            Assert.AreEqual(100, actual.SortingPriority);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Creates the filter.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="values">The values.</param>
        /// <param name="isNegative">if set to <c>true</c> if negative.</param>
        /// <returns>Returns filter</returns>
        private static RawFilter CreateFilter(string field, ICollection<string> values, bool isNegative)
        {
            var filter = new RawFilter(field) { IsNegative = isNegative };
            filter.Values.AddRange(values);
            return filter;
        }

        #endregion

    }
}
