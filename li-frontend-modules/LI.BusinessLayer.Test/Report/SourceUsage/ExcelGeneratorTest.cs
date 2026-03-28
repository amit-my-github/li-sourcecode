using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.SourceUsage
{
    /// <summary>
    /// Excel generator test class.
    /// </summary>
    [TestClass]
    public class ExcelGeneratorTest : TestBase
    {
        #region Member variables

        private ExcelGenerator _target;
        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new ExcelGenerator("LI")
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
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetExportTest()
        {
            //Act
            var actual = _target.Export(ExportRequestForSelectedSingleCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data weekly
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void GetExportWeeklyTest()
        {
            //Act
            var actual = _target.Export(ExportRequestForCompanyAdmin);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data weekly where publication title is available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void GetExportWeeklyTestForAvailablePublicationTitle()
        {
            //Act
            var actual = _target.Export(ExportRequestWithAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data weekly where publication title is available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void GetExportWeeklyTestForAvailable()
        {
            //Act
            var actual = _target.Export(ExportRequestWithAvailable);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data where export data is null
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetExportTestForNullExportData()
        {
            //Act
            var actual = _target.Export(ExportRequestWithNullUsageExportData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data monthly where publication title is available
        /// Expectation: Result should not be null and should return data for export monthly
        /// </summary>
        [TestMethod]
        public void GetExportTestForAvailablePublicationTitle()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonth);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data monthly where publication title is not available
        /// Expectation: Result should not be null and should return data for export monthly
        /// </summary>
        [TestMethod]
        public void GetExportTestForAvailablePublicationTitleIsFalse()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonthNoPublisherTitle);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetExportTestForExistCompany()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonthWithSelectedSingleCompany);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data with single company publisher user
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetPublisherUserExportForExistCompany()
        {
            //Act
            var actual = _target.Export(ExportRequestMonthWithSelectedSingleCompanyForPublisherUser);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data where all departments available with single company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void GetExportTestForExistCompanyWithAllDepartments()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonthWithAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportData
        {
            get
            {
                return new SourceUsageReportExportData
                {
                    SourceUsageExportData = SolrPublisherData,
                    ExportUserData = SourceUsageViewWeekUserExportData,
                    ExportViewData = SourceUsageViewWeekExportData,
                    ViewHeader = MonthOrWeekHeader()
                };
            }
        }

        /// <summary>
        /// Gets the source usage report weekly request.
        /// </summary>
        /// <value>
        /// The source usage report weekly request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportWeeklyRequest => new SourceUsageReportRequest
        {
            IsPublisher = false,
            ReportPeriod = AppUsageIndex.Week
        };

        /// <summary>
        /// Gets the source usage report monthly request.
        /// </summary>
        /// <value>
        /// The source usage report monthly request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportMonthlyRequest => new SourceUsageReportRequest
        {
            IsPublisher = false,
            ReportPeriod = AppUsageIndex.Month
        };

        /// <summary>
        /// Gets the source usage report quarterly request.
        /// </summary>
        /// <value>
        /// The source usage report quarterly request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportQuarterlyRequest => new SourceUsageReportRequest
        {
            IsPublisher = false,
            ReportPeriod = AppUsageIndex.Quarter
        };

        /// <summary>
        /// Gets the source usage report yearly request.
        /// </summary>
        /// <value>
        /// The source usage report yearly request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportYearlyRequest => new SourceUsageReportRequest
        {
            ReportPeriod = AppUsageIndex.Year
        };

        /// <summary>
        /// Gets the source usage report publisher user.
        /// </summary>
        /// <value>
        /// The source usage report publisher user.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportPublisherUser => new SourceUsageReportRequest
        {
            IsPublisher = true,
            ReportPeriod = AppUsageIndex.Month
        };

        /// <summary>
        /// Gets the source usage report export data for exist company.
        /// </summary>
        /// <value>
        /// The source usage report export data for exist company.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportDataForExistCompany
        {
            get
            {
                return new SourceUsageReportExportData
                {
                    SourceUsageExportData = SolrPublisherDataForExistCompany,
                    ExportUserData = SourceUsageViewWeekUserExportDataForExistCompany,
                    ExportViewData = SourceUsageViewWeekExportDataForExistCompany,
                    ViewHeader = MonthOrWeekHeader()
                };
            }
        }

        /// <summary>
        /// Gets the source usage report export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage report export data for all departments.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportDataForAllDepartments
        {
            get
            {
                return new SourceUsageReportExportData
                {
                    SourceUsageExportData = SolrPublisherDataForAllDepartments,
                    ExportUserData = SourceUsageViewWeekUserExportDataForAllDepartments,
                    ExportViewData = SourceUsageViewWeekExportDataForAllDepartments,
                    ViewHeader = YearHeader()
                };
            }
        }

        /// <summary>
        /// Gets the solr publisher data.
        /// </summary>
        /// <value>
        /// The solr publisher data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherData
        {
            get
            {
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "publisher2±Publication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var yearWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "publisher2±Publication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>{
                    { AppUsageIndex.Year, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers), yearWishUniqueUsers }
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the solr publisher data for exist company.
        /// </summary>
        /// <value>
        /// The solr publisher data for exist company.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherDataForExistCompany
        {
            get
            {
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var companyIdWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>{
                    { AppUsageIndex.CompanyId, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.CompanyId, separator, AppUsageIndex.UniqueUsers), companyIdWishUniqueUsers }
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the solr publisher data for all departments.
        /// </summary>
        /// <value>
        /// The solr publisher data for all departments.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherDataForAllDepartments
        {
            get
            {
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "IT±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                        }
                    },
                    {
                        "Test±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                        }
                    }
                };
                var departmentWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "IT±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                        }
                    },
                    {
                        "Test±Diverson±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>{
                    { AppUsageIndex.Department, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Department, separator, AppUsageIndex.UniqueUsers), departmentWishUniqueUsers }
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the source usage view week export data.
        /// </summary>
        /// <value>
        /// The source usage view week export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekExportData
        {
            get
            {
                return new List<SourceUsageExportData>
                    {
                        new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands)}
                    };
            }
        }

        /// <summary>
        /// Gets the source usage view week export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage view week export data for all departments.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekExportDataForAllDepartments
        {
            get
            {
                return new List<SourceUsageExportData>
                    {
                        new SourceUsageExportData {Department = "IT", Publisher = "Kluwer", Title = "50 vragen over erfpacht", TotalSearchTypes = TotalSearchTypesMonthorView(), IsSourceUsage = true},
                        new SourceUsageExportData {Department = "-geen-", Publisher = "Diversen", Title = "AB", TotalSearchTypes = TotalSearchTypesMonthorView(), IsSourceUsage = true},
                        new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands), Title = "AB", TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the source usage view week export data for exist company.
        /// </summary>
        /// <value>
        /// The source usage view week export data for exist company.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekExportDataForExistCompany
        {
            get
            {
                return new List<SourceUsageExportData>
                    {
                        new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView() },
                        new SourceUsageExportData {Publisher = "Diverson", Title = "TestPublication", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView() },
                        new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView() }
                    };
            }
        }

        /// <summary>
        /// Gets the source usage view month user export data.
        /// </summary>
        /// <value>
        /// The source usage view month user export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekUserExportData
        {
            get
            {
                return new List<SourceUsageExportData>
                    {
                        new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands)}
                    };
            }
        }

        /// <summary>
        /// Gets the source usage view week user export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage view week user export data for all departments.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekUserExportDataForAllDepartments
        {
            get
            {
                return new List<SourceUsageExportData>
                    {
                        new SourceUsageExportData {Department = "IT", Publisher = "Kluwer", Title = "50 vragen over erfpacht", TotalSearchTypes = TotalSearchTypesMonthorView(), IsSourceUsage = true},
                        new SourceUsageExportData {Department = "-geen-", Publisher = "Diversen", Title = "AB", TotalSearchTypes = TotalSearchTypesMonthorView(), IsSourceUsage = true},
                        new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands), Title = "AB", TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the source usage view week user export data for exist company.
        /// </summary>
        /// <value>
        /// The source usage view week user export data for exist company.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekUserExportDataForExistCompany
        {
            get
            {
                return new List<SourceUsageExportData>
                    {
                        new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView() },
                        new SourceUsageExportData {Publisher = "Diverson", Title = "TestPublication", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView() },
                        new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthorView() }
                    };
            }
        }

        /// <summary>
        /// Totals the search types monthor view.
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> TotalSearchTypesMonthorView()
        {
            var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"2015-01", ""},
                        {"2016", "2"},
                        {"2017-02", "2"}
                    };
            return globalPlaceholders;
        }

        /// <summary>
        /// Years the header.
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> YearHeader()
        {
            var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"2015", ""},
                        {"2016", "2"},
                        {"2017", "2"}
                    };
            return globalPlaceholders;
        }

        /// <summary>
        /// Monthes the or week header.
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> MonthOrWeekHeader()
        {
            var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"2015-01", "1"},
                        {"2016-01", "2"},
                        {"2017-02", "2"}
                    };
            return globalPlaceholders;
        }

        /// <summary>
        /// Gets the export request for company admin.
        /// </summary>
        /// <value>
        /// The export request for company admin.
        /// </value>
        private static ExportRequest ExportRequestForCompanyAdmin
        {
            get { return new ExportRequest { IsSingleCompanySelectedWithMultipleDepartment = true, IsSingleCompanySelected = false, IsPublicationTitleAvailable = false, IsWeeklyExport = true, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportWeeklyRequest }; }
        }

        /// <summary>
        /// Gets the export request with available publication title.
        /// </summary>
        /// <value>
        /// The export request with available publication title.
        /// </value>
        private static ExportRequest ExportRequestWithAvailablePublicationTitle
        {
            get { return new ExportRequest { IsSingleCompanySelected = false, IsPublicationTitleAvailable = true, IsWeeklyExport = true, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportWeeklyRequest }; }
        }

        /// <summary>
        /// Gets the export request with null usage export data.
        /// </summary>
        /// <value>
        /// The export request with null usage export data.
        /// </value>
        private static ExportRequest ExportRequestWithNullUsageExportData
        {
            get { return new ExportRequest { IsSingleCompanySelected = false, IsPublicationTitleAvailable = true, IsWeeklyExport = true, SourceUsageReportExportData = null, SourceUsageReportRequest = SourceUsageReportQuarterlyRequest }; }
        }

        /// <summary>
        /// Gets the export request with available publication title.
        /// </summary>
        /// <value>
        /// The export request with available publication title.
        /// </value>
        private static ExportRequest ExportRequestWithAvailable
        {
            get { return new ExportRequest { IsSingleCompanySelectedWithMultipleDepartment = false, IsSingleCompanySelected = false, IsPublicationTitleAvailable = false, IsWeeklyExport = true, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportWeeklyRequest }; }
        }

        /// <summary>
        /// Gets the export request for month.
        /// </summary>
        /// <value>
        /// The export request for month.
        /// </value>
        private static ExportRequest ExportRequestForMonth
        {
            get { return new ExportRequest { IsSingleCompanySelected = true, IsPublicationTitleAvailable = true, IsWeeklyExport = false, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportMonthlyRequest }; }
        }

        /// <summary>
        /// Gets the export request for month np publisher title.
        /// </summary>
        /// <value>
        /// The export request for month np publisher title.
        /// </value>
        private static ExportRequest ExportRequestForMonthNoPublisherTitle
        {
            get { return new ExportRequest { IsSingleCompanySelected = false, IsPublicationTitleAvailable = false, IsWeeklyExport = false, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportMonthlyRequest }; }
        }

        /// <summary>
        /// Gets the export request for selected single company.
        /// </summary>
        /// <value>
        /// The export request for selected single company.
        /// </value>
        private static ExportRequest ExportRequestForSelectedSingleCompany
        {
            get { return new ExportRequest { IsSingleCompanySelected = true, IsPublicationTitleAvailable = false, IsWeeklyExport = false, SourceUsageReportRequest = SourceUsageReportYearlyRequest }; }
        }

        /// <summary>
        /// Gets the export request for month with selected single company.
        /// </summary>
        /// <value>
        /// The export request for month with selected single company.
        /// </value>
        private static ExportRequest ExportRequestForMonthWithSelectedSingleCompany
        {
            get { return new ExportRequest { IsSingleCompanySelected = true, IsPublicationTitleAvailable = false, IsWeeklyExport = true, SourceUsageReportExportData = SourceUsageReportExportDataForExistCompany, SourceUsageReportRequest = SourceUsageReportMonthlyRequest }; }
        }

        /// <summary>
        /// Gets the export request month with selected single company for publisher user.
        /// </summary>
        /// <value>
        /// The export request month with selected single company for publisher user.
        /// </value>
        private static ExportRequest ExportRequestMonthWithSelectedSingleCompanyForPublisherUser
        {
            get { return new ExportRequest { IsSingleCompanySelected = true, IsPublicationTitleAvailable = false, IsWeeklyExport = true, SourceUsageReportExportData = SourceUsageReportExportDataForExistCompany, SourceUsageReportRequest = SourceUsageReportPublisherUser }; }
        }

        /// <summary>
        /// Gets the export request for month with all departments.
        /// </summary>
        /// <value>
        /// The export request for month with all departments.
        /// </value>
        private static ExportRequest ExportRequestForMonthWithAllDepartments
        {
            get { return new ExportRequest { IsSingleCompanySelected = true, IsSingleCompanySelectedWithMultipleDepartment = true, IsWeeklyExport = false, SourceUsageReportExportData = SourceUsageReportExportDataForAllDepartments, SourceUsageReportRequest = SourceUsageReportMonthlyRequest }; }
        }

        #endregion
    }
}
