using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Globalization;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier note management test class
    /// </summary>
    [TestClass]
    public class DossierNoteManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The targets
        /// </summary>
        private IDossierNoteManagement _target;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock dossier note display property provider
        /// </summary>
        private Mock<IDossierNoteDisplayPropertyProvider> _mockDossierNoteDisplayPropertyProvider;

        /// <summary>
        /// The mock dossier note status updater
        /// </summary>
        private Mock<IDossierNoteStatusUpdater> _mockDossierNoteStatusUpdater;

        /// <summary>
        /// The mock dossier management unit of work
        /// </summary>
        private IDossierManagementUnitOfWork _dossierManagementUnitOfWork;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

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
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _dossierPermalink = new DossierPermalink(SubSiteCode.LegalIntelligence)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockDossierNoteDisplayPropertyProvider = new Mock<IDossierNoteDisplayPropertyProvider>();
            _mockDossierNoteStatusUpdater = new Mock<IDossierNoteStatusUpdater>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            _dossierManagementUnitOfWork = new DossierManagementUnitOfWork(_mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierNoteRepository.Object, _mockDossierDocTagRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, _mockSharedDossierRepository.Object, _mockAppUserRepository.Object, _mockUserPreferencesRepository.Object, _mockDocumentAnnotationRepository.Object);
            _target = new DossierNoteManagement(SubSiteCode.LegalIntelligence, _dossierPermalink, _mockDossierAuthorization.Object, _mockDossierNoteDisplayPropertyProvider.Object, _mockDossierNoteStatusUpdater.Object, _dossierManagementUnitOfWork)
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
        /// Scenario: Test for verifying UUID for pending note
        /// Expectation: UUID for pending note should not be null.
        /// </summary>
        [TestMethod]
        public void GetUuidForPendingNoteTest()
        {
            //Arrange
            const string uuid = "b421793e-5e5a-4d66-9afc-84d727b883dc";
            const long id = 10;
            _mockDossierNoteRepository.Setup(x => x.GetUuidForPendingNote(It.IsAny<long>())).Returns(uuid);

            //Act
            var actual = _target.GetUuidForPendingNote(id);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("b421793e-5e5a-4d66-9afc-84d727b883dc", actual, "UUID is not same");
        }

        /// <summary>
        /// Scenario: Test for verifying dossier note permalink URL.
        /// Expectation: Dossier note permalink URL should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void GetDossierNotePermalinkByNoteIdTest()
        {
            //Arrange
            const string expectedDossierNotePermalink = "https://localhost/LIWeb/permalink?dnid=b421793e-5e5a-4d66-9afc-84d727b883dc";
            _mockDossierNoteRepository.Setup(x => x.GetUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");

            //Act
            var actualDossierNotePermalink = _target.GetDossierNotePermalinkByNoteId(10);

            //Assert
            Assert.IsNotNull(actualDossierNotePermalink);
            Assert.AreEqual(true, !string.IsNullOrWhiteSpace(actualDossierNotePermalink));
            Assert.AreEqual(expectedDossierNotePermalink, actualDossierNotePermalink);
        }

        /// <summary>
        /// Scenario: Test for Detach dossier note.
        /// Expectation: Returns dossier note data.
        /// </summary>
        [TestMethod]
        public void DetachDossierNoteTest()
        {
            //Arrange
            var expected = Document;
            const int sortingPriority = 1;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDocumentSortingPriorityById(It.IsAny<long>())).Returns(sortingPriority);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierDocIdByNoteId(It.IsAny<long>()));
            _mockDossierDocRepository.Setup(x => x.ShiftDossierDocumentSortingPriority(It.IsAny<long>(), sortingPriority));
            _mockDossierDocRepository.Setup(x => x.AddDossierDocument(It.IsAny<DossierDoc>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierNoteDisplayPropertyProvider.Setup(x => x.GetDossierNoteSubtitle(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<bool>())).Returns(DossierNoteField.DossierNoteTitleTextPrefix + CultureHelper.GetShortDate(CultureCode.DutchNetherlands, DateTime.Now));


            //Act
            var actual = _target.DetachDossierNote(DossierNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Id, actual.Id);
            Assert.AreEqual(expected.Title, actual.Title);
            Assert.AreEqual(expected.DisplaySubtitle, actual.DisplaySubtitle);
            Assert.AreEqual(expected.DisplayTitle, actual.DisplayTitle);
            Assert.AreEqual(expected.ResultDocumentType, actual.ResultDocumentType);
        }

        /// <summary>
        /// Scenario:  Detaches the dossier note test for no authorize dossier access.
        /// Expectation: Returns response as null.
        /// </summary>
        [TestMethod]
        public void DetachDossierNoteTestForNoAuthorizeDossierAccess()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(false);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.DetachDossierNote(DossierNoteRequest);

            //Assert
            Assert.IsNull(actual);
            _mockDossierNoteRepository.Verify(x => x.GetDocumentSortingPriorityById(It.IsAny<long>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.UpdateDossierDocIdByNoteId(It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.ShiftDossierDocumentSortingPriority(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.AddDossierDocument(new DossierDoc()), Times.Never);
        }

        /// <summary>
        /// Scenario:  Detaches the dossier note test for null request.
        /// Expectation: Returns response as null.
        /// </summary>
        [TestMethod]
        public void DetachDossierNoteTestForNullRequest()
        {
            //Act
            var actual = _target.DetachDossierNote(null);

            //Assert
            Assert.IsNull(actual);
            _mockDossierNoteRepository.Verify(x => x.GetDocumentSortingPriorityById(It.IsAny<long>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.UpdateDossierDocIdByNoteId(It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.ShiftDossierDocumentSortingPriority(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.AddDossierDocument(new DossierDoc()), Times.Never);
        }

        /// <summary>
        /// Scenario:Tests for attach dossier note
        /// Expectation:Returns note data
        /// </summary>
        [TestMethod]
        public void AttachDossierNoteTest()
        {
            //Arrange
            var expected = DossierNote;
            const int sortingPriority = 1;
            const long documentId = 2;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierDocRepository.Setup(x => x.IsNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(documentId);
            _mockDossierNoteRepository.Setup(x => x.GetMinimumSortingPriorityForNote(It.IsAny<long>())).Returns(sortingPriority);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(DossierNotes);
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDossierDocId(It.IsAny<long>(), It.IsAny<long>()));
            _mockDossierDocRepository.Setup(x => x.DeleteByNoteId(It.IsAny<long>(), It.IsAny<long>()));


            //Act
            var actual = _target.AttachDossierNote(DossierNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].DocumentId, actual[0].DocumentId);
            Assert.AreEqual(expected[0].Id, actual[0].Id);
            Assert.AreEqual(expected[0].IsPendingNote, actual[0].IsPendingNote);
            Assert.AreEqual(expected[0].Subtitle, actual[0].Subtitle);
            Assert.AreEqual(expected[0].Title, actual[0].Title);

        }

        /// <summary>
        /// Scenario:Attaches the dossier note test for Unauthorized dossier access.
        /// Expectation:Returns response as null
        /// </summary>
        [TestMethod]
        public void AttachDossierNoteTestForUnauthorizedDossierAccess()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(false);
            _mockDossierDocRepository.Setup(x => x.IsNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.AttachDossierNote(DossierNoteRequest);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockDossierDocRepository.Verify(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDossierDocId(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteByNoteId(It.IsAny<long>(), It.IsAny<long>()), Times.Never);

        }

        /// <summary>
        /// Scenario: Attaches the dossier note test for null request.
        /// Expectation:Returns response as null
        /// </summary>
        [TestMethod]
        public void AttachDossierNoteTestForNullRequest()
        {
            //Act
            var actual = _target.AttachDossierNote(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
            _mockDossierDocRepository.Verify(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDossierDocId(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteByNoteId(It.IsAny<long>(), It.IsAny<long>()), Times.Never);

        }

        /// <summary>
        /// Scenario: Attaches the dossier note test for sorting priority.
        /// Expectation: Returns zero as the sorting priority.
        /// </summary>
        [TestMethod]
        public void AttachDossierNoteTestForMinimumPriority()
        {
            //Arrange
            const long dossierDocId = 1;
            _mockDossierNoteRepository.Setup(x => x.GetMinimumSortingPriorityForNote(It.IsAny<int>())).Returns(0);

            //Act
            var actual = _target.GetMinimumSortingPriorityForNote(dossierDocId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Verify fetch of dossier note details in case note is a separate/standalone note
        /// Expectation: Returns note data
        /// </summary>
        [TestMethod]
        public void GetDossierSeparateNoteDetailsForPermalinkTest()
        {
            //Arrange
            const int dossierId = 7981;
            const int dossierNoteId = 7700;
            const string status = "SUCCESS";
            const string uuid = "b421793e-5e5a-4d66-9afc-84d727b883dc";
            _mockDossierNoteRepository.Setup(x => x.GetDossierSeparateNoteDetailsForPermalink(It.IsAny<string>())).Returns(GetDossierNoteDetailsForPermalinkTestData);

            //Act
            var actual = _target.GetDossierNoteDetailsForPermalink(uuid);

            //Assert
            Assert.AreEqual(dossierNoteId, actual.DossierNoteId);
            Assert.AreEqual(dossierId, actual.DossierId);
            Assert.AreEqual(status, actual.Status);
        }

        /// <summary>
        /// Scenario: Verify fetch of dossier note details in case note is an attached note
        /// Expectation: Returns note data
        /// </summary>
        [TestMethod]
        public void GetDossierAttachedNoteDetailsForPermalink()
        {
            //Arrange
            const int dossierId = 7981;
            const int dossierNoteId = 7700;
            const string status = "SUCCESS";
            const string uuid = "fab8b610-8b45-4a90-b54d-9fb5e8684dad";
            _mockDossierNoteRepository.Setup(x => x.GetDossierAttachedNoteDetailsForPermalink(It.IsAny<string>())).Returns(GetDossierNoteDetailsForPermalinkTestData);

            //Act
            var actual = _target.GetDossierNoteDetailsForPermalink(uuid);

            //Assert
            Assert.AreEqual(dossierNoteId, actual.DossierNoteId);
            Assert.AreEqual(dossierId, actual.DossierId);
            Assert.AreEqual(status, actual.Status);
        }

        /// <summary>
        /// Scenario : Test method to get document note preview details.
        /// Expectation: Response should not be null and returns document note preview details
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewSuccessTest()
        {
            //Arrange
            var requestData = new DossierNotePreviewRequest
            {
                DossierId = 7895,
                DossierNoteId = 7743,
                UserId = 115586
            };
            const string uuid = "44cdaba0-d442-478e-b73c-5d52d1e7c9dc";
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetUuidForPendingNote(It.IsAny<long>())).Returns(uuid);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>(), It.IsAny<int>())).Returns(DossierNoteDetails);
            _mockDossierNoteRepository.Setup(x => x.GetTagsForDossierNotePreview(It.IsAny<long>(), It.IsAny<long>())).Returns(TagsData);

            //Act
            var actual = _target.GetDossierNotePreview(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Name);
            Assert.AreEqual(DateTime.Now.Date, actual.DateAdded);
            Assert.AreEqual(DateTime.Now.Date, actual.DateModified);
            Assert.AreEqual("Nikita", actual.DossierNoteAddedBy);
            Assert.AreEqual("Nikita", actual.LastModifiedByUser);
            Assert.AreEqual(115586, actual.DossierNoteUserId);
            Assert.AreEqual(false, actual.IsPublicNote);
            Assert.AreEqual("6a98d03b-6b86-4a68-9a32-427661653787", actual.UniqueId);
            Assert.AreEqual(null, actual.DossierDocDocumentId);
            Assert.AreEqual(7895, actual.DossierId);
            Assert.AreEqual(null, actual.DossierDocId);
            Assert.AreEqual("PROCESSED", actual.Status);
            Assert.AreEqual(null, actual.Url);
            Assert.AreEqual(ResponseStatus.Success, actual.AuthorizationStatus);
            Assert.AreEqual(2, actual.Tags.Count);
            Assert.AreEqual("Tag2020", actual.Tags[0]);
            Assert.AreEqual("MyTag2020", actual.Tags[1]);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying when request is null.
        /// Expectation: Response should be not be null and returns Failure.
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewNullRequestTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetUuidForPendingNote(It.IsAny<long>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>(), It.IsAny<int>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetTagsForDossierNotePreview(It.IsAny<long>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.GetDossierNotePreview(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual.Status);
            _mockDossierAuthorization.Verify(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetUuidForPendingNote(It.IsAny<long>()), Times.Never());
            _mockDossierNoteRepository.Verify(x => x.GetDossierNoteDetails(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetTagsForDossierNotePreview(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is verifying dossier access.
        /// Expectation: Response should be not be null and returns No Access.
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewNoAccessTest()
        {
            //Arrange
            var requestData = new DossierNotePreviewRequest
            {
                DossierId = 7895,
                DossierNoteId = 7743,
                UserId = 115586
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Returns(false);
            _mockDossierNoteRepository.Setup(x => x.GetUuidForPendingNote(It.IsAny<long>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>(), It.IsAny<int>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetTagsForDossierNotePreview(It.IsAny<long>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.GetDossierNotePreview(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            _mockDossierNoteRepository.Verify(x => x.GetUuidForPendingNote(It.IsAny<long>()), Times.Never());
            _mockDossierNoteRepository.Verify(x => x.GetDossierNoteDetails(It.IsAny<long>(), It.IsAny<int>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.GetTagsForDossierNotePreview(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is verifying Authorization.
        /// Expectation: Response should be not be null and returns No Access.
        /// </summary>
        [TestMethod]
        public void GetDossierNotePreviewWhenDossierNoteNotFoundTest()
        {
            //Arrange
            var requestData = new DossierNotePreviewRequest
            {
                DossierId = 7895,
                DossierNoteId = 7743,
                UserId = 115586
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.Access)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetUuidForPendingNote(It.IsAny<long>())).Returns((string)null);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockDossierNoteRepository.Setup(x => x.GetTagsForDossierNotePreview(It.IsAny<long>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.GetDossierNotePreview(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.AuthorizationStatus);
            _mockDossierNoteRepository.Verify(x => x.GetTagsForDossierNotePreview(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to test Move the attached dossier note method for null request.
        /// Expected : Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNotesForNullRequest()
        {
            //Act
            var actual = _target.MoveAttachedDossierNote(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Move the attached dossier note method for not authorized dossier.
        /// Expected : Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNoteForNotAuthorizedDossierTest()
        {
            //Arrange
            var requestData = new MoveDossierNoteRequest
            {
                UserId = 12345,
                DossierId = 7456
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(false);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(false);

            //Act
            var actual = _target.MoveAttachedDossierNote(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Move the attached dossier note method.
        /// Expected : Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNoteTest()
        {
            //Arrange
            var requestData = new MoveDossierNoteRequest
            {
                UserId = 12345,
                DossierId = 7456,
                DocumentId = "123456789",
                NoteId = 1235,
                PreviousNoteId = 1234
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteDetails(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<DossierNoteDTO>
            {
                new DossierNoteDTO
                {
                    DocumentID = "123456789",
                    ID = 1234,
                    SortPrio = 1
                }
            });
            _mockDossierDocRepository.Setup(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(5);
            _mockDossierNoteRepository.Setup(x => x.UpdateSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.MoveAttachedDossierNote(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Move the attached dossier note method when no previous note is there.
        /// Expected : Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNoteWhenNoPreviousNoteTest()
        {
            //Arrange
            var requestData = new MoveDossierNoteRequest
            {
                UserId = 12345,
                DossierId = 7456,
                DocumentId = "123456789",
                NoteId = 1234
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteDetails(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<DossierNoteDTO>
            {
                new DossierNoteDTO
                {
                    DocumentID = "123456789",
                    ID = 1234,
                    SortPrio = 1
                }
            });
            _mockDossierDocRepository.Setup(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(5);
            _mockDossierNoteRepository.Setup(x => x.UpdateSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.MoveAttachedDossierNote(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Move the attached dossier note method.
        /// Expected : Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNotesTest()
        {
            //Arrange
            var requestData = new MoveDossierNoteRequest
            {
                UserId = 12345,
                DossierId = 7456,
                DocumentId = "123456789",
                NoteId = 1236,
                PreviousNoteId = 1235
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteDetails(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<DossierNoteDTO>
            {
                new DossierNoteDTO
                {
                    DocumentID = "123456789",
                    ID = 1234,
                    SortPrio = 1
                }
            });
            _mockDossierDocRepository.Setup(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(5);
            _mockDossierNoteRepository.Setup(x => x.UpdateSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.MoveAttachedDossierNote(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Move the attached dossier note method for moved note.
        /// Expected : Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNotesForMovedNoteTest()
        {
            //Arrange
            var requestData = new MoveDossierNoteRequest
            {
                UserId = 12345,
                DossierId = 7456,
                DocumentId = "123456789",
                NoteId = 1234,
                PreviousNoteId = 1234
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteDetails(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<DossierNoteDTO>
            {
                new DossierNoteDTO
                {
                    DocumentID = "123456789",
                    ID = 1234,
                    SortPrio = 1
                }
            });
            _mockDossierDocRepository.Setup(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(5);
            _mockDossierNoteRepository.Setup(x => x.UpdateSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.MoveAttachedDossierNote(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        ///  Scenario: Test method to test Move the attached dossier note method for previous note.
        /// Expected : Result should not be null.
        /// </summary>
        [TestMethod]
        public void MoveAttachedDossierNoteForPreviousNoteTest()
        {
            //Arrange
            var requestData = new MoveDossierNoteRequest
            {
                UserId = 12345,
                DossierId = 7456,
                DocumentId = "123456789",
                NoteId = 1234
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.IsAttachedNoteExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetAttachedNoteDetails(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<DossierNoteDTO>
            {
                new DossierNoteDTO
                {
                    DocumentID = "123456789",
                    ID = 1236,
                    SortPrio = 1
                }
            });
            _mockDossierDocRepository.Setup(x => x.GetIdByDocumentId(It.IsAny<long>(), It.IsAny<string>())).Returns(5);
            _mockDossierNoteRepository.Setup(x => x.UpdateSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.MoveAttachedDossierNote(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Dossiers the note data.
        /// </summary>
        /// <returns>
        /// Returns dossier note data.
        /// </returns>
        private static DataSet DossierNoteData()
        {
            var dossierNoteData = new DataSet { Locale = CultureInfo.InvariantCulture };
            using (var dataTable = new DataTable())
            {
                dataTable.Locale = CultureInfo.InvariantCulture;
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("DateUpdated", typeof(DateTime));
                dataTable.Columns.Add("DossierDocumentId", typeof(long));
                dataTable.Columns.Add("Url", typeof(string));
                dataTable.Columns.Add("Text", typeof(string));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("Uuid", typeof(string));

                var dataRow = dataTable.NewRow();
                dataRow["ID"] = 1;
                dataRow["DocumentID"] = "1";
                dataRow["Title"] = "Test Note";
                dataRow["DateUpdated"] = DateTime.Now.Date;
                dataRow["DossierDocumentId"] = 1100;
                dataRow["Url"] = "https://www.google.com";
                dataRow["Text"] = "";
                dataRow["Status"] = "PROCESSED";
                dataRow["Uuid"] = "b421793e-5e5a-4d66-9afc-84d727b883dc";
                dataTable.Rows.Add(dataRow);
                dossierNoteData.Tables.Add(dataTable);
            }
            return dossierNoteData;
        }

        /// <summary>
        /// Dossiers the note request.
        /// </summary>
        /// <returns>
        /// Returns Dossier note request
        /// </returns>
        private static DossierNoteRequest DossierNoteRequest =>
            new DossierNoteRequest
            {
                DossierId = 1,
                Title = "TestNote",
                Text = "",
                IsPublic = true,
                NoteId = 2,
                UserId = 3,
                DocumentId = "2",
                DossierDocumentId = 1,
                SortPriority = 1,
                Status = "PROCESSED",
                DossierNoteId = 1,
                CompanyId = 1,
                IsShareViaLink = false
            };

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        private static Model.BusinessModel.SearchV2.Document Document =>
            new Model.BusinessModel.SearchV2.Document
            {
                Id = "1",
                Title = "Test Note",
                DisplayTitle = "Test Note",
                DisplaySubtitle = DossierNoteField.DossierNoteTitleTextPrefix + CultureHelper.GetShortDate(CultureCode.DutchNetherlands, DateTime.Now),
                ResultDocumentType = ResultDocumentType.DossierNote,
                DossierSearchInformation = new DossierSearchInformation
                {
                    NoteId = 1,
                    IsPendingNote = false,
                    DossierDocumentId = null,
                    DossierNoteUrl = "",
                    NoteUuid = "b421793e-5e5a-4d66-9afc-84d727b883dc"
                }
            };

        /// <summary>
        /// Gets the dossier note.
        /// </summary>
        /// <value>
        /// The dossier note.
        /// </value>
        private static List<Model.BusinessModel.Search.DossierNote> DossierNote => new List<Model.BusinessModel.Search.DossierNote>
        {
            new Model.BusinessModel.Search.DossierNote
            {
                Id = 1,
                DocumentId = "1",
                UniqueId = "", IsPendingNote = false,
                Title = "TestNote"
            }
        };

        /// <summary>
        /// Dossiers note data
        /// </summary>
        /// <returns>
        /// Returns Dossier note data
        /// </returns>
        private static DataSet DossierNotes()
        {
            var dossierNoteData = new DataSet { Locale = CultureInfo.InvariantCulture };
            using (var dataTable = new DataTable())
            {
                dataTable.Locale = CultureInfo.InvariantCulture;
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("DocumentID", typeof(string));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("DateUpdated", typeof(DateTime));
                dataTable.Columns.Add("Subtitle", typeof(string));
                dataTable.Columns.Add("DossierDocumentId", typeof(long));
                dataTable.Columns.Add("Status", typeof(string));
                dataTable.Columns.Add("Text", typeof(string));
                dataTable.Columns.Add("Url", typeof(string));
                dataTable.Columns.Add("Uuid", typeof(string));

                var dataRow = dataTable.NewRow();
                dataRow["ID"] = 1;
                dataRow["DocumentID"] = "1";
                dataRow["Title"] = "TestNote";
                dataRow["DateUpdated"] = DateTime.Now.Date;
                dataRow["Subtitle"] = "SubTitle-Test";
                dataRow["DossierDocumentId"] = 1100;
                dataRow["Status"] = "PROCESSED";
                dataRow["Text"] = "";
                dataRow["Url"] = "https://www.google.com";
                dataRow["Uuid"] = "b421793e-5e5a-4d66-9afc-84d727b883dc";
                dataTable.Rows.Add(dataRow);
                dossierNoteData.Tables.Add(dataTable);
            }
            return dossierNoteData;
        }

        /// <summary>
        /// Dossiers note details for permalink
        /// </summary>
        /// <returns>
        /// Returns Dossier note details for permalink
        /// </returns>
        private static DossierDocDTO GetDossierNoteDetailsForPermalinkTestData => new DossierDocDTO
        {
            DossierNoteID = 7700,
            DossierID = 7981
        };

        /// <summary>
        /// Dossiers the note details.
        /// </summary>
        /// <returns>Returns dataSet</returns>
        private static DataSet DossierNoteDetails()
        {
            var dossierDataSet = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = DossierNoteStructure();
            var row = table.NewRow();
            row["Text"] = null;
            row["UserID"] = 115586;
            row["IsPublic"] = false;
            row["Uuid"] = "6a98d03b-6b86-4a68-9a32-427661653787";
            row["DossierDocDocumentID"] = null;
            row["DateAdded"] = DateTime.Now.Date;
            row["DateModified"] = DateTime.Now.Date;
            row["AddedBy"] = "Nikita";
            row["LastModifiedByUser"] = "Nikita";
            row["DossierDocID"] = DBNull.Value;
            row["Status"] = "PROCESSED";
            row["Url"] = null;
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
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("Text", typeof(string));
            table.Columns.Add("UserID", typeof(int));
            table.Columns.Add("IsPublic", typeof(bool));
            table.Columns.Add("Uuid", typeof(string));
            table.Columns.Add("DossierDocDocumentID", typeof(string));
            table.Columns.Add("DateAdded", typeof(DateTime));
            table.Columns.Add("DateModified", typeof(DateTime));
            table.Columns.Add("AddedBy", typeof(string));
            table.Columns.Add("LastModifiedByUser", typeof(string));
            table.Columns.Add("DossierDocID", typeof(long));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("Url", typeof(string));
            return table.Clone();
        }

        /// <summary>
        /// Gets the tags data.
        /// </summary>
        /// <value>
        /// The tags data.
        /// </value>
        private static ICollection<DossierTagMappingDTO> TagsData => new List<DossierTagMappingDTO>
        {
            new DossierTagMappingDTO {ID = 648, TagName = "Tag2020"},
            new DossierTagMappingDTO {ID = 649, TagName = "MyTag2020"}
        };

        #endregion

    }
}