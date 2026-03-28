using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Publisher contract report provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PublisherContractReportProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherContractReportProvider _target;

        /// <summary>
        /// The mock publisher contract report provider
        /// </summary>
        private Mock<IPublisherContractReportGenerator> _mockPublisherContractReportGenerator;

        /// <summary>
        /// The mock publisher contract repository
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockPublisherContractReportGenerator = new Mock<IPublisherContractReportGenerator>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new PublisherContractReportProvider(SubSiteCode.LegalIntelligence, _mockPublicationTitlesRepository.Object, _mockPublisherContractReportGenerator.Object, _mockPublisherContractRepository.Object, _mockCompanyRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };

        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test for export report.
        /// Expectation: Expected result should be excel file which contain deatils for specific company.
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var exportRequest = new PublisherContractReportRequest
            {
                CompanyId = 1,
                SubSiteId = 1
            };
            _mockPublicationTitlesRepository.Setup(x => x.GetExportData(It.IsAny<int>(), It.IsAny<int>())).Returns(ExportDataSet);
            _mockPublisherContractReportGenerator.Setup(x => x.Export(It.IsAny<ICollection<PublisherContractReportData>>())).Returns(GetBytes());
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(PublisherContractDataSet);
            _mockCompanyRepository.Setup(x => x.GetCompanyContractDetail(It.IsAny<int>())).Returns(CompanyData);
            var array = GetBytes();
            var count = array.Length;

            //Act
            var actual = _target.Export(exportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(count, actual.Length);
        }

        /// <summary>
        /// Scenario: Test for export report when no data exist for export.
        /// Expectation: Expected result should be excel file with no data.
        /// </summary>
        [TestMethod]
        public void ExportNoDataTest()
        {
            //Arrange
            var exportRequest = new PublisherContractReportRequest
            {
                CompanyId = 1,
                SubSiteId = 1
            };
            _mockPublicationTitlesRepository.Setup(x => x.GetExportData(It.IsAny<int>(), It.IsAny<int>())).Returns(EmptyPublishersContractDataSet);
            _mockPublisherContractReportGenerator.Setup(x => x.Export(It.IsAny<ICollection<PublisherContractReportData>>())).Returns((byte[])null);

            //Act
            var actual = _target.Export(exportRequest);

            //Assert
            Assert.IsNull(actual);

        }

        /// <summary>
        /// Scenario: Test to handling the nullability of the export method.
        /// Expectation: Expected result should be empty.
        /// </summary>
        [TestMethod]
        public void ExportNullTest()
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
        /// Gets the export data set.
        /// </summary>
        /// <value>
        /// The export data set.
        /// </value>
        private static DataSet ExportDataSet
        {
            get
            {
                var response = new DataSet("ExportDataDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var exportData = ExportDataTable;
                response.Tables.Add(exportData);
                return response;
            }
        }

        /// <summary>
        /// Gets the export data table.
        /// </summary>
        /// <value>
        /// The export data table.
        /// </value>
        private static DataTable ExportDataTable
        {
            get
            {
                var dataTable = new DataTable("ExportDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("Publisher", typeof(string));
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                var dataRow = dataTable.NewRow();
                dataRow["Title"] = "AAK - Ars Aequi KwartaalSignaal";
                dataRow["AccessCode"] = "ARS_AAK";
                dataRow["AccessCodeID"] = 135;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublisherID"] = 3;
                dataRow["StartDate"] = DBNull.Value;
                dataRow["EndDate"] = DBNull.Value;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "AA - Ars Aequi Maandblad";
                dataRow["AccessCode"] = "ARS_AA";
                dataRow["AccessCodeID"] = 136;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublisherID"] = 3;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2002, 12, 31);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht";
                dataRow["AccessCode"] = "ARS_JPB_MediaEnInfo";
                dataRow["AccessCodeID"] = 143;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublisherID"] = 3;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2002, 12, 31);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "--";
                dataRow["AccessCode"] = "KLU_Ass";
                dataRow["AccessCodeID"] = 5;
                dataRow["Publisher"] = "--";
                dataRow["PublisherID"] = 0;
                dataRow["StartDate"] = DBNull.Value;
                dataRow["EndDate"] = DBNull.Value;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "--";
                dataRow["AccessCode"] = "KLU_Gro";
                dataRow["AccessCodeID"] = 8;
                dataRow["Publisher"] = "--";
                dataRow["PublisherID"] = 0;
                dataRow["StartDate"] = DBNull.Value;
                dataRow["EndDate"] = DBNull.Value;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "Executief - Executief : Maandblad v. Burgerlijke Rechtsvordering";
                dataRow["AccessCode"] = "BJU_EXEC";
                dataRow["AccessCodeID"] = 118;
                dataRow["Publisher"] = "BJU";
                dataRow["PublisherID"] = 7;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2004, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "BJu boeken - Algemeen";
                dataRow["AccessCode"] = "BJU_LIBRA_NW";
                dataRow["AccessCodeID"] = 2218;
                dataRow["Publisher"] = "BJU";
                dataRow["PublisherID"] = 7;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2004, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "BJu boeken - Arbeidsrecht en socialezekerheidsrecht";
                dataRow["AccessCode"] = "BJU_LIBRA_NW";
                dataRow["AccessCodeID"] = 2218;
                dataRow["Publisher"] = "BJU";
                dataRow["PublisherID"] = 7;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2004, 01, 01);
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Get the bytes.
        /// </summary>
        /// <value>
        /// Returns random bytes.
        /// </value>
        private static byte[] GetBytes()
        {
            const string dummyByte = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
            return Convert.FromBase64String(dummyByte);
        }


        /// <summary>
        /// Gets the publisher contract data set.
        /// </summary>
        /// <value>
        /// The publisher contract data set.
        /// </value>
        private static DataSet PublisherContractDataSet
        {
            get
            {
                var response = new DataSet("PublishersContractDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publishersContractDataTable = PublisherContractDataTable;
                response.Tables.Add(publishersContractDataTable);
                return response;
            }
        }


        /// <summary>
        /// Gets the publisher contract data table.
        /// </summary>
        /// <value>
        /// The publisher contract data table.
        /// </value>
        private static DataTable PublisherContractDataTable
        {
            get
            {
                var dataTable = new DataTable("PublisherContractData")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("Publisher", typeof(string));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                dataTable.Columns.Add("Remarks", typeof(string));
                dataTable.Columns.Add("ContractType", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["PublisherID"] = 0;
                dataRow["Publisher"] = "--";
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2004, 01, 01);
                dataRow["Remarks"] = "Tested-Remarks";
                dataRow["ContractType"] = null;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["PublisherID"] = 3;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["StartDate"] = DBNull.Value;
                dataRow["EndDate"] = DBNull.Value;
                dataRow["Remarks"] = "Tested-Remarks";
                dataRow["ContractType"] = ContractType.AllIn;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["PublisherID"] = 7;
                dataRow["Publisher"] = "BJU";
                dataRow["StartDate"] = DBNull.Value;
                dataRow["EndDate"] = DBNull.Value;
                dataRow["Remarks"] = "Tested-Remarks";
                dataRow["ContractType"] = null;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static CompanyDTO CompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    IsMailtoAdmins = true,
                    Name = "HarshadTest",
                    Contract_Start = new DateTime(2015, 06, 10, 00, 00, 00),
                    Contract_End = new DateTime(2020, 01, 01, 00, 00, 00),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 100
                };
            }
        }


        /// <summary>
        /// Gets the empty publishers contract data set.
        /// </summary>
        /// <value>
        /// The empty publishers contract data set.
        /// </value>
        private static DataSet EmptyPublishersContractDataSet
        {
            get
            {
                var response = new DataSet("EmptyPublishersContractDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var accessCodeDetailTable = EmptyPublishersContractDataTable;
                response.Tables.Add(accessCodeDetailTable);
                return response;
            }
        }


        /// <summary>
        /// Gets the empty publishers contract data table.
        /// </summary>
        /// <value>
        /// The empty publishers contract data table.
        /// </value>
        private static DataTable EmptyPublishersContractDataTable
        {
            get
            {
                var dataTable = new DataTable("EmptyPublishersContractDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Locale = CultureInfo.InvariantCulture;
                dataTable.Clear();
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("Publisher", typeof(string));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                dataTable.Columns.Add("Remarks", typeof(string));
                dataTable.Columns.Add("ContractType", typeof(string));
                return dataTable;
            }
        }

        #endregion
    }
}