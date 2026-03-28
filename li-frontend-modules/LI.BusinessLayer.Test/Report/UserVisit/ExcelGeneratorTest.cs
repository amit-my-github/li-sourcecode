using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.UserVisit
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
            var actual = _target.Export(ExportRequest);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data weekly where segment is available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void GetExportWeeklyTestForAvailableSegment()
        {
            //Act
            var actual = _target.Export(ExportRequestWithAvailableSegment);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting export data weekly where multiple department available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void GetExportWeeklyMultipleDepartmentTest()
        {
            //Act
            var actual = _target.Export(ExportRequestWithMultipleDepartment);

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
        /// Scenario: Test method for getting export data monthly where Segment is available
        /// Expectation: Result should not be null and should return data for export monthly
        /// </summary>
        [TestMethod]
        public void GetExportTestForAvailableSegment()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonth);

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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetExportForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null);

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

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user visit report export data.
        /// </summary>
        /// <value>
        /// The user visit report export data.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportData
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentData,
                    ExportMonthlyUserData = UserVisitViewMonthUserExportData,
                    ExportMonthlyViewData = UserVisitViewMonthExportData,
                    ExportWeeklyUserData = UserVisitViewWeekUserExportData,
                    ExportWeeklyViewData = UserVisitViewWeekExportData,
                    ExportYearlyViewData = UserVisitViewYearExportData,
                    ExportYearlyUserData = UserVisitViewYearUserExportData,
                    MonthOrWeekViewHeader = MonthOrWeekHeader(),
                    YearViewHeader = YearHeader()
                };
            }
        }

        /// <summary>
        /// Gets the user visit report export data for exist company.
        /// </summary>
        /// <value>
        /// The user visit report export data for exist company.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportDataForExistCompany
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentDataForExistCompany,
                    ExportMonthlyUserData = UserVisitViewMonthUserExportDataForExistCompany,
                    ExportMonthlyViewData = UserVisitViewMonthExportDataForExistCompany,
                    ExportWeeklyUserData = UserVisitViewWeekUserExportDataForExistCompany,
                    ExportWeeklyViewData = UserVisitViewWeekExportDataForExistCompany,
                    ExportYearlyViewData = UserVisitViewYearExportDataForExistCompany,
                    ExportYearlyUserData = UserVisitViewYearUserExportDataForExistCompany,
                    MonthOrWeekViewHeader = MonthOrWeekHeader(),
                    YearViewHeader = YearHeader()
                };
            }
        }

        /// <summary>
        /// Gets the user visit report export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit report export data for all departments.
        /// </value>
        public static UserVisitReportExportData UserVisitReportExportDataForAllDepartments
        {
            get
            {
                return new UserVisitReportExportData
                {
                    UserVisitExportData = SolrSegmentDataForAllDepartments,
                    ExportMonthlyUserData = UserVisitViewMonthUserExportDataForAllDepartments,
                    ExportMonthlyViewData = UserVisitViewMonthExportDataForAllDepartments,
                    ExportWeeklyUserData = UserVisitViewWeekUserExportDataForAllDepartments,
                    ExportWeeklyViewData = UserVisitViewWeekExportDataForAllDepartments,
                    ExportYearlyViewData = UserVisitViewYearExportDataForAllDepartments,
                    ExportYearlyUserData = UserVisitViewYearUserExportDataForAllDepartments,
                    MonthOrWeekViewHeader = MonthOrWeekHeader(),
                    YearViewHeader = YearHeader()
                };
            }
        }

        /// <summary>
        /// Gets the solr Segment data.
        /// </summary>
        /// <value>
        /// The solr Segment data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<Dictionary<string, List<VisitReportExportData>>> SolrSegmentData
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                    {
                        new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "Segment1±Test2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                                        }
                                },
                                {
                                    "Segment2±test", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            },
                            new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "Segment1±Test2", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                                        }
                                },
                                {
                                    "Segment2±Test", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the solr Segment data for exist company.
        /// </summary>
        /// <value>
        /// The solr Segment data for exist company.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<Dictionary<string, List<VisitReportExportData>>> SolrSegmentDataForExistCompany
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                    {
                        new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "2±BJU±ARUpdates", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "1±Diverson±TestTest", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            },
                            new Dictionary<string, List<VisitReportExportData>>
                            {
                                {
                                    "2±BJU±ARUpdates", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                },
                                {
                                    "1±Diverson±TestTest", new List<VisitReportExportData>
                                        {
                                            new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                            new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                                        }
                                }
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the solr Segment data for all departments.
        /// </summary>
        /// <value>
        /// The solr Segment data for all departments.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<Dictionary<string, List<VisitReportExportData>>> SolrSegmentDataForAllDepartments
        {
            get
            {
                return new List<Dictionary<string, List<VisitReportExportData>>>
                {
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "IT±BJU±ARUpdates", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            "Test±Diverson±TestTest", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        }
                    },
                    new Dictionary<string, List<VisitReportExportData>>
                    {
                        {
                            "IT±BJU±ARUpdates", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        },
                        {
                            "Test±Diverson±TestTest", new List<VisitReportExportData>
                            {
                                new VisitReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                                new VisitReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}

                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the user visit view month export data.
        /// </summary>
        /// <value>
        /// The user visit view month export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewMonthExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment =  ReportVisit.Geen, TotalSearchTypes = TotalSearchTypesMonthorView()},
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view month export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit view month export data for all departments.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewMonthExportDataForAllDepartments
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                         new UserVisitExportData {Department = "IT", Segment = "Kluwer",  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department =  ReportVisit.Geen, Segment = "Diversen", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminUserVisitAllDepartment, CultureCode.DutchNetherlands), TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view month export data for exist company.
        /// </summary>
        /// <value>
        /// The user visit view month export data for exist company.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewMonthExportDataForExistCompany
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "Bju", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "Diverson", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "Bju",  TotalSearchTypes = TotalSearchTypesMonthorView()}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view year export data.
        /// </summary>
        /// <value>
        /// The user visit view year export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewYearExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment =  ReportVisit.Geen, TotalSearchTypes = TotalSearchTypes()}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view year export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit view year export data for all departments.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewYearExportDataForAllDepartments
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Department = "IT", Segment = "Kluwer",  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = "-geen-", Segment = "Diversen", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminUserVisitAllDepartment, CultureCode.DutchNetherlands),  TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view year export data for exist company.
        /// </summary>
        /// <value>
        /// The user visit view year export data for exist company.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewYearExportDataForExistCompany
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "Bju",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "Diverson", TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "Bju",  TotalSearchTypes = TotalSearchTypes()}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view year user export data.
        /// </summary>
        /// <value>
        /// The user visit view year user export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewYearUserExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment =  ReportVisit.Geen,  TotalSearchTypes = TotalSearchTypes()}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view year user export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit view year user export data for all departments.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewYearUserExportDataForAllDepartments
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Department = "IT", Segment = "Kluwer",  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = "-geen-", Segment = "Diversen", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminUserVisitAllDepartment, CultureCode.DutchNetherlands),  TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view year user export data for exist company.
        /// </summary>
        /// <value>
        /// The user visit view year user export data for exist company.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewYearUserExportDataForExistCompany
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "Bju",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "Diverson",  TotalSearchTypes = TotalSearchTypes()},
                        new UserVisitExportData {Segment = "Bju",   TotalSearchTypes = TotalSearchTypes()}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view week export data.
        /// </summary>
        /// <value>
        /// The user visit view week export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewWeekExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "new1",TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment =  ReportVisit.Geen,  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminUserVisitAllDepartment, CultureCode.DutchNetherlands)}
                    };
            }
        }


        /// <summary>
        /// Gets the user visit view week export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit view week export data for all departments.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewWeekExportDataForAllDepartments
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Department = "IT", Segment = "Segment1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = "-geen-", Segment = "Segment2", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminUserVisitAllDepartment, CultureCode.DutchNetherlands),  TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view week export data for exist company.
        /// </summary>
        /// <value>
        /// The user visit view week export data for exist company.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewWeekExportDataForExistCompany
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "Bju",  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "Diverson",  TotalSearchTypes = TotalSearchTypesMonthorView() },
                        new UserVisitExportData {Segment = "Bju",  TotalSearchTypes = TotalSearchTypesMonthorView()}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view week user export data.
        /// </summary>
        /// <value>
        /// The user visit view week user export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewWeekUserExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "new1",  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment =  ReportVisit.Geen, TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminUserVisitAllDepartment, CultureCode.DutchNetherlands)}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view week user export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit view week user export data for all departments.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewWeekUserExportDataForAllDepartments
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Department = "IT", Segment = "Kluwer", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = "-geen-", Segment = "Diversen",TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminUserVisitAllDepartment, CultureCode.DutchNetherlands),  TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view week user export data for exist company.
        /// </summary>
        /// <value>
        /// The user visit view week user export data for exist company.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewWeekUserExportDataForExistCompany
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "Bju", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "Diverson", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "Bju",TotalSearchTypes = TotalSearchTypesMonthorView()}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view month user export data.
        /// </summary>
        /// <value>
        /// The user visit view month user export data.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewMonthUserExportData
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "new1", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment =  ReportVisit.Geen, TotalSearchTypes = TotalSearchTypesMonthorView()},
                };
            }
        }

        /// <summary>
        /// Gets the user visit view month user export data for all departments.
        /// </summary>
        /// <value>
        /// The user visit view month user export data for all departments.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewMonthUserExportDataForAllDepartments
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Department = "IT", Segment = "Kluwer", TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = "-geen-", Segment = "Diversen",TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands), TotalSearchTypes = null}
                    };
            }
        }

        /// <summary>
        /// Gets the user visit view month user export data for exist company.
        /// </summary>
        /// <value>
        /// The user visit view month user export data for exist company.
        /// </value>
        public static ICollection<UserVisitExportData> UserVisitViewMonthUserExportDataForExistCompany
        {
            get
            {
                return new List<UserVisitExportData>
                    {
                        new UserVisitExportData {Segment = "Bju",  TotalSearchTypes = TotalSearchTypesMonthorView()},
                        new UserVisitExportData {Segment = "Diverson",  TotalSearchTypes = TotalSearchTypesMonthorView()}
                    };
            }
        }

        /// <summary>
        /// Totals the search types.
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> TotalSearchTypes()
        {
            var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"2015", ""},
                        {"2016", "2"}
                    };
            return globalPlaceholders;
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
        /// Gets the export request.
        /// </summary>
        /// <value>
        /// The export request.
        /// </value>
        private static ExportRequest ExportRequest
        {
            get { return new ExportRequest { IsSingleCompanySelected = false, IsWeeklyExport = false, UserVisitReportExportData = UserVisitReportExportData }; }
        }

        /// <summary>
        /// Gets the export request with available segment.
        /// </summary>
        /// <value>
        /// The export request with available segment.
        /// </value>
        private static ExportRequest ExportRequestWithAvailableSegment
        {
            get { return new ExportRequest { IsSingleCompanySelected = false, IsWeeklyExport = true, UserVisitReportExportData = UserVisitReportExportData }; }
        }

        /// <summary>
        /// Gets the export request with multiple department.
        /// </summary>
        /// <value>
        /// The export request with multiple department.
        /// </value>
        private static ExportRequest ExportRequestWithMultipleDepartment
        {
            get { return new ExportRequest { IsSingleCompanySelected = false, IsWeeklyExport = true, UserVisitReportExportData = UserVisitReportExportData,IsSingleCompanySelectedWithMultipleDepartment = true}; }
        }

        private static ExportRequest ExportRequestWithNullUsageExportData
        {
            get { return new ExportRequest { IsSingleCompanySelected = false, IsWeeklyExport = true, UserVisitReportExportData = null }; }
        }

        /// <summary>
        /// Gets the export request for month.
        /// </summary>
        /// <value>
        /// The export request for month.
        /// </value>
        private static ExportRequest ExportRequestForMonth
        {
            get { return new ExportRequest { IsSingleCompanySelected = true,  IsWeeklyExport = false, UserVisitReportExportData = UserVisitReportExportData }; }
        }

        /// <summary>
        /// Gets the export request for selected single company.
        /// </summary>
        /// <value>
        /// The export request for selected single company.
        /// </value>
        private static ExportRequest ExportRequestForSelectedSingleCompany
        {
            get { return new ExportRequest { IsSingleCompanySelected = true, IsWeeklyExport = false }; }
        }

        /// <summary>
        /// Gets the export request for month with selected single company.
        /// </summary>
        /// <value>
        /// The export request for month with selected single company.
        /// </value>
        private static ExportRequest ExportRequestForMonthWithSelectedSingleCompany
        {
            get { return new ExportRequest { IsSingleCompanySelected = true,  IsWeeklyExport = true, UserVisitReportExportData = UserVisitReportExportDataForExistCompany }; }
        }

        /// <summary>
        /// Gets the export request for month with all departments.
        /// </summary>
        /// <value>
        /// The export request for month with all departments.
        /// </value>
        private static ExportRequest ExportRequestForMonthWithAllDepartments
        {
            get { return new ExportRequest { IsSingleCompanySelected = true, IsSingleCompanySelectedWithMultipleDepartment = true, IsWeeklyExport = false, UserVisitReportExportData = UserVisitReportExportDataForAllDepartments }; }
        }

        #endregion
    }
}
