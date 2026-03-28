using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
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
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Document searcher test class
    /// </summary>
    [TestClass]
    public class DocumentSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentSearcher _target;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierSearchUnitOfWork> _mockDossierSearchUnitOfWork;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock dossier note display property provider
        /// </summary>
        private Mock<IDossierNoteDisplayPropertyProvider> _mockDossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The mock document criteria provider
        /// </summary>
        private Mock<IDocumentCriteriaProvider> _mockDocumentCriteriaProvider;

        /// <summary>
        /// The mock dossier tag navigation provider
        /// </summary>
        private Mock<IDossierTagNavigationProvider> _mockDossierTagNavigationProvider;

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
            _mockDossierSearchUnitOfWork = new Mock<IDossierSearchUnitOfWork>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockDossierNoteDisplayPropertyProvider = new Mock<IDossierNoteDisplayPropertyProvider>();
            _mockDocumentCriteriaProvider = new Mock<IDocumentCriteriaProvider>();
            _mockDossierTagNavigationProvider = new Mock<IDossierTagNavigationProvider>();
            _target = new DocumentSearcher(subSiteCode, _mockDossierSearchUnitOfWork.Object, _mockDossierNoteDisplayPropertyProvider.Object, _mockSolrSearcher.Object, _mockDocumentCriteriaProvider.Object, _mockDossierTagNavigationProvider.Object)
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

        #region TestMethods

        /// <summary>
        /// Scenario: When to retrive the documents having attached notes but passes null as class object or zero as user id or dossier id. 
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetDocumentsHavingAttachedNotesWithZeroDossierTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 0, UserId = 0 };

            //Act
            var actual = _target.GetDocumentsHavingAttachedNotes(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.HasItem());
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierDocRepository.GetDocumentsHavingAttachedNotes(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When to retrive the documents having attached notes but having no notes attached with any document.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetDocumentHavingAttachedNotesHavingNoDocumentsTest()
        {
            //Arrange
            var documentHavingNoAttachNote = DocumentHavingAttachNote.Clone();
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4250, UserId = 114754 };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsHavingAttachedNotes(It.IsAny<long>(), It.IsAny<int>())).Returns(documentHavingNoAttachNote);

            //Act
            var actual = _target.GetDocumentsHavingAttachedNotes(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.HasItem());
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierDocRepository.GetDocumentsHavingAttachedNotes(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrieve the documents having attached notes.
        /// Expectation: Result should not be null and returns the documents having attached notes.
        ///</summary>
        [TestMethod]
        public void GetDocumentHavingAttachedNotesTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4250, UserId = 114754 };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsHavingAttachedNotes(It.IsAny<long>(), It.IsAny<int>())).Returns(DocumentHavingAttachNote);
            _mockDossierSearchUnitOfWork.Setup(x => x.AppUserRepository.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DocumentHavingAttachNoteSolrResult);

            //Act
            var actual = _target.GetDocumentsHavingAttachedNotes(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierDocRepository.GetDocumentsHavingAttachedNotes(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier headers but passes null as class object or zero as dossier id.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetDossierHeadersNullTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 0 };

            //Act
            var actual = _target.GetDossierHeaders(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNull(actual);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier headers but no header found.
        /// Expectation: Result should not be null.
        ///</summary>
        [TestMethod]
        public void GetDossierHeadersNoHeaderTest()
        {
            //Arrange
            var emptyDossierHeaderDataSet = DossierHeader.Clone();
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4520 };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>())).Returns(emptyDossierHeaderDataSet);

            //Act
            var actual = _target.GetDossierHeaders(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(emptyDossierHeaderDataSet, actual);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier headers but passes only dossier id.
        /// Expectation: Result should not be null and returns the header of level 1.
        ///</summary>
        [TestMethod]
        public void GetDossierHeadersTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4520 };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>())).Returns(DossierHeader);

            //Act
            var actual = _target.GetDossierHeaders(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierHeader.Tables[0].AsEnumerable().Count(x => x.Field<int>("Level") == 1), actual.Tables[0].Rows.Count);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier headers but with sub dossier and dossier id.
        /// Expectation: Result should not be null and returns the header of sub dossier.
        ///</summary>
        [TestMethod]
        public void GetDossierHeadersWithSubDossierIdTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4520, SubDossierId = 162984 };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>())).Returns(DossierHeader);

            //Act
            var actual = _target.GetDossierHeaders(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Tables[0].Rows.Count);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier headers but with sub dossier and dossier id.
        /// Expectation: Result should not be null and returns the header of sub dossier.
        ///</summary>
        [TestMethod]
        public void GetDossierHeadersWithSubDossierIdLevelTwoTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4520, SubDossierId = 162985 };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>())).Returns(DossierHeader);

            //Act
            var actual = _target.GetDossierHeaders(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Tables[0].Rows.Count);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier headers for export dossier call.
        /// Expectation: Result should not be null and returns all the headers.
        ///</summary>
        [TestMethod]
        public void GetDossierHeadersWithExportDossierCallTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4520, IsExportDossierCall = true };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>())).Returns(DossierHeader);

            //Act
            var actual = _target.GetDossierHeaders(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierHeader.Tables[0].Rows.Count, actual.Tables[0].Rows.Count);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrive the dossier headers with sub dossier id -1.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetDossierHeadersWithSubDossierIdMinOneTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4520, SubDossierId = -1 };
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>())).Returns(DossierHeader);

            //Act
            var actual = _target.GetDossierHeaders(dossierDocumentSearchRequest);

            //Assert
            Assert.AreEqual(false, actual.HasData());
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierRepository.GetDossierHeaders(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When to retrive the attached notes of the respective documents but passes dossierid zero or no document is passed.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void SetAttachedNotesNullTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 0 };

            //Act
            _target.SetAttachedNotes(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(dossierDocumentSearchRequest.Documents);
            _mockDossierSearchUnitOfWork.Verify(x => x.DossierNoteRepository.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When to retrive the attached notes of the respective documents.
        /// Expectation: Result should not be null.
        ///</summary>
        [TestMethod]
        public void SetAttachedNotesTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4520, UserId = 114754 };
            var documents = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document {Id = "123456"},
                new Model.BusinessModel.SearchV2.Document {Id = "799845"},
                new Model.BusinessModel.SearchV2.Document {Id = "8964478"}
            };
            dossierDocumentSearchRequest.Documents.AddRange(documents);
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierNoteRepository.GetAttachedNotes(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<bool>())).Returns(AttachNotes);

            //Act
            _target.SetAttachedNotes(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(documents);
            Assert.AreEqual(3, documents.Count);
            var documentsWithAttachedNotes = documents.FirstOrDefault(x => string.Equals(x.Id, "123456"));
            Assert.IsNotNull(documentsWithAttachedNotes);
            Assert.IsNotNull(documentsWithAttachedNotes.DossierSearchInformation);
            Assert.IsNotNull(documentsWithAttachedNotes.DossierSearchInformation.AttachedNotes);
            Assert.AreEqual(1, documentsWithAttachedNotes.DossierSearchInformation.AttachedNotes.Count);
        }

        /// <summary>
        /// Scenario: To retrive dossier documents but passes null as class object or dossier id zero.
        /// Expectation: Result should be Empty.
        ///</summary>
        [TestMethod]
        public void GetDossierDocumentsEmptyTest()
        {
            //Act
            var actual = _target.GetDossierDocuments(null);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: To retrive dossier documents but no dossier document found with respect to dossier id and sub dossier id.
        /// Expectation: Result should not be null and returns no document.
        ///</summary>
        [TestMethod]
        public void GetDossierDocumentWhenNoDocumentFoundTest()
        {
            //Arrange
            var emptyDossierDocumentDataSet = DossierDocuments.Clone();
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4250, SubDossierId = 16384, IsExportDossierCall = false };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteria()).Returns(new DocumentCriteria { MinimumSortingPriority = 12, MaximumSortingPriority = 57 });
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsByDossier(It.IsAny<DossierDocumentCriteria>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>())).Returns(emptyDossierDocumentDataSet);

            //Act
            var actual = _target.GetDossierDocuments(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: To retrive dossier documents.
        /// Expectation: Result should not be null and returns all the documents.
        ///</summary>
        [TestMethod]
        public void GetDossierDocumentTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4250, IsExportDossierCall = false };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteria()).Returns(new DocumentCriteria { MinimumSortingPriority = 12, MaximumSortingPriority = 57 });
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsByDossier(It.IsAny<DossierDocumentCriteria>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>())).Returns(DossierDocuments);

            //Act
            var actual = _target.GetDossierDocuments(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocuments.Tables[0].AsEnumerable().Count(), actual.Count);
        }

        /// <summary>
        /// Scenario: sort dossier documents.
        /// Expectation: Result should not be null and returns all the documents.
        ///</summary>
        [TestMethod]
        public void GetDossierDocumentSortTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4250, IsExportDossierCall = false, SortBy = DossierSortOrder.DateAddedDesc };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteria()).Returns(new DocumentCriteria { MinimumSortingPriority = 12, MaximumSortingPriority = 57 });
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsByDossier(It.IsAny<DossierDocumentCriteria>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>())).Returns(DossierDocumentsWithAddedDate);

            //Act
            var actual = _target.GetDossierDocuments(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocuments.Tables[0].AsEnumerable().Count(), actual.Count);
        }

        /// <summary>
        /// Scenario: To retrive dossier documents in case of export dossier call.
        /// Expectation: Result should not be null and returns all the documents.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierDocumentWhenExportDossierCallTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4250, IsExportDossierCall = true };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsByDossier(It.IsAny<DossierDocumentCriteria>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>())).Returns(DossierDocuments);

            //Act
            var actual = _target.GetDossierDocuments(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocuments.Tables[0].AsEnumerable().Count(), actual.Count);
            _mockDocumentCriteriaProvider.Verify(x => x.GetDocumentCriteria(), Times.Never);
        }

        /// <summary>
        /// Scenario: To retrieve dossier documents when dossier tags (included or excluded) filters are passed externally specially in case of alert replay.
        /// Expectation: Result should not be null and returns all the documents.
        ///</summary>
        [TestMethod]
        public void GetDossierDocumentWhenTagsFiltersApplied()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 4250, IsExportDossierCall = false, IsReplayAlertCall = true };
            dossierDocumentSearchRequest.IncludedTags.AddRange(new List<ICollection<long>> { new List<long> { 789, 741 }, new List<long> { 745 } });
            dossierDocumentSearchRequest.ExcludedTags.AddRange(new List<long> { 753, 159 });
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsByDossier(It.IsAny<DossierDocumentCriteria>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>())).Returns(DossierDocuments);

            //Act
            var actual = _target.GetDossierDocuments(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(DossierDocuments.Tables[0].AsEnumerable().Count(), actual.Count);
        }

        /// <summary>
        /// Scenario: To retrieve dossier documents when dossier tags (included or excluded) filters are passed externally specially in case of alert replay.
        /// Expectation: Result should not be null and returns all the documents.
        ///</summary>
        [TestMethod]
        public void GetDocumentCriteriaForSubDossierTest()
        {
            //Arrange
            var dossierDocumentSearchRequest = new DossierDocumentSearchRequest { DossierId = 1, SubDossierId = 2, IsAlertSelectorCall = true };
            _mockDocumentCriteriaProvider.Setup(x => x.GetDocumentCriteriaForSubDossier()).Returns(new DocumentCriteria() { MinimumSortingPriority = 3, MaximumSortingPriority = 10 });
            _mockDossierSearchUnitOfWork.Setup(x => x.DossierDocRepository.GetDocumentsByDossier(It.IsAny<DossierDocumentCriteria>(), It.IsAny<ICollection<long>>(), It.IsAny<ICollection<ICollection<long>>>())).Returns(SubDossierDocuments);
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());

            //Act
            var actual = _target.GetDossierDocuments(dossierDocumentSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SubDossierDocuments.Tables[0].AsEnumerable().Count(), actual.Count);
            Assert.AreEqual(4, actual.ElementAt(0).SortingPriority, "SubDossier sorting should be same");
            Assert.AreEqual(9, actual.ElementAt(1).SortingPriority, "SubDossier sorting should be same");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the document having attach note.
        /// </summary>
        /// <value>
        /// The document having attach note.
        /// </value>
        private static DataSet DocumentHavingAttachNote
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("DocumentId", typeof(string));
                dataTable.Columns.Add("DossierNoteDocumentId", typeof(string));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                var row = dataTable.NewRow();
                row["DocumentId"] = 19987114;
                row["DossierNoteDocumentId"] = 2000487;
                row["SortingPrio"] = 12;
                dataTable.Rows.Add(row);
                row = dataTable.NewRow();
                row["DocumentId"] = 19987118;
                row["DossierNoteDocumentId"] = 2000499;
                row["SortingPrio"] = 13;
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets or sets the document having attach note solr result.
        /// </summary>
        /// <value>
        /// The document having attach note solr result.
        /// </value>
        private static SolrResult DocumentHavingAttachNoteSolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 4,
                    FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                    {
                            {
                                SearchIndex.Id,
                                new List<KeyValuePair<string, int>>
                                    {
                                        new KeyValuePair<string, int>("2000487", 1),
                                        new KeyValuePair<string, int>("2000499", 1)
                                    }
                            }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the dossier header.
        /// </summary>
        /// <value>
        /// The dossier header.
        /// </value>
        private static DataSet DossierHeader
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("Level", typeof(int));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DID", typeof(long));
                dataTable.Columns.Add("dossierHeaderId", typeof(long));
                dataTable.Columns.Add("LinkedAlertCount", typeof(int));
                dataTable.Columns.Add("NewResults", typeof(int));

                var row = dataTable.NewRow();
                row["ID"] = 2641;
                row["Name"] = "Sub dossier 1";
                row["Level"] = 1;
                row["SortingPrio"] = 1;
                row["DID"] = 162985;
                row["dossierHeaderId"] = 2641;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 0;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 2643;
                row["Name"] = "Sub Sub dossier 1";
                row["Level"] = 2;
                row["SortingPrio"] = 2;
                row["DID"] = 162987;
                row["dossierHeaderId"] = 2643;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 0;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 2642;
                row["Name"] = "Sub dossier 2";
                row["Level"] = 2;
                row["SortingPrio"] = 3;
                row["DID"] = 162986;
                row["dossierHeaderId"] = 2642;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 0;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 2640;
                row["Name"] = "Sub dossier 1";
                row["Level"] = 1;
                row["SortingPrio"] = 4;
                row["DID"] = 162984;
                row["dossierHeaderId"] = 2640;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 0;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 2645;
                row["Name"] = "Sub Sub dossier 1";
                row["Level"] = 2;
                row["SortingPrio"] = 5;
                row["DID"] = 162989;
                row["dossierHeaderId"] = 2645;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 0;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 2644;
                row["Name"] = "Sub dossier 2";
                row["Level"] = 2;
                row["SortingPrio"] = 6;
                row["DID"] = 162988;
                row["dossierHeaderId"] = 2644;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 0;
                dataTable.Rows.Add(row);

                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the attach notes.
        /// </summary>
        /// <value>
        /// The attach notes.
        /// </value>
        private static DataSet AttachNotes
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("UUID", typeof(string));
                dataTable.Columns.Add("DossierNoteID", typeof(long));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("DossierNoteDocID", typeof(string));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("Text", typeof(string));
                dataTable.Columns.Add("DateUpdated", typeof(DateTime));
                dataTable.Columns.Add("SortPrio", typeof(int));
                dataTable.Columns.Add("PublicationDate", typeof(DateTime));
                dataTable.Columns.Add("Authors", typeof(string));
                dataTable.Columns.Add("Url", typeof(string));

                var row = dataTable.NewRow();
                row["UUID"] = "8d4b16dd-1179-4e9c-b623-d5adafe0b00c";
                row["DossierNoteID"] = "5179";
                row["Status"] = "PROCESSED";
                row["DocumentID"] = "123456";
                row["DossierNoteDocID"] = "19887112";
                row["Title"] = "Test";
                row["Text"] = "";
                row["DateUpdated"] = DateTime.Now;
                row["SortPrio"] = 0;
                row["PublicationDate"] = DateTime.Now;
                row["Authors"] = "Kluwer";
                row["Url"] = "https://www.abc.com";
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static DataSet DossierDocuments
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("ID", typeof(string));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DocAddedDate", typeof(DateTime));

                var row = dataTable.NewRow();
                row["ID"] = "1";
                row["DocumentID"] = "123475";
                row["SortingPrio"] = 51;
                row["DocAddedDate"] = DateTime.Now;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = "5";
                row["DocumentID"] = "123999";
                row["SortingPrio"] = 55;
                row["DocAddedDate"] = DateTime.Now.AddDays(-2);
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sub dossier documents.
        /// </summary>
        /// <value>
        /// The sub dossier documents.
        /// </value>
        private static DataSet SubDossierDocuments
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("ID", typeof(string));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DocAddedDate", typeof(DateTime));

                var row = dataTable.NewRow();
                row["ID"] = "1";
                row["DocumentID"] = "123475";
                row["SortingPrio"] = 4;
                row["DocAddedDate"] = DateTime.Now;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = "5";
                row["DocumentID"] = "123999";
                row["SortingPrio"] = 9;
                row["DocAddedDate"] = DateTime.Now.AddDays(-2);
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the dossier documents with added date.
        /// </summary>
        /// <value>
        /// The dossier documents with added date.
        /// </value>
        private static DataSet DossierDocumentsWithAddedDate
        {
            get
            {
                var dataSet = new DataSet()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable()
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("ID", typeof(string));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DocAddedDate", typeof(DateTime));

                var row = dataTable.NewRow();
                row["ID"] = "1";
                row["DocumentID"] = "123475";
                row["SortingPrio"] = 51;
                row["DocAddedDate"] = DateTime.Now;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = "5";
                row["DocumentID"] = "123999";
                row["SortingPrio"] = 55;
                row["DocAddedDate"] = DateTime.Now.AddDays(-2);
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        #endregion
    }
}
