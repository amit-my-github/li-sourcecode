using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Report.WoltersKluwerCollections;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections data provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class WoltersKluwerCollectionsDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private WoltersKluwerCollectionsDataProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new WoltersKluwerCollectionsDataProvider("LI", _mockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object, _mockPublicationTitlesRepository.Object)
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
        /// Scenario: GetWoltersKluwerCollectionsDetails method null test
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsDetailsNullTest()
        {
            //Act
            var actual = _target.GetWoltersKluwerCollectionsDetails(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalRows);
            Assert.AreEqual(0, actual.WoltersKluwerCollectionsReportData.Count);
        }

        /// <summary>
        /// Scenario: Test GetWoltersKluwerCollectionsDetails action method to get collections details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsDetailsTest()
        {
            //Arrange
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_Klu_All_\")");
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPublicationTitlesDetails);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.TotalRows);
            Assert.AreEqual("KLuwer - Collectie Notariaat Vastgoedrecht Compleet", actual.WoltersKluwerCollectionsReportData.ElementAt(0).CollectionName);
            Assert.AreEqual("Arbeids/Sociaal Recht", actual.WoltersKluwerCollectionsReportData.ElementAt(0).LawArea);
        }

        /// <summary>
        /// Scenario: Test GetWoltersKluwerCollectionsDetails action method for collection filter.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsDetailsForCollectionFilterTest()
        {
            //Arrange
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_KLU_All_\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPublicationTitlesDetails);

            //Act
            var actual = _target.GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequestForCollection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.TotalRows);
            Assert.AreEqual("KLuwer - Collectie Notariaat Vastgoedrecht Compleet", actual.WoltersKluwerCollectionsReportData.ElementAt(0).CollectionName);
            Assert.AreEqual("Arbeids/Sociaal Recht", actual.WoltersKluwerCollectionsReportData.ElementAt(0).LawArea);
        }

        /// <summary>
        /// Scenario: Test GetWoltersKluwerCollectionsDetails action method with solr response null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsDetailsNullResultTest()
        {
            //Arrange
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_KLU_All\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 0, Documents = new List<SolrDocument>() });
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPublicationTitlesDetails); 
            
            //Act
            var actual = _target.GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequestForCollection);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalRows);
        }

        /// <summary>
        /// Scenario: Test GetWoltersKluwerCollectionsDetails action method to get collections details for export of report.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetWoltersKluwerCollectionsDetailsForExportTest()
        {
            //Arrange
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_Klu_All_\")");
            _mockPublicationTitlesRepository.Setup(x => x.GetPublicationTitlesData(It.IsAny<ICollection<int>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetPublicationTitlesDetails);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultForExport);

            //Act
            var actual = _target.GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(150, actual.TotalRows);
            Assert.AreEqual("KLuwer - Collectie Notariaat Vastgoedrecht Compleet", actual.WoltersKluwerCollectionsReportData.ElementAt(0).CollectionName);
            Assert.AreEqual("Arbeids/Sociaal Recht", actual.WoltersKluwerCollectionsReportData.ElementAt(0).LawArea);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the product overview report request.
        /// </summary>
        /// <value>
        /// The product overview report request.
        /// </value>
        private static WoltersKluwerCollectionsReportRequest WoltersKluwerCollectionsReportRequest => new WoltersKluwerCollectionsReportRequest
        {
            SourceType = SourceType.Blog,
            PageNumber = 2,
            ExportedBy = 1,
            SubSiteId = 1,
            CompanyId = 1,
            LawArea = "Arbeids/Sociaal Recht",
            IsExportReport = true,
        };

        /// <summary>
        /// Gets the wolters kluwer collections report request for collection.
        /// </summary>
        /// <value>
        /// The wolters kluwer collections report request for collection.
        /// </value>
        private static WoltersKluwerCollectionsReportRequest WoltersKluwerCollectionsReportRequestForCollection => new WoltersKluwerCollectionsReportRequest
        {
            SourceType = SourceType.Blog,
            PageNumber = 2,
            ExportedBy = 1,
            SubSiteId = 1,
            CompanyId = 1,
            LawArea = "Arbeids/Sociaal Recht",
            PublicationTitleId = 1
        };

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult =>
            new SolrResult
            {
                NumberFound = 3,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] { "KLU_COL_NOTA_VAST_COMP_NW", "KLU_COL_CONT_BASIS_NW"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "NJ"), 
                            new DocumentField(SearchIndex.LawArea, new[] { "Arbeids/Sociaal Recht" }),
                            new DocumentField(SearchIndex.SourceType, "Model")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] { "KLU_COL_NOTA_VAST_COMP_NW", "KLU_COL_CONT_BASIS_NW"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "ABkort"),
                            new DocumentField(SearchIndex.LawArea, new[] { "Arbeids/Sociaal Recht" }),
                            new DocumentField(SearchIndex.SourceType, "Model")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] { "KLU_COL_NOTA_VAST_COMP_NW", "KLU_COL_CONT_BASIS_NW"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "AB"),
                            new DocumentField(SearchIndex.LawArea,new[] {"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType, "Model")
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the solr result for export.
        /// </summary>
        /// <value>
        /// The solr result for export.
        /// </value>
        private static SolrResult SolrResultForExport =>
            new SolrResult
            {
                NumberFound = 150,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] { "KLU_COL_NOTA_VAST_COMP_NW", "KLU_COL_CONT_BASIS_NW"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "NJ"),
                            new DocumentField(SearchIndex.LawArea,new[] {"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType, "Model")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] { "KLU_COL_NOTA_VAST_COMP_NW", "KLU_COL_CONT_BASIS_NW"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "AB"),
                            new DocumentField(SearchIndex.LawArea,new[] {"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType, "Model")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] { "KLU_COL_NOTA_VAST_COMP_NW", "KLU_COL_CONT_BASIS_NW"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "ABkort"),
                            new DocumentField(SearchIndex.LawArea,new[] {"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType, "Model")
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the publication titles details.
        /// </summary>
        /// <returns>
        /// Returns publication titles details.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetPublicationTitlesDetails()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("AccessCode", typeof(string));
            table.Columns.Add("ID", typeof(int));
            var row = table.NewRow();
            row["Name"] = "KLuwer - Collectie Notariaat Vastgoedrecht Compleet";
            row["AccessCode"] = "KLU_COL_NOTA_VAST_COMP_NW";
            row["ID"] = 1678;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie Omgevingsrecht Basis";
            row["AccessCode"] = "KLU_COL_OMG_BASIS_NW";
            row["ID"] = 3456;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie Arbeidsrecht Basis";
            row["AccessCode"] = "KLU_COL_ARBEID_BASIS_NW";
            row["ID"] = 1555;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie Banking & Finance Compleet";
            row["AccessCode"] = "KLU_COL_BANK_COMP_NW";
            row["ID"] = 1888;
            table.Rows.Add(row);
            row = table.NewRow();
            row["Name"] = "Kluwer - Collectie IE- & ICT-recht Basis";
            row["AccessCode"] = "KLU_COL_IE_BASIS_NW";
            row["ID"] = 1687;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        #endregion
    }
}
