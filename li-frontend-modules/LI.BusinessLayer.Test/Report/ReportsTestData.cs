using LI.BusinessLayer.Report.SourceUsage;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Report test data class
    /// </summary>
    public static class ReportTestData
    {
        #region Properties

        /// <summary>
        /// Gets the user visit report request.
        /// </summary>
        /// <value>
        /// The user visit report request.
        /// </value>
        public static Model.BusinessModel.Reports.UserVisitReportRequest UserVisitReportRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new Model.BusinessModel.Reports.UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    SearchTypeIds = new List<string> { "31", "32", "34" },
                    FilterQueryData = new List<string>()
                };
            }
        }

        /// <summary>
        /// Gets the get application usage report request.
        /// </summary>
        /// <value>
        /// The get application usage report request.
        /// </value>
        public static ApplicationUsageReportRequest ApplicationUsageReportRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" },
                    FilterQueryData = new List<string>()
                };
            }
        }

        /// <summary>
        /// Gets the application usage report request without company identifier.
        /// </summary>
        /// <value>
        /// The application usage report request without company identifier.
        /// </value>
        public static ApplicationUsageReportRequest ApplicationUsageReportRequestWithoutCompanyId
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new ApplicationUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    SearchTypeIds = new List<string> { "31", "32", "34" }
                };
            }
        }

        /// <summary>
        /// Gets the export request.
        /// </summary>
        /// <value>
        /// The export request.
        /// </value>
        public static ExportRequest ExportRequest => new ExportRequest { SourceUsageReportRequest = SourceUsageReportRequest };

        /// <summary>
        /// Gets the export user request.
        /// </summary>
        /// <value>
        /// The export user request.
        /// </value>
        public static BusinessLayer.Report.UserVisit.ExportRequest ExportUserRequest => new BusinessLayer.Report.UserVisit.ExportRequest
        {
            UserVisitReportRequest = UserVisitReportRequest
        };

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0",
                    FilterQueryData = new List<string>()
                };
            }
        }

        /// <summary>
        /// Gets the get source usage report publisher user request.
        /// </summary>
        /// <value>
        /// The get source usage report publisher user request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportForPublisherUserRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0",
                    IsPublisher = true,
                    FilterQueryData = new List<string>()
                };
            }
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources list.
        /// </value>
        public static List<string> Sources
        {
            get
            {
                var sourceList = new List<string>
                {
                    "test1",
                    "test2"
                };
                return sourceList;
            }
        }

        /// <summary>
        /// Gets the public sources.
        /// </summary>
        /// <value>
        /// The public sources.
        /// </value>
        public static ICollection<string> PublicSources => new List<string>
        {
            "ACM", "Beleidsonderzoek Online", "Blog - BirdBuzz", "Blog - Kluwer Arbitration Blog", "Blog - Kluwer Copyright Blog", "Blog - Overwater",  "DNB - Nieuws", "Europese Unie", "Openbaar Ministerie", "Overheid.nl - Lagere overheden", "Overheid.nl", "Reclameboek.nl", "Rechtspraak.nl", "Tuchtrecht.nl", "VvERecht.nl", "wetten.nl"
        };

        /// <summary>
        /// Gets the public access codes.
        /// </summary>
        /// <value>
        /// The public access codes.
        /// </value>
        public static ICollection<string> PublicAccessCodes => new List<string>
        {
            "_FREE_", "KLU_SEW JEG1", "_FREE_NW_", "BJU_RENR_NW", "BJU_REM_NW", "BJU_ARBAC_NW", "BJU_ELR_NW", "BJU_NALL_NW", "BJU_FR_NW", "DIV_BLOGS_NW", "BJU_BO_NW", "DIV_LETSELSCHADEMAG", "DIV_DNB", "KLI_BLOGS"
        };

        /// <summary>
        /// Gets the source usage report request without company.
        /// </summary>
        /// <value>
        /// The source usage report request without company.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0"
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request without company.
        /// </summary>
        /// <value>
        /// The user visit report request without company.
        /// </value>
        public static Model.BusinessModel.Reports.UserVisitReportRequest UserVisitReportRequestWithoutCompany
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new Model.BusinessModel.Reports.UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = null,
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    SegmentName = "alle uitgevers"
                };
            }
        }

        /// <summary>
        /// Gets the export request with all publication titles.
        /// </summary>
        /// <value>
        /// The export request with all publication titles.
        /// </value>
        public static ExportRequest ExportRequestWithAllPublicationTitles => new ExportRequest
        {
            SourceUsageReportRequest = SourceUsageReportRequestWithAllPublicationTitles,
            IsPublicationTitleAvailable = true,
            IsSingleCompanySelectedWithMultipleDepartment = false
        };

        /// <summary>
        /// Gets the export request for all departments.
        /// </summary>
        /// <value>
        /// The export request for all departments.
        /// </value>
        public static ExportRequest ExportRequestForAllDepartments => new ExportRequest
        {
            SourceUsageReportRequest = SourceUsageReportRequestForAllDepartments,
            IsPublicationTitleAvailable = false,
            IsSingleCompanySelectedWithMultipleDepartment = true
        };

        /// <summary>
        /// Gets the export request for week all departments.
        /// </summary>
        /// <value>
        /// The export request for all week departments.
        /// </value>
        public static ExportRequest ExportRequestForWeekAllDepartments => new ExportRequest
        {
            SourceUsageReportRequest = SourceUsageReportRequestForAllDepartment,
            IsPublicationTitleAvailable = false,
            IsSingleCompanySelectedWithMultipleDepartment = true
        };

        /// <summary>
        /// Gets the export user request for all departments.
        /// </summary>
        /// <value>
        /// The export user request for all departments.
        /// </value>
        public static BusinessLayer.Report.UserVisit.ExportRequest ExportUserRequestForAllDepartments => new BusinessLayer.Report.UserVisit.ExportRequest
        {
            UserVisitReportRequest = UserVisitReportRequestForAllDepartments,
            IsSingleCompanySelectedWithMultipleDepartment = true
        };

        /// <summary>
        /// Gets the export user request for all departments.
        /// </summary>
        /// <value>
        /// The export user request for all departments.
        /// </value>
        public static BusinessLayer.Report.UserVisit.ExportRequest ExportWeekExportRequestForAllDepartments
        {
            get
            {
                return new BusinessLayer.Report.UserVisit.ExportRequest
                {
                    UserVisitReportRequest = UserWeekExportRequestForAllDepartments,
                    IsSingleCompanySelectedWithMultipleDepartment = true
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request for all departments.
        /// </summary>
        /// <value>
        /// The user visit report request for all departments.
        /// </value>
        public static Model.BusinessModel.Reports.UserVisitReportRequest UserWeekExportRequestForAllDepartments
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new Model.BusinessModel.Reports.UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1 },
                    DepartmentName = "IT",
                    FunctionName = "all",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    Sites = new List<int> { 1, 2, 3 },
                    Segment = "alle uitgevers"
                };
            }
        }

        /// <summary>
        /// Gets the user visit report request for all departments.
        /// </summary>
        /// <value>
        /// The user visit report request for all departments.
        /// </value>
        public static Model.BusinessModel.Reports.UserVisitReportRequest UserVisitReportRequestForAllDepartments
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new Model.BusinessModel.Reports.UserVisitReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1 },
                    DepartmentName = "IT",
                    FunctionName = "all",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    Sites = new List<int> { 1, 2, 3 },
                    Segment = "alle uitgevers"
                };
            }
        }

        /// <summary>
        /// Gets the source usage report request for all departments.
        /// </summary>
        /// <value>
        /// The source usage report request for all departments.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestForAllDepartments
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1 },
                    DepartmentName = "IT",
                    FunctionName = "all",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0"
                };
            }
        }

        /// <summary>
        /// Gets the source usage report request for all departments.
        /// </summary>
        /// <value>
        /// The source usage report request for all departments.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestForAllDepartment
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1 },
                    DepartmentName = "IT",
                    FunctionName = "all",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0"
                };
            }
        }

        /// <summary>
        /// Gets the source usage report request with all publication titles.
        /// </summary>
        /// <value>
        /// The source usage report request with all publication titles.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithAllPublicationTitles
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                return new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "All"
                };
            }
        }

        /// <summary>
        /// Gets the export null request.
        /// </summary>
        /// <value>
        /// The export null request.
        /// </value>
        public static ExportRequest ExportNullRequest
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the export null user request.
        /// </summary>
        /// <value>
        /// The export null user request.
        /// </value>
        public static BusinessLayer.Report.UserVisit.ExportRequest ExportNullUserRequest
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the result.
        /// </summary>
        /// <value>
        /// The result.
        /// </value>
        public static SolrResult Result
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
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
                                            Count = 10, HasSubFacets = false,
                                            SubFacets = new Dictionary<string, JsonFacet>
                                            {
                                                {
                                                    AppUsageIndex.UniqueUsers,
                                                    new JsonFacet
                                                    {
                                                        AllBuckets = 0,
                                                        Buckets = new List<JsonFacetBucket> {new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "2014"}},
                                                        HasSingleValue = false,
                                                        NumberOfBuckets = 1,
                                                        Value = 1
                                                    }
                                                }
                                            },
                                            Value = "2014"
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
            }
        }

        /// <summary>
        /// Gets the yearly result.
        /// </summary>
        /// <value>
        /// The yearly result.
        /// </value>
        public static SolrResult YearlyResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false, SubFacets = null, Value = "2014"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            }
                                                     }
                                                }, Value = "2016"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                         }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the weekly result.
        /// </summary>
        /// <value>
        /// The weekly result.
        /// </value>
        public static SolrResult MonthlyResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Monthly", new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false, SubFacets = null, Value = "2014"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            }
                                                     }
                                                }, Value = "2014"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                         }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the facet without bucket result.
        /// </summary>
        /// <value>
        /// The facet without bucket result.
        /// </value>
        public static SolrResult FacetWithoutBucketResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>(),
                                                HasSingleValue = false,
                                                NumberOfBuckets = null,
                                                Value = null
                                            }
                                        }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the week result.
        /// </summary>
        /// <value>
        /// The week result.
        /// </value>
        public static SolrResult WeekResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Week",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "53"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2014"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = null,
                                                Value = null
                                            }
                                        }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the weekly result.
        /// </summary>
        /// <value>
        /// The weekly result.
        /// </value>
        public static SolrResult WeeklyResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.Week,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 13
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "13"},
                                                                   new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 2
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "5"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "3"},
                                                                 new JsonFacetBucket { Count = 11, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "13"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 11
                                                            } }
                                                                   },

                                                                 Value = "11"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 14
                                                            }
                                                            }
                                                },
                                                Value = "2015"},
                                                new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.Week,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "5"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "2"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            }
                                                            }
                                                },
                                                Value = "2016"},
                                                 new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.Week,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 2
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "5"},
                                                                   new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 2
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "5"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "3"},
                                                                 new JsonFacetBucket { Count = 11, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "6"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "2"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            }
                                                            }
                                                },
                                                Value = "2017"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                         }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the facet result without sub facet.
        /// </summary>
        /// <value>
        /// The facet result without sub facet.
        /// </value>
        public static SolrResult FacetResultWithoutSubFacet
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Quarter", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                 Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 1, HasSubFacets = false,
                                                     SubFacets =null, Value = "2014"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = null,
                                                Value = null
                                            }
                                        }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the month result.
        /// </summary>
        /// <value>
        /// The month result.
        /// </value>
        public static SolrResult MonthResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Month",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "12"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2015"},
                                                    new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Month",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "12"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2016"},
                                                    new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Month",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "12"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2017"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = null,
                                                Value = null
                                            }
                                        }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the quarter result.
        /// </summary>
        /// <value>
        /// The quarter result.
        /// </value>
        public static SolrResult QuarterResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Quarter",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                           new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "UniqueUsers",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets =null,
                                                                    Value = 16
                                                                }
                                                        }
                                                    }}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2015"},new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Quarter",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "4"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2016"},new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Quarter",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "4"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2017"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = null,
                                                Value = null
                                            }
                                        }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the  quarterly result.
        /// </summary>
        /// <value>
        /// The quarterly result.
        /// </value>
        public static SolrResult QuarterlyResult
        {
            get
            {
                return new SolrResult
                {
                    JsonFacet = new JsonFacetResult
                    {
                        Count = 1,
                        Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.Quarter,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 2
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "5"},
                                                                   new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 2
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "5"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "3"},
                                                                 new JsonFacetBucket { Count = 11, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "6"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "2"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            }
                                                            }
                                                },
                                                Value = "2015"},
                                                new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.Quarter,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "5"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "2"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            }
                                                            }
                                                },
                                                Value = "2016"},
                                                 new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                    SubFacets = new Dictionary<string, JsonFacet>                                                                                                                            {
                                                    {
                                                        AppUsageIndex.Quarter,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 2
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "5"},
                                                                   new JsonFacetBucket { Count = 10, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>
                                                                       {
                                                                           {
                                                                                "UniqueUsers",
                                                        new JsonFacet
                                                            {
                                                                Value = 2
                                                            }
                                                                           }
                                                                       }
                                                                   ,Value = "5"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "3"},
                                                                 new JsonFacetBucket { Count = 11, HasSubFacets = false,
                                                                   SubFacets = new Dictionary<string, JsonFacet>{
                                                                       {
                                                                           AppUsageIndex.UniqueUsers,
                                                        new JsonFacet
                                                            {
                                                                AllBuckets = 0,
                                                               Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 10, HasSubFacets = false,SubFacets = null,Value = "6"}},
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            } }
                                                                   },

                                                                 Value = "2"}
                                                               },
                                                                HasSingleValue = false,
                                                                NumberOfBuckets = 1,
                                                                Value = 1
                                                            }
                                                            }
                                                },
                                                Value = "2017"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                         }
                                    }
                    }

                };
            }
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public static QueryBuilder Query
        {
            get
            {
                return new QueryBuilder(SolrQuery.All)
                {
                    Rows = 0,
                    Facet = new FacetParameters
                    {
                        Facets = new ISolrFacet[]
                                {
                                    new SolrJsonFacet("Year", JsonFacetType.Terms)
                                        {
                                            TermsFacetParameters = new JsonTermsFacetParameters("Year")
                                                {
                                                    Limit = -1,
                                                    SortBy = "index",
                                                    SortingDirection = SortingDirection.Asc
                                                },
                                            SubFacet = new SolrJsonFacet("Month", JsonFacetType.Terms)
                                                {
                                                    TermsFacetParameters = new JsonTermsFacetParameters("Month")
                                                        {
                                                            Limit = -1,
                                                            SortBy = "index",
                                                            SortingDirection = SortingDirection.Asc
                                                        }
                                                }
                                        }
                                }
                    },
                    FilterQueries = new List<ISolrQuery>
                        {
                            new SolrHasValueQuery("Year"),
                            new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId,new List<string>{"1","2"})
                        }
                };
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ApplicationUsageReportData ApplicationUsageReportData
        {
            get
            {
                var applicationUsageReportData = new ApplicationUsageReportData
                {
                    TotalSearchType = "Year"
                };
                applicationUsageReportData.ChartData.AddRange(AllChartData);
                applicationUsageReportData.UniqueUserData.AddRange(AllChartData);
                applicationUsageReportData.Years.AddRange(new List<string> { "2015", "2016" });
                return applicationUsageReportData;
            }
        }

        /// <summary>
        /// Gets the visit usage report data.
        /// </summary>
        /// <value>
        /// The visit usage report data.
        /// </value>
        public static VisitUsageReportData VisitUsageReportData
        {
            get
            {
                var applicationUsageReportData = new VisitUsageReportData
                {
                    TotalSearchType = "Year"
                };
                applicationUsageReportData.ChartData.AddRange(AllChartData);
                applicationUsageReportData.UniqueUserData.AddRange(AllChartData);
                applicationUsageReportData.Years.AddRange(new List<string> { "2015", "2016" });
                return applicationUsageReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static SourceUsageReportData SourceUsageReportData
        {
            get
            {
                return new SourceUsageReportData
                {
                    Charts = AllChartData,
                    UniqueUsers = AllChartData,
                    Years = new List<string> { "2015", "2016" },
                    TotalSearchType = "Year"

                };
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static List<ChartData> AllChartData
        {
            get
            {
                return new List<ChartData>
                    {
                        new ChartData {Name = "2015", Count = 10, Drilldown = true, Level = 4},
                        new ChartData {Name = "2015", Count = 12, Drilldown = true, Level = 4},
                        new ChartData {Name = "2016", Count = 11, Drilldown = true, Level = 4}
                    };
            }
        }

        /// <summary>
        /// Gets the report request.
        /// </summary>
        /// <value>
        /// The report request.
        /// </value>
        public static UsageReportRequest ReportRequest
        {
            get
            {
                const string startDate = "02-02-2015";
                const string endDate = "02-02-2016";
                return new UsageReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                };
            }
        }

        /// <summary>
        /// Gets the source usage report data request.
        /// </summary>
        /// <value>
        /// The source usage report data request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportDataRequest
        {
            get
            {
                const string startDate = "02-02-2015";
                const string endDate = "02-02-2016";
                return new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    IsApplyUniqueUser = true
                };
            }
        }

        /// <summary>
        /// Gets the source usage report detail request.
        /// </summary>
        /// <value>
        /// The source usage report detail request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportDetailRequest
        {
            get
            {
                const string startDate = "02-02-2015";
                const string endDate = "02-02-2016";
                return new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    IsApplyUniqueUser = false
                };
            }
        }

        /// <summary>
        /// Gets the report request weekly.
        /// </summary>
        /// <value>
        /// The report request weekly.
        /// </value>
        public static UsageReportRequest ReportRequestWeekly
        {
            get
            {
                const string startDate = "02-02-2015";
                const string endDate = "02-02-2016";
                return new UsageReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                };
            }
        }

        /// <summary>
        /// Gets the report request monthly.
        /// </summary>
        /// <value>
        /// The report request monthly.
        /// </value>
        public static UsageReportRequest ReportRequestMonthly
        {
            get
            {
                const string startDate = "02-02-2015";
                const string endDate = "02-02-2016";
                return new UsageReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Month,
                };
            }
        }

        /// <summary>
        /// Gets the report request quarterly.
        /// </summary>
        /// <value>
        /// The report request quarterly.
        /// </value>
        public static UsageReportRequest ReportRequestQuarterly
        {
            get
            {
                const string startDate = "02-02-2015";
                const string endDate = "02-02-2016";
                return new UsageReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Quarter,
                };
            }
        }

        /// <summary>
        /// Gets the visit usage report null request.
        /// </summary>
        /// <value>
        /// The visit usage report null request.
        /// </value>
        public static UsageReportRequest VisitUsageReportNullRequest => null;

        /// <summary>
        /// Gets the empty facets.
        /// </summary>
        /// <value>
        /// The empty facets.
        /// </value>
        public static List<JsonFacetBucket> EmptyFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket{Count = 0,HasSubFacets = false,SubFacets = null, Value = "1"},
            new JsonFacetBucket{Count = 0,HasSubFacets = false,SubFacets = null, Value = "2"},
            new JsonFacetBucket{Count = 0,HasSubFacets = false,SubFacets = null, Value = "3"},
            new JsonFacetBucket{Count = 0,HasSubFacets = false,SubFacets = null, Value = "4"},
            new JsonFacetBucket{Count = 0,HasSubFacets = false,SubFacets = null, Value = "5"}
        };

        /// <summary>
        /// Gets the refill facets.
        /// </summary>
        /// <value>
        /// The refill facets.
        /// </value>
        public static List<JsonFacetBucket> RefillFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket{Count = 10, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>{ { AppUsageIndex.Month,new JsonFacet{AllBuckets = 0,
                    Buckets = new List<JsonFacetBucket>{new JsonFacetBucket{Count = 0, HasSubFacets = false, SubFacets = null,Value = "2"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "3"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "4"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "5"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "6"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "7"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "8"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "9"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "10"},
                                                        new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "11"},
                                                        new JsonFacetBucket {Count = 2, HasSubFacets = false, SubFacets = null, Value = "12"}
                    },
                    HasSingleValue = false, NumberOfBuckets = 1, Value = 11}}},Value = "2015"
            },
            new JsonFacetBucket{Count = 2, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>{
                { AppUsageIndex.Month,
                    new JsonFacet{AllBuckets = 0,
                        Buckets = new List<JsonFacetBucket> {
                            new JsonFacetBucket{Count = 0, HasSubFacets = false, SubFacets = null,Value = "1"},
                            new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "2"}
                                },
                    HasSingleValue = false, NumberOfBuckets = 1, Value = 11}}},Value = "2016"
            },
        };

        /// <summary>
        /// Gets all sub site information.
        /// </summary>
        /// <value>
        /// All sub site information.
        /// </value>
        public static ICollection<Model.BusinessModel.SubSite.SubSiteInformation> AllSubSiteInformation => new List<Model.BusinessModel.SubSite.SubSiteInformation>
        {
            new Model.BusinessModel.SubSite.SubSiteInformation{Id = 1, Name = SubSiteCode.LegalIntelligence},
            new Model.BusinessModel.SubSite.SubSiteInformation{Id = 3, Name = SubSiteCode.PublicIntelligence},
            new Model.BusinessModel.SubSite.SubSiteInformation{Id = 2, Name = SubSiteCode.TaxIntelligence}
        };

        /// <summary>
        /// Gets the search report request weekly.
        /// </summary>
        /// <value>
        /// The search report request weekly.
        /// </value>
        public static SearchReportRequest SearchReportRequestWeekly => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week
        };

        /// <summary>
        /// Gets the search report request weekly.
        /// </summary>
        /// <value>
        /// The search report request weekly.
        /// </value>
        public static SearchReportRequest SearchReportRequestMonthlyWithPreviousYear => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Month,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the search report request monthly.
        /// </summary>
        /// <value>
        /// The search report request monthly.
        /// </value>
        public static SearchReportRequest SearchReportRequestMonthly => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Month
        };

        /// <summary>
        /// Gets the search report request quarterly.
        /// </summary>
        /// <value>
        /// The search report request quarterly.
        /// </value>
        public static SearchReportRequest SearchReportRequestQuarterly => new SearchReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Quarter
        };

        /// <summary>
        /// Gets the weekly with previous result.
        /// </summary>
        /// <value>
        /// The weekly with previous result.
        /// </value>
        public static SolrResult WeeklyWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 2373,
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
                                    Count = 1578, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 183, HasSubFacets = false, SubFacets = null, Value = "14"},
                                                    new JsonFacetBucket {Count = 285, HasSubFacets = false, SubFacets = null, Value = "15"},
                                                    new JsonFacetBucket {Count = 409, HasSubFacets = false, SubFacets = null, Value = "16"},
                                                    new JsonFacetBucket {Count = 561, HasSubFacets = false, SubFacets = null, Value = "17"},
                                                    new JsonFacetBucket {Count = 141, HasSubFacets = false, SubFacets = null, Value = "18"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 795, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 24, HasSubFacets = false, SubFacets = null, Value = "14"},
                                                    new JsonFacetBucket {Count = 373, HasSubFacets = false, SubFacets = null, Value = "15"},
                                                    new JsonFacetBucket {Count = 243, HasSubFacets = false, SubFacets = null, Value = "16"},
                                                    new JsonFacetBucket {Count = 105, HasSubFacets = false, SubFacets = null, Value = "17"},
                                                    new JsonFacetBucket {Count = 50, HasSubFacets = false, SubFacets = null, Value = "18"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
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
        /// Gets the frequent search result.
        /// </summary>
        /// <value>
        /// The frequent search result.
        /// </value>
        public static SolrResult FrequentSearchResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 20,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.SearchText, new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket { Value= " artikel", Count= 1 },
                                new JsonFacetBucket { Value= " artikel", Count= 1 },
                                new JsonFacetBucket { Value= " boek 1", Count= 1 },
                                new JsonFacetBucket { Value= " bw 6=162", Count= 1 },
                                new JsonFacetBucket { Value= " lokale bekendmakingen - oldebroek - 11-7-2019", Count= 1 },
                                new JsonFacetBucket { Value= " sf alert 14 oct", Count= 1 },
                                new JsonFacetBucket { Value= " software rechten", Count= 2 },
                                new JsonFacetBucket { Value= " test entry for", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht auto\"", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht\"rech\"", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht\"rech\" gdgd", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht\"rech\"gdgd", Count= 1 },
                                new JsonFacetBucket { Value= "<script>alert(1);</script>", Count= 1 },
                                new JsonFacetBucket { Value= "'", Count= 1 },
                                new JsonFacetBucket { Value= "*", Count= 2718 },
                                new JsonFacetBucket { Value= "*=*", Count= 7 },
                                new JsonFacetBucket { Value= "*sasafsaf", Count= 2 },
                                new JsonFacetBucket{ Value= "+", Count= 1 },
                                new JsonFacetBucket{ Value= "+(aa*)", Count= 8 },
                                new JsonFacetBucket { Value= "+(recht) -(auto)", Count= 1 },
                                new JsonFacetBucket{ Value= "+(recht) -(van)", Count= 5 }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 37
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the frequent search facet without bucket result.
        /// </summary>
        /// <value>
        /// The frequent search facet without bucket result.
        /// </value>
        public static SolrResult FrequentSearchFacetWithoutBucketResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.SearchText, new JsonFacet
                        {
                            AllBuckets = null,
                            Buckets = new List<JsonFacetBucket>(),
                            HasSingleValue = false,
                            NumberOfBuckets = null,
                            Value = null
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the frequent search result with search query.
        /// </summary>
        /// <value>
        /// The frequent search result with search query.
        /// </value>
        public static SolrResult FrequentSearchResultWithSearchQuery => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.SearchText, new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket { Value = "avg", Count = 1 }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the segment facet without bucket result.
        /// </summary>
        /// <value>
        /// The segment facet without bucket result.
        /// </value>
        public static SolrResult SegmentFacetWithoutBucketResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "CustomerSegmentUnit", new JsonFacet
                        {
                            AllBuckets = null,
                            Buckets = new List<JsonFacetBucket>(),
                            HasSingleValue = false,
                            NumberOfBuckets = null,
                            Value = null
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the segment facet result.
        /// </summary>
        /// <value>
        /// The segment facet result.
        /// </value>
        public static SolrResult SegmentFacetResult => new SolrResult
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
        /// Gets the search per segment facet result with search query.
        /// </summary>
        /// <value>
        /// The search per segment facet result with search query.
        /// </value>
        public static SolrResult SearchPerSegmentFacetResultWithSearchQuery => new SolrResult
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
                                    Count = 478, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.CustomerSegment,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8, HasSubFacets = false, SubFacets = null, Value = "Companies"},
                                                    new JsonFacetBucket {Count = 2, HasSubFacets = false, SubFacets = null, Value = "Law Small"},
                                                    new JsonFacetBucket {Count = 468, HasSubFacets = false, SubFacets = null, Value = "Reprorights"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "Legal"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.CustomerSegment,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 1, HasSubFacets = false, SubFacets = null, Value = "Environmental Services"},
                                                    new JsonFacetBucket {Count = 1, HasSubFacets = false, SubFacets = null, Value = "Central Government"}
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
        /// Gets the automatic complete report request weekly with previous year.
        /// </summary>
        /// <value>
        /// The automatic complete report request weekly with previous year.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestWeeklyWithPreviousYear => new AutoCompleteReportRequest
        {
            SubSiteId = 1,
            StartDate = new DateTime(2019, 06, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = AppUsageIndex.Week,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the automatic complete report request monthly.
        /// </summary>
        /// <value>
        /// The automatic complete report request monthly.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestMonthly => new AutoCompleteReportRequest
        {
            SubSiteId = 1,
            StartDate = new DateTime(2019, 06, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = AppUsageIndex.Month,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the automatic complete report request weekly.
        /// </summary>
        /// <value>
        /// The automatic complete report request weekly.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestWeekly => new AutoCompleteReportRequest
        {
            SubSiteId = 1,
            StartDate = new DateTime(2019, 06, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = AppUsageIndex.Week,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the automatic complete weekly with previous result.
        /// </summary>
        /// <value>
        /// The automatic complete weekly with previous result.
        /// </value>
        public static SolrResult AutoCompleteWeeklyWithPreviousResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null,Value = "Wet" }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "19"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = "Wet" }

                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the automatic complete week result.
        /// </summary>
        /// <value>
        /// The automatic complete week result.
        /// </value>
        public static SolrResult AutoCompleteWeekResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "Wet" }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the automatic complete month result.
        /// </summary>
        /// <value>
        /// The automatic complete month result.
        /// </value>
        public static SolrResult AutoCompleteMonthResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "Wet" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "Publicatie"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    },
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "Wet" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "Publicatie"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "Wet" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "Publicatie"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "Wet" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "Publicatie"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "4"
                                                    },
                                                    new JsonFacetBucket {Count = 5,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 1, HasSubFacets = false, SubFacets = null, Value = "Wet" },
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "Publicatie"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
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
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the month result end year.
        /// </summary>
        /// <value>
        /// The month result end year.
        /// </value>
        public static SolrResult MonthResultEndYear => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = null,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            "Month", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 2, HasSubFacets = false, SubFacets = null, Value = "12"}
                                                }
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            "Month", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 2, HasSubFacets = false, SubFacets = null, Value = "12"}
                                                }
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = null,
                            Value = null
                        }
                    }
                }
            }

        };

        /// <summary>
        /// Gets the facet result monthly without sub facet.
        /// </summary>
        /// <value>
        /// The facet result monthly without sub facet.
        /// </value>
        public static SolrResult FacetResultMonthlyWithoutSubFacet => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = null,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month, new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 2, HasSubFacets = false, SubFacets = null, Value = "12"}
                                                }
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month, new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 2, HasSubFacets = false, SubFacets = null, Value = "12"}
                                                }
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = null,
                            Value = null
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the position clicked histogram weekly with previous result.
        /// </summary>
        /// <value>
        /// The position clicked histogram weekly with previous result.
        /// </value>
        public static SolrResult PositionClickedHistogramWeeklyWithPreviousResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null,Value = "1" }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "23"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket { Count = 10, HasSubFacets = false, SubFacets = null, Value = "1" }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the parse position clicked histogram month result.
        /// </summary>
        /// <value>
        /// The parse position clicked histogram month result.
        /// </value>
        public static SolrResult ParsePositionClickedHistogramMonthResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "4"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    },
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "4"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "3"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1" },
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "3"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "4"
                                                    },
                                                    new JsonFacetBucket {Count = 5,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 1, HasSubFacets = false, SubFacets = null, Value = "1" },
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "4"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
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
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the parse position clicked histogram week result.
        /// </summary>
        /// <value>
        /// The parse position clicked histogram week result.
        /// </value>
        public static SolrResult ParsePositionClickedHistogramWeekResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1" }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the automatic complete unique users week result.
        /// </summary>
        /// <value>
        /// The automatic complete unique users week result.
        /// </value>
        public static SolrResult AutoCompleteUniqueUsersWeekResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.SourceTitle
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the unique users with previous week result.
        /// </summary>
        /// <value>
        /// The unique users with previous week result.
        /// </value>
        public static SolrResult UniqueUsersWithPreviousWeekResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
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
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 3,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {

                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.SourceTitle
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 7
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the unique users month result.
        /// </summary>
        /// <value>
        /// The unique users month result.
        /// </value>
        public static SolrResult UniqueUsersMonthResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.SourceTitle
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = AutoCompleteCategory.SourceTitle
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 11
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the unique users month result end year.
        /// </summary>
        /// <value>
        /// The unique users month result end year.
        /// </value>
        public static SolrResult UniqueUsersMonthResultEndYear => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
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
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 3,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "12"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 7
                                                                }
                                                            }
                                                        },
                                                        Value = "12"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the parse total keystrokes saved month result.
        /// </summary>
        /// <value>
        /// The parse total keystrokes saved month result.
        /// </value>
        public static SolrResult ParseTotalKeystrokesSavedMonthResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.TotalKeystrokesSaved,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1"},
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "4"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.TotalKeystrokesSaved,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1"},
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "4"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.TotalKeystrokesSaved,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1"},
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "3"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the parse total keystrokes saved week result.
        /// </summary>
        /// <value>
        /// The parse total keystrokes saved week result.
        /// </value>
        public static SolrResult ParseTotalKeystrokesSavedWeekResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.TotalKeystrokesSaved,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "1"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };


        /// <summary>
        /// Gets the total keystrokes saved weekly with previous result.
        /// </summary>
        /// <value>
        /// The total keystrokes saved weekly with previous result.
        /// </value>

        public static SolrResult TotalKeystrokesSavedWeeklyWithPreviousResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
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
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.TotalKeystrokesSaved,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null, Value = "1"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "23"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.TotalKeystrokesSaved,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 10, HasSubFacets = false, SubFacets = null, Value = "1"}
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the total keystrokes saved yearly with previous result.
        /// </summary>
        /// <value>
        /// The total keystrokes saved yearly with previous result.
        /// </value>
        public static SolrResult TotalKeystrokesSavedYearlyWithPreviousResult => new SolrResult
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
                                    Count = 1986, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.TotalKeystrokesSaved,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 1986, HasSubFacets = false, SubFacets = null, Value = "1"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1986
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                 new JsonFacetBucket
                                {
                                    Count = 986, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.TotalKeystrokesSaved,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 986, HasSubFacets = false, SubFacets = null, Value = "1"},
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 986
                                            }
                                        }
                                    },
                                    Value = "2021"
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
        /// Gets the automatic complete report request yearly with previous year.
        /// </summary>
        /// <value>
        /// The automatic complete report request yearly with previous year.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequestYearlyWithPreviousYear => new AutoCompleteReportRequest
        {
            SubSiteId = 1,
            StartDate = new DateTime(2020, 06, 06),
            EndDate = new DateTime(2021, 06, 05),
            ReportPeriod = AppUsageIndex.Year,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the report data response.
        /// </summary>
        /// <returns>
        /// Returns general report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static GeneralReportData GetReportDataResponse()
        {
            var response = new GeneralReportData();
            response.Charts.AddRange(new List<ChartData>
            {
                new ChartData {Name = "2020-01", Count = 24},
                new ChartData {Name = "2020-02", Count = 214},
                new ChartData {Name = "2020-03", Count = 524}
            });
            response.Years.AddRange(new List<string> { "2020-01", "2020-02", "2020-03" });
            return response;
        }

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static GeneralReportRequest GeneralReportRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                var generalReportRequest = new GeneralReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = 1
                };
                generalReportRequest.EventId.AddRange(new List<int> { 191 });
                generalReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return generalReportRequest;
            }
        }

        /// <summary>
        /// Gets the generals report request weekly.
        /// </summary>
        /// <value>
        /// The generals report request weekly.
        /// </value>
        public static GeneralReportRequest GeneralsReportRequestWeekly => new GeneralReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            EventId = { 191 }
        };

        /// <summary>
        /// Gets the general report request quarterly.
        /// </summary>
        /// <value>
        /// The general report request quarterly.
        /// </value>
        public static GeneralReportRequest GeneralReportRequestQuarterly => new GeneralReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Quarter,
            EventId = { 191 }
        };

        /// <summary>
        /// Gets the general report request monthly.
        /// </summary>
        /// <value>
        /// The general report request monthly.
        /// </value>
        public static GeneralReportRequest GeneralReportRequestMonthly => new GeneralReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Month
        };

        /// <summary>
        /// Gets the general report request weekly.
        /// </summary>
        /// <value>
        /// The general report request weekly.
        /// </value>
        public static GeneralReportRequest GeneralReportRequestWeekly => new GeneralReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            EventId = { 191 }
        };

        /// <summary>
        /// Gets the general report request weekly.
        /// </summary>
        /// <value>
        /// The general report request weekly.
        /// </value>
        public static GeneralReportRequest GeneralReportRequestMonthlyWithPreviousYear => new GeneralReportRequest
        {
            ApplicationId = 1,
            StartDate = new DateTime(2019, 03, 23),
            EndDate = new DateTime(2020, 04, 24),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.PreviousYear,
            EventId = { 191 }
        };

        /// <summary>
        /// Gets the refill facets monthly result.
        /// </summary>
        /// <value>
        /// The refill facets monthly result.
        /// </value>
        public static SolrResult RefillFacetsMonthlyResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Month",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "53"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2015"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = null,
                                                Value = null
                                            }
                                        }
                                    }
            }
        };

        /// <summary>
        /// Gets the refill facets quarter result.
        /// </summary>
        /// <value>
        /// The refill facets quarter result.
        /// </value>
        public static SolrResult RefillFacetsQuarterResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                                    {
                                        {"Year", new JsonFacet
                                            {
                                                AllBuckets = null,
                                                Buckets = new List<JsonFacetBucket>{ new JsonFacetBucket { Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                                    {
                                                        {
                                                            "Quarter",new JsonFacet
                                                                {
                                                                    AllBuckets = null,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                        {
                                                                            new JsonFacetBucket {Count = 2,HasSubFacets = false,SubFacets = null,Value = "53"}
                                                                        }
                                                                }
                                                        }
                                                    }, Value = "2015"}},
                                                HasSingleValue = false,
                                                NumberOfBuckets = null,
                                                Value = null
                                            }
                                        }
                                    }
            }
        };

        /// <summary>
        /// Gets the user visit report monthly type request.
        /// </summary>
        /// <value>
        /// The user visit report monthly type request.
        /// </value>
        public static Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest UserVisitReportMonthlyTypeRequest
        {
            get
            {
                var request = new Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest
                {
                    StartDate = new DateTime(2020, 06, 18),
                    EndDate = new DateTime(2021, 06, 19),
                    ReportPeriod = ReportPeriod.Month,
                    ReportOption = SearchReportGroup.PreviousYear
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the visit usage report data for user visit chart.
        /// </summary>
        /// <value>
        /// The visit usage report data for user visit chart.
        /// </value>
        public static VisitUsageReportData VisitUsageReportDataForUserVisitChart
        {
            get
            {
                var visitUsageReportData = new VisitUsageReportData();
                visitUsageReportData.UniqueUserData.AddRange(ChartDataForUserVisit);
                visitUsageReportData.PreviousYearChartData.AddRange(PreviousYearChartDataForUserVisit);
                visitUsageReportData.Years.AddRange(YearsForUserVisit);
                return visitUsageReportData;
            }
        }

        /// <summary>
        /// Gets the chart data for user visit.
        /// </summary>
        /// <value>
        /// The chart data for user visit.
        /// </value>
        public static ICollection<ChartData> ChartDataForUserVisit => new List<ChartData>
        {
            new ChartData {Name = "2020-06", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-07", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-08", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-09", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-10", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-11", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-12", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-01", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-02", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-03", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-04", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-05", Count = 10, Drilldown = false},
            new ChartData {Name = "2021-06", Count = 10, Drilldown = false}
        };

        /// <summary>
        /// Gets the previous year chart data for user visit.
        /// </summary>
        /// <value>
        /// The previous year chart data for user visit.
        /// </value>
        public static ICollection<ChartData> PreviousYearChartDataForUserVisit => new List<ChartData>
        {
            new ChartData {Name = "2019-06", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-07", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-08", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-09", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-10", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-11", Count = 10, Drilldown = false},
            new ChartData {Name = "2019-12", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-01", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-02", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-03", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-04", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-05", Count = 10, Drilldown = false},
            new ChartData {Name = "2020-06", Count = 10, Drilldown = false}
        };

        /// <summary>
        /// Gets the source usage report with source type request.
        /// </summary>
        /// <value>
        /// The source usage report with source type request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportWithSourceTypeRequest
        {
            get
            {
                const string startDate = "10-02-2015";
                const string endDate = "10-02-2016";
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 1, 2, 3 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    SubSiteId = null,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0",
                    IsPublisher = true,
                    FilterQueryData = new List<string>()
                };
                sourceUsageReportRequest.SourceTypes.AddRange(new List<string> { "BOOK" });
                return sourceUsageReportRequest;
            }
        }

        /// <summary>
        /// Gets the years for user visit.
        /// </summary>
        /// <value>
        /// The years for user visit.
        /// </value>
        private static ICollection<string> YearsForUserVisit => new List<string> { "2020-06", "2020-07", "2020-08", "2020-09", "2020-10", "2020-11", "2020-12", "2021-01", "2021-02", "2021-03", "2021-04", "2021-05", "2021-06" };

        /// <summary>
        /// Gets the automatic complete aearly report request .
        /// </summary>
        /// <value>
        /// The automatic complete yearly report request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteYearlyReportRequest => new AutoCompleteReportRequest
        {
            SubSiteId = 1,
            StartDate = new DateTime(2020, 06, 06),
            EndDate = new DateTime(2021, 06, 05),
            ReportPeriod = AppUsageIndex.Year,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the unique users with previous year result.
        /// </summary>
        /// <value>
        /// The unique users with previous year result.
        /// </value>
        public static SolrResult UniqueUsersWithPreviousYearResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteCategory,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = AutoCompleteCategory.Law
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteCategory,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = AutoCompleteCategory.Thesaurus
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = AutoCompleteCategory.Law
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 4
                                                                }
                                                            }
                                                        },
                                                        Value = AutoCompleteCategory.SourceTitle
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 6
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the automatic complete yearly with previous result.
        /// </summary>
        /// <value>
        /// The automatic complete yearly with previous result.
        /// </value>
        public static SolrResult AutoCompleteYearlyWithPreviousResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
                                    SubFacets  = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteCategory,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null,Value = "Wet" }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets  = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteCategory,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 4, HasSubFacets = false, SubFacets = null, Value = "Wet"  }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the facet result yearly without sub facet.
        /// </summary>
        /// <value>
        /// The facet result yearly without sub facet.
        /// </value>
        public static SolrResult FacetResultYearlyWithoutSubFacet => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = null,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = true, SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteCategory,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null,Value = "Wet" }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 10, HasSubFacets = true, SubFacets  = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteCategory,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 15, HasSubFacets = false, SubFacets = null,Value = "Wet" }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = null,
                            Value = null
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the position clicked histogram yearly with previous result.
        /// </summary>
        /// <value>
        /// The position clicked histogram yearly with previous result.
        /// </value>
        public static SolrResult PositionClickedHistogramYearlyWithPreviousResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
                                    SubFacets  = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteResultPosition,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3, HasSubFacets = false, SubFacets = null,Value = "1" }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets  = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.AutoCompleteResultPosition,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket { Count = 10, HasSubFacets = false, SubFacets = null, Value = "1" }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the parse unique users yearly without sub facet.
        /// </summary>
        /// <value>
        /// The parse unique users yearly without sub facet.
        /// </value>
        public static SolrResult ParseUniqueUsersYearlyWithoutSubFacet => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = null,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = true, SubFacets = null,
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = true, SubFacets = null,
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = null,
                            Value = null
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the library report detail request.
        /// </summary>
        /// <value>
        /// The library report detail request.
        /// </value>
        public static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryReportDetailRequest
        {
            get
            {
                const string startDate = "11-10-2020";
                const string endDate = "11-10-2021";
                return new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                };
            }
        }

        /// <summary>
        /// Gets the library report data request.
        /// </summary>
        /// <value>
        /// The library report data request.
        /// </value>
        public static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryReportDataRequest
        {
            get
            {
                const string startDate = "11-10-2020";
                const string endDate = "11-10-2021";
                var request = new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = 0
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.Publishers.AddRange(new List<string> { "Kluwer", "Diversen" });
                request.PublicationTitles.AddRange(new List<string> { "DJ", "NJ" });
                return request;
            }
        }



        /// <summary>
        /// Gets the library report week result.
        /// </summary>
        /// <value>
        /// The library report week result.
        /// </value>
        public static SolrResult LibraryReportWeekResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 12,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "40"
                                                    },
                                                    new JsonFacetBucket {Count = 38,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "41"
                                                    },
                                                    new JsonFacetBucket {Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 3
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the library report weekly with previous result.
        /// </summary>
        /// <value>
        /// The library report weekly with previous result.
        /// </value>
        public static SolrResult LibraryReportWeeklyWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "40"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "41"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 0
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 12,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "40"
                                                    },
                                                    new JsonFacetBucket {Count = 38,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "41"
                                                    },
                                                    new JsonFacetBucket {Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 57
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the library report monthly result.
        /// </summary>
        /// <value>
        /// The library report monthly result.
        /// </value>
        public static SolrResult LibraryReportMonthlyResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "9"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "10"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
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
        /// Gets the library report monthly with previous result.
        /// </summary>
        /// <value>
        /// The library report monthly with previous result.
        /// </value>
        public static SolrResult LibraryReportMonthlyWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "9"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "10"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "11"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 0
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "9"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "10"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 2,
                                                Value = 57
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 6
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the library report quarter result.
        /// </summary>
        /// <value>
        /// The library report quarter result.
        /// </value>
        public static SolrResult LibraryReportQuarterResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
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
        /// Gets the library report quarter with previous result.
        /// </summary>
        /// <value>
        /// The library report quarter with previous result.
        /// </value>
        public static SolrResult LibraryReportQuarterWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 0
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 2,
                                                Value = 57
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 6
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the library report year result.
        /// </summary>
        /// <value>
        /// The library report year result.
        /// </value>
        public static SolrResult LibraryReportYearResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                 new JsonFacetBucket {
                                     Count = 51,
                                     HasSubFacets = false,
                                     SubFacets  = null,
                                     Value = "2021"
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
        /// Gets the library report year with previous result.
        /// </summary>
        /// <value>
        /// The library report year with previous result.
        /// </value>
        public static SolrResult LibraryReportYearWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                               new JsonFacetBucket {
                                     Count = 50,
                                     HasSubFacets = false,
                                     SubFacets  = null,
                                     Value = "2020"
                                 },
                               new JsonFacetBucket {
                                     Count = 51,
                                     HasSubFacets = false,
                                     SubFacets  = null,
                                     Value = "2021"
                                 }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 6
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the search performance yearly report request.
        /// </summary>
        /// <value>
        /// The search performance yearly report request.
        /// </value>
        public static SearchReportRequest SearchPerformanceYearlyReportRequest => new SearchReportRequest
        {
            SubSiteId = 1,
            StartDate = new DateTime(2020, 06, 06),
            EndDate = new DateTime(2021, 06, 05),
            ReportPeriod = AppUsageIndex.Year,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the get search performance report yearly result.
        /// </summary>
        /// <value>
        /// The get search performance report yearly result.
        /// </value>
        public static SolrResult GetSearchPerformanceReportYearlyResult => new SolrResult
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
                                            AppUsageIndex.AverageResponseTime,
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
                                    Value = "2021"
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
        /// Gets the refill search performance report yearly yearly facets.
        /// </summary>
        /// <value>
        /// The refill search performance report yearly yearly facets.
        /// </value>
        public static List<JsonFacetBucket> RefillSearchPerformanceReportYearlyYearlyFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket{Count = 10, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.AverageResponseTime,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket{
                                    Count = 0, HasSubFacets = false, SubFacets = null,Value = "1135.3724094620054"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 11
                        }
                    }
                },Value = "2021"
            }
        };


        /// <summary>
        /// Gets the catalog report data request.
        /// </summary>
        /// <value>
        /// The catalog report data request.
        /// </value>
        public static Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest CatalogUsageReportDataRequest
        {
            get
            {
                const string startDate = "11-10-2020";
                const string endDate = "11-10-2021";
                var request = new Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = 0
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.Publishers.AddRange(new List<string> { "Kluwer", "Diversen" });
                return request;
            }
        }

        /// <summary>
        /// Gets the catalog report detail request.
        /// </summary>
        /// <value>
        /// The catalog report detail request.
        /// </value>
        public static Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest CatalogUsageReportDetailRequest
        {
            get
            {
                const string startDate = "11-10-2020";
                const string endDate = "11-10-2021";
                return new Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                };
            }
        }

        /// <summary>
        /// Gets the catalog report week result.
        /// </summary>
        /// <value>
        /// The catalog report week result.
        /// </value>
        public static SolrResult CatalogUsageReportWeekResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 12,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "40"
                                                    },
                                                    new JsonFacetBucket {Count = 38,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "41"
                                                    },
                                                    new JsonFacetBucket {Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 3
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the catalog report weekly with previous result.
        /// </summary>
        /// <value>
        /// The catalog report weekly with previous result.
        /// </value>
        public static SolrResult CatalogUsageReportWeeklyWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "40"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "41"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 0
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 12,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "40"
                                                    },
                                                    new JsonFacetBucket {Count = 38,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "41"
                                                    },
                                                    new JsonFacetBucket {Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 57
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the catalog report monthly result.
        /// </summary>
        /// <value>
        /// The catalog report monthly result.
        /// </value>
        public static SolrResult CatalogUsageReportMonthlyResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "9"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "10"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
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
        /// Gets the catalog report monthly with previous result.
        /// </summary>
        /// <value>
        /// The catalog report monthly with previous result.
        /// </value>
        public static SolrResult CatalogUsageReportMonthlyWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "9"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "10"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "11"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 0
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Month,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "9"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "10"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 2,
                                                Value = 57
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 6
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the catalog report quarter result.
        /// </summary>
        /// <value>
        /// The catalog report quarter result.
        /// </value>
        public static SolrResult CatalogUsageReportQuarterResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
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
        /// Gets the catalog report quarter with previous result.
        /// </summary>
        /// <value>
        /// The catalog report quarter with previous result.
        /// </value>
        public static SolrResult CatalogUsageReportQuarterWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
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
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 0,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 3,
                                                Value = 0
                                            }
                                        }
                                    },
                                    Value = "2020"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 51, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.Quarter,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket {Count = 43,
                                                        HasSubFacets = false,
                                                        SubFacets  = null,
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 2,
                                                Value = 57
                                            }
                                        }
                                    },
                                    Value = "2021"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 6
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the catalog report year result.
        /// </summary>
        /// <value>
        /// The catalog report year result.
        /// </value>
        public static SolrResult CatalogUsageReportYearResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                 new JsonFacetBucket {
                                     Count = 51,
                                     HasSubFacets = false,
                                     SubFacets  = null,
                                     Value = "2021"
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
        /// Gets the catalog report year with previous result.
        /// </summary>
        /// <value>
        /// The catalog report year with previous result.
        /// </value>
        public static SolrResult CatalogUsageReportYearWithPreviousResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 51,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                               new JsonFacetBucket {
                                     Count = 50,
                                     HasSubFacets = false,
                                     SubFacets  = null,
                                     Value = "2020"
                                 },
                               new JsonFacetBucket {
                                     Count = 51,
                                     HasSubFacets = false,
                                     SubFacets  = null,
                                     Value = "2021"
                                 }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 6
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the unique users monthly without sub facet result.
        /// </summary>
        /// <value>
        /// The unique users monthly without sub facet result.
        /// </value>
        public static SolrResult UniqueUsersMonthlyWithoutSubFacetResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.SourceTitle
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = AutoCompleteCategory.SourceTitle
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 11
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the users report request yearly.
        /// </summary>
        /// <value>
        /// The users report request yearly.
        /// </value>
        public static UsersReportRequest UsersReportRequestYearly
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the users report request monthly.
        /// </summary>
        /// <value>
        /// The users report request monthly.
        /// </value>
        public static UsersReportRequest UsersReportRequestMonthly
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Month,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the users report request weekly.
        /// </summary>
        /// <value>
        /// The users report request weekly.
        /// </value>
        public static UsersReportRequest UsersReportRequestWeekly
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return request;
            }
        }

        /// <summary>
        /// Gets the users report request yearly with previous year.
        /// </summary>
        /// <value>
        /// The users report request yearly with previous year.
        /// </value>
        public static UsersReportRequest UsersReportRequestYearlyWithPreviousYear
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                return new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Year,
                    ReportOption = SearchReportGroup.PreviousYear,
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the users report request weekly with previous year.
        /// </summary>
        /// <value>
        /// The users report request weekly with previous year.
        /// </value>
        public static UsersReportRequest UsersReportRequestWeeklyWithPreviousYear
        {
            get
            {
                const string startDate = "01-01-2022";
                const string endDate = "01-01-2023";
                var request = new UsersReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.PreviousYear,
                    SubSiteId = null,
                };
                return request;
            }
        }

        /// <summary>
        /// Gets the sub sites unique users week result.
        /// </summary>
        /// <value>
        /// The sub sites unique users week result.
        /// </value>
        public static SolrResult SubSitesUniqueUsersWeekResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "3"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "4"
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
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users month result end year.
        /// </summary>
        /// <value>
        /// The sub site unique users month result end year.
        /// </value>
        public static SolrResult SubSiteUniqueUsersMonthResultEndYear => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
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
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 3,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "12"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 7
                                                                }
                                                            }
                                                        },
                                                        Value = "12"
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
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users month result.
        /// </summary>
        /// <value>
        /// The sub site unique users month result.
        /// </value>
        public static SolrResult SubSiteUniqueUsersMonthResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "3"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 11
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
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
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users with previous week result.
        /// </summary>
        /// <value>
        /// The sub site unique users with previous week result.
        /// </value>
        public static SolrResult SubSiteUniqueUsersWithPreviousWeekResult => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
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
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 3,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "3"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 7
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "2"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "3"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 7
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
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
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users with previous year result.
        /// </summary>
        /// <value>
        /// The sub site unique users with previous year result.
        /// </value>
        public static SolrResult SubSiteUniqueUsersWithPreviousYearResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Year, new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = null,
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 10
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = null,
                                                        Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 6
                                            }
                                        }
                                    },
                                    Value = "2023"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users monthly without sub facet result.
        /// </summary>
        /// <value>
        /// The sub site unique users monthly without sub facet result.
        /// </value>
        public static SolrResult SubSiteUniqueUsersMonthlyWithoutSubFacetResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "3"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 11
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = null,
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users week result.
        /// </summary>
        /// <value>
        /// The sub site unique users week result.
        /// </value>
        public static SolrResult SubSiteUniqueUsersWeekResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "4"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users refill facets.
        /// </summary>
        /// <value>
        /// The sub site unique users refill facets.
        /// </value>
        public static List<JsonFacetBucket> SubSiteUniqueUsersRefillFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.Month,
                        new JsonFacet{
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 4
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 7
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 35
                                            }
                                        }
                                    },
                                    Value = "2"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 8
                                            }
                                        }
                                    },
                                    Value = "3"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 8
                                            }
                                        }
                                    },
                                    Value = "4"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 7 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                                    Value = "5"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 3 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                                    Value = "6"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 1 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                                    Value = "7"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 6 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                                    Value = "8"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 8 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                                    Value = "9"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 34 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                                    Value = "10"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = null,
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 8
                                            }
                                        }
                                    },
                                    Value = "11"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = false,
                                    SubFacets = null,
                                    Value = "12"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 11
                        }
                    }
                },
                Value = "2022"
            },
            new JsonFacetBucket
            {
                Count = 2, HasSubFacets = false,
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
                                    Count = 0, HasSubFacets = false,
                                    SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 7 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                                    Value = "1"
                                }
                            },
                            HasSingleValue = false, NumberOfBuckets = 1, Value = 11
                        }
                    }
                },
                Value = "2023"
            },
        };

        /// <summary>
        /// Gets the sub site unique users yearly refill facets.
        /// </summary>
        /// <value>
        /// The sub site unique users yearly refill facets.
        /// </value>
        public static List<JsonFacetBucket> SubSiteUniqueUsersYearlyRefillFacets => new List<JsonFacetBucket>
        {
            new JsonFacetBucket
            {
                Count = 10, HasSubFacets = false,
                SubFacets = null,
                Value = "2019"
            },
            new JsonFacetBucket
            {
                Count = 10, HasSubFacets = false,
                SubFacets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.SiteId,
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 1,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.UniqueUsers,
                                            new JsonFacet
                                            {
                                                Value = 6
                                            }
                                        }
                                    },
                                    Value = "1"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 1,
                                    HasSubFacets = false,
                                    SubFacets = null,
                                    Value = "2"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.UniqueUsers,
                                            new JsonFacet
                                            {
                                                Value = 7
                                            }
                                        }
                                    },
                                    Value = "3"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 35
                        }
                    }
                },
                Value = "2022"
            },
            new JsonFacetBucket
            {
                Count = 2, HasSubFacets = false,
                SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.SiteId, new JsonFacet { AllBuckets = 0, Buckets = new List < JsonFacetBucket > { new JsonFacetBucket { Count = 1, HasSubFacets = false, SubFacets = new Dictionary < string, JsonFacet > { { AppUsageIndex.UniqueUsers, new JsonFacet { Value = 7 } } }, Value = "1" } }, HasSingleValue = false, NumberOfBuckets = 1, Value = 8 } } },
                Value = "2023"
            },
        };

        /// <summary>
        /// Gets the sub site unique users quarter result.
        /// </summary>
        /// <value>
        /// The sub site unique users quarter result.
        /// </value>
        public static SolrResult SubSiteUniqueUsersQuarterResult => new SolrResult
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
                                    Count = 4, HasSubFacets = false,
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
                                                        Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "3"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    },
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.SiteId,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = "1"
                                                                        },
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = "2"
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 11
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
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
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the sub site unique users yearly without sub facet.
        /// </summary>
        /// <value>
        /// The sub site unique users yearly without sub facet.
        /// </value>
        public static SolrResult SubSiteUniqueUsersYearlyWithoutSubFacet => new SolrResult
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
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.UniqueUsers,
                                                                new JsonFacet
                                                                {
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "1"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SiteId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 1,
                                                        HasSubFacets = false,
                                                        SubFacets = null,
                                                        Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 6
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        #endregion
    }
}