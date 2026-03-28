using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.UserSatisfactionScore;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.UserSatisfactionScore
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
        /// The mock empty facet filler
        /// </summary>
        private Mock<IEmptyFacetFiller> _mockEmptyFacetFiller;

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
            _mockEmptyFacetFiller = new Mock<IEmptyFacetFiller>();
            _target = new ResultParser(SubSiteCode.LegalIntelligence, _mockEmptyFacetFiller.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "ParseReportResult" method with null request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseReportResultNullTest()
        {
            //Act
            var actual = _target.ParseReportResult(null, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Charts.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test "ParseReportResult" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseReportResultTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacets);


            //Act
            var actual = _target.ParseReportResult(GetSolrResult, UserSatisfactionScoreReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Charts.Count);
        }

        /// <summary>
        /// Scenario: Test "ParseReportResult" method with previous year request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseReportResultPreviousYearTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(PreviousYearRefillFacets);


            //Act
            var actual = _target.ParseReportResult(GetPreviousYearSolrResult, UserSatisfactionScoreReportPreviousYearRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Charts.Count);
            Assert.AreEqual(3, actual.PreviousYearChartData.Count);
            Assert.AreEqual(3, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test "ParseReportResult" method with year option request.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseReportResultYearOptionTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacet);


            //Act
            var actual = _target.ParseReportResult(GetYearlySolrResult, UserSatisfactionScoreReportYearRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Charts.Count);
            Assert.AreEqual(1, actual.PreviousYearChartData.Count);
        }

        /// <summary>
        /// Scenario: Test "ParseReportResult" method without sub facet.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ParseReportResultQuarterlyWithoutSubFacetTest()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.FillEmptySubFacets(It.IsAny<FillEmptyFacetRequest>())).Returns(ReportTestData.EmptyFacets);
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(ReportTestData.RefillFacets);

            //Act
            var actual = _target.ParseReportResult(ReportTestData.FacetResultWithoutSubFacet, UserSatisfactionScoreReportQuarterlyRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the get solr result.
        /// </summary>
        /// <value>
        /// The get solr result.
        /// </value>
        public static SolrResult GetSolrResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10406, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AverageSatisfactionScore,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1135.3724094620054"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 986
                                            }
                                        }
                                    },
                                    Value = "2023"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 2
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the get previous year solr result.
        /// </summary>
        /// <value>
        /// The get previous year solr result.
        /// </value>
        public static SolrResult GetPreviousYearSolrResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10406, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AverageSatisfactionScore,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1135.3724094620054"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 986
                                            }
                                        }
                                    },
                                    Value = "2023"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10406, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AverageSatisfactionScore,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1137.3724094620054"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 986
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 2
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the get previous year solr result.
        /// </summary>
        /// <value>
        /// The get previous year solr result.
        /// </value>
        public static SolrResult GetYearlySolrResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10406, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AverageSatisfactionScore,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "11.3724094620054"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 986
                                            }
                                        }
                                    },
                                    Value = "2022"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10406, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AverageSatisfactionScore,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1135.3724094620054"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 986
                                            }
                                        }
                                    },
                                    Value = "2023"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 2
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the refill facets.
        /// </summary>
        /// <value>
        /// The refill facets.
        /// </value>
        public static ICollection<JsonFacetBucket> RefillFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10406, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.AverageSatisfactionScore,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1135.3724094620054"},
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 986
                        }
                    }
                },
                Value = "2023"
            },
            new JsonFacetBucket
            {
                Count = 10406, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.AverageSatisfactionScore,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "0"},
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 986
                        }
                    }
                },
                Value = "2023"
            }
        };

        /// <summary>
        /// Gets the previous year refill facets.
        /// </summary>
        /// <value>
        /// The previous year refill facets.
        /// </value>
        public static ICollection<JsonFacetBucket> PreviousYearRefillFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10406, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.AverageSatisfactionScore,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1135.3724094620054"},
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 986
                        }
                    }
                },
                Value = "2023"
            },
            new JsonFacetBucket
            {
                Count = 10406, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.AverageSatisfactionScore,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "0"},
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 986
                        }
                    }
                },
                Value = "2023"
            },
            new JsonFacetBucket
            {
                Count = 10406, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.AverageSatisfactionScore,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1137.3724094620054"},
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 986
                        }
                    }
                },
                Value = "2022"
            }
        };

        /// <summary>
        /// Gets the refill facet.
        /// </summary>
        /// <value>
        /// The refill facet.
        /// </value>
        public static ICollection<JsonFacetBucket> RefillFacet => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10406, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.AverageSatisfactionScore,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {HasSubFacets = false, SubFacets = null, Value = "1135.3724094620054"},
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 986
                        }
                    }
                },
                Value = "2023"
            }
        };

        /// <summary>
        /// Gets the user satisfaction score report request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Gets the user satisfaction score report request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportPreviousYearRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.PreviousYear,
                ReportPeriod = ReportPeriod.Month,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Gets the user satisfaction score report quarterly request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report quarterly request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportQuarterlyRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Quarter,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Gets the user satisfaction score report year request.
        /// </summary>
        /// <value>
        /// The user satisfaction score report year request.
        /// </value>
        private static UserSatisfactionScoreReportRequest UserSatisfactionScoreReportYearRequest =>
            new UserSatisfactionScoreReportRequest
            {
                ReportOption = SearchReportGroup.PreviousYear,
                ReportPeriod = ReportPeriod.Year,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        #endregion
    }
}
