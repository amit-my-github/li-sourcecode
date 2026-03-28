using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Navigation;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Navigation
{
    /// <summary>
    /// Navigation parser test class
    /// </summary>
    [TestClass]
    public class NavigationParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INavigationParser _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user identifier
        /// </summary>
        private const int UserId = 11109;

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
            _target = new NavigationParser("LI", _mockAppUserRepository.Object)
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
            var actual = _target.Parse(null, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with null FacetFields.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseWithNullFacetFieldsTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 500
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            var actual = _target.Parse(result, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.NavigationGroups.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseTest()
        {
            //Arrange
            var result = new SolrResult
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
                                        new KeyValuePair<string, int>("Bouwrecht", 50),
                                        new KeyValuePair<string, int>("Mededinging", 50),
                                        new KeyValuePair<string, int>("Strafrecht/Strafvordering", 25),
                                        new KeyValuePair<string, int>("Telecom/ICT/Mediarecht", 25)
                                    }
                            },
                            {
                                "Source_HF",
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("0|500_Naslagwerken", 200),
                                        new KeyValuePair<string, int>("0|200_Tijdschriften", 150),
                                        new KeyValuePair<string, int>("0|600_Boeken", 100),
                                        new KeyValuePair<string, int>("0|800_Websites", 25),
                                        new KeyValuePair<string, int>("0|300_Nieuwsbrieven", 25),
                                        new KeyValuePair<string, int>("1|200_Tijdschriften|250_Contracteren", 1),
                                        new KeyValuePair<string, int>("0|600_Intern", 1)
                                    }
                            },
                            {
                                "Series",
                                new List<KeyValuePair<string, int>>
                                {
                                        new KeyValuePair<string, int>("100_Zakboek Strafvordering Hulpofficier", 1),
                                        new KeyValuePair<string, int>("101_Nieuwe Burgerlijk Wetboek", 1),
                                        new KeyValuePair<string, int>("100_Fed fiscale studieserie", 1),
                                        new KeyValuePair<string, int>("100_Arbeidswetgeving", 1),
                                        new KeyValuePair<string, int>("100_Parlementaire geschiedenis van het Nieuwe Burgerlijk Wetboek", 1),
                                        new KeyValuePair<string, int>("2_Groene Serie", 1),
                                        new KeyValuePair<string, int>("2_Asser Serie", 1),
                                        new KeyValuePair<string, int>("3_Tekst & Commentaar", 1),
                                        new KeyValuePair<string, int>("1_Politiekunde", 1),
                                        new KeyValuePair<string, int>("0_Tuchtrecht Serie", 1),
                                        new KeyValuePair<string, int>("_Maastricht Law Series", 1),
                                        new KeyValuePair<string, int>("Aviation Law and Policy Series", 1)
                                }
                            }
                        },
                FacetQueries = new Dictionary<string, int>
                        {
                            {"SOURCE_COLLECTION|123|Collection 1", 5},
                            {"SOURCE_COLLECTION|456|Collection 2", 10},
                            {"SOURCE_COLLECTION|457|Collection 3", 0}
                        }
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _target.GroupSortingPriority.Add(CustomNavigations.SourceCollection, 1);
            _target.GroupSortingPriority.Add(SearchIndex.SourceHf, 2);
            _target.GroupSortingPriority.Add(SearchIndex.Series, 3);
            _target.GroupSortingPriority.Add(SearchIndex.LawArea, 4);
            _target.GroupSortingPriority.Add(SearchIndex.Publisher, 5);
            var expectedSortedSeriesNavigationItems = new[] { "Tuchtrecht Serie", "Politiekunde", "Asser Serie", "Groene Serie", "Tekst & Commentaar", "Arbeidswetgeving", "Aviation Law and Policy Series", "Fed fiscale studieserie", "Maastricht Law Series", "Parlementaire geschiedenis van het Nieuwe Burgerlijk Wetboek", "Zakboek Strafvordering Hulpofficier", "Nieuwe Burgerlijk Wetboek" };

            //Act
            var actual = _target.Parse(result, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual("SOURCE_COLLECTION", actual.NavigationGroups.ElementAt(0).Field);
            Assert.AreEqual(1, actual.NavigationGroups.ElementAt(0).SortingPriority);
            Assert.AreEqual(2, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual("Collection 1", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[0].DisplayText);
            Assert.AreEqual("123", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[0].Value);
            Assert.AreEqual(5, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[0].Count);
            Assert.AreEqual("Source_HF", actual.NavigationGroups.ElementAt(1).Field);
            Assert.AreEqual(2, actual.NavigationGroups.ElementAt(1).SortingPriority);
            Assert.AreEqual(7, actual.NavigationGroups.ElementAt(1).NavigationItems.Count);
            Assert.AreEqual("Tijdschriften", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].DisplayText);
            Assert.AreEqual("0|200_Tijdschriften", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].Value);
            Assert.AreEqual(200, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].SortingPriority);
            Assert.AreEqual(150, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].Count);
            var seriesNavigationGroup = actual.NavigationGroups.ElementAt(2);
            Assert.AreEqual(SearchIndex.Series, seriesNavigationGroup.Field);
            Assert.AreEqual(3, seriesNavigationGroup.SortingPriority);
            var actualSortedSeriesNavigationItems = seriesNavigationGroup.NavigationItems;
            Assert.IsNotNull(actualSortedSeriesNavigationItems);
            CollectionAssert.AreEqual(expectedSortedSeriesNavigationItems, actualSortedSeriesNavigationItems.Select(x => x.DisplayText).ToArray());
            Assert.AreEqual("LawArea", actual.NavigationGroups.ElementAt(3).Field);
            Assert.AreEqual(4, actual.NavigationGroups.ElementAt(3).SortingPriority);
            Assert.AreEqual(6, actual.NavigationGroups.ElementAt(3).NavigationItems.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" with Jurisdiction top level facet.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseJurisdictionTopLevelFacetTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 500,
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|010_Nederland|010_Rechtspraak", Count = 200},
                                    new JsonFacetBucket {Value = "1|010_Nederland|030_Officiële publicaties", Count = 100},
                                    new JsonFacetBucket {Value = "1|010_Nederland|250_Verdragen", Count = 45},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|000_Regelingen", Count = 50},
                                    new JsonFacetBucket {Value = "1|011_Lokaal|030_Officiële publicaties", Count = 50},
                                    new JsonFacetBucket {Value = "1|015_Europa|000_Internationaal", Count = 50},
                                    new JsonFacetBucket {Value = "1|015_Europa|010_Rechtspraak", Count = 25},
                                    new JsonFacetBucket {Value = "1|015_Europa|060_Verdragen", Count = 25}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 200},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 150},
                                    new JsonFacetBucket {Value = "0|600_Boeken", Count = 100},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 25},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 25},
                                    new JsonFacetBucket {Value = "1|200_Tijdschriften|250_Contracteren", Count = 1},
                                    new JsonFacetBucket {Value = "0|100_Intern", Count = 1}
                                }
                            }
                        },
                        {
                            "Source_HF@Internal",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|100_Intern|250_Bestanden", Count = 1}
                                }
                            }
                        },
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
                        "DatePublication",
                        GetPublicationDateYearData()
                    }
                }
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            SetGroupSortingPriority();

            //Act
            var actual = _target.Parse(result, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.NavigationGroups.Count);
            Assert.AreEqual("Source_HF", actual.NavigationGroups.ElementAt(0).Field);
            Assert.AreEqual("Test Company", actual.NavigationGroups.ElementAt(0).DisplayText);
            Assert.AreEqual(-10, actual.NavigationGroups.ElementAt(0).SortingPriority);
            Assert.AreEqual(1, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual("Jurisdiction_HF", actual.NavigationGroups.ElementAt(1).Field);
            Assert.AreEqual("Nederland", actual.NavigationGroups.ElementAt(1).DisplayText);
            Assert.AreEqual(51.0001, actual.NavigationGroups.ElementAt(1).SortingPriority);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(1).NavigationItems.Count);
            Assert.AreEqual("Jurisdiction_HF", actual.NavigationGroups.ElementAt(2).Field);
            Assert.AreEqual("Lokaal", actual.NavigationGroups.ElementAt(2).DisplayText);
            Assert.AreEqual(51.00011, actual.NavigationGroups.ElementAt(2).SortingPriority);
            Assert.AreEqual(2, actual.NavigationGroups.ElementAt(2).NavigationItems.Count);
            Assert.AreEqual("Jurisdiction_HF", actual.NavigationGroups.ElementAt(3).Field);
            Assert.AreEqual("Europa", actual.NavigationGroups.ElementAt(3).DisplayText);
            Assert.AreEqual(51.00015, actual.NavigationGroups.ElementAt(3).SortingPriority);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(3).NavigationItems.Count);
            Assert.AreEqual("Source_HF", actual.NavigationGroups.ElementAt(4).Field);
            Assert.AreEqual(null, actual.NavigationGroups.ElementAt(4).DisplayText);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHf), actual.NavigationGroups.ElementAt(4).SortingPriority);
            Assert.AreEqual(6, actual.NavigationGroups.ElementAt(4).NavigationItems.Count);
            Assert.AreEqual("Rechtspraak", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].DisplayText);
            Assert.AreEqual("1|010_Nederland|010_Rechtspraak", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].Value);
            Assert.AreEqual(10, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].SortingPriority);
            Assert.AreEqual(200, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].Count);
            Assert.AreEqual("Officiële publicaties", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[1].DisplayText);
            Assert.AreEqual("Verdragen", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[2].DisplayText);
            Assert.AreEqual("Regelingen", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[0].DisplayText);
            Assert.AreEqual("Officiële publicaties", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[1].DisplayText);
            Assert.AreEqual("Internationaal", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[0].DisplayText);
            Assert.AreEqual("Rechtspraak", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[1].DisplayText);
            Assert.AreEqual("Verdragen", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[2].DisplayText);
            Assert.AreEqual("Tijdschriften", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(4).NavigationItems)[0].DisplayText);
            Assert.AreEqual("0|200_Tijdschriften", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(4).NavigationItems)[0].Value);
            Assert.AreEqual(200, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(4).NavigationItems)[0].SortingPriority);
            Assert.AreEqual(150, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(4).NavigationItems)[0].Count);
            Assert.AreEqual("PublicationYearGroup", actual.NavigationGroups.ElementAt(5).Field);
            Assert.AreEqual(null, actual.NavigationGroups.ElementAt(5).DisplayText);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(CustomNavigations.PublicationYearGroup), actual.NavigationGroups.ElementAt(5).SortingPriority);
            Assert.AreEqual(4, actual.NavigationGroups.ElementAt(5).NavigationItems.Count);
            Assert.AreEqual("2010-heden", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(5).NavigationItems)[0].DisplayText);
            Assert.AreEqual("2010-heden", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(5).NavigationItems)[0].Value);
            Assert.AreEqual(1, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(5).NavigationItems)[0].SortingPriority);
            Assert.AreEqual(300, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(5).NavigationItems)[0].Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse"
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseFacetTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 500,
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Artikel 80a RO-zaken", Count = 6},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Belemmeringenwet Privaatrecht", Count = 1},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Beroepschrift", Count = 45},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Uitspraak na prejudiciële beslissing", Count = 50}
                                }
                            }
                        },
                        {
                            "Source_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 200},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 150},
                                    new JsonFacetBucket {Value = "0|600_Boeken", Count = 100},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 25},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 25},
                                    new JsonFacetBucket {Value = "0|600_Intern", Count = 1}
                                }
                            }
                        },
                        {
                            "Source_HF@1",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|200_Tijdschriften|250_Contracteren", Count = 1}
                                }
                            }
                        },
                        {
                            "Annotated",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "True", Count = 150},
                                    new JsonFacetBucket {Value = "False", Count = 190},
                                    new JsonFacetBucket {Value = "xyz", Count = 2}
                                }
                            }
                        },
                        {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 500
                            }
                        }
                    }
                },
                FacetRanges = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "DatePublication",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("2016-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2015-01-01T00:00:00Z", 150),
                            new KeyValuePair<string, int>("2014-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2013-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2012-01-01T00:00:00Z", 70),
                            new KeyValuePair<string, int>("2011-01-01T00:00:00Z", 30),
                            new KeyValuePair<string, int>("2010-01-01T00:00:00Z", 100)
                        }
                    }
                }
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            SetGroupSortingPriority();

            //Act
            var actual = _target.Parse(result, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.NavigationGroups.Count);
            Assert.AreEqual(SearchIndex.JurisdictionHf, actual.NavigationGroups.ElementAt(0).Field);
            Assert.AreEqual(null, actual.NavigationGroups.ElementAt(0).DisplayText);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(SearchIndex.JurisdictionHf), actual.NavigationGroups.ElementAt(0).SortingPriority);
            Assert.AreEqual(4, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
            Assert.AreEqual(SearchIndex.SourceHf, actual.NavigationGroups.ElementAt(1).Field);
            Assert.AreEqual(null, actual.NavigationGroups.ElementAt(1).DisplayText);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHf), actual.NavigationGroups.ElementAt(1).SortingPriority);
            Assert.AreEqual(7, actual.NavigationGroups.ElementAt(1).NavigationItems.Count);
            Assert.AreEqual("Artikel 80a RO-zaken", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[0].DisplayText);
            Assert.AreEqual("2|010_Nederland|010_Rechtspraak|250_Artikel 80a RO-zaken", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[0].Value);
            Assert.AreEqual(250, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[0].SortingPriority);
            Assert.AreEqual(6, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[0].Count);
            Assert.AreEqual("Belemmeringenwet Privaatrecht", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[1].DisplayText);
            Assert.AreEqual("Beroepschrift", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[2].DisplayText);
            Assert.AreEqual("Uitspraak na prejudiciële beslissing", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(0).NavigationItems)[3].DisplayText);
            Assert.AreEqual("Tijdschriften", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].DisplayText);
            Assert.AreEqual("0|200_Tijdschriften", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].Value);
            Assert.AreEqual(200, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].SortingPriority);
            Assert.AreEqual(150, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(1).NavigationItems)[0].Count);

            Assert.AreEqual(SearchIndex.Annotated, actual.NavigationGroups.ElementAt(2).Field);
            Assert.AreEqual(null, actual.NavigationGroups.ElementAt(2).DisplayText);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(SearchIndex.Annotated), actual.NavigationGroups.ElementAt(2).SortingPriority);
            Assert.AreEqual(3, actual.NavigationGroups.ElementAt(2).NavigationItems.Count);
            Assert.AreEqual("Annotated", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[0].DisplayText);
            Assert.AreEqual("/*Annotated*/True", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[0].Value);
            Assert.AreEqual(150, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[0].Count);
            Assert.AreEqual("Not annotated", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[1].DisplayText);
            Assert.AreEqual("/*Not annotated*/False", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[1].Value);
            Assert.AreEqual(190, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(2).NavigationItems)[1].Count);

            Assert.AreEqual(CustomNavigations.PublicationDateYear, actual.NavigationGroups.ElementAt(3).Field);
            Assert.AreEqual(null, actual.NavigationGroups.ElementAt(3).DisplayText);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(CustomNavigations.PublicationDateYear), actual.NavigationGroups.ElementAt(3).SortingPriority);
            Assert.AreEqual(7, actual.NavigationGroups.ElementAt(3).NavigationItems.Count);
            Assert.AreEqual("2016", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[0].DisplayText);
            Assert.AreEqual("2016", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[0].Value);
            Assert.AreEqual(-2016, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[0].SortingPriority);
            Assert.AreEqual(50, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[0].Count);
            Assert.AreEqual("2015", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[1].DisplayText);
            Assert.AreEqual("2015", ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[1].Value);
            Assert.AreEqual(-2015, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[1].SortingPriority);
            Assert.AreEqual(150, ((List<NavigationItem>)actual.NavigationGroups.ElementAt(3).NavigationItems)[1].Count);
        }

        /// <summary>
        /// Scenario: Test method for "Parse" when multivalued facet has same count as total result
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ParseFacetWhenMultivaluedFacetHasSameCountAsTotalResultTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 20,
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Topic",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Financiën", Count = 20},
                                    new JsonFacetBucket {Value = "Belastingen", Count = 20}
                                }
                            }
                        },
                        {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 20
                            }
                        }
                    }
                },
                FacetRanges = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "DatePublication",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("2016-01-01T00:00:00Z", 10),
                            new KeyValuePair<string, int>("2015-01-01T00:00:00Z", 10)
                        }
                    }
                }
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            SetGroupSortingPriority();

            //Act
            var actual = _target.Parse(result, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroups.Count);
            Assert.AreEqual(CustomNavigations.PublicationDateYear, actual.NavigationGroups.ElementAt(0).Field);
            Assert.AreEqual(2, actual.NavigationGroups.ElementAt(0).NavigationItems.Count);
        }

        ///<summary>
        /// Scenario: Test method for "Parse" when all documents are case law
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseFacetWhenAllDocumentsAreCaseLawTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 500,
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Artikel 80a RO-zaken", Count = 156},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Belemmeringenwet Privaatrecht", Count = 1},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Beroepschrift", Count = 145},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Uitspraak na prejudiciële beslissing", Count = 50}
                                }
                            }
                        },
                        {
                            "IssuingInstitution_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|003_Rechtbanken", Count = 100},
                                    new JsonFacetBucket {Value = "0|012_Overige instanties", Count = 50},
                                    new JsonFacetBucket {Value = "0|009_Geschillencommissies", Count = 25}
                                }
                            }
                        },
                        {
                            "DocumentTypes",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "Rechtspraak", Count = 500},
                                    new JsonFacetBucket {Value = "Overig", Count = 190}
                                }
                            }
                        },
                        {
                            "Source_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "0|500_Naslagwerken", Count = 200},
                                    new JsonFacetBucket {Value = "0|200_Tijdschriften", Count = 150},
                                    new JsonFacetBucket {Value = "0|600_Boeken", Count = 100},
                                    new JsonFacetBucket {Value = "0|800_Websites", Count = 25},
                                    new JsonFacetBucket {Value = "0|300_Nieuwsbrieven", Count = 25},
                                    new JsonFacetBucket {Value = "0|600_Intern", Count = 1}
                                }
                            }
                        },
                        {
                            "Annotated",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "True", Count = 150},
                                    new JsonFacetBucket {Value = "False", Count = 190}
                                }
                            }
                        },
                        {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 500
                            }
                        }
                    }
                },
                FacetRanges = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "DatePublication",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("2016-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2015-01-01T00:00:00Z", 150),
                            new KeyValuePair<string, int>("2014-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2013-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2012-01-01T00:00:00Z", 70),
                            new KeyValuePair<string, int>("2011-01-01T00:00:00Z", 30),
                            new KeyValuePair<string, int>("2010-01-01T00:00:00Z", 100)
                        }
                    }
                }
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            SetGroupSortingPriority();

            //Act
            var actual = _target.Parse(result, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.NavigationGroups.Count);
            Assert.AreEqual(SearchIndex.IssuingInstitutionHf, actual.NavigationGroups.ElementAt(0).Field);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(SearchIndex.JurisdictionHf), actual.NavigationGroups.ElementAt(0).SortingPriority);
            Assert.AreEqual(SearchIndex.JurisdictionHf, actual.NavigationGroups.ElementAt(1).Field);
            Assert.AreEqual(GroupSortingPriority.GetSortingPriority(SearchIndex.IssuingInstitutionHf), actual.NavigationGroups.ElementAt(1).SortingPriority);
            Assert.AreEqual(0, actual.NavigationGroups.Count(x => string.Equals(x.Field, SearchIndex.DocumentTypes, StringComparison.Ordinal)));
        }

        ///<summary>
        /// Scenario: Test method for "Parse" when Source_HF has year data
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseFacetWhenSourceHfHasYearDataTest()
        {
            //Arrange
            var result = new SolrResult
            {
                NumberFound = 500,
                JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Source_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|200_Tijdschriften|250_NJ|210_1990-2000", Count = 200},
                                    new JsonFacetBucket {Value = "2|200_Tijdschriften|250_NJ|220_1980-1990", Count = 150},
                                    new JsonFacetBucket {Value = "2|200_Tijdschriften|250_NJ|200_2000-2010", Count = 150}
                                }
                            }
                        },
                        {
                            "PublicationYearGroup$2010-heden",
                            new JsonFacet
                            {
                                Count = 200
                            }
                        },
                        {
                            "PublicationYearGroup$2000-2009",
                            new JsonFacet
                            {
                                Count = 150
                            }
                        },
                        {
                            "PublicationYearGroup$1990-1999",
                            new JsonFacet
                            {
                                Count = 150
                            }
                        }
                    }
                },
                FacetRanges = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        "DatePublication",
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("2016-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2015-01-01T00:00:00Z", 150),
                            new KeyValuePair<string, int>("2014-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2013-01-01T00:00:00Z", 50),
                            new KeyValuePair<string, int>("2012-01-01T00:00:00Z", 70),
                            new KeyValuePair<string, int>("2011-01-01T00:00:00Z", 30),
                            new KeyValuePair<string, int>("2010-01-01T00:00:00Z", 34),
                            new KeyValuePair<string, int>("2005-01-01T00:00:00Z", 12),
                            new KeyValuePair<string, int>("1998-01-01T00:00:00Z", 4)
                        }
                    }
                }
            };
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            SetGroupSortingPriority();

            //Act
            var actual = _target.Parse(result, UserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.NavigationGroups.Count);
            Assert.AreEqual(SearchIndex.SourceHf, actual.NavigationGroups.ElementAt(0).Field);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Sets the group sorting priority.
        /// </summary>
        private void SetGroupSortingPriority()
        {
            _target.GroupSortingPriority.Clear();
            _target.GroupSortingPriority.AddRange(NavigationUtility.GetGroupSortingPriority());
        }

        /// <summary>
        /// Gets the Publication date year navigation data.
        /// </summary>
        /// <returns>
        /// Publication date year navigation data
        /// </returns>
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
