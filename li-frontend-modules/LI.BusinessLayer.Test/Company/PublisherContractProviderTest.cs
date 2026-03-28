using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Publisher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Publisher contract provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PublisherContractProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherContractProvider _target;

        /// <summary>
        /// The mock publication title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPublicationTitleContractRepository;

        /// <summary>
        /// The mock publisher contract repository
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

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
            _mockPublicationTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _target = new PublisherContractProvider(SubSiteCode.LegalIntelligence, _mockPublicationTitleContractRepository.Object, _mockPublisherContractRepository.Object)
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
        /// Scenario: Test publisher contract list display.
        /// Expectation: Returns publisher contract list.
        /// </summary>
        [TestMethod]
        public void GetContractTest()
        {
            //Arrange
            var companyId = 2;
            var subSiteId = 1;
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationContractByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(PublicationsContractDataSet);
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(PublisherContractDataSet);

            //Act
            var actual = _target.GetContract(companyId, subSiteId);

            //Assert
            Assert.IsNotNull(actual);
            var publishers = actual.ToList();
            Assert.AreEqual(0, publishers[0].Id, "Publisher Id is not same");
            Assert.AreEqual("--", publishers[0].Name, "Publisher name is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publishers[0].ContractStartDate, "Publisher contract start date is not same");
            Assert.AreEqual(new DateTime(2004, 01, 01), publishers[0].ContractEndDate, "Publisher contract end date is not same");
            Assert.AreEqual(null, publishers[0].ContractType, "Publisher contract type is not same");
            Assert.AreEqual("Tested-Remarks", publishers[0].Remarks, "Publisher remarks is not same");
            var publications = publishers[0].TitleContracts.ToList();
            Assert.AreEqual(5, publications[0].Id, "Access code Id is not same");
            Assert.AreEqual("--", publications[0].Title, "Publications title is not same");
            Assert.AreEqual("KLU_Ass", publications[0].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publications[0].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2003, 01, 01), publications[0].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(8, publications[1].Id, "Publications Id is not same");
            Assert.AreEqual("--", publications[1].Title, "Publications title is not same");
            Assert.AreEqual("KLU_Gro", publications[1].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publications[1].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2003, 01, 01), publications[1].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(3, publishers[1].Id, "Publisher Id is not same");
            Assert.AreEqual("Ars Aequi", publishers[1].Name, "Publisher name is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publishers[1].ContractStartDate, "Publisher contract start date is not same");
            Assert.AreEqual(new DateTime(2003, 12, 31), publishers[1].ContractEndDate, "Publisher contract end date is not same");
            Assert.AreEqual(ContractType.AllIn, publishers[1].ContractType, "Publisher contract type is not same");
            Assert.AreEqual("Tested-Remarks", publishers[1].Remarks, "Publisher remarks is not same");
            publications = publishers[1].TitleContracts.ToList();
            Assert.AreEqual(135, publications[0].Id, "Access code is not same");
            Assert.AreEqual("AAK - Ars Aequi KwartaalSignaal", publications[0].Title, "Publications title is not same");
            Assert.AreEqual("ARS_AAK", publications[0].Code, "Access code id is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publications[0].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2002, 12, 31), publications[0].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(136, publications[1].Id, "Access code is not same");
            Assert.AreEqual("AA - Ars Aequi Maandblad", publications[1].Title, "Publications title is not same");
            Assert.AreEqual("ARS_AA", publications[1].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publications[1].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2002, 12, 31), publications[1].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(143, publications[2].Id, "Access code id is not same");
            Assert.AreEqual("Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht", publications[2].Title, "Publications title is not same");
            Assert.AreEqual("ARS_JPB_MediaEnInfo", publications[2].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publications[2].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2002, 12, 31), publications[2].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(7, publishers[2].Id, "Publisher Id is not same");
            Assert.AreEqual("BJU", publishers[2].Name, "Publisher name is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publishers[2].ContractStartDate, "Publisher contract start date is not same");
            Assert.AreEqual(new DateTime(2005, 12, 31), publishers[2].ContractEndDate, "Publisher contract end date is not same");
            Assert.AreEqual(null, publishers[2].ContractType, "Publisher contract type is not same");
            Assert.AreEqual("Tested-Remarks", publishers[2].Remarks, "Publisher remarks is not same");
            publications = publishers[2].TitleContracts.ToList();
            Assert.AreEqual(118, publications[0].Id, "Access code Id is not same");
            Assert.AreEqual("Executief - Executief : Maandblad v. Burgerlijke Rechtsvordering", publications[0].Title, "Publications title is not same");
            Assert.AreEqual("BJU_EXEC", publications[0].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publications[0].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2012, 12, 31), publications[0].ContractEndDate, "Publications contract end date is not same");
            Assert.AreEqual(2218, publications[1].Id, "Access code Id is not same");
            Assert.AreEqual("BJu boeken - Algemeen; BJu boeken - Arbeidsrecht en socialezekerheidsrecht", publications[1].Title, "Publications title is not same");
            Assert.AreEqual("BJU_LIBRA_NW", publications[1].Code, "Access code is not same");
            Assert.AreEqual(new DateTime(2001, 01, 01), publications[1].ContractStartDate, "Publications contract start date is not same");
            Assert.AreEqual(new DateTime(2004, 01, 01), publications[1].ContractEndDate, "Publications contract end date is not same");
        }


        /// <summary>
        /// Scenario: Test to verifying the case when no data exist for export.
        /// Expectation: Publisher contract list should be null.
        /// </summary>
        [TestMethod]
        public void GetContractNullTest()
        {
            //Arrange
            var companyId = 2;
            var subSiteId = 1;
            _mockPublicationTitleContractRepository.Setup(x => x.GetPublicationContractByCompany(It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContract(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(PublisherContractDataSet);

            //Act
            var actual = _target.GetContract(companyId, subSiteId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        #endregion

        #region TestData


        /// <summary>
        /// Gets the publications contract data set.
        /// </summary>
        /// <value>
        /// The publications contract data set.
        /// </value>
        private static DataSet PublicationsContractDataSet
        {
            get
            {
                var response = new DataSet("PublicationsContractDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationsContractDataTable = PublicationsContractDataTable;
                response.Tables.Add(publicationsContractDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publications contract data table.
        /// </summary>
        /// <value>
        /// The publications contract data table.
        /// </value>
        private static DataTable PublicationsContractDataTable
        {
            get
            {
                var dataTable = new DataTable("PublicationsContractDataTable")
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
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2002, 12, 31);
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
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2003, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "--";
                dataRow["AccessCode"] = "KLU_Gro";
                dataRow["AccessCodeID"] = 8;
                dataRow["Publisher"] = "--";
                dataRow["PublisherID"] = 0;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2003, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Title"] = "Executief - Executief : Maandblad v. Burgerlijke Rechtsvordering";
                dataRow["AccessCode"] = "BJU_EXEC";
                dataRow["AccessCodeID"] = 118;
                dataRow["Publisher"] = "BJU";
                dataRow["PublisherID"] = 7;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2012, 12, 31);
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
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2003, 12, 31);
                dataRow["Remarks"] = "Tested-Remarks";
                dataRow["ContractType"] = ContractType.AllIn;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["PublisherID"] = 7;
                dataRow["Publisher"] = "BJU";
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2005, 12, 31);
                dataRow["Remarks"] = "Tested-Remarks";
                dataRow["ContractType"] = null;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        #endregion
    }
}