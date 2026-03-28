using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier note processor test class.
    /// </summary>
    [TestClass]
    public class DossierNoteProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierNoteProcessor _target;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock dossier note status updater
        /// </summary>
        private Mock<IDossierNoteStatusUpdater> _mockDossierNoteStatusUpdater;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier document provider
        /// </summary>
        private Mock<IDossierDocumentProvider> _mockDossierDocumentProvider;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockDossierNoteStatusUpdater = new Mock<IDossierNoteStatusUpdater>();
            _mockDossierDocumentProvider = new Mock<IDossierDocumentProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _target = new DossierNoteProcessor("LI", _mockBatchJobProvider.Object, _mockDossierNoteStatusUpdater.Object,_mockDossierNoteRepository.Object,_mockDossierDocumentProvider.Object, _mockBatchJobManager.Object)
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
        /// Scenario: Test the process dossier note method to process pending notes.
        /// Expectation: Returns success as response. 
        /// </summary>
        [TestMethod]
        public void ProcessDossierNoteTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsForProcessing()).Returns(DossierNoteDetails());
            _mockDossierNoteStatusUpdater.Setup(x => x.UpdateNoteStatus(It.IsAny<ICollection<string>>())).Returns(Document);
            _mockDossierDocumentProvider.Setup(x => x.SaveDossierNote(It.IsAny<DossierNoteRequest>())).Returns(new SaveDossierNoteResponse
            {
                Status = ResponseStatus.Success,
                NoteId = 12
            });

            //Act
            var actual = _target.ProcessDossierNote();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the process dossier note method to process pending notes.
        /// Expectation: Returns no data found as response. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ProcessDossierNoteNoDataFoundTest()
        {
            //Arrange
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsForProcessing()).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });

            //Act
            var actual = _target.ProcessDossierNote();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
        }

        /// <summary>
        /// Scenario: Test the process dossier note method to process pending notes.
        /// Expectation: Returns exception. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ProcessDossierNoteWhenThrowsExceptionTest()
        {
            //Arrange
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsForProcessing()).Returns(DossierNoteDetails());
            _mockDossierNoteStatusUpdater.Setup(x => x.UpdateNoteStatus(It.IsAny<ICollection<string>>())).Returns(new List<DossierNote>());
            _mockDossierDocumentProvider.Setup(x => x.SaveDossierNote(It.IsAny<DossierNoteRequest>())).Throws(new SystemException());

            //Act
            var actual = _target.ProcessDossierNote();

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Dossiers the note batch.
        /// </summary>
        /// <returns>
        /// Returns dossier note details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet DossierNoteDetails()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("DossierDocDocumentID", typeof(string));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("Authors", typeof(string));
            table.Columns.Add("IsPublic", typeof(bool));
            table.Columns.Add("ID", typeof(long));
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Text", typeof(string));
            table.Columns.Add("PublicationDate", typeof(DateTime));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("CompanyName", typeof(string));
            table.Columns.Add("URL", typeof(string));
            table.Columns.Add("UUID", typeof(string));
            table.Columns.Add("DossierId", typeof(long));

            var row = table.NewRow();
            row["DossierDocDocumentID"] = "2345";
            row["UserID"] = 11195;
            row["Authors"] = "xyz";
            row["IsPublic"] = true;
            row["ID"] = 1234;
            row["Title"] = "note1";
            row["Text"] = "testing";
            row["PublicationDate"] = DateTime.Now;
            row["Status"] = "PENDING";
            row["CompanyName"] = "P company";
            row["URL"] = "test url";
            row["UUID"] = "44cdaba0-d442-478e-b73c-5d52d1e7c9dc";
            row["DossierId"] = 2687;

            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        private static ICollection<DossierNote> Document =>
            new List<DossierNote>
            {
                new DossierNote
                {
                    Uuid = "43cdaba0-d442-478e-b73c-5d52d1e7c9dc",
                    DocumentID = "12345"
                }
            };

        #endregion

    }
}
