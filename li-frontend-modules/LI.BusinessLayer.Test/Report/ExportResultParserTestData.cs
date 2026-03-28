using LI.BusinessLayer.Report.SourceUsage;
using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Export Result parser test data provider class.
    /// </summary>
    public static class ExportResultParserTestData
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
                    IsPublicationTitleAvailable = false,
                    IsSingleCompanySelectedWithMultipleDepartment = false
                };
            }
        }

        /// <summary>
        /// Gets the export request data solr without facet key.
        /// </summary>
        /// <value>
        /// The export request data solr without facet key.
        /// </value>
        public static ExportRequest ExportRequestDataSolrWithoutFacetKey
        {
            get
            {
                return new ExportRequest
                {
                    IsPublicationTitleAvailable = false,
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
                    IsPublicationTitleAvailable = true,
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
                    IsPublicationTitleAvailable = false,
                    IsSingleCompanySelectedWithMultipleDepartment = true
                };
            }
        }

        /// <summary>
        /// Gets the export request null data.
        /// </summary>
        /// <value>
        /// The export request null data.
        /// </value>
        public static ExportRequest ExportRequestNullData
        {
            get { return null; }

        }

        /// <summary>
        /// Gets the result.
        /// </summary>
        /// <value>
        /// The result.
        /// </value>
        public static SolrResult SolrNullResult
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the result.
        /// </summary>
        /// <value>
        /// The result.
        /// </value>
        public static SolrResult SolrWeekResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"Year,Week,SearchTypeID", new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                    new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Week,new JsonFacet{AllBuckets = 0,Buckets =
                    new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,
                    new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets =
                    new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet{Value = 2}}},Value = "5"},new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets =
                    new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet{Value = 2}}},Value = "5"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1} }},Value = "3"},
                    new JsonFacetBucket { Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,new JsonFacet{AllBuckets = 0,Buckets =
                    new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "6"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1} }},Value = "2"}},
                    HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2015"},new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Week,
                    new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,
                    new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "5"}},HasSingleValue = false,NumberOfBuckets = 1,
                    Value = 1} }},Value = "2"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2016"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr monthly result.
        /// </summary>
        /// <value>
        /// The solr monthly result.
        /// </value>
        public static SolrResult SolrMonthlyResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"Year,Month,SearchTypeID", new JsonFacet{AllBuckets = 0,Buckets =
                    new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month,new JsonFacet{AllBuckets = 0,Buckets =
                    new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,
                    new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",
                    new JsonFacet{Value = 2}}},Value = "5"},new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet{Value = 2}}},Value = "5"}},
                    HasSingleValue = false,NumberOfBuckets = 1,Value = 1} }},Value = "3"},
                    new JsonFacetBucket { Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,new JsonFacet{AllBuckets = 0,Buckets =
                    new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "6"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1} }},
                    Value = "2"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2015"},new JsonFacetBucket { Count = 10, HasSubFacets = false, SubFacets =
                    new Dictionary<string, JsonFacet>{{AppUsageIndex.Month,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets =
                    new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "5"}},
                    HasSingleValue = false,NumberOfBuckets = 1,Value = 1} }},Value = "2"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2016"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr quarter result.
        /// </summary>
        /// <value>
        /// The solr quarter result.
        /// </value>
        public static SolrResult SolrQuarterResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"Year,Quarter,SearchTypeID", new JsonFacet{AllBuckets = 0,Buckets =
                     new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Quarter,new JsonFacet{AllBuckets = 0,Buckets =
                     new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,new JsonFacet{AllBuckets = 0,Buckets =
                     new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet{Value = 2}}},Value = "5"},
                     new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet{Value = 2}}},Value = "5"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "3"},
                     new JsonFacetBucket { Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,new JsonFacet{AllBuckets = 0,Buckets =
                     new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "6"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2015"},
                     new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Quarter,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets =
                     new Dictionary<string, JsonFacet>{{AppUsageIndex.SearchTypeId,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "5"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},
                     Value = "2"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2016"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr year result.
        /// </summary>
        /// <value>
        /// The solr year result.
        /// </value>
        public static SolrResult SolrYearResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet> {{"Year,SearchTypeID", new JsonFacet {AllBuckets = 0, Buckets = null, HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr publisher and publication.
        /// </summary>
        /// <value>
        /// The solr publisher and publication.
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
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher, new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet {AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.Publisher, new JsonFacet {AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},{"Year,UniqueUsers",
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,
                        new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket {Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{AppUsageIndex.Publisher, new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}, Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1
                       }}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr source usage data without facet key.
        /// </summary>
        /// <value>
        /// The solr source usage data without facet key.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1809:AvoidExcessiveLocals")]
        public static SolrResult SolrSourceUsageDataWithoutFacetKey
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>(), Value = "Amad"},new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.UniqueUsers,new JsonFacet{Value = 2}}}, Value = "Amad"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 3}}},Value = "asasd"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>(),HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>(), Value = "3"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.UniqueUsers,new JsonFacet{Value = 2}}}, Value = "newAmd"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 3}}},Value = "4"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>(),HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "6"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>(), Value = "Amad"},new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.UniqueUsers,new JsonFacet{Value = 2}}}, Value = "newAmad"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 3}}},Value = "4"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>(),HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>(), Value = "3"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.UniqueUsers,new JsonFacet{Value = 2}}}, Value = "newAmd"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 3}}},Value = "4"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>(),HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "7"},new JsonFacetBucket{Count = 11, HasSubFacets = false,SubFacets = new Dictionary<string, JsonFacet>{{
                        AppUsageIndex.Publisher,new JsonFacet{AllBuckets = 0,Buckets = new List<JsonFacetBucket>(),HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2"}},
                        HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}},Value = "2015"}},HasSingleValue = false,NumberOfBuckets = 1,Value = 1}}}
                    }
                };
            }
        }


        /// <summary>
        /// Gets the solr publisher and publication.
        /// </summary>
        /// <value>
        /// The solr publisher and publication.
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
                        SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"},
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "10"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "4"}},HasSingleValue = false,
                        NumberOfBuckets = 1, Value = 1}}},Value = "3"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},{"CompID,UniqueUsers", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},
                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2}}}
                    }
                };
            }
        }

        /// <summary>
        /// Gets the solr publisher and publication for all department.
        /// </summary>
        /// <value>
        /// The solr publisher and publication for all department.
        /// </value>
        public static SolrResult SolrPublisherAndPublicationForAllDepartment
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>{{"Department", new JsonFacet{AllBuckets = 0, Buckets =
                        new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false,
                        SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher,
                        new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"}, new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},
                        new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"},
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "10"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "4"}},HasSingleValue = false,
                        NumberOfBuckets = 1, Value = 1}}},Value = "3"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}},{"Department,UniqueUsers", new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Year, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Month, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{
                        new JsonFacetBucket{Count = 2, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.Publisher, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource, new JsonFacet{AllBuckets = 0, Buckets = new List<JsonFacetBucket>{new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet> {{"UniqueUsers", new JsonFacet {Value = 2}}}, Value = "5"},
                        new JsonFacetBucket{Count = 10, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{"UniqueUsers",new JsonFacet {Value = 2}}},Value = "5"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "3"},new JsonFacetBucket{Count = 11, HasSubFacets = false, SubFacets = new Dictionary<string, JsonFacet>{{AppUsageIndex.DocumentSource,new JsonFacet {AllBuckets = 0, Buckets = new List<JsonFacetBucket>(), HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 1}}},Value = "2"}},
                        HasSingleValue = false, NumberOfBuckets = 1, Value = 4}}},Value = "2015"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2015}}},Value = "2"}},HasSingleValue = false, NumberOfBuckets = 1, Value = 2}}}
                    }
                };
            }
        }
        #endregion
    }
}
