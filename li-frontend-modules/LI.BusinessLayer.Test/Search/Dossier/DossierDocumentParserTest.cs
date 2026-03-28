using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Dossier document parser test class.
    /// </summary>
    [TestClass]
    public class DossierDocumentParserTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierDocumentParser _target;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The dossier note display property provider
        /// </summary>
        private IDossierNoteDisplayPropertyProvider _dossierNoteDisplayPropertyProvider;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            const string subSiteCode = "LI";
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _dossierNoteDisplayPropertyProvider = new DossierNoteDisplayPropertyProvider(subSiteCode);
            _target = new DossierDocumentParser(subSiteCode, _mockDossierNoteRepository.Object, _mockDossierDocRepository.Object, _dossierNoteDisplayPropertyProvider)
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

        #region Test Method

        /// <summary>
        /// Scenario: When null or no documents are passed for parsing.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void ParseDossierDocumentsNullTest()
        {
            //Act
            _target.ParseDossierDocuments(null, 0);

            //Assert
            _mockDossierNoteRepository.Verify(x => x.GetDossierNoteDetail(It.IsAny<ICollection<string>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierDocDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When documents are passed to retrieve the required details.
        /// Expectation: Result should not be null.
        ///</summary>
        [TestMethod]
        public void ParseDossierDocumentsTest()
        {
            //Arrange
            const long dossierId = 4520;
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetail(It.IsAny<ICollection<string>>())).Returns(DossierNoteDetail);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Returns(DossierDocDetail);

            //Act
            _target.ParseDossierDocuments(Documents, dossierId);

            //Assert
            _mockDossierNoteRepository.Verify(x => x.GetDossierNoteDetail(It.IsAny<ICollection<string>>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.GetDossierDocDetail(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        private static ICollection<Model.BusinessModel.SearchV2.Document> Documents
        {
            get
            {
                var documents = new List<Model.BusinessModel.SearchV2.Document>
                {
                    new Model.BusinessModel.SearchV2.Document { Id = "145456", ResultDocumentType = ResultDocumentType.DossierNote},
                    new Model.BusinessModel.SearchV2.Document { Id = "5446", ResultDocumentType = ResultDocumentType.Default},
                    new Model.BusinessModel.SearchV2.Document { Id = "8768", ResultDocumentType = ResultDocumentType.DossierNote}
                };
                return documents;
            }
        }

        /// <summary>
        /// Gets or sets the dossier document detail.
        /// </summary>
        /// <value>
        /// The dossier document detail.
        /// </value>
        private static ICollection<LI.Data.Entity.DTO.DossierDocDTO> DossierDocDetail
        {
            get
            {
                var dossierDocDetail = new List<LI.Data.Entity.DTO.DossierDocDTO>
                {
                    new LI.Data.Entity.DTO.DossierDocDTO {DocumentID = "5446", ID = 1000, SortingPrio = -1, DocAddedDate = new DateTime()}
                };
                return dossierDocDetail;
            }
        }

        /// <summary>
        /// Gets the dossier note detail.
        /// </summary>
        /// <value>
        /// The dossier note detail.
        /// </value>
        private static DataSet DossierNoteDetail
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("DateUpdated", typeof(DateTime));
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("UUID", typeof(string));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("Text", typeof(string));
                dataTable.Columns.Add("URL", typeof(string));
                dataTable.Columns.Add("DossierDocId", typeof(long));
                dataTable.Columns.Add("DocAddedDate", typeof(DateTime));

                var row = dataTable.NewRow();
                row["DateUpdated"] = new DateTime(2018, 06, 05);
                row["ID"] = 3953;
                row["UUID"] = Guid.NewGuid().ToString();
                row["SortingPrio"] = 40;
                row["DocumentID"] = "145456";
                row["Text"] = "test";
                row["URL"] = "www.abcd.xyz";
                row["DossierDocId"] = 12293;
                row["DocAddedDate"] = new DateTime(2018, 06, 04);
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["DateUpdated"] = new DateTime(2018, 07, 31);
                row["ID"] = 4087;
                row["UUID"] = Guid.NewGuid().ToString();
                row["SortingPrio"] = 41;
                row["DocumentID"] = "8768";
                row["Text"] = "test text";
                row["URL"] = "www.abcd.xyz";
                row["DossierDocId"] = "12318";
                row["DocAddedDate"] = new DateTime(2018, 07, 30);
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        #endregion
    }
}