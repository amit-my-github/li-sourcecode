using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Report.ProductOverview;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Report.ProductOverview
{
    /// <summary>
    /// Product overview data provider test class.
    /// </summary>
    [TestClass]
    public class ProductOverviewDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ProductOverviewDataProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new ProductOverviewDataProvider("LI", _mockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object, _mockAccessCodeRepository.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: GetProductOverviewDetails method null test
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewDetailsNullTest()
        {
            //Act
            var actual = _target.GetProductOverviewDetails(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalRows);
            Assert.AreEqual(0, actual.ProductOverviewReportData.Count);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method to get product details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewDetailsTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodeWithSubSite(It.IsAny<int>())).Returns(GetFreeAccessCodes);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceID:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetProductOverviewDetails(ProductOverviewReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.TotalRows);
            Assert.AreEqual("Kluwer", actual.ProductOverviewReportData.ElementAt(0).PublisherName);
            Assert.AreEqual("Arbeids/Sociaal Recht", actual.ProductOverviewReportData.ElementAt(0).LawArea);
            Assert.AreEqual("101", actual.ProductOverviewReportData.ElementAt(0).Id);
            Assert.AreEqual(1, actual.ProductOverviewReportData.ElementAt(0).SourceId);
            Assert.AreEqual("Thomas, R.L., Warendorf, H.C.S.", actual.ProductOverviewReportData.ElementAt(0).Authors);
            Assert.AreEqual("Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer", actual.ProductOverviewReportData.ElementAt(0).SecondaryTitle);
            Assert.AreEqual("DAR/2012/000012", actual.ProductOverviewReportData.ElementAt(0).IssueNumber);
            Assert.AreEqual("2019", actual.ProductOverviewReportData.ElementAt(0).IssueYear);
            Assert.AreEqual("9789054542917", actual.ProductOverviewReportData.ElementAt(0).Isbn);
            Assert.AreEqual("https://localhost/LIWeb/permalink?sourceId=101", actual.ProductOverviewReportData.ElementAt(0).Permalink);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method with free accessType to get product details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewDetailsFreeAccessTypeTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodeWithSubSite(It.IsAny<int>())).Returns(GetFreeAccessCodes);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceID:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultForFreeAccessType);

            //Act
            var actual = _target.GetProductOverviewDetails(ProductOverviewReportRequestForFreeAccessType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalRows);
            Assert.AreEqual("Kluwer", actual.ProductOverviewReportData.ElementAt(0).PublisherName);
            Assert.AreEqual("Arbeids/Sociaal Recht", actual.ProductOverviewReportData.ElementAt(0).LawArea);
            Assert.AreEqual("101", actual.ProductOverviewReportData.ElementAt(0).Id);
            Assert.AreEqual(1, actual.ProductOverviewReportData.ElementAt(0).SourceId);
            Assert.AreEqual("Thomas, R.L., Warendorf, H.C.S.", actual.ProductOverviewReportData.ElementAt(0).Authors);
            Assert.AreEqual("Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer", actual.ProductOverviewReportData.ElementAt(0).SecondaryTitle);
            Assert.AreEqual("DAR/2012/000012", actual.ProductOverviewReportData.ElementAt(0).IssueNumber);
            Assert.AreEqual("2019", actual.ProductOverviewReportData.ElementAt(0).IssueYear);
            Assert.AreEqual("9789054542917", actual.ProductOverviewReportData.ElementAt(0).Isbn);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method with paid accessType to get product details.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewDetailsPaidAccessTypeTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodeWithSubSite(It.IsAny<int>())).Returns(GetFreeAccessCodes);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceID:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultForPaidAccessType);

            //Act
            var actual = _target.GetProductOverviewDetails(ProductOverviewReportRequestForPaidAccessType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalRows);
            Assert.AreEqual("Kluwer", actual.ProductOverviewReportData.ElementAt(0).PublisherName);
            Assert.AreEqual("Arbeids/Sociaal Recht", actual.ProductOverviewReportData.ElementAt(0).LawArea);
            Assert.AreEqual("102", actual.ProductOverviewReportData.ElementAt(0).Id);
            Assert.AreEqual(2, actual.ProductOverviewReportData.ElementAt(0).SourceId);
            Assert.AreEqual("Thomas, R.L., Warendorf, H.C.S.", actual.ProductOverviewReportData.ElementAt(0).Authors);
            Assert.AreEqual("Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer", actual.ProductOverviewReportData.ElementAt(0).SecondaryTitle);
            Assert.AreEqual("DAR/2012/000012", actual.ProductOverviewReportData.ElementAt(0).IssueNumber);
            Assert.AreEqual("2019", actual.ProductOverviewReportData.ElementAt(0).IssueYear);
            Assert.AreEqual("9789054542917", actual.ProductOverviewReportData.ElementAt(0).Isbn);
        }

        /// <summary>
        /// Scenario: Test GetProductOverviewDetails action method with solr response null.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetProductOverviewDetailsNullResultTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(SiteInformation);
            _mockAccessCodeRepository.Setup(x => x.GetFreeAccessCodeWithSubSite(It.IsAny<int>())).Returns(GetFreeAccessCodes);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByCompany(It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceID:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 0, Documents = new List<SolrDocument>() });

            //Act
            var actual = _target.GetProductOverviewDetails(ProductOverviewReportRequestForPaidAccessType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalRows);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the product overview report request.
        /// </summary>
        /// <value>
        /// The product overview report request.
        /// </value>
        private static ProductOverviewReportRequest ProductOverviewReportRequest => new ProductOverviewReportRequest
        {
            AccessType = ProductAccessType.Library,
            SourceType = SourceType.Blog,
            PageSize = 20,
            ExportedBy = 1,
            SubSiteId = 1,
            CompanyId = 1,
            StartOffset = 0,
            LawArea = "Arbeids/Sociaal Recht"
        };

        /// <summary>
        /// Gets the type of the product overview report request for free access.
        /// </summary>
        /// <value>
        /// The type of the product overview report request for free access.
        /// </value>
        private static ProductOverviewReportRequest ProductOverviewReportRequestForFreeAccessType => new ProductOverviewReportRequest
        {
            AccessType = ProductAccessType.Free,
            SourceType = SourceType.Blog,
            PageSize = 20,
            ExportedBy = 1,
            SubSiteId = 1,
            CompanyId = 1,
            StartOffset = 0,
            LawArea = "Arbeids/Sociaal Recht"
        };

        /// <summary>
        /// Gets the type of the product overview report request for free access.
        /// </summary>
        /// <value>
        /// The type of the product overview report request for free access.
        /// </value>
        private static ProductOverviewReportRequest ProductOverviewReportRequestForPaidAccessType => new ProductOverviewReportRequest
        {
            AccessType = ProductAccessType.Paid,
            SourceType = SourceType.Blog,
            PageSize = 20,
            ExportedBy = 1,
            SubSiteId = 1,
            CompanyId = 1,
            StartOffset = 0,
            LawArea = "Arbeids/Sociaal Recht"
        };

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        private static SiteInformationDTO SiteInformation
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        /// <summary>
        /// Gets the free access codes.
        /// </summary>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetFreeAccessCodes()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("AccessCode", typeof(string));
            table.Columns.Add("Code", typeof(string));
            var row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["Code"] = "LI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["Code"] = "TI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_";
            row["Code"] = "PI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "_FREE_NW_";
            row["Code"] = "LI";
            table.Rows.Add(row);
            row = table.NewRow();
            row["AccessCode"] = "BJU_ARBAC_NW";
            row["Code"] = "TI";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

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
                            new DocumentField(SearchIndex.AccessCode, new [] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150991"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.PrimaryTitle, "De zwoegers uit het vooronder: over ambtelijke taakuitoefening, ministeriële verantwoordelijkheid en parlementaire controle - druk: 1 - 2001"),
                            new DocumentField(SearchIndex.LawArea,new[] {"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType, "BLOG"),
                            new DocumentField(SearchIndex.SourceId, 1),
                            new DocumentField(SearchIndex.Id, "101"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SecondaryTitle, "Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer"),
                            new DocumentField(SearchIndex.SummaryText, "Is het wenselijk de huidige positie van bedrijfsverenigingen en werknemers, financiers en leveranciers en de fiscus bij surséanc... - druk: 1 - 1986"),
                            new DocumentField(SearchIndex.IssueNumber, "DAR/2012/000012"),
                            new DocumentField(SearchIndex.IsbnIssn, "9789054542917"),
                            new DocumentField(SearchIndex.IssueYear, "2019")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150992"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.PrimaryTitle, "Is het wenselijk de huidige positie van bedrijfsverenigingen en werknemers, financiers en leveranciers en de fiscus bij surséanc... - druk: 1 - 1986"),
                            new DocumentField(SearchIndex.LawArea,new[] {"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType, "BLOG"),
                            new DocumentField(SearchIndex.SourceId, 2),
                            new DocumentField(SearchIndex.Id, "102"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SecondaryTitle, "Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer"),
                            new DocumentField(SearchIndex.SummaryText, "Is het wenselijk de huidige positie van bedrijfsverenigingen en werknemers, financiers en leveranciers en de fiscus bij surséanc... - druk: 1 - 1986"),
                            new DocumentField(SearchIndex.IssueNumber, "DAR/2012/000012"),
                            new DocumentField(SearchIndex.IsbnIssn, "9789054542918"),
                            new DocumentField(SearchIndex.IssueYear, "2019")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEBCOLL_KLUWER_K_C", "DIGIBIEB_9789013150997"}),
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.PrimaryTitle, "'Koude uitsluiting: materiële problemen en onbillijkheden na scheiding van in koude uitsluiting gehuwde echtgenoten en na scheid... - druk: 1 - 2011"),
                            new DocumentField(SearchIndex.LawArea,new[] {"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType, "BLOG"),
                            new DocumentField(SearchIndex.SourceId, 3),
                            new DocumentField(SearchIndex.Id, "103"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SecondaryTitle, "Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer"),
                            new DocumentField(SearchIndex.SummaryText, "Koude uitsluiting: materiële problemen en onbillijkheden na scheiding van in koude uitsluiting gehuwde echtgenoten en na scheid... - druk: 1 - 2011"),
                            new DocumentField(SearchIndex.IssueNumber, "DAR/2012/000012"),
                            new DocumentField(SearchIndex.IsbnIssn, "9789054542918"),
                            new DocumentField(SearchIndex.IssueYear, "2019")
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResultForFreeAccessType =>
            new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"\"_FREE_\""}),
                            new DocumentField(SearchIndex.PrimaryTitle, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                            new DocumentField(SearchIndex.LawArea, new []{"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType,"BLOG"),
                            new DocumentField(SearchIndex.SourceId, 1),
                            new DocumentField(SearchIndex.Id, "101"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SecondaryTitle, "Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer"),
                            new DocumentField(SearchIndex.SummaryText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                            new DocumentField(SearchIndex.IssueNumber, "DAR/2012/000012"),
                            new DocumentField(SearchIndex.IsbnIssn, "9789054542917"),
                            new DocumentField(SearchIndex.IssueYear, "2019")
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResultForPaidAccessType =>
            new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_BP_ALG"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                            new DocumentField(SearchIndex.LawArea, new []{"Arbeids/Sociaal Recht"}),
                            new DocumentField(SearchIndex.SourceType,"BLOG"),
                            new DocumentField(SearchIndex.SourceId, 2),
                            new DocumentField(SearchIndex.Id, "102"),
                            new DocumentField(SearchIndex.Authors, new[] {"Thomas, R.L.", "Warendorf, H.C.S."}),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2019, 12, 21, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SecondaryTitle, "Uitgavenummer - DAR/2012/000012 - 21-12-2019 - Tijdschriften - Kluwer"),
                            new DocumentField(SearchIndex.SummaryText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                            new DocumentField(SearchIndex.IssueNumber, "DAR/2012/000012"),
                            new DocumentField(SearchIndex.IsbnIssn, "9789054542917"),
                            new DocumentField(SearchIndex.IssueYear, "2019")
                        }
                    }
                }
            };

        #endregion
    }
}
