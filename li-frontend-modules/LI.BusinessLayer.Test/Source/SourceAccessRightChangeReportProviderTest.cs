using LI.BusinessLayer.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Source;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Source
{
    /// <summary>
    /// Source access right change report provider test class
    /// </summary>
    [TestClass]
    public class SourceAccessRightChangeReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceAccessRightChangeReportProvider _target;

        /// <summary>
        /// The mock source access rights change repository
        /// </summary>
        private Mock<ISourceAccessRightsChangeRepository> _mockSourceAccessRightsChangeRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockSourceAccessRightsChangeRepository = new Mock<ISourceAccessRightsChangeRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new SourceAccessRightChangeReportProvider(SubSiteCode.DefaultSubSiteCode, _mockSourceAccessRightsChangeRepository.Object, _mockSolrSearcher.Object)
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
        /// Scenario: Test method to get byte for source access rights change report.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SourceAccessRightChangeReportFileTest()
        {
            //Act
            var actual = _target.SourceAccessRightChangeReportFile(SourceAccessRightsChanges, "Test", CultureCode.EnglishUnitedStates);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method to get report periods.
        /// Expectation: Result should return report periods.
        /// </summary>
        [TestMethod]
        public void GetReportPeriodsTest()
        {
            //Arrange
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetReportPeriods(It.IsAny<int>(), It.IsAny<int>())).Returns(ReportPeriodDataSet);

            //Act
            var actual = _target.GetReportPeriods(1);

            //Assert
            Assert.IsNotNull(actual);
            var sourceAccessRightsChange = (List<SourceAccessRightsChange>)actual;
            Assert.AreEqual(2, sourceAccessRightsChange.Count);
            Assert.AreEqual(2, sourceAccessRightsChange[0].RunId);
            Assert.AreEqual(new DateTime(2019, 03, 02, 14, 17, 04, DateTimeKind.Unspecified), sourceAccessRightsChange[0].DateAdded);
            Assert.AreEqual(1, sourceAccessRightsChange[1].RunId);
            Assert.AreEqual(new DateTime(2019, 01, 01, 14, 17, 04, DateTimeKind.Unspecified), sourceAccessRightsChange[1].DateAdded);
        }

        /// <summary>
        /// Scenario: Test method to get report periods when report period data is null.
        /// Expectation: Result should return null.
        /// </summary>
        [TestMethod]
        public void GetReportPeriodsWithNullDataTest()
        {
            //Arrange
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetReportPeriods(It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetReportPeriods(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get report periods when given invalid company.
        /// Expectation: Result should return null.
        /// </summary>
        [TestMethod]
        public void GetReportPeriodsWithInvalidCompanyIdTest()
        {
            //Act
            var actual = _target.GetReportPeriods(0);

            //Assert
            Assert.IsNull(actual);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetReportPeriods(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get source access rights change report data.
        /// Expectation: Result should return source access rights change report data.
        /// </summary>
        [TestMethod]
        public void GetSourceAccessRightsChangeReportTest()
        {
            //Arrange
            _mockSourceAccessRightsChangeRepository.SetupSequence(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChangesData).Returns(SourceAccessRightsChangesPreviousData);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetPreviousRunId(It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Document);

            //Act
            var actual = _target.GetSourceAccessRightsChangeReport(2, 1);

            //Assert
            Assert.IsNotNull(actual);
            var sourceAccessRightsChange = (List<SourceAccessRightsChange>)actual;
            Assert.AreEqual(5, sourceAccessRightsChange.Count);
            Assert.AreEqual("BJu", sourceAccessRightsChange[0].Publisher);
            Assert.AreEqual("Achtergestelde vorderingen - druk: 1 - 2005", sourceAccessRightsChange[0].Title);
            Assert.AreEqual("Title added", sourceAccessRightsChange[0].ChangeType);
            Assert.AreEqual("BJu", sourceAccessRightsChange[1].Publisher);
            Assert.AreEqual("Derivative Actions in Chinese Company Law - druk: onbekend - 2015", sourceAccessRightsChange[1].Title);
            Assert.AreEqual("Title added", sourceAccessRightsChange[1].ChangeType);
            Assert.AreEqual("Kluwer", sourceAccessRightsChange[2].Publisher);
            Assert.AreEqual("Handboek Milieurecht - druk: 3 - 2010", sourceAccessRightsChange[2].Title);
            Assert.AreEqual("Title added", sourceAccessRightsChange[2].ChangeType);
            Assert.AreEqual("BJu", sourceAccessRightsChange[3].Publisher);
            Assert.AreEqual("Industrial Design Rights - druk: 2 - 2015", sourceAccessRightsChange[3].Title);
            Assert.AreEqual("Title removed", sourceAccessRightsChange[3].ChangeType);
            Assert.AreEqual("Kluwer", sourceAccessRightsChange[4].Publisher);
            Assert.AreEqual("Social enterprises in the EU - druk: 1 - 2018", sourceAccessRightsChange[4].Title);
            Assert.AreEqual("Title removed", sourceAccessRightsChange[4].ChangeType);
        }

        /// <summary>
        /// Scenario: Test method to get source access rights change report data when given invalid input.
        /// Expectation: Result should return null.
        /// </summary>
        [TestMethod]
        public void GetSourceAccessRightsChangeReportWithInvalidInputTest()
        {
            //Act
            var actual = _target.GetSourceAccessRightsChangeReport(0, 0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetPreviousRunId(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get source access rights change report data when no change in rights.
        /// Expectation: Result should return null.
        /// </summary>
        [TestMethod]
        public void GetSourceAccessRightsChangeReportWithNoChangeTest()
        {
            //Arrange
            _mockSourceAccessRightsChangeRepository.SetupSequence(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChangesData).Returns(SourceAccessRightsChangesData);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetPreviousRunId(It.IsAny<int>(), It.IsAny<int>())).Returns(1);

            //Act
            var actual = _target.GetSourceAccessRightsChangeReport(2, 2);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to export byte array of source access rights change report.
        /// Expectation:  Result should be match with expected value. 
        /// </summary>
        [TestMethod]
        public void GetSourceAccessRightsChangeReportExportDataTest()
        {
            //Arrange
            _mockSourceAccessRightsChangeRepository.SetupSequence(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>())).Returns(SourceAccessRightsChangesData).Returns(SourceAccessRightsChangesPreviousData);
            _mockSourceAccessRightsChangeRepository.Setup(x => x.GetPreviousRunId(It.IsAny<int>(), It.IsAny<int>())).Returns(1);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Document);
          
            //Act
            var actual = _target.GetSourceAccessRightsChangeReportExportData(2, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Test method to export byte array of source access rights change report when applied invalid input.
        /// Expectation:  Result should be match with expected value. 
        /// </summary>
        [TestMethod]
        public void GetSourceAccessRightsChangeReportExportDataWithInvalidInputTest()
        {
            //Act
            var actual = _target.GetSourceAccessRightsChangeReportExportData(0, 0);

            //Assert
            Assert.AreEqual(0, actual.Length);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetSourceAccessRightsChange(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockSourceAccessRightsChangeRepository.Verify(x => x.GetPreviousRunId(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get solr data and setSolrData.
        /// Expectation:  Result should be not null and solr data are null. 
        /// </summary>
        [TestMethod]
        public void SetSolrDataTest()
        {
            //Act
            var actual = _target.SetSolrData(SourceAccessRights);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.ElementAt(0).Isbn);
            Assert.AreEqual(null, actual.ElementAt(0).IssueYear);
            Assert.AreEqual(null, actual.ElementAt(0).SourceType);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the source access rights.
        /// </summary>
        /// <value>
        /// The source access rights.
        /// </value>
        private static ICollection<SourceAccessRightsChangeDTO> SourceAccessRights => new Collection<SourceAccessRightsChangeDTO>
        {
            new SourceAccessRightsChangeDTO
            {
                Publisher = "BJuTest",
                Title = "Familie test data",
                ChangeType = "Adds"
            }
        };

        /// <summary>
        /// Gets the source access rights changes.
        /// </summary>
        /// <value>
        /// The source access rights changes.
        /// </value>
        private static ICollection<SourceAccessRightsChangeDTO> SourceAccessRightsChanges => new Collection<SourceAccessRightsChangeDTO>
        {
            new SourceAccessRightsChangeDTO
            {
                Publisher = "BJu",
                Title = "Familie & Recht (F&R)",
                ChangeType = "Add"
            },
            new SourceAccessRightsChangeDTO
            {
                Publisher = "BJu",
                Title = "Recht en Methode (ReM)",
                ChangeType = "Remove"
            }
        };

        /// <summary>
        /// Gets the report period data set.
        /// </summary>
        /// <value>
        /// The report period data set.
        /// </value>
        private static DataSet ReportPeriodDataSet
        {
            get
            {
                var response = new DataSet("ReportPeriod") { Locale = CultureInfo.InvariantCulture };
                var reportPeriodTable = ReportPeriodDataTable;
                response.Tables.Add(reportPeriodTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the report period data table.
        /// </summary>
        /// <value>
        /// The report period data table.
        /// </value>
        private static DataTable ReportPeriodDataTable
        {
            get
            {
                var selectedData = new DataTable("ReportPeriod") { Locale = CultureInfo.InvariantCulture };
                selectedData.Clear();
                selectedData.Columns.Add("RunId", typeof(long));
                selectedData.Columns.Add("DateAdded", typeof(DateTime));
                var dataRow = selectedData.NewRow();
                dataRow["RunId"] = 2;
                dataRow["DateAdded"] = new DateTime(2019, 03, 02, 14, 17, 04, DateTimeKind.Unspecified);
                selectedData.Rows.Add(dataRow);
                dataRow = selectedData.NewRow();
                dataRow["RunId"] = 1;
                dataRow["DateAdded"] = new DateTime(2019, 01, 01, 14, 17, 04, DateTimeKind.Unspecified);
                selectedData.Rows.Add(dataRow);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the source access rights changes data.
        /// </summary>
        /// <value>
        /// The source access rights changes data.
        /// </value>
        private static ICollection<SourceAccessRightsChangeDTO> SourceAccessRightsChangesData => new List<SourceAccessRightsChangeDTO>
        {
            new SourceAccessRightsChangeDTO
            {
                Publisher = "BJu",
                Title = "Achtergestelde vorderingen - druk: 1 - 2005",
                CompanyId = 2,
                Source ="Achtergestelde vorderingen - druk: 1 - 2005",
                SourceType = "DIGIBIEB"
            },
            new SourceAccessRightsChangeDTO
            {
                Publisher = "BJu",
                Title = "Derivative Actions in Chinese Company Law - druk: onbekend - 2015",
                CompanyId = 2,
                Source ="Derivative Actions in Chinese Company Law - druk: onbekend - 2015",
                SourceType = "DIGIBIEB"
            },
            new SourceAccessRightsChangeDTO
            {
                Publisher = "Kluwer",
                Title = "Handboek Milieurecht - druk: 3 - 2010",
                CompanyId = 2,
                Source ="Handboek Milieurecht - druk: 3 - 2010",
                SourceType = "DIGIBIEB"
            }
        };

        /// <summary>
        /// Gets the source access rights changes previous data.
        /// </summary>
        /// <value>
        /// The source access rights changes previous data.
        /// </value>
        private static ICollection<SourceAccessRightsChangeDTO> SourceAccessRightsChangesPreviousData => new Collection<SourceAccessRightsChangeDTO>
        {
            new SourceAccessRightsChangeDTO
            {
                Publisher = "BJu",
                Title = "Industrial Design Rights - druk: 2 - 2015",
                CompanyId = 2,
                Source ="Industrial Design Rights - druk: 2 - 2015",
                SourceType = "DIGIBIEB"
            },
            new SourceAccessRightsChangeDTO
            {
                Publisher = "Kluwer",
                Title = "Social enterprises in the EU - druk: 1 - 2018",
                CompanyId = 2,
                Source ="Sancties in het vermogensrecht - druk: 2 - 2003",
                SourceType = "DIGIBIEB"
            }
        };

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        private static SolrResult Document
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Authors, new[] {"Boetzelaer van-Gulyas, I.A.M."}),
                                new DocumentField(SearchIndex.Source, new[] {"Handboek Milieurecht - druk: 3 - 2010"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150991"),
                                new DocumentField(SearchIndex.TitleText, "Handboek Milieurecht - druk: 3 - 2010"),
                                new DocumentField(SearchIndex.SourceType, "DIGIBIEB")
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
