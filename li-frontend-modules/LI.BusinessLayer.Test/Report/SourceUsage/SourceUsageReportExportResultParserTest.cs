using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.SourceUsage
{
    /// <summary>
    /// Source usage report export result parser test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SourceUsageReportExportResultParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SourceUsageReportExportResultParser _target;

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
            _target = new SourceUsageReportExportResultParser("LI")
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
        /// Scenario: Test method of parsing source the data for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForWeekly()
        {
            //Act
            var actual = _target.ParseSourceUsage(SolrPublisherAndPublication, ExportRequestDataSolr);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.SourceUsageExportData.Count);
            Assert.AreEqual(1, actual.SourceUsageExportData.ElementAt(0).Value.Count);
            Assert.AreEqual(1, actual.SourceUsageExportData.ElementAt(1).Value.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data where key is empty for export 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceWithoutFacetKeyTest()
        {
            //Act
            var actual = _target.ParseSourceUsage(SolrSourceUsageDataWithoutFacetKey, ExportRequestDataSolrWithoutFacetKey);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.SourceUsageExportData.Count);
            Assert.AreEqual(5, actual.SourceUsageExportData.ElementAt(0).Value.Count);
        }

        /// <summary>
        /// Scenario: Test method of source usage parsing the data for export 
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ParseSourceUsageNullTest()
        {
            //Act
            var actual = _target.ParseSourceUsage(null, ExportRequestNullData);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export when single publication title selected 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForSelectedPublicationTitle()
        {
            //Act
            var actual = _target.ParseSourceUsage(SolrPublisherAndPublicationForCompanyForTotalUsage, ExportRequestDataForAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.SourceUsageExportData.Count);
            Assert.AreEqual(3, actual.SourceUsageExportData.ElementAt(0).Value.Count);
            Assert.AreEqual(2, actual.SourceUsageExportData.ElementAt(1).Value.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing source the data for export when all department selected with single company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseSourceTestForAllDepartment()
        {
            //Act
            var actual = _target.ParseSourceUsage(SolrPublisherAndPublicationForAllDepartment, ExportRequestDataForAllDepartment);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.SourceUsageExportData.Count);
            Assert.AreEqual(2, actual.SourceUsageExportData.ElementAt(0).Value.Count);
            Assert.AreEqual(1, actual.SourceUsageExportData.ElementAt(1).Value.Count);
        }

        /// <summary>
        /// Scenario: Test method of parsing unique user source the data for export when single publication title selected 
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ParseUniqueUserSourceTestForSelectedPublicationTitle()
        {
            //Arrange
            var request = ExportRequestDataForAvailablePublicationTitle;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.ParseSourceUsage(SolrPublisherAndPublicationForCompanyForUniqueUser, request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.SourceUsageExportData.Count);
            Assert.AreEqual(3, actual.SourceUsageExportData.ElementAt(0).Value.Count);
            Assert.AreEqual(2, actual.SourceUsageExportData.ElementAt(1).Value.Count);
        }

        #endregion

        #region TempData

        /// <summary>
        /// Gets the export request data null.
        /// </summary>
        /// <value>
        /// The export request data null.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestDataSolr => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            IsPublicationTitleAvailable = false,
            IsCompanySelected = false
        };

        /// <summary>
        /// Gets the export request data solr without facet key.
        /// </summary>
        /// <value>
        /// The export request data solr without facet key.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestDataSolrWithoutFacetKey => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            IsPublicationTitleAvailable = false,
            IsCompanySelected = false
        };

        /// <summary>
        /// Gets the export request data for available publication title.
        /// </summary>
        /// <value>
        /// The export request data for available publication title.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestDataForAvailablePublicationTitle => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            IsPublicationTitleAvailable = true,
            IsCompanySelected = false
        };

        /// <summary>
        /// Gets the export request data for all department.
        /// </summary>
        /// <value>
        /// The export request data for all department.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestDataForAllDepartment => new Model.BusinessModel.Reports.SourceUsage.ExportRequest
        {
            IsPublicationTitleAvailable = false,
            IsCompanySelected = true
        };

        /// <summary>
        /// Gets the export request null data.
        /// </summary>
        /// <value>
        /// The export request null data.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestNullData => null;

        /// <summary>
        /// Gets the solr publisher and publication.
        /// </summary>
        /// <value>
        /// The solr publisher and publication.
        /// </value>
        public static SolrResult SolrPublisherAndPublicationForCompanyForTotalUsage => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "CompID", new JsonFacet
                        {
                            AllBuckets = 0, Buckets =
                                new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket
                                    {
                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                        {
                                            {
                                                AppUsageIndex.Year, new JsonFacet
                                                {
                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                    {
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 2, HasSubFacets = false,
                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                            {
                                                                {
                                                                    AppUsageIndex.Month, new JsonFacet
                                                                    {
                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket
                                                                            {
                                                                                Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                {
                                                                                    {
                                                                                        AppUsageIndex.Publisher,
                                                                                        new JsonFacet
                                                                                        {
                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                            {
                                                                                                new JsonFacetBucket
                                                                                                {
                                                                                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                    {
                                                                                                        {
                                                                                                            AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                            {
                                                                                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                                {
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "5"}, new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "5"}
                                                                                                                },
                                                                                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                            }
                                                                                                        }
                                                                                                    },
                                                                                                    Value = "3"
                                                                                                },
                                                                                                new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                                            },
                                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                        }
                                                                                    }
                                                                                },
                                                                                Value = "2"
                                                                            }
                                                                        },
                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                    }
                                                                }
                                                            },
                                                            Value = "2022"
                                                        },
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                            {
                                                                {
                                                                    AppUsageIndex.Month, new JsonFacet
                                                                    {
                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket
                                                                            {
                                                                                Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                {
                                                                                    {
                                                                                        AppUsageIndex.Publisher, new JsonFacet
                                                                                        {
                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                            {
                                                                                                new JsonFacetBucket
                                                                                                {
                                                                                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                    {
                                                                                                        {
                                                                                                            AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                            {
                                                                                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                                {
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "5"},
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "5"}
                                                                                                                },
                                                                                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                            }
                                                                                                        }
                                                                                                    },
                                                                                                    Value = "10"
                                                                                                },
                                                                                                new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "4"}
                                                                                            },
                                                                                            HasSingleValue = false,
                                                                                            NumberOfBuckets = 1, Value = 1
                                                                                        }
                                                                                    }
                                                                                },
                                                                                Value = "3"
                                                                            }
                                                                        },
                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                    }
                                                                }
                                                            },
                                                            Value = "2022"
                                                        }
                                                    },
                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 2022
                                                }
                                            }
                                        },
                                        Value = "2"
                                    }
                                },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                        }
                    },
                    {
                        "CompID,DocumentSource", new JsonFacet
                        {
                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Year, new JsonFacet
                                            {
                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.Month, new JsonFacet
                                                                {
                                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.Publisher, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                        {
                                                                                            new JsonFacetBucket
                                                                                            {
                                                                                                Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                {
                                                                                                    {
                                                                                                        AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                        {
                                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                            {
                                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "5"},
                                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "5"}
                                                                                                            },
                                                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                        }
                                                                                                    }
                                                                                                },
                                                                                                Value = "3"
                                                                                            },
                                                                                            new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                                        },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                }
                                                            }
                                                        },
                                                        Value = "2022"
                                                    }
                                                },
                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 2022
                                            }
                                        }
                                    },
                                    Value = "2"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 2
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr publisher and publication for company for unique user.
        /// </summary>
        /// <value>
        /// The solr publisher and publication for company for unique user.
        /// </value>
        public static SolrResult SolrPublisherAndPublicationForCompanyForUniqueUser => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "CompID", new JsonFacet
                        {
                            AllBuckets = 0, Buckets =
                                new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket
                                    {
                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                        {
                                            {
                                                AppUsageIndex.Year, new JsonFacet
                                                {
                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                    {
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 2, HasSubFacets = false,
                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                            {
                                                                {
                                                                    AppUsageIndex.Month, new JsonFacet
                                                                    {
                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket
                                                                            {
                                                                                Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                {
                                                                                    {
                                                                                        AppUsageIndex.Publisher,
                                                                                        new JsonFacet
                                                                                        {
                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                            {
                                                                                                new JsonFacetBucket
                                                                                                {
                                                                                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                    {
                                                                                                        {
                                                                                                            AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                            {
                                                                                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                                {
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                                                },
                                                                                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                            }
                                                                                                        }
                                                                                                    },
                                                                                                    Value = "3"
                                                                                                },
                                                                                                new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                                            },
                                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                        }
                                                                                    }
                                                                                },
                                                                                Value = "2"
                                                                            }
                                                                        },
                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                    }
                                                                }
                                                            },
                                                            Value = "2022"
                                                        },
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                            {
                                                                {
                                                                    AppUsageIndex.Month, new JsonFacet
                                                                    {
                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket
                                                                            {
                                                                                Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                {
                                                                                    {
                                                                                        AppUsageIndex.Publisher, new JsonFacet
                                                                                        {
                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                            {
                                                                                                new JsonFacetBucket
                                                                                                {
                                                                                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                    {
                                                                                                        {
                                                                                                            AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                            {
                                                                                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                                {
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                                                },
                                                                                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                            }
                                                                                                        }
                                                                                                    },
                                                                                                    Value = "10"
                                                                                                },
                                                                                                new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "4"}
                                                                                            },
                                                                                            HasSingleValue = false,
                                                                                            NumberOfBuckets = 1, Value = 1
                                                                                        }
                                                                                    }
                                                                                },
                                                                                Value = "3"
                                                                            }
                                                                        },
                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                    }
                                                                }
                                                            },
                                                            Value = "2022"
                                                        }
                                                    },
                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 2022
                                                }
                                            }
                                        },
                                        Value = "2"
                                    }
                                },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                        }
                    },
                    {
                        "CompID,UniqueUsers", new JsonFacet
                        {
                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Year, new JsonFacet
                                            {
                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.Month, new JsonFacet
                                                                {
                                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.Publisher, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                        {
                                                                                            new JsonFacetBucket
                                                                                            {
                                                                                                Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                {
                                                                                                    {
                                                                                                        AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                        {
                                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                            {
                                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                                            },
                                                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                        }
                                                                                                    }
                                                                                                },
                                                                                                Value = "3"
                                                                                            },
                                                                                            new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                                        },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                }
                                                            }
                                                        },
                                                        Value = "2022"
                                                    }
                                                },
                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 2022
                                            }
                                        }
                                    },
                                    Value = "2"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 2
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr publisher and publication for all department.
        /// </summary>
        /// <value>
        /// The solr publisher and publication for all department.
        /// </value>
        public static SolrResult SolrPublisherAndPublicationForAllDepartment => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Department", new JsonFacet
                        {
                            AllBuckets = 0, Buckets =
                                new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket
                                    {
                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                        {
                                            {
                                                AppUsageIndex.Year, new JsonFacet
                                                {
                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                    {
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 2, HasSubFacets = false,
                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                            {
                                                                {
                                                                    AppUsageIndex.Month, new JsonFacet
                                                                    {
                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket
                                                                            {
                                                                                Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                {
                                                                                    {
                                                                                        AppUsageIndex.Publisher,
                                                                                        new JsonFacet
                                                                                        {
                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                            {
                                                                                                new JsonFacetBucket
                                                                                                {
                                                                                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                    {
                                                                                                        {
                                                                                                            AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                            {
                                                                                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                                {
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                                                },
                                                                                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                            }
                                                                                                        }
                                                                                                    },
                                                                                                    Value = "3"
                                                                                                },
                                                                                                new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                                            },
                                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                        }
                                                                                    }
                                                                                },
                                                                                Value = "2"
                                                                            }
                                                                        },
                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                    }
                                                                }
                                                            },
                                                            Value = "2022"
                                                        },
                                                        new JsonFacetBucket
                                                        {
                                                            Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                            {
                                                                {
                                                                    AppUsageIndex.Month, new JsonFacet
                                                                    {
                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket
                                                                            {
                                                                                Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                {
                                                                                    {
                                                                                        AppUsageIndex.Publisher, new JsonFacet
                                                                                        {
                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                            {
                                                                                                new JsonFacetBucket
                                                                                                {
                                                                                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                    {
                                                                                                        {
                                                                                                            AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                            {
                                                                                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                                {
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                                                                                                                    new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                                                },
                                                                                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                            }
                                                                                                        }
                                                                                                    },
                                                                                                    Value = "10"
                                                                                                },
                                                                                                new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "4"}
                                                                                            },
                                                                                            HasSingleValue = false,
                                                                                            NumberOfBuckets = 1, Value = 1
                                                                                        }
                                                                                    }
                                                                                },
                                                                                Value = "3"
                                                                            }
                                                                        },
                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                    }
                                                                }
                                                            },
                                                            Value = "2022"
                                                        }
                                                    },
                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 2022
                                                }
                                            }
                                        },
                                        Value = "2"
                                    }
                                },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                        }
                    },
                    {
                        "Department,UniqueUsers", new JsonFacet
                        {
                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Year, new JsonFacet
                                            {
                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.Month, new JsonFacet
                                                                {
                                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.Publisher, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                        {
                                                                                            new JsonFacetBucket
                                                                                            {
                                                                                                Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                                {
                                                                                                    {
                                                                                                        AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                        {
                                                                                                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                                            {
                                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                                            },
                                                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                        }
                                                                                                    }
                                                                                                },
                                                                                                Value = "3"
                                                                                            },
                                                                                            new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                                        },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 4
                                                                }
                                                            }
                                                        },
                                                        Value = "2022"
                                                    }
                                                },
                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 2022
                                            }
                                        }
                                    },
                                    Value = "2"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 2
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr source usage data without facet key.
        /// </summary>
        /// <value>
        /// The solr source usage data without facet key.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1809:AvoidExcessiveLocals")]
        public static SolrResult SolrSourceUsageDataWithoutFacetKey => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Year, new JsonFacet
                        {
                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month, new JsonFacet
                                            {
                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.Publisher, new JsonFacet
                                                                {
                                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.DocumentSource, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                        {
                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>(), Value = "Amad"}, new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.UniqueUsers, new JsonFacet {Value = 2}}}, Value = "Amad"}
                                                                                        },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 3
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "asasd"
                                                                        },
                                                                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.DocumentSource, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                        {
                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>(), Value = "3"},
                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.UniqueUsers, new JsonFacet {Value = 2}}}, Value = "newAmd"}
                                                                                        },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 3
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "4"
                                                                        },
                                                                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                    },
                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "6"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.Publisher, new JsonFacet
                                                                {
                                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.DocumentSource, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                        {
                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>(), Value = "Amad"}, new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.UniqueUsers, new JsonFacet {Value = 2}}}, Value = "newAmad"}
                                                                                        },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 3
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "4"
                                                                        },
                                                                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"},
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.DocumentSource, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                                        {
                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>(), Value = "3"},
                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.UniqueUsers, new JsonFacet {Value = 2}}}, Value = "newAmd"}
                                                                                        },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 3
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "4"
                                                                        },
                                                                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.DocumentSource, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                                    },
                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "7"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.Publisher, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}
                                                            }
                                                        },
                                                        Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr publisher and publication.
        /// </summary>
        /// <value>
        /// The solr publisher and publication.
        /// </value>
        public static SolrResult SolrPublisherAndPublication => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0, Buckets =
                                new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket
                                    {
                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                        {
                                            {
                                                AppUsageIndex.Month, new JsonFacet
                                                {
                                                    AllBuckets = 0, Buckets =
                                                        new List<JsonFacetBucket>
                                                        {
                                                            new JsonFacetBucket
                                                            {
                                                                Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                {
                                                                    {
                                                                        AppUsageIndex.Publisher, new JsonFacet
                                                                        {
                                                                            AllBuckets = 0, Buckets =
                                                                                new List<JsonFacetBucket>
                                                                                {
                                                                                    new JsonFacetBucket
                                                                                    {
                                                                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                        {
                                                                                            {
                                                                                                AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                {
                                                                                                    AllBuckets = 0, Buckets =
                                                                                                        new List<JsonFacetBucket>
                                                                                                        {
                                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                                                                                                            new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                                        },
                                                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                }
                                                                                            }
                                                                                        },
                                                                                        Value = "3"
                                                                                    },
                                                                                    new JsonFacetBucket
                                                                                    {
                                                                                        Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                                        {
                                                                                            {
                                                                                                AppUsageIndex.DocumentSource, new JsonFacet
                                                                                                {
                                                                                                    AllBuckets = 0, Buckets =
                                                                                                        new List<JsonFacetBucket>(),
                                                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                                }
                                                                                            }
                                                                                        },
                                                                                        Value = "2"
                                                                                    }
                                                                                },
                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                        }
                                                                    }
                                                                },
                                                                Value = "3"
                                                            },
                                                            new JsonFacetBucket
                                                            {
                                                                Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                {
                                                                    {
                                                                        AppUsageIndex.Publisher, new JsonFacet
                                                                        {
                                                                            AllBuckets = 0, Buckets =
                                                                                new List<JsonFacetBucket>(),
                                                                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                        }
                                                                    }
                                                                },
                                                                Value = "2"
                                                            }
                                                        },
                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                }
                                            }
                                        },
                                        Value = "2022"
                                    }
                                },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                        }
                    },
                    {
                        "Year,UniqueUsers",
                        new JsonFacet
                        {
                            AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.Publisher,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0, Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.DocumentSource, new JsonFacet
                                                                                    {
                                                                                        AllBuckets = 0, Buckets =
                                                                                            new List<JsonFacetBucket>
                                                                                            {
                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                                                                                                new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}
                                                                                            },
                                                                                        HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "3"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.DocumentSource,
                                                                                    new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}
                                                                                }
                                                                            },
                                                                            Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.Publisher, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}
                                                },
                                                HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                        }
                    }
                }
            }
        };

        #endregion
    }
}
