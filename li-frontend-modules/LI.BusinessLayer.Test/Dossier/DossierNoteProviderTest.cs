using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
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
    /// Dossier note provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DossierNoteProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierNoteProvider _target;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _target = new DossierNoteProvider("LI", _mockDossierAuthorization.Object, _mockDossierRepository.Object, _mockDossierNoteRepository.Object)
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
        /// Scenario: Test get dossier note detail with write access.
        /// Expectation: Returns dossier note detail with success status. 
        /// </summary>
        [TestMethod]
        public void GetDossierNoteDetailsWithWriteAccessTest()
        {
            //Arrange
            var request = new DossierNoteDetailRequest { DossierId = 101, UserId = 201, CompanyId = 301, NoteId = 401, Mode = "write" };
            _mockDossierRepository.Setup(x => x.IsEnableSharingWithExternalCompany(It.IsAny<long>())).Returns(true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsById(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(DossierNoteDetails);

            //Act
            var actual = _target.GetDossierNoteDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier note detail with un authorized dossier.
        /// Expectation: Returns dossier note detail with no access status. 
        /// </summary>
        [TestMethod]
        public void GetDossierNoteDetailsNotAuthorizedDossierTest()
        {
            //Arrange
            var request = new DossierNoteDetailRequest { DossierId = 101, UserId = 201, CompanyId = 301, NoteId = 401, Mode = "write" };
            _mockDossierRepository.Setup(x => x.IsEnableSharingWithExternalCompany(It.IsAny<long>())).Returns(true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.GetDossierNoteDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier note detail which created by login user.
        /// Expectation: Returns dossier note detail with success status. 
        /// </summary>
        [TestMethod]
        public void GetDossierNoteDetailsWithLogOnUserDossierTest()
        {
            //Arrange
            var request = new DossierNoteDetailRequest { DossierId = 101, UserId = 115586, CompanyId = 301, NoteId = 401, Mode = "write" };
            _mockDossierRepository.Setup(x => x.IsEnableSharingWithExternalCompany(It.IsAny<long>())).Returns(true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsById(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(DossierNoteDetails);

            //Act
            var actual = _target.GetDossierNoteDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier note detail with read access.
        /// Expectation: Returns dossier note detail with success status. 
        /// </summary>
        [TestMethod]
        public void GetDossierNoteDetailsWithReadAccessTest()
        {
            //Arrange
            var request = new DossierNoteDetailRequest { DossierId = 101, UserId = 201, CompanyId = 301, NoteId = 401, Mode = "read" };
            _mockDossierRepository.Setup(x => x.IsEnableSharingWithExternalCompany(It.IsAny<long>())).Returns(true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsById(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(DossierNoteDetails);

            //Act
            var actual = _target.GetDossierNoteDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier note detail with write access with some null data.
        /// Expectation: Returns dossier note detail with success status. 
        /// </summary>
        [TestMethod]
        public void GetDossierNoteDetailsWithNullWriteAccessTest()
        {
            //Arrange
            var request = new DossierNoteDetailRequest { DossierId = 101, UserId = 201, CompanyId = 301, NoteId = 401, Mode = "write" };
            _mockDossierRepository.Setup(x => x.IsEnableSharingWithExternalCompany(It.IsAny<long>())).Returns(true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsById(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(DossierNoteNullDetails);

            //Act
            var actual = _target.GetDossierNoteDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get dossier note detail with read access with some null data.
        /// Expectation: Returns dossier note detail with success status. 
        /// </summary>
        [TestMethod]
        public void GetDossierNoteDetailsWithNullReadAccessTest()
        {
            //Arrange
            var request = new DossierNoteDetailRequest { DossierId = 101, UserId = 201, CompanyId = 301, NoteId = 401, Mode = "read" };
            _mockDossierRepository.Setup(x => x.IsEnableSharingWithExternalCompany(It.IsAny<long>())).Returns(true);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetailsById(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(DossierNoteNullDetails);

            //Act
            var actual = _target.GetDossierNoteDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Dossiers the note null details.
        /// </summary>
        /// <returns>Returns dataSet</returns>
        private static DataSet DossierNoteNullDetails()
        {
            var dossierDataSet = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var table = DossierNoteStructure();
            var row = table.NewRow();
            row["Text"] = null;
            row["Title"] = null;
            row["Authors"] = null;
            row["FullName"] = null;
            row["UserName"] = null;
            row["DocumentID"] = "";
            row["UserID"] = 115586;
            row["IsPublic"] = false;
            row["Uuid"] = "6a98d03b-6b86-4a68-9a32-427661653787";
            row["DossierDocDocumentID"] = 23;
            row["DateAdded"] = DateTime.Now;
            row["DateModified"] = DBNull.Value;
            row["AddedBy"] = "Peter";
            row["PublicationDate"] = DBNull.Value;
            row["DossierDocID"] = DBNull.Value;
            row["Status"] = "PROCESSED";
            row["Url"] = "https://localhost/liweb/dossiers/8570/?subdossierid=524112";
            table.Rows.Add(row);
            dossierDataSet.Tables.Add(table);
            return dossierDataSet;
        }

        /// <summary>
        /// Dossiers the note details.
        /// </summary>
        /// <returns>Returns dataSet</returns>
        private static DataSet DossierNoteDetails()
        {
            var dossierDataSet = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            var table = DossierNoteStructure();
            var row = table.NewRow();
            row["Text"] = "test";
            row["Title"] = "test title";
            row["Authors"] = "Authors";
            row["FullName"] = "test name";
            row["UserName"] = "peter1";
            row["DocumentID"] = "5656565";
            row["UserID"] = 115586;
            row["IsPublic"] = false;
            row["Uuid"] = "6a98d03b-6b86-4a68-9a32-427661653787";
            row["DossierDocDocumentID"] = 23;
            row["DateAdded"] = DateTime.Now.Date;
            row["DateModified"] = DateTime.Now.Date;
            row["AddedBy"] = "Peter";
            row["PublicationDate"] = DateTime.Now.Date;
            row["DossierDocID"] = DBNull.Value;
            row["Status"] = "PROCESSED";
            row["Url"] = "https://localhost/liweb/dossiers/8570/?subdossierid=524112";
            table.Rows.Add(row);
            dossierDataSet.Tables.Add(table);
            return dossierDataSet;
        }

        /// <summary>
        /// Dossiers the note structure.
        /// </summary>
        /// <returns>Returns table structure</returns>
        private static DataTable DossierNoteStructure()
        {
            var table = new DataTable("DossierNoteStructure")
            {
                Locale = CultureInfo.InvariantCulture
            };
            table.Clear();
            table.Columns.Add("Text", typeof(string));
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Authors", typeof(string));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("UserName", typeof(string));
            table.Columns.Add("DocumentID", typeof(string));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("IsPublic", typeof(bool));
            table.Columns.Add("Uuid", typeof(string));
            table.Columns.Add("DossierDocDocumentID", typeof(string));
            table.Columns.Add("DateAdded", typeof(DateTime));
            table.Columns.Add("DateModified", typeof(DateTime));
            table.Columns.Add("AddedBy", typeof(string));
            table.Columns.Add("PublicationDate", typeof(DateTime));
            table.Columns.Add("DossierDocID", typeof(long));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("Url", typeof(string));
            return table;
        }

        #endregion
    }
}