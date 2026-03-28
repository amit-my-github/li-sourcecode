using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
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
    /// Dossier filter test class 
    /// </summary>
    [TestClass]
    public class DossierFillerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private DossierFiller _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier document provider
        /// </summary>
        private Mock<IDossierDocumentProvider> _mockDossierDocumentProvider;

        /// <summary>
        /// The mock dossier feature assistant
        /// </summary>
        private Mock<IDossierFeatureAssistant> _mockDossierFeatureAssistant;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock document annotation repository
        /// </summary>
        private Mock<IDocumentAnnotationRepository> _mockDocumentAnnotationRepository;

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
            _mockDossierDocumentProvider = new Mock<IDossierDocumentProvider>();
            _mockDossierFeatureAssistant = new Mock<IDossierFeatureAssistant>();

            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            var dossierManagementUnitOfWork = new DossierManagementUnitOfWork(_mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierNoteRepository.Object, _mockDossierDocTagRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, _mockSharedDossierRepository.Object, _mockAppUserRepository.Object, _mockUserPreferencesRepository.Object, _mockDocumentAnnotationRepository.Object);

            _target = new DossierFiller("LI", _mockDossierAuthorization.Object, _mockDossierDocumentProvider.Object, _mockDossierFeatureAssistant.Object, dossierManagementUnitOfWork)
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
        /// Scenario: Test add documents in dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [TestMethod]
        public void AddDocumentTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));

            //Act
            var actual = _target.Add(DossierDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add new documents in dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDocumentNewTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            _mockDossierDocumentProvider.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDocumentSaveRequest>(), It.IsAny<bool>(), It.IsAny<ICollection<DossierNote>>(), It.IsAny<long>(), It.IsAny<Stack<string>>())).Returns(new Tuple<ICollection<DossierNote>, long>(DossierNote, 7));

            //Act
            var actual = _target.Add(DossierDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add documents in existing dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDocumentExistingDossierTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            _mockDossierDocumentProvider.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDocumentSaveRequest>(), It.IsAny<bool>(), It.IsAny<ICollection<DossierNote>>(), null, null)).Returns(new Tuple<ICollection<DossierNote>, long>(DossierNote, 7));

            //Act
            var actual = _target.Add(ExistingDossierDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add invalid request. 
        /// Expectation: Returns invalid status. 
        /// </summary>
        [TestMethod]
        public void AddDocumentInvalidTest()
        {
            //Act
            var actual = _target.Add(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
            Assert.AreEqual(null, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add documents in dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [TestMethod]
        public void AddDocumentWithNoteTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetNoteData);

            //Act
            var actual = _target.Add(DossierDocumentWithNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test duplicate document allow if mor then one documents in dossier.
        /// Expectation: Returns the duplicateDocumentAllowed message. 
        /// </summary>
        [TestMethod]
        public void AddDocumentDuplicateAllowTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(2);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            _mockDossierDocRepository.Setup(x => x.GetExistingDossierDocuments(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Returns(ExistingDocument);

            //Act
            var actual = _target.Add(DossierDuplicateNoteDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DuplicateDocumentAllowed, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add documents in dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [TestMethod]
        public void AddDocumentCrabTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            _mockAppUserRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<string>())).Returns(GetEmailData);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetNoteData);

            //Act
            var actual = _target.Add(DossierDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add the stand alone note in dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [TestMethod]
        public void AddNoteTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(2);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));

            //Act
            var actual = _target.Add(DossierNoteDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add the attached note in dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [TestMethod]
        public void AddAttachedNoteTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(2);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));

            //Act
            var actual = _target.Add(DossierAttachedNoteDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test the no access while document save in dossier.
        /// Expectation: Returns the no access message. 
        /// </summary>
        [TestMethod]
        public void AddNoAccessTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.Add(DossierAttachedNoteDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test the maximum dossier reached.
        /// Expectation: Returns the max dossier reached message. 
        /// </summary>
        [TestMethod]
        public void AddMaximumDossierReachedTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2332);
            //Act
            var actual = _target.Add(DossierMaximumReachedRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxDossiersReached, actual.Status);
            Assert.AreEqual(null, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test the duplicate documents add in dossier.
        /// Expectation: Returns the not allowed duplicate dossier status message. 
        /// </summary>
        [TestMethod]
        public void AddDuplicateDocumentTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(2);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            _mockDossierDocRepository.Setup(x => x.GetExistingDossierDocuments(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Returns(ExistingDocument);

            //Act
            var actual = _target.Add(DossierAttachedNoteDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DuplicateDocumentNotAllowed, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test the duplicate dossier note in dossier.
        /// Expectation: Returns the not allowed duplicate dossier status message. 
        /// </summary>
        [TestMethod]
        public void AddDuplicateDossierNoteTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(2);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            _mockDossierNoteRepository.Setup(x => x.GetExistingDossierNotes(It.IsAny<ICollection<long>>(), It.IsAny<long>())).Returns(ExistingNotes);

            //Act
            var actual = _target.Add(DossierExistingNoteDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DuplicateDocumentNotAllowed, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add source document in dossier and document id is null.
        /// Expectation: Returns the invalid status message. 
        /// </summary>
        [TestMethod]
        public void AddSourceAndDocumentIdNullTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));

            //Act
            var actual = _target.Add(DossierSourceDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add source document in dossier.
        /// Expectation: Returns the success status message. 
        /// </summary>
        [TestMethod]
        public void AddSourceTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));

            //Act
            var actual = _target.Add(DossierSourceDataWithDocumentRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        /// <summary>
        /// Scenario: Test add catalog documents in dossier.
        /// Expectation: Returns the success message. 
        /// </summary>
        [TestMethod]
        public void AddCatalogDocumentTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierCountByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCount(It.IsAny<long>())).Returns(0);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNoteData());
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));
            var catalogDocumentRequest = DossierDataRequest;
            catalogDocumentRequest.DossierDocuments.Clear();
            catalogDocumentRequest.DossierDocuments.AddRange(DossierCatalogDocument);

            //Act
            var actual = _target.Add(catalogDocumentRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(7784, actual.DossierId);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the attached note data.
        /// </summary>
        /// <returns>Return attached note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetAttachedNoteData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("DocumentID", typeof(string));
            table.Columns.Add("ID", typeof(string));
            var row = table.NewRow();
            row["DocumentID"] = "21313";
            row["ID"] = "213";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the email data.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetEmailData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("userid", typeof(long));
            table.Columns.Add("Email", typeof(string));
            var row = table.NewRow();
            row["userid"] = "21313";
            row["Email"] = "test@com.comx";
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the dossier attached note document.
        /// </summary>
        /// <value>
        /// The dossier attached note document.
        /// </value>
        private static List<DossierDocument> DossierAttachedNoteDocument
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "21313", DocumentType = DossierDocumentType.General, DossierNoteId = 1606, SourceId = 0}
                };
            }
        }

        /// <summary>
        /// Gets the dossier attached duplicate.
        /// </summary>
        /// <value>
        /// The dossier attached duplicate.
        /// </value>
        private static List<DossierDocument> DossierAttachedDuplicate
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "21313", DocumentType = DossierDocumentType.General, DossierNoteId = 1606, SourceId = 0},
                    new DossierDocument { DocumentId = "213213", DocumentType = DossierDocumentType.General, DossierNoteId = 1606, SourceId = 0}
                };
            }
        }

        /// <summary>
        /// Gets the existing document.
        /// </summary>
        /// <value>
        /// The existing document.
        /// </value>
        private static ICollection<DossierDocDTO> ExistingDocument
        {
            get
            {
                return new List<DossierDocDTO>
                {
                    new DossierDocDTO { ID = 21313, DocumentID = "21313",DossierID = 7784 }
                };
            }
        }

        /// <summary>
        /// Gets the existing notes.
        /// </summary>
        /// <value>
        /// The existing notes.
        /// </value>
        private static List<DossierDocDTO> ExistingNotes
        {
            get
            {
                return new List<DossierDocDTO>
                {
                    new DossierDocDTO { ID = 21313, DocumentID = "21313",DossierID = 7784, DossierNoteID = 1606}
                };
            }
        }

        /// <summary>
        /// Gets the dossier note document.
        /// </summary>
        /// <value>
        /// The dossier note document.
        /// </value>
        private static List<DossierDocument> DossierNoteDocument
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "", DocumentType = DossierDocumentType.Note, DossierNoteId = 1606, SourceId = 0}
                };
            }
        }

        /// <summary>
        /// Gets the dossier source document.
        /// </summary>
        /// <value>
        /// The dossier source document.
        /// </value>
        private static List<DossierDocument> DossierSourceDocument
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = null, DocumentType = DossierDocumentType.Source, DossierNoteId = 0, SourceId = 44454}
                };
            }
        }

        /// <summary>
        /// Gets the dossier source with document identifier.
        /// </summary>
        /// <value>
        /// The dossier source with document identifier.
        /// </value>
        private static List<DossierDocument> DossierSourceWithDocumentId
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "26565656", DocumentType = DossierDocumentType.Source, DossierNoteId = 0, SourceId = 44454}
                };
            }
        }

        /// <summary>
        /// Gets the dossier duplicate note.
        /// </summary>
        /// <value>
        /// The dossier duplicate note.
        /// </value>
        private static List<DossierDocument> DossierDuplicateNote
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "26565656", DocumentType = DossierDocumentType.Note, DossierNoteId = 1606, SourceId = 44454}
                };
            }
        }

        /// <summary>
        /// Gets the dossier document.
        /// </summary>
        /// <value>
        /// The dossier document.
        /// </value>
        private static List<DossierDocument> DossierDocument
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "12323", DocumentType = DossierDocumentType.General, DossierNoteId = 0, SourceId = 0}
                };
            }
        }

        /// <summary>
        /// Gets the dossier catalog document.
        /// </summary>
        /// <value>
        /// The dossier catalog document.
        /// </value>
        private static List<DossierDocument> DossierCatalogDocument => new List<DossierDocument>
        {
            new DossierDocument { DocumentId = "112425", DocumentType = DossierDocumentType.Catalog, DossierNoteId = 0, SourceId = 0}
        };

        /// <summary>
        /// Gets the dossier note.
        /// </summary>
        /// <value>
        /// The dossier note.
        /// </value>
        private static List<DossierNote> DossierNote
        {
            get
            {
                return new List<DossierNote>
                {
                    new DossierNote { ID= 2 , DossierDocID = 323, Authors = "test", IsPublic =true ,SortPrio = 5,DateAdded = DateTime.Now,Title = "test1"},
                    new DossierNote { ID= 22 , DossierDocID = 3223, Authors = "tes2t", IsPublic =true ,SortPrio = 4,DateAdded = DateTime.Now,Title = "test"}
                };
            }
        }

        /// <summary>
        /// Gets the dossier document.
        /// </summary>
        /// <value>
        /// The dossier document.
        /// </value>
        private static List<DossierDocument> DossierDocumentWithNote
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "12323", DocumentType = DossierDocumentType.General, DossierNoteId = 0, SourceId = 0},
                    new DossierDocument { DocumentId = "", DocumentType = DossierDocumentType.Note, DossierNoteId = 1556, SourceId = 0}
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest DossierExistingNoteDataRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierDuplicateNote
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest DossierAttachedNoteDataRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierAttachedNoteDocument
                };
            }
        }


        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest DossierDuplicateNoteDataRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierAttachedDuplicate
                };
            }
        }


        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest DossierMaximumReachedRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = null,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierDocument
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest DossierDataRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierDocument
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest ExistingDossierDataRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 0,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierDocument
                };
            }
        }

        /// <summary>
        /// Gets the dossier document with note request.
        /// </summary>
        /// <value>
        /// The dossier document with note request.
        /// </value>
        public static SaveDocumentInDossierRequest DossierDocumentWithNoteRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Collection,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierDocumentWithNote
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest DossierNoteDataRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierNoteDocument
                };
            }
        }

        /// <summary>
        /// Gets the dossier source data request.
        /// </summary>
        /// <value>
        /// The dossier source data request.
        /// </value>
        public static SaveDocumentInDossierRequest DossierSourceDataRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierSourceDocument
                };
            }
        }

        /// <summary>
        /// Gets the dossier source data request.
        /// </summary>
        /// <value>
        /// The dossier source data request.
        /// </value>
        public static SaveDocumentInDossierRequest DossierSourceDataWithDocumentRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    UserEmail = "test@com.com",
                    CurrentlyOpenedDossierId = 212121,
                    NoteText = "TestNote",
                    CurrentlyOpenedSubDossierDocumentId = 2132323,
                    NoteTitle = "TitleNote",
                    CompanyId = 2,
                    CompanyName = "LI",
                    DossierName = "Test Dossier",
                    SubDossierDocumentId = 2222,
                    DossierDocuments = DossierSourceWithDocumentId
                };
            }
        }

        /// <summary>
        /// Gets the note data.
        /// </summary>
        /// <returns>Return the note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetNoteData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("DossierDocumentId", typeof(long));
            table.Columns.Add("AttachedDossierDocumentId", typeof(long));
            table.Columns.Add("ID", typeof(long));
            table.Columns.Add("DocumentID", typeof(int));
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Text", typeof(string));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("DateUpdated", typeof(DateTime));
            table.Columns.Add("URL", typeof(string));
            table.Columns.Add("UUID", typeof(string));

            var row = table.NewRow();
            row["DossierDocumentId"] = 323;
            row["AttachedDossierDocumentId"] = 2424;
            row["ID"] = 323;
            row["DocumentID"] = "545465";
            row["Title"] = "title";
            row["Text"] = "text";
            row["Status"] = "status";
            row["DateUpdated"] = DateTime.Now;
            row["URL"] = "test url";
            row["UUID"] = "44cdaba0-d442-478e-b73c-5d52d1e7c9dc";

            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        #endregion
    }
}