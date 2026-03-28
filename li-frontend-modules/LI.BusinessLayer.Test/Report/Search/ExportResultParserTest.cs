using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.Search
{
    /// <summary>
    /// Export result parser test class
    /// </summary>
    [TestClass]
    public class ExportResultParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IExportResultParser _target;

        /// <summary>
        /// The mock empty facet filler
        /// </summary>
        private Mock<BusinessLayer.Report.IEmptyFacetFiller> _mockEmptyFacetFiller;

        /// <summary>
        /// The mock chart result parser
        /// </summary>
        private Mock<BusinessLayer.Report.IChartResultParser> _mockChartResultParser;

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
            _mockEmptyFacetFiller = new Mock<BusinessLayer.Report.IEmptyFacetFiller>();
            _mockChartResultParser = new Mock<BusinessLayer.Report.IChartResultParser>();
            _target = new ExportResultParser("LI", _mockEmptyFacetFiller.Object, _mockChartResultParser.Object)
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
        /// Scenario: Test method of parsing the data for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForWeekly()
        {
            //Arrange
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacets);

            //Act
            var actual = _target.Parse(SolrWeekResult, GetSearchReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.ExportData.Count);
            Assert.AreEqual(2021, actual.ExportData.ElementAt(0).Year);
            Assert.AreEqual(10, actual.ExportData.ElementAt(0).SearchesTotal);
            Assert.AreEqual(1, actual.ExportData.ElementAt(0).SearchTypeId);
            Assert.AreEqual(3, actual.ExportData.ElementAt(0).Subtype);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export monthly
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForMonthly()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = AppUsageIndex.Month;
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacetsForMonth);

            //Act
            var actual = _target.Parse(SolrMonthlyResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.ExportData.Count);
            Assert.AreEqual(2021, actual.ExportData.ElementAt(0).Year);
            Assert.AreEqual(10, actual.ExportData.ElementAt(0).SearchesTotal);
            Assert.AreEqual(1, actual.ExportData.ElementAt(0).SearchTypeId);
            Assert.AreEqual(3, actual.ExportData.ElementAt(0).Subtype);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export Quarterly 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForQuarterly()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = AppUsageIndex.Quarter;
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacetsForQuarter);

            //Act
            var actual = _target.Parse(SolrQuarterlyResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.ExportData.Count);
            Assert.AreEqual(2021, actual.ExportData.ElementAt(0).Year);
            Assert.AreEqual(10, actual.ExportData.ElementAt(0).SearchesTotal);
            Assert.AreEqual(1, actual.ExportData.ElementAt(0).SearchTypeId);
            Assert.AreEqual(1, actual.ExportData.ElementAt(0).Subtype);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export yearly
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseTestForYearly()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = AppUsageIndex.Year;
            _mockEmptyFacetFiller.Setup(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacets);

            //Act
            var actual = _target.Parse(SolrYearResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.ExportData.Count);
            Assert.AreEqual(2021, actual.ExportData.ElementAt(0).Year);
            Assert.AreEqual(10, actual.ExportData.ElementAt(0).SearchesTotal);
            Assert.AreEqual(1, actual.ExportData.ElementAt(0).SearchTypeId);
            Assert.AreEqual(3, actual.ExportData.ElementAt(0).Subtype);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export year for previous year
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseYearForPreviousYearTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = AppUsageIndex.Year;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.SetupSequence(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacetsForPreviousYear).Returns(RefillFacets);

            //Act
            var actual = _target.Parse(SolrYearForPreviousYearResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(9, actual.ExportData.Count);
            Assert.AreEqual(2021, actual.ExportData.ElementAt(0).Year);
            Assert.AreEqual(10, actual.ExportData.ElementAt(0).SearchesTotal);
            Assert.AreEqual(1, actual.ExportData.ElementAt(0).SearchTypeId);
            Assert.AreEqual(3, actual.ExportData.ElementAt(0).Subtype);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export the unique users weekly for previous year
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseUniqueUsersWeeklyForPreviousYearTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockEmptyFacetFiller.SetupSequence(x => x.RefillFacets(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<Dictionary<string, JsonFacet>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<Dictionary<string, int>>(), It.IsAny<string>())).Returns(RefillFacetsUniqueUsersForPreviousYear).Returns(RefillFacetsForUniqueUsers);

            //Act
            var actual = _target.Parse(SolrUniqueUsersWeeklyForPreviousYearResult, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.ExportUniqueUserReportData.Count);
            Assert.AreEqual(2021, actual.ExportUniqueUserReportData.ElementAt(0).Year);
            Assert.AreEqual(2, actual.ExportUniqueUserReportData.ElementAt(0).UniqueUsers);
            Assert.AreEqual(1, actual.ExportUniqueUserReportData.ElementAt(0).SearchTypeId);
            Assert.AreEqual(3, actual.ExportUniqueUserReportData.ElementAt(0).Subtype);
            Assert.AreEqual(7, actual.ExportPreviousYearUniqueUserReportData.Count);
            Assert.AreEqual(2020, actual.ExportPreviousYearUniqueUserReportData.ElementAt(0).Year);
            Assert.AreEqual(2, actual.ExportPreviousYearUniqueUserReportData.ElementAt(0).UniqueUsers);
            Assert.AreEqual(1, actual.ExportPreviousYearUniqueUserReportData.ElementAt(0).SearchTypeId);
            Assert.AreEqual(3, actual.ExportPreviousYearUniqueUserReportData.ElementAt(0).Subtype);
        }

        /// <summary>
        /// Scenario: Test method of parsing the data for export 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseNullTest()
        {
            //Act
            var actual = _target.Parse(ExportResultParserTestData.SolrNullResult, GetSearchReportRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total searches per segment chart data for export 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseTotalSearchesPerSegmentChartDataNullTest()
        {
            //Act
            var actual = _target.ParseTotalSearchesPerSegmentChartData(ExportResultParserTestData.SolrNullResult);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing the total searches per segment chart data for export 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseTotalSearchesPerSegmentChartDataTest()
        {
            //Arrange
            _mockChartResultParser.Setup(x => x.ParseSegmentReport(It.IsAny<SolrResult>())).Returns(SearchesPerSegmentData);

            //Act
            var actual = _target.ParseTotalSearchesPerSegmentChartData(SearchPerSegmentFacetResult);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchesPerSegmentData.Count, actual.ExportSegmentChartData.Count);
            Assert.AreEqual(SearchesPerSegmentData.ElementAt(0).Count, actual.ExportSegmentChartData.ElementAt(0).Count);
            Assert.AreEqual(SearchesPerSegmentData.ElementAt(0).Name, actual.ExportSegmentChartData.ElementAt(0).Name);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the search per segment facet result.
        /// </summary>
        /// <value>
        /// The search per segment facet result.
        /// </value>
        public static SolrResult SearchPerSegmentFacetResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 6,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "CustomerSegmentUnit", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 6, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.CustomerSegment,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "Reprorights"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "Legal"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the searches per segment data.
        /// </summary>
        /// <value>
        /// The searches per segment data.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the get search report request.
        /// </summary>
        /// <value>
        /// The get search report request.
        /// </value>
        private static SearchReportRequest GetSearchReportRequest
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 02, 23),
                    EndDate = new DateTime(2022, 01, 24),
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the solr week result.
        /// </summary>
        /// <value>
        /// The solr week result.
        /// </value>
        private static SolrResult SolrWeekResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year,Week,SearchTypeID",
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 33,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1
                                                                    ,Value = 1
                                                                }
                                                            }
                                                        },Value = "3"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 46,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 18,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 34,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr monthly result.
        /// </summary>
        /// <value>
        /// The solr monthly result.
        /// </value>
        private static SolrResult SolrMonthlyResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year,Month,SearchTypeID",
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 33,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1
                                                                    ,Value = 1
                                                                }
                                                            }
                                                        },Value = "11"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 46,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 18,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "12"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 34,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr quarterly result.
        /// </summary>
        /// <value>
        /// The solr quarterly result.
        /// </value>
        private static SolrResult SolrQuarterlyResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year,Quarter,SearchTypeID",
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 33,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1
                                                                    ,Value = 1
                                                                }
                                                            }
                                                        },Value = "3"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 46,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 18,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 34,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr year result.
        /// </summary>
        /// <value>
        /// The solr year result.
        /// </value>
        private static SolrResult SolrYearResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year,SearchTypeID",
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr year for previous year result.
        /// </summary>
        /// <value>
        /// The solr year for previous year result.
        /// </value>
        private static SolrResult SolrYearForPreviousYearResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year,SearchTypeID",
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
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
        private static ICollection<JsonFacetBucket> RefillFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 33,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1
                                                                    ,Value = 1
                                                                }
                                                            }
                                                        },Value = "3"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 46,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 18,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
            new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 34,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 8,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "22"
                                                                        },new JsonFacetBucket
                                                                        {
                                                                            Count = 15,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,Value = "52"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
        };

        /// <summary>
        /// Gets the refill facets for month.
        /// </summary>
        /// <value>
        /// The refill facets for month.
        /// </value>
        private static ICollection<JsonFacetBucket> RefillFacetsForMonth => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10,
                HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Month,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "3"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 46,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 18,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                },Value = "2021"
            },
            new JsonFacetBucket
            {
                Count = 10,
                HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Month,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 34,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "1"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                },
                Value = "2022"
            }
        };

        /// <summary>
        /// Gets the refill facets for quarter.
        /// </summary>
        /// <value>
        /// The refill facets for quarter.
        /// </value>
        private static ICollection<JsonFacetBucket> RefillFacetsForQuarter => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10,
                HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Quarter,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "1"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 46,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 18,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                },Value = "2021"
            },
            new JsonFacetBucket
            {
                Count = 10,
                HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Quarter,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 34,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "1"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                },
                Value = "2022"
            }
        };

        /// <summary>
        /// Gets the refill facets for previous year.
        /// </summary>
        /// <value>
        /// The refill facets for previous year.
        /// </value>
        private static ICollection<JsonFacetBucket> RefillFacetsForPreviousYear => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10,
                HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Week,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "3"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 46,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 18,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                },Value = "2021"
            },
            new JsonFacetBucket
            {
                Count = 10,
                HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Week,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "3"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 46,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                    {
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 10,
                                                            HasSubFacets = false,
                                                            SubFacets = null,Value = "1"},
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 8,
                                                            HasSubFacets = false,
                                                            SubFacets = null,Value = "22"
                                                        },new JsonFacetBucket
                                                        {
                                                            Count = 18,
                                                            HasSubFacets = false,
                                                            SubFacets = null,Value = "52"
                                                        }
                                                    },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                },Value = "2021"
            },
            new JsonFacetBucket
            {
                Count = 10,
                HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Week,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 34,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "1"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                },
                Value = "2022"
            }
        };

        /// <summary>
        /// Gets the refill facets for unique users.
        /// </summary>
        /// <value>
        /// The refill facets for unique users.
        /// </value>
        private static ICollection<JsonFacetBucket> RefillFacetsForUniqueUsers => new List<JsonFacetBucket>
        {
             new JsonFacetBucket
             {
                 Count = 10,
                 HasSubFacets = false,
                 SubFacets = new Dictionary<string, JsonFacet>
                 {
                     {
                         AppUsageIndex.Week,
                         new JsonFacet
                         {
                             AllBuckets = 0,
                             Buckets = new List<JsonFacetBucket>
                             {
                                 new JsonFacetBucket
                                 {
                                     Count = 10,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },Value = "1"},
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },Value = "2"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1
                                                 ,Value = 1
                                             }
                                         }
                                     },Value = "3"
                                 },
                                 new JsonFacetBucket
                                 {
                                     Count = 11,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },
                                                         Value = "6"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1,
                                                 Value = 1
                                             }
                                         }
                                     },Value = "4"
                                 }
                             },
                             HasSingleValue = false,
                             NumberOfBuckets = 1,
                             Value = 1
                         }
                     }
                 },Value = "2021"
             },
             new JsonFacetBucket
             {
                 Count = 10,
                 HasSubFacets = false,
                 SubFacets = new Dictionary<string, JsonFacet>
                 {
                     {
                         AppUsageIndex.Week,
                         new JsonFacet
                         {
                             AllBuckets = 0,
                             Buckets = new List<JsonFacetBucket>
                             {
                                 new JsonFacetBucket
                                 {
                                     Count = 10,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },
                                                         Value = "5"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1,
                                                 Value = 1
                                             }
                                         }
                                     },Value = "1"
                                 }
                             },
                             HasSingleValue = false,
                             NumberOfBuckets = 1,
                             Value = 1
                         }
                     }
                 },
                 Value = "2022"
             }
        };

        /// <summary>
        /// Gets the refill facets unique users for previous year.
        /// </summary>
        /// <value>
        /// The refill facets unique users for previous year.
        /// </value>
        private static ICollection<JsonFacetBucket> RefillFacetsUniqueUsersForPreviousYear => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
             {
                 Count = 10,
                 HasSubFacets = false,
                 SubFacets = new Dictionary<string, JsonFacet>
                 {
                     {
                         AppUsageIndex.Week,
                         new JsonFacet
                         {
                             AllBuckets = 0,
                             Buckets = new List<JsonFacetBucket>
                             {
                                 new JsonFacetBucket
                                 {
                                     Count = 10,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },Value = "1"},
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },Value = "2"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1
                                                 ,Value = 1
                                             }
                                         }
                                     },Value = "3"
                                 },
                                 new JsonFacetBucket
                                 {
                                     Count = 11,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },
                                                         Value = "6"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1,
                                                 Value = 1
                                             }
                                         }
                                     },Value = "4"
                                 }
                             },
                             HasSingleValue = false,
                             NumberOfBuckets = 1,
                             Value = 1
                         }
                     }
                 },Value = "2020"
             },
            new JsonFacetBucket
             {
                 Count = 10,
                 HasSubFacets = false,
                 SubFacets = new Dictionary<string, JsonFacet>
                 {
                     {
                         AppUsageIndex.Week,
                         new JsonFacet
                         {
                             AllBuckets = 0,
                             Buckets = new List<JsonFacetBucket>
                             {
                                 new JsonFacetBucket
                                 {
                                     Count = 10,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },Value = "1"},
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },Value = "2"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1
                                                 ,Value = 1
                                             }
                                         }
                                     },Value = "3"
                                 },
                                 new JsonFacetBucket
                                 {
                                     Count = 11,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },
                                                         Value = "6"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1,
                                                 Value = 1
                                             }
                                         }
                                     },Value = "4"
                                 }
                             },
                             HasSingleValue = false,
                             NumberOfBuckets = 1,
                             Value = 1
                         }
                     }
                 },Value = "2021"
             },
            new JsonFacetBucket
             {
                 Count = 10,
                 HasSubFacets = false,
                 SubFacets = new Dictionary<string, JsonFacet>
                 {
                     {
                         AppUsageIndex.Week,
                         new JsonFacet
                         {
                             AllBuckets = 0,
                             Buckets = new List<JsonFacetBucket>
                             {
                                 new JsonFacetBucket
                                 {
                                     Count = 10,
                                     HasSubFacets = false,
                                     SubFacets = new Dictionary<string, JsonFacet>
                                     {
                                         {
                                             AppUsageIndex.SearchTypeId,
                                             new JsonFacet
                                             {
                                                 AllBuckets = 0,
                                                 Buckets = new List<JsonFacetBucket>
                                                 {
                                                     new JsonFacetBucket
                                                     {
                                                         Count = 10,
                                                         HasSubFacets = false,
                                                         SubFacets = new Dictionary<string, JsonFacet>
                                                         {
                                                             {
                                                                 "UniqueUsers",
                                                                 new JsonFacet
                                                                 {
                                                                     Value = 2
                                                                 }
                                                             }
                                                         },
                                                         Value = "5"
                                                     }
                                                 },
                                                 HasSingleValue = false,
                                                 NumberOfBuckets = 1,
                                                 Value = 1
                                             }
                                         }
                                     },Value = "1"
                                 }
                             },
                             HasSingleValue = false,
                             NumberOfBuckets = 1,
                             Value = 1
                         }
                     }
                 },
                 Value = "2022"
             }
        };

        /// <summary>
        /// Gets the solr unique users weekly for previous year result.
        /// </summary>
        /// <value>
        /// The solr unique users weekly for previous year result.
        /// </value>
        private static SolrResult SolrUniqueUsersWeeklyForPreviousYearResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year,Week,SearchTypeID",
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    "UniqueUsers",
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 2
                                                                                    }
                                                                                }
                                                                            },Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    "UniqueUsers",
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 2
                                                                                    }
                                                                                }
                                                                            },Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1
                                                                    ,Value = 1
                                                                }
                                                            }
                                                        },Value = "3"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 11,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    "UniqueUsers",
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 2
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "6"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    "UniqueUsers",
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 2
                                                                                    }
                                                                                }
                                                                            },Value = "1"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    "UniqueUsers",
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 2
                                                                                    }
                                                                                }
                                                                            },Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1
                                                                    ,Value = 1
                                                                }
                                                            }
                                                        },Value = "3"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 11,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    "UniqueUsers",
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 2
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "6"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SearchTypeId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    "UniqueUsers",
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 2
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "5"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        #endregion
    }
}
