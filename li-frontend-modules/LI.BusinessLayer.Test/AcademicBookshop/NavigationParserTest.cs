using LI.BusinessLayer.AcademicBookshop.Navigation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Navigation Parser Test Class
    /// </summary>
    [TestClass]
    public class NavigationParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INavigationParser _target;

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
            _target = new NavigationParser(SubSiteCode.LegalIntelligence)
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

        #region Test Methods

        /// <summary>
        /// Scenario: This method is verifying the null parameter handling case.
        /// Expectation: Expected response object has no navigation items. 
        /// </summary>
        [TestMethod]
        public void ParserNullTest()
        {
            //Act
            var actual = _target.Parse(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NavigationGroups.Count, "Item count should be same");
        }


        /// <summary>
        /// Scenario: This method is verifying solr result which contain publisher facet.
        /// Expectation: Expected NavigationResult object has one group. 
        /// </summary>
        [TestMethod]
        public void ParserPublisherFacetTest()
        {
            //Arrange
            SolrResult result = new SolrResult
            {
                NumberFound = 10,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.Publisher,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Kluwer", 5),
                            new KeyValuePair<string, int>("Ars Aequi", 3),
                            new KeyValuePair<string, int>("BJu", 2)
                        }
                    }
                }
            };

            _target.GroupSortingPriority.Clear();


            //Act
            _target.GroupSortingPriority.Add(SearchIndex.Publisher, 1);

            var actual = _target.Parse(result);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroups.Count, "Item count should be same");
            Assert.AreEqual("Uitgever", actual.NavigationGroups.ElementAt(0).DisplayText, "Display text should be same");
            Assert.AreEqual(SearchIndex.Publisher, actual.NavigationGroups.ElementAt(0).Field, "Field name should be same");
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(0).NavigationItems.Count, "Item count should be same");

        }

        /// <summary>
        /// Scenario: This method is verifying solr result which contain multiple facets.
        /// Expectation: Expected NavigationResult object has more than one group. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
        [TestMethod]
        public void ParserMultiFacetTest()
        {
            //Arrange
            SolrResult result = new SolrResult
            {
                NumberFound = 10,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.Publisher,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Kluwer", 5),
                            new KeyValuePair<string, int>("Ars Aequi", 3),
                            new KeyValuePair<string, int>("BJu", 2)
                        }
                    },
                    {
                        SearchIndex.LawArea,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Bank- en effectenrecht", 4),
                            new KeyValuePair<string, int>("Mededinging", 3),
                            new KeyValuePair<string, int>("Algemeen", 2),
                            new KeyValuePair<string, int>("Bouwrecht", 1),

                        }
                    },
                }
            };
            _target.GroupSortingPriority.Clear();

            //Act

            _target.GroupSortingPriority.Add(SearchIndex.Publisher, 1);
            _target.GroupSortingPriority.Add(SearchIndex.LawArea, 2);

            var actual = _target.Parse(result);

            //Assert
            Assert.IsNotNull(actual);

            Assert.AreEqual(2, actual.NavigationGroups.Count, "Item count should be same");

            Assert.AreEqual("Uitgever", actual.NavigationGroups.ElementAt(0).DisplayText, "Display text should be same");
            Assert.AreEqual(SearchIndex.Publisher, actual.NavigationGroups.ElementAt(0).Field, "Field name should be same");

            Assert.AreEqual("Rechtsgebied", actual.NavigationGroups.ElementAt(1).DisplayText, "Display text should be same");
            Assert.AreEqual(SearchIndex.LawArea, actual.NavigationGroups.ElementAt(1).Field, "Field name should be same");

            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(0).NavigationItems.Count, "Item count should be same");
        }

        /// <summary>
        /// Scenario: This method is verifying solr result which contain Json facet and range facet result.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParserPublicationYearGroupTest()
        {
            SolrResult result = new SolrResult
            {
                NumberFound = 500,
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                       {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 300
                            }
                        },
                        {
                            "PublicationYearGroup$2000-2009",
                            new JsonFacet
                            {
                                Count = 156
                            }
                        },
                        {
                            "PublicationYearGroup$1990-1999",
                            new JsonFacet
                            {
                                Count = 47
                            }
                        },
                        {
                            "PublicationYearGroup$<1980",
                            new JsonFacet
                            {
                                Count = 98
                            }
                        }
                    }
                },
                FacetRanges = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.DatePublication,
                        GetPublicationDateYearData()
                    }
                }
            };
            _target.GroupSortingPriority.Clear();

            //Act
            _target.GroupSortingPriority.Add(CustomNavigations.PublicationDate, 1);

            var actual = _target.Parse(result);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroups.Count, "Item count should be same");
            Assert.AreEqual("Datum publicatie", actual.NavigationGroups.ElementAt(0).DisplayText, "Display text should be same");
            Assert.AreEqual(CustomNavigations.PublicationYearGroup, actual.NavigationGroups.ElementAt(0).Field, "Field name should be same");
            Assert.AreEqual(4, actual.NavigationGroups.ElementAt(0).NavigationItems.Count, "Item count should be same");
        }

        /// <summary>
        /// Scenario: This method is verifying publication date year result.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParserPublicationDateYearTest()
        {
            SolrResult result = new SolrResult
            {
                NumberFound = 500,
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                       {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 300
                            }
                        },
                    }
                },
                FacetRanges = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.DatePublication,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("2016-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2015-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2014-01-01T00:00:00Z", 30),
                            new KeyValuePair<string, int>("2013-01-01T00:00:00Z", 20),
                            new KeyValuePair<string, int>("2012-01-01T00:00:00Z", 100),
                            new KeyValuePair<string, int>("2011-01-01T00:00:00Z", 30),
                            new KeyValuePair<string, int>("2010-01-01T00:00:00Z", 20),
                        }
                    }
                }
            };
            _target.GroupSortingPriority.Clear();

            //Act

            _target.GroupSortingPriority.Add(CustomNavigations.PublicationDateYear, 1);
            var actual = _target.Parse(result);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroups.Count, "Item count should be same");
            Assert.AreEqual("Datum publicatie", actual.NavigationGroups.ElementAt(0).DisplayText, "Display text should be same");
            Assert.AreEqual(CustomNavigations.PublicationDateYear, actual.NavigationGroups.ElementAt(0).Field, "Field name should be same");
            Assert.AreEqual(7, actual.NavigationGroups.ElementAt(0).NavigationItems.Count, "Sorting priority should be same");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the publication date year data.
        /// </summary>
        /// <returns></returns>
        private static IList<KeyValuePair<string, int>> GetPublicationDateYearData()
        {
            var data = new List<KeyValuePair<string, int>>();
            for (var year = 1970; year <= 2010; year++)
            {
                data.Add(new KeyValuePair<string, int>(year.ToString(CultureInfo.InvariantCulture) + "-01-01T00:00:00Z", 25));
            }
            return data;
        }

        #endregion
    }
}