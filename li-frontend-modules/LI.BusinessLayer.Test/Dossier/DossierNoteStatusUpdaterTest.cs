using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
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

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier note status updater test class
    /// </summary>
    [TestClass]
    public class DossierNoteStatusUpdaterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The targets
        /// </summary>
        private IDossierNoteStatusUpdater _target;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new DossierNoteStatusUpdater(SubSiteCode.LegalIntelligence, _mockDossierNoteRepository.Object, _mockSolrSearcher.Object)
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
        /// Scenario: When dossier id is zero while updating the dossier note status.
        /// Expectation: No note will be updated and no function will be called.
        /// </summary>
        [TestMethod]
        public void UpdateWithZeroDossierIdTest()
        {
            //Arrange
            const int dossierId = 0;

            //Act
            _target.Update(dossierId);

            //Assert
            _mockDossierNoteRepository.Verify(x => x.GetDossierPendingNotes(It.IsAny<long>()), Times.Never);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When no pending note is found with respect to dossier id.
        /// Expectation: No note will be updated.
        /// </summary>
        [TestMethod]
        public void UpdateWhenNoPendingNoteTest()
        {
            //Arrange
            const int dossierId = 114754;
            var noPendingDossierNote = PendingDossierNotes;
            noPendingDossierNote.Tables[0].Clear();
            noPendingDossierNote.AcceptChanges();
            _mockDossierNoteRepository.Setup(x => x.GetDossierPendingNotes(It.IsAny<long>())).Returns(noPendingDossierNote);

            //Act
            _target.Update(dossierId);

            //Assert
            _mockDossierNoteRepository.Verify(x => x.GetDossierPendingNotes(It.IsAny<long>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When pending note is found with respect to dossier id
        /// Expectation: Processed notes will be updated with given document id and mark PROCESSED as status in database.
        /// </summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            const int dossierId = 114754;
            _mockDossierNoteRepository.Setup(x => x.GetDossierPendingNotes(It.IsAny<long>())).Returns(PendingDossierNotes);
            _mockDossierNoteRepository.Setup(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>())).Verifiable();
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Document);

            //Act
            _target.Update(dossierId);

            //Assert
            _mockDossierNoteRepository.Verify(x => x.GetDossierPendingNotes(It.IsAny<long>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockDossierNoteRepository.Verify(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>()), Times.Exactly(Document.Documents.Count));
        }

        /// <summary>
        /// Scenario: When pending note is found with respect to dossier id but solr result is null or no document is returned.
        /// Expectation: No note will be updated.
        /// </summary>
        [TestMethod]
        public void UpdateSolrResultNullTest()
        {
            //Arrange
            const int dossierId = 114754;
            _mockDossierNoteRepository.Setup(x => x.GetDossierPendingNotes(It.IsAny<long>())).Returns(PendingDossierNotes);
            _mockDossierNoteRepository.Setup(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>())).Verifiable();
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            _target.Update(dossierId);

            //Assert
            _mockDossierNoteRepository.Verify(x => x.GetDossierPendingNotes(It.IsAny<long>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockDossierNoteRepository.Verify(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When pending notes are found and having count more than batch-count(i.e.50) with respect to dossier id.
        /// Expectation: Processed notes will be updated with given document id and mark PROCESSED as status in database.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateMoreThanBatchCountTest()
        {
            //Arrange
            const int dossierId = 114754;
            _mockDossierNoteRepository.Setup(x => x.GetDossierPendingNotes(It.IsAny<long>())).Returns(GetPendingNotesMoreThanBatchCount());
            _mockDossierNoteRepository.Setup(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>())).Verifiable();
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Document).Returns((SolrResult)null);

            //Act
            _target.Update(dossierId);

            //Assert
            _mockDossierNoteRepository.Verify(x => x.GetDossierPendingNotes(It.IsAny<long>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
            _mockDossierNoteRepository.Verify(x => x.UpdateDocumentId(It.IsAny<List<DossierNote>>()), Times.Exactly(Document.Documents.Count));
        }


        /// <summary>
        /// Gets the pending notes more than batch count.
        /// </summary>
        /// <returns>Returns pending notes more than batch count</returns>
        private static DataSet GetPendingNotesMoreThanBatchCount()
        {
            const int batchCount = 50;
            var pendingDossierNotes = PendingDossierNotes;
            var pendingDossierNotesDataTable = pendingDossierNotes.Tables[0];
            for (var i = 1; i <= batchCount; i++)
            {
                var dataRow = pendingDossierNotesDataTable.NewRow();
                dataRow["UUID"] = Guid.NewGuid().ToString();
                pendingDossierNotesDataTable.Rows.Add(dataRow);
            }
            pendingDossierNotesDataTable.AcceptChanges();
            return pendingDossierNotes;
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the pending dossier notes.
        /// </summary>
        /// <value>
        /// The pending dossier notes.
        /// </value>
        private static DataSet PendingDossierNotes
        {
            get
            {
                var dossierNotes = new DataSet("PendingDossierNote")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var pendingDossierDetail = new DataTable("PendingDossierDetail")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                pendingDossierDetail.Clear();
                pendingDossierDetail.Columns.Add("UUID", typeof(string));
                var dataRow = pendingDossierDetail.NewRow();
                dataRow["UUID"] = "66fc9918-e248-4d5e-9ea2-fa642a7d2a7e";
                pendingDossierDetail.Rows.Add(dataRow);
                dataRow = pendingDossierDetail.NewRow();
                dataRow["UUID"] = "b056a0dd-0fc3-40a4-b026-e9a76a3ac24a";
                pendingDossierDetail.Rows.Add(dataRow);
                dataRow = pendingDossierDetail.NewRow();
                dataRow["UUID"] = "5fb79828-cfbd-44c3-b5e2-2c05c9d3a0ed";
                pendingDossierDetail.Rows.Add(dataRow);
                dossierNotes.Tables.Add(pendingDossierDetail);
                return dossierNotes;
            }
        }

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
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "12312606"),
                                new DocumentField(SearchIndex.Url, "https://localhost/LIWeb/Permalink.aspx?dnid=66fc9918-e248-4d5e-9ea2-fa642a7d2a7e")
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}