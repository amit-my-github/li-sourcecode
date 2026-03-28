using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Repository.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier pending document test class
    /// </summary>
    [TestClass]
    public class DossierPendingDocumentTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierPendingDocument _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier note display property provider
        /// </summary>
        private Mock<IDossierNoteDisplayPropertyProvider> _mockDossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierNoteDisplayPropertyProvider = new Mock<IDossierNoteDisplayPropertyProvider>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new DossierPendingDocument(subSiteCode, _mockDossierAuthorization.Object, _mockDossierNoteDisplayPropertyProvider.Object, _mockDossierRepository.Object)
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
        /// Scenario: Test method for verifying the response if null or unauthorized dossier id is passed with respect to the given user id.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetPendingDocumentsNullTest()
        {
            //Arrange 
            const int dossierId = 1;
            const int userId = 1;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetPendingDocuments(dossierId, userId, null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method for verifying pending dossier document list. 
        /// Expectation: Result should not be null and returns list of documents.
        /// </summary>
        [TestMethod]
        public void GetPendingDocumentsTest()
        {
            //Arrange 
            const int dossierId = 1;
            const int userId = 1;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetPendingNotes(It.IsAny<long>(), It.IsAny<int>(), null)).Returns(Documents);
            _mockDossierNoteDisplayPropertyProvider.SetupSequence(x => x.GetDossierNoteSubtitle(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns("Notitie - 6-12-2008 - SubTitle-Test").Returns("Notitie - 7-12-2008 - SubTitle-1-Test");

            //Act
            var actual = _target.GetPendingDocuments(dossierId, userId, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("adfb50f9-a491-4bc4-b7a5-a9d15daf0382", actual.ElementAt(0).Id);
            Assert.AreEqual(ResultDocumentType.DossierNote, actual.ElementAt(0).ResultDocumentType);
            Assert.AreEqual("Title-Test", actual.ElementAt(0).Title);
            Assert.AreEqual("Notitie - 6-12-2008 - SubTitle-Test", actual.ElementAt(0).DisplaySubtitle);
            Assert.IsNotNull(actual.ElementAt(0).DossierSearchInformation);
            Assert.AreEqual(1101, actual.ElementAt(0).DossierSearchInformation.NoteId);
            Assert.AreEqual(1100, actual.ElementAt(0).DossierSearchInformation.DossierDocumentId);
            Assert.AreEqual(-26, actual.ElementAt(0).DossierSearchInformation.DossierSortingPriority);
            Assert.AreEqual("adfb50f9-a492-4bc4-b7a5-a9d15daf0382", actual.ElementAt(1).Id);
            Assert.AreEqual("Title-1-Test", actual.ElementAt(1).Title);
            Assert.AreEqual("Notitie - 7-12-2008 - SubTitle-1-Test", actual.ElementAt(1).DisplaySubtitle);
            Assert.IsNotNull(actual.ElementAt(1).DossierSearchInformation);
            Assert.AreEqual(1102, actual.ElementAt(1).DossierSearchInformation.NoteId);
            Assert.AreEqual(1101, actual.ElementAt(1).DossierSearchInformation.DossierDocumentId);
            Assert.AreEqual(-25, actual.ElementAt(1).DossierSearchInformation.DossierSortingPriority);
        }


        #endregion

        #region TestData

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        private static DataSet Documents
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
                dataTable.Clear();
                dataTable.Columns.Add("ID", typeof(string));
                dataTable.Columns.Add("SpecialType", typeof(string));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("DateUpdated", typeof(DateTime));
                dataTable.Columns.Add("Subtitle", typeof(string));
                dataTable.Columns.Add("DossierDocumentId", typeof(long));
                dataTable.Columns.Add("SortingPriority", typeof(int));
                dataTable.Columns.Add("NoteId", typeof(long));
                dataTable.Columns.Add("Url", typeof(string));

                var dataRow = dataTable.NewRow();
                dataRow["ID"] = "adfb50f9-a491-4bc4-b7a5-a9d15daf0382";
                dataRow["SpecialType"] = DossierDocumentType.Note;
                dataRow["Title"] = "Title-Test";
                dataRow["DateUpdated"] = new DateTime(2008, 12, 06);
                dataRow["Subtitle"] = "SubTitle-Test";
                dataRow["DossierDocumentId"] = 1100;
                dataRow["SortingPriority"] = -26;
                dataRow["NoteId"] = 1101;
                dataRow["Url"] = "https://www.google.com";
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["ID"] = "adfb50f9-a492-4bc4-b7a5-a9d15daf0382";
                dataRow["SpecialType"] = DossierDocumentType.Note;
                dataRow["Title"] = "Title-1-Test";
                dataRow["DateUpdated"] = new DateTime(2008, 12, 07);
                dataRow["Subtitle"] = "SubTitle-1-Test";
                dataRow["DossierDocumentId"] = 1101;
                dataRow["SortingPriority"] = -25;
                dataRow["NoteId"] = 1102;
                dataRow["Url"] = "https://www.google.com";
                dataTable.Rows.Add(dataRow);

                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        #endregion
    }
}