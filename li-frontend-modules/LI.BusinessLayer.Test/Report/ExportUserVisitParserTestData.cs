using LI.BusinessLayer.Report.UserVisit;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    ///  ExportUserVisitParserTestData class.
    /// </summary>
    public static class ExportUserVisitParserTestData
    {
        #region TestData

        /// <summary>
        /// Gets the export request data null.
        /// </summary>
        /// <value>
        /// The export request data null.
        /// </value>
        public static ExportRequest ExportRequestDataSolr
        {
            get
            {
                return new ExportRequest
                {
                    IsSingleCompanySelectedWithMultipleDepartment = false
                };
            }
        }

        /// <summary>
        /// Gets the export request data for available publication title.
        /// </summary>
        /// <value>
        /// The export request data for available publication title.
        /// </value>
        public static ExportRequest ExportRequestDataForAvailablePublicationTitle
        {
            get
            {
                return new ExportRequest
                {
                    IsSingleCompanySelectedWithMultipleDepartment = false
                };
            }
        }

        /// <summary>
        /// Gets the export request data for all department.
        /// </summary>
        /// <value>
        /// The export request data for all department.
        /// </value>
        public static ExportRequest ExportRequestDataForAllDepartment
        {
            get
            {
                return new ExportRequest
                {
                    IsSingleCompanySelectedWithMultipleDepartment = true
                };
            }
        }

        /// <summary>
        /// Gets the solr Segment.
        /// </summary>
        /// <value>
        /// The solr Segment.
        /// </value>
        public static SolrResult SolrPublisherAndPublication
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"Year", new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month,new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.CustomerSegment, new JsonFacet {AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},{"Year,UniqueUsers",
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,
                        new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.CustomerSegment, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                       }}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr Segment.
        /// </summary>
        /// <value>
        /// The solr Segment.
        /// </value>
        public static SolrResult SolrPublisherAndPublicationForCompany
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"CompID", new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false,
                        SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"},
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "10"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "4"}},HasSingleValue = false,
                        NumberOfBuckets = 1, Value = 1}}},Value = "3"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},{"CompID,UniqueUsers", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},
                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr publisher.
        /// </summary>
        /// <value>
        /// The solr publisher.
        /// </value>
        public static SolrResult SolrPublisher
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"CompID", new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false,
                            SubFacets = new Dictionary<string, JsonFacet>{{"", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false,
                        SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"},
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "10"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "4"}},HasSingleValue = false,
                        NumberOfBuckets = 1, Value = 1}}},Value = "3"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},{"CompID,UniqueUsers", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},
                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr user.
        /// </summary>
        /// <value>
        /// The solr user.
        /// </value>
        public static SolrResult SolrUniqueUsers
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"CompID", new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false,
                            SubFacets = new Dictionary<string, JsonFacet>{{"", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false,
                        SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.UniqueUsers, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"},
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "10"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "4"}},HasSingleValue = false,
                        NumberOfBuckets = 1, Value = 1}}},Value = "3"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},{"CompID,UniqueUsers", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},
                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr user.
        /// </summary>
        /// <value>
        /// The solr user.
        /// </value>
        public static SolrResult SolrUniqueMissingUsers
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"Year", new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false,
                            SubFacets = new Dictionary<string, JsonFacet>{{"", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false,
                        SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.UniqueUsers, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "8"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2"},
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 13, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "10"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.CustomerSegment,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "4"}},HasSingleValue = false,
                        NumberOfBuckets = 1, Value = 1}}},Value = "3"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "8"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 8}}},Value = "2020"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},
                        {"Year,UniqueUsers",
                            new JsonFacet{
                                Buckets =
                                    new List<JsonFacetBucket>
                                    {
                                        new JsonFacetBucket
                                        {
                                            Count = 3,
                                            HasSubFacets = true,
                                            SubFacets = new Dictionary<string, JsonFacet>
                                            {
                                                {   AppUsageIndex.CustomerSegment,
                                                    new JsonFacet
                                                    {
                                                        AllBuckets = 0,
                                                        Buckets =  new List<JsonFacetBucket>(),
                                                        Missing = new JsonFacetBucket()
                                                        {
                                                            Count = 3,
                                                            HasSubFacets = true,
                                                            SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}}
                                                        },
                                                        Value = 5

                                                    }}
                                            },
                                            Value = "2020"
                                        },
                                        new JsonFacetBucket
                                        {
                                            Count = 6,
                                            HasSubFacets = true,
                                            SubFacets = new Dictionary<string, JsonFacet>
                                            {
                                                {   AppUsageIndex.CustomerSegment,
                                                    new JsonFacet
                                                    {
                                                        AllBuckets = 0,
                                                        Buckets =  new List<JsonFacetBucket>(),
                                                        Missing = new JsonFacetBucket()
                                                        {
                                                            Count = 8,
                                                            HasSubFacets = true,
                                                            SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 5}}}
                                                        },
                                                        Value = 19

                                                    }}
                                            },
                                            Value = "2021"
                                        }

                                    }
                            ,HasSingleValue = false, NumberOfBuckets = 1, Value = 2}}}
                    }
                };
            }
        }

        #endregion
    }
}