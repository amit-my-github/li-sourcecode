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
    /// Source usage report excel generator test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SourceUsageReportExcelGeneratorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private SourceUsageReportExcelGenerator _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SourceUsageReportExcelGenerator("LI")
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageForNullRequestTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageTest()
        {
            //Act
            var actual = _target.Export(ExportRequestForCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3946, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data weekly
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageWeeklyTest()
        {
            //Act
            var actual = _target.Export(ExportRequestForCompanyAdmin);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4066, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data weekly where publication title is available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageWeeklyTestForAvailablePublicationTitle()
        {
            //Act
            var actual = _target.Export(ExportRequestWithAvailablePublicationTitle);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4113, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data weekly where publication title is available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageWeeklyTestForAvailable()
        {
            //Act
            var actual = _target.Export(ExportRequestWithAvailable);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4066, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data where export data is null
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageTestForNullExportData()
        {
            //Act
            var actual = _target.Export(ExportRequestWithNullUsageExportData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3643, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data monthly where publication title is available
        /// Expectation: Result should not be null and should return data for export monthly
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageTestForAvailablePublicationTitle()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonth);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3983, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data monthly where publication title is not available
        /// Expectation: Result should not be null and should return data for export monthly
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageTestForAvailablePublicationTitleIsFalse()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonthNoPublisherTitle);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4067, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data with company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageTestWithCompany()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonthWithCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3946, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export total usage data where all departments available with company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportTotalUsageTestForCompanyWithAllDepartments()
        {
            //Act
            var actual = _target.Export(ExportRequestForMonthWithAllDepartments);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4119, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserTest()
        {
            //Arrange
            var request = ExportRequestForCompany;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3949, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data weekly
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserWeeklyTest()
        {
            //Arrange
            var request = ExportRequestForCompanyAdmin;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4068, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data weekly where publication title is available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserWeeklyTestForAvailablePublicationTitle()
        {
            //Arrange
            var request = ExportRequestWithAvailablePublicationTitle;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4115, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data weekly where publication title is available
        /// Expectation: Result should not be null and should return data for export weekly
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserWeeklyTestForAvailable()
        {
            //Arrange
            var request = ExportRequestWithAvailable;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4068, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data where export data is null
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserTestForNullExportData()
        {
            //Arrange
            var request = ExportRequestWithNullUsageExportData;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);

            Assert.AreEqual(3644, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data monthly where publication title is available
        /// Expectation: Result should not be null and should return data for export monthly
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserTestForAvailablePublicationTitle()
        {
            //Arrange
            var request = ExportRequestForMonth;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3986, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data monthly where publication title is not available
        /// Expectation: Result should not be null and should return data for export monthly
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserTestForAvailablePublicationTitleIsFalse()
        {
            //Arrange
            var request = ExportRequestForMonthNoPublisherTitle;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4070, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data with company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserTestWithCompany()
        {
            //Arrange
            var request = ExportRequestForMonthWithCompany;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3949, actual.Length);
        }

        /// <summary>
        /// Scenario: Test method for export unique user data where all departments available with company
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void ExportUniqueUserTestForCompanyWithAllDepartments()
        {
            //Arrange
            var request = ExportRequestForMonthWithAllDepartments;
            request.IsApplyUniqueUser = true;

            //Act
            var actual = _target.Export(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4121, actual.Length);
        }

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

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export request for company admin.
        /// </summary>
        /// <value>
        /// The export request for company admin.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForCompanyAdmin => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = false, IsPublicationTitleAvailable = false, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportWeeklyRequest };

        /// <summary>
        /// Gets the export request with available publication title.
        /// </summary>
        /// <value>
        /// The export request with available publication title.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestWithAvailablePublicationTitle => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = false, IsPublicationTitleAvailable = true, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportWeeklyRequest };

        /// <summary>
        /// Gets the export request with null usage export data.
        /// </summary>
        /// <value>
        /// The export request with null usage export data.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestWithNullUsageExportData => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = false, IsPublicationTitleAvailable = true, SourceUsageReportExportData = null, SourceUsageReportRequest = SourceUsageReportQuarterlyRequest };

        /// <summary>
        /// Gets the export request with available publication title.
        /// </summary>
        /// <value>
        /// The export request with available publication title.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestWithAvailable => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = false, IsPublicationTitleAvailable = false, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportWeeklyRequest };

        /// <summary>
        /// Gets the export request for month.
        /// </summary>
        /// <value>
        /// The export request for month.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForMonth => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = true, IsPublicationTitleAvailable = true, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportMonthlyRequest };

        /// <summary>
        /// Gets the export request for month np publisher title.
        /// </summary>
        /// <value>
        /// The export request for month np publisher title.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForMonthNoPublisherTitle => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = false, IsPublicationTitleAvailable = false, SourceUsageReportExportData = SourceUsageReportExportData, SourceUsageReportRequest = SourceUsageReportMonthlyRequest };

        /// <summary>
        /// Gets the export request for selected single company.
        /// </summary>
        /// <value>
        /// The export request for selected single company.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForCompany => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = true, IsPublicationTitleAvailable = false, SourceUsageReportRequest = SourceUsageReportMonthlyRequest, SourceUsageReportExportData = SourceUsageReportExportDataForExistCompany };

        /// <summary>
        /// Gets the export request for month with selected single company.
        /// </summary>
        /// <value>
        /// The export request for month with selected single company.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForMonthWithCompany => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = true, IsPublicationTitleAvailable = false, SourceUsageReportRequest = SourceUsageReportMonthlyRequest, SourceUsageReportExportData = SourceUsageReportExportDataForExistCompany };

        /// <summary>
        /// Gets the export request for month with all departments.
        /// </summary>
        /// <value>
        /// The export request for month with all departments.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForMonthWithAllDepartments => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = true, SourceUsageReportExportData = SourceUsageReportExportDataForAllDepartments, SourceUsageReportRequest = SourceUsageReportWeeklyRequest };

        /// <summary>
        /// Gets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherData,
            ExportUserData = SourceUsageViewWeekUserExportData,
            ExportViewData = SourceUsageViewWeekExportData,
            ViewHeader = ViewHeader,
        };

        /// <summary>
        /// Gets the source usage report export data for exist company.
        /// </summary>
        /// <value>
        /// The source usage report export data for exist company.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportDataForExistCompany => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForExistCompany,
            ExportUserData = SourceUsageViewWeekUserExportDataForExistCompany,
            ExportViewData = SourceUsageViewWeekExportDataForExistCompany,
            ViewHeader = ViewHeader,
        };

        /// <summary>
        /// Gets the source usage report export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage report export data for all departments.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportDataForAllDepartments => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForAllDepartments,
            ExportUserData = SourceUsageViewWeekUserExportDataForAllDepartments,
            ExportViewData = SourceUsageViewWeekExportDataForAllDepartments,
            ViewHeader = YearHeader
        };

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
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "publisher2±Publication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var yearWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "publisher2±Publication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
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
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diversion±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var companyIdWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "2±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "1±Diversion±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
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
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Test±Diversion±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    }
                };
                var departmentWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "IT±BJU±ARUpdates", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
                        }
                    },
                    {
                        "Test±Diversion±TestPublication", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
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
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView},
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView},
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView},
            new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands)}
        };

        /// <summary>
        /// Gets the source usage view week export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage view week export data for all departments.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekExportDataForAllDepartments => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Department = "IT", Publisher = "Kluwer", Title = "50 vragen over erfpacht", TotalSearchTypes = TotalSearchTypesMonthView, IsSourceUsage = true},
            new SourceUsageExportData {Department = "-geen-", Publisher = "Diversion", Title = "AB", TotalSearchTypes = TotalSearchTypesMonthView, IsSourceUsage = true},
            new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands), Title = "AB", TotalSearchTypes = null}
        };

        /// <summary>
        /// Gets the source usage view week export data for exist company.
        /// </summary>
        /// <value>
        /// The source usage view week export data for exist company.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekExportDataForExistCompany => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView },
            new SourceUsageExportData {Publisher = "Diversion", Title = "TestPublication", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView },
            new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView }
        };

        /// <summary>
        /// Gets the source usage view month user export data.
        /// </summary>
        /// <value>
        /// The source usage view month user export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekUserExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView},
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView},
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView},
            new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands)}
        };

        /// <summary>
        /// Gets the source usage view week user export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage view week user export data for all departments.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekUserExportDataForAllDepartments => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Department = "IT", Publisher = "Kluwer", Title = "50 vragen over erfpacht", TotalSearchTypes = TotalSearchTypesMonthView, IsSourceUsage = true},
            new SourceUsageExportData {Department = "-geen-", Publisher = "Diversion", Title = "AB", TotalSearchTypes = TotalSearchTypesMonthView, IsSourceUsage = true},
            new SourceUsageExportData {Department = TextResourceManager.GetResource(TextResourceKeys.AdminSourceUsageAllDepartment, CultureCode.DutchNetherlands), Title = "AB", TotalSearchTypes = null}
        };

        /// <summary>
        /// Gets the source usage view week user export data for exist company.
        /// </summary>
        /// <value>
        /// The source usage view week user export data for exist company.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekUserExportDataForExistCompany => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView },
            new SourceUsageExportData {Publisher = "Diversion", Title = "TestPublication", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView },
            new SourceUsageExportData {Publisher = "Bju", Title = "ARUpdates", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypesMonthView }
        };

        /// <summary>
        /// Totals the search types month view.
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> TotalSearchTypesMonthView => new Dictionary<string, string> { { "2019-01", "" }, { "2021", "2" }, { "2022-02", "2" } };

        /// <summary>
        /// Years the header.
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> YearHeader => new Dictionary<string, string> { { "2019", "" }, { "2021", "2" }, { "2022", "2" } };

        /// <summary>
        /// Gets the view header.
        /// </summary>
        /// <value>
        /// The view header.
        /// </value>
        private static Dictionary<string, string> ViewHeader => new Dictionary<string, string> { { "2019-01", "1" }, { "2021-01", "2" }, { "2022-02", "2" } };

        /// <summary>
        /// Gets the source usage report weekly request.
        /// </summary>
        /// <value>
        /// The source usage report weekly request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportWeeklyRequest => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ReportPeriod = AppUsageIndex.Week
        };

        /// <summary>
        /// Gets the source usage report monthly request.
        /// </summary>
        /// <value>
        /// The source usage report monthly request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportMonthlyRequest => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ReportPeriod = AppUsageIndex.Month
        };

        /// <summary>
        /// Gets the source usage report quarterly request.
        /// </summary>
        /// <value>
        /// The source usage report quarterly request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportQuarterlyRequest => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ReportPeriod = AppUsageIndex.Quarter
        };

        /// <summary>
        /// Gets the source usage report yearly request.
        /// </summary>
        /// <value>
        /// The source usage report yearly request.
        /// </value>
        public static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportYearlyRequest => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ReportPeriod = AppUsageIndex.Year
        };

        /// <summary>
        /// Gets the export request for selected single company.
        /// </summary>
        /// <value>
        /// The export request for selected single company.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.ExportRequest ExportRequestForSelectedSingleCompany => new Model.BusinessModel.Reports.SourceUsage.ExportRequest { IsCompanySelected = true, IsPublicationTitleAvailable = false, SourceUsageReportRequest = SourceUsageReportYearlyRequest };

        #endregion
    }
}
