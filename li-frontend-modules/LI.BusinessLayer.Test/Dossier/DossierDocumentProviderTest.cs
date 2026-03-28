using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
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
    /// Dossier document provider test class.
    /// </summary>
    [TestClass]
    public class DossierDocumentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierDocumentProvider _target;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier note XML generator
        /// </summary>
        private Mock<IDossierNoteXmlGenerator> _mockDossierNoteXmlGenerator;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

        /// <summary>
        /// The mock dossier note management
        /// </summary>
        private Mock<IDossierNoteManagement> _mockDossierNoteManagement;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierNoteManagement = new Mock<IDossierNoteManagement>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierNoteXmlGenerator = new Mock<IDossierNoteXmlGenerator>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockIndexer = new Mock<IIndexer>();
            _target = new DossierDocumentProvider("LI", _mockDossierAuthorization.Object, _mockIndexer.Object, _mockDossierDocRepository.Object, _mockDossierRepository.Object, _mockDossierNoteRepository.Object, _mockDossierNoteManagement.Object, _mockDossierLogger.Object, _mockDossierNoteXmlGenerator.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test minimum sorting priority test.
        /// Expectation: Returns sorting priority. 
        /// </summary>
        [TestMethod]
        public void GetMinSortingPriorityTest()
        {
            //Arrange
            const long dossierId = 65656;
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());

            //Act
            var actual = _target.GetMinSortingPriority(dossierId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual);
        }

        /// <summary>
        /// Scenario: Test save dossier document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void SaveDossierDocumentTest()
        {
            //Arrange
            long? subDossierId = 65656;
            var documents = new Stack<string>();
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveDossierDocument(DossierRequest, false, DossierNote, subDossierId, documents);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Item2);
        }

        /// <summary>
        /// Scenario: Test save dossier document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteDocumentTest()
        {
            //Arrange
            long? subDossierId = 65656;
            var documents = new Stack<string>();
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierRepository.Setup(x => x.CreateNewDossier(It.IsAny<Data.Entity.Dossier>())).Returns(5);
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveDossierDocument(DossierSaveRequest, false, DossierNote, subDossierId, documents);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Item2);
        }

        /// <summary>
        /// Scenario: Test save dossier document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void SaveAttachedNoteTest()
        {
            //Arrange
            long? subDossierId = 65656;
            var documents = new Stack<string>();
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveDossierDocument(AttachedNoteRequest, false, DossierNote, subDossierId, documents);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Item2);
        }

        /// <summary>
        /// Scenario: Test save dossier in note test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void SaveDocumentNoteTest()
        {
            //Arrange
            long? subDossierId = 65656;
            var documents = new Stack<string>();
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveDossierDocument(DossierNoteDocumentRequest, false, DossierNote, subDossierId, documents);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Item2);
        }

        /// <summary>
        /// Scenario: Test dossier private note test.
        /// Expectation: Returns dossier id. 
        /// </summary>
        [TestMethod]
        public void EditDossierDocumentTest()
        {
            //Arrange
            long? subDossierId = 65656;
            var documents = new Stack<string>();
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteNotPublicData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));

            //Act
            var actual = _target.SaveDossierDocument(DossierEditRequest, true, DossierNote, subDossierId, documents);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test save move document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void MoveDocumentsToHeaderTest()
        {
            //Arrange
            long? subDossierId = 65656;
            var documents = new Stack<string>();
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetSubDossierData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveDossierDocument(DossierRequest, false, DossierNote, subDossierId, documents);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Item2);
        }

        /// <summary>
        /// Scenario: Test save move document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void DossierEmptyAndAddDocumentTest()
        {
            //Arrange
            var request = new MoveDossierDocumentRequest { DocumentId = "12656", UserId = 56, DossierId = 4545, IsTopLevel = true, SubDossierDocumentId = -1, SubDossierId = 56 };
            request.Documents.AddRange(MoveDossierDocument);
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetSubDossierData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.IsSubDossierExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));
            //Act
            var actual = _target.MoveToSubDossier(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test save move sub dossier null test.
        /// Expectation: Returns false. 
        /// </summary>
        [TestMethod]
        public void MoveToSubDossierNullTest()
        {
            //Act
            var actual = _target.MoveToSubDossier(null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test save move document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void DossierCreatedFromAlertLightBoxTest()
        {
            //Arrange
            var request = new MoveDossierDocumentRequest { DocumentId = "12656", UserId = 56, DossierId = 4545, IsTopLevel = true, SubDossierDocumentId = -1, SubDossierId = 56 };
            request.Documents.AddRange(MoveDossierDocument);
            _mockDossierDocRepository.Setup(x => x.GetSortingPriority(It.IsAny<long>())).Returns(GetMinSortingPriorityData());
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<ICollection<long>>())).Returns(GetDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveDossierNoteData);
            _mockDossierDocRepository.Setup(x => x.CheckNullAndGetDocumentId(It.IsAny<long>())).Returns("4");
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierDocRepository.Setup(x => x.IsSubDossierExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));
            //Act
            var actual = _target.MoveToSubDossier(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test move to sub dossier document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void MoveToSubDossierTest()
        {
            //Arrange
            var request = new MoveDossierDocumentRequest { DocumentId = "12656", UserId = 56, DossierId = 4545, IsTopLevel = true, SubDossierDocumentId = 234, SubDossierId = 56 };
            request.Documents.AddRange(MoveDossierDocument);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveSubDossierNullData);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.MoveToSubDossier(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test move to sub dossier document test.
        /// Expectation: Returns success and inserted document id. 
        /// </summary>
        [TestMethod]
        public void MoveToSubDossierNotAuthorizedTest()
        {
            //Arrange
            var request = new MoveDossierDocumentRequest { DocumentId = "12656", UserId = 56, DossierId = 4545, IsTopLevel = true, SubDossierDocumentId = 234, SubDossierId = 56 };
            request.Documents.AddRange(MoveDossierDocument);
            _mockDossierDocRepository.Setup(x => x.GetDocumentIdForMoveHeader(It.IsAny<long>())).Returns(GetMoveSubDossierNullData);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockDossierDocRepository.Setup(x => x.IsSubDossierExist(It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNote(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierLogger.Setup(x => x.LogDossierCreated(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.MoveToSubDossier(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test get document count test.
        /// Expectation: Returns success and document count. 
        /// </summary>
        [TestMethod]
        public void GetDocumentCountTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);

            //Act
            var actual = _target.GetNewDocumentCount(DossierDocument, 5);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(-4, actual);

        }

        /// <summary>
        /// Scenario: Test the new document note count.
        /// Expectation: Returns status success and document count. 
        /// </summary>
        [TestMethod]
        public void GetNewDocumentNoteCountTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);

            //Act
            var actual = _target.GetNewDocumentCount(Note, 5);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(-3, actual);

        }

        /// <summary>
        /// Scenario: Test the null request save note while saving document.
        /// Expectation: Returns status success. 
        /// </summary>
        [TestMethod]
        public void SaveNoteWhileSavingDocumentInDossierNullTest()
        {
            //Arrange
            const long subDossierId = 65656;
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);


            //Act
            var actual = _target.SaveNoteWhileSavingDocumentInDossier(subDossierId, SaveDocumentInDossierRequest);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test the save note while saving document.
        /// Expectation: Returns status success. 
        /// </summary>
        [TestMethod]
        public void SaveNoteWhileSavingDocumentInDossierTest()
        {
            //Arrange
            const long subDossierId = 65656;
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);

            //Act
            var actual = _target.SaveNoteWhileSavingDocumentInDossier(subDossierId, SaveDocument);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the save note while dossier have document.
        /// Expectation: Returns status success. 
        /// </summary>
        [TestMethod]
        public void SaveNoteWhileSavingDocumentInDossierWhileDossierHasDocumentTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);

            //Act
            var actual = _target.SaveNoteWhileSavingDocumentInDossier(0, SaveDocumentInDossierNoAccessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test the standalone note.
        /// Expectation: Returns status success and save note id. 
        /// </summary>
        [TestMethod]
        public void SaveNoteTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveDossierNote(DossierNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the standalone note.
        /// Expectation: Returns status success and save note id. 
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteNullRequestTest()
        {
            //Act
            var actual = _target.SaveDossierNote(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the standalone note.
        /// Expectation: Returns status success and save note id. 
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteNoAccessTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveDossierNote(DossierNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the standalone note edit mode.
        /// Expectation: Returns status success and edit note id. 
        /// </summary>
        [TestMethod]
        public void EditNoteTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);

            //Act
            var actual = _target.SaveDossierNote(EditNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(56, actual.NoteId);
        }

        /// <summary>
        /// Scenario: Test the save dossier note.
        /// Expectation: Returns status success id. 
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(5);

            //Act
            var actual = _target.SaveDossierNote(SaveDossierNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(56, actual.NoteId);
        }

        /// <summary>
        /// Scenario: Test the standalone note edit mode.
        /// Expectation: Returns status success and edit note id. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessStandaloneNoteTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(5);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.SaveDossierNote(StandaloneNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the standalone note edit mode.
        /// Expectation: Returns status success and edit note id. 
        /// </summary>
        [TestMethod]
        public void EditDetachNoteTest()
        {
            //Arrange
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetDetachNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);

            //Act
            var actual = _target.SaveDossierNote(EditNoteRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(56, actual.NoteId);
        }


        /// <summary>
        /// Scenario: Test the save dossier note while no access.
        /// Expectation: Returns no access status. 
        /// </summary>
        [TestMethod]
        public void SaveNoteWhileSavingDocumentInDossierNoAccessTest()
        {
            //Arrange
            const long subDossierId = 65656;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveNoteWhileSavingDocumentInDossier(subDossierId, SaveDocumentInDossierNoAccessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test the crab service while upload the data.
        /// Expectation: Process data nothing return. 
        /// </summary>
        [TestMethod]
        public void CrabDossierNoteUploadTest()
        {
            //Arrange

            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);

            //Act
            _target.CrabDossierNote(DossierNoteUploadBatch);

            //Assert
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test the crab service while update the data.
        /// Expectation: Process data nothing return. 
        /// </summary>
        [TestMethod]
        public void CrabDossierNoteUpdateTest()
        {
            //Arrange

            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);

            //Act
            _target.CrabDossierNote(DossierNoteUpdateBatch);

            //Assert
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test the crab service while delete the data.
        /// Expectation: Process data nothing return. 
        /// </summary>
        [TestMethod]
        public void CrabDossierNoteDeleteTest()
        {
            //Arrange

            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByNoteId(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(4);
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);

            //Act
            _target.CrabDossierNote(DossierNoteDeleteBatch);

            //Assert
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test the save dossier note when call from library viewer.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SaveDossierNoteWhenCallFromLibraryViewerTest()
        {
            //Arrange
            var request = SaveDossierNoteRequest;
            request.IsCallFromLibraryViewer = true;
            _mockDossierDocRepository.Setup(x => x.GetDossierDocumentCountByDocumentId(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(5);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.SaveDossierNote(It.IsAny<DossierNote>())).Returns(7);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteOwnerId(It.IsAny<long>())).Returns(4);
            _mockDossierNoteRepository.Setup(x => x.UpdateDossierNoteDetails(It.IsAny<DossierNote>(), It.IsAny<long>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteUuid(It.IsAny<long>())).Returns("b421793e-5e5a-4d66-9afc-84d727b883dc");
            _mockDossierDocRepository.Setup(x => x.GetSortingPriorityOfDocumentSection(It.IsAny<long>())).Returns(12);
            _mockDossierDocRepository.Setup(x => x.ChangeSortingPriority(It.IsAny<long>(), It.IsAny<int>()));
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDocumentId(It.IsAny<long>())).Returns("5454");
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>())).Returns(GetNoteData);
            _mockDossierRepository.Setup(x => x.GetDossierType(It.IsAny<long>())).Returns(DossierType.Dossier);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns(XmlData);
            _mockDossierDocRepository.Setup(x => x.SaveDossierDocument(It.IsAny<DossierDoc>())).Returns(5);
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));

            //Act
            var actual = _target.SaveDossierNote(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(56, actual.NoteId);
            _mockDossierRepository.Verify(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()), Times.Exactly(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// The XML data
        /// </summary>
        private const string XmlData = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";

        /// <summary>
        /// Gets the dossier attached note document.
        /// </summary>
        /// <value>
        /// The dossier attached note document.
        /// </value>
        private static DossierDoc DossierDoc => new DossierDoc { DocumentID = "21313", DocType = DossierDocumentType.General, DossierID = 1606, DossierNoteID = 32 };

        /// <summary>
        /// Gets the dossier note upload batch.
        /// </summary>
        /// <value>
        /// The dossier note upload batch.
        /// </value>
        private static List<DossierNoteBatch> DossierNoteUploadBatch
        {
            get
            {
                return new List<DossierNoteBatch>
                {
                    new DossierNoteBatch {DocumentId  = "2323",UserId = "1",DossierId = "112",CompanyId = "2",IsPublic = true,UserEmail = "test@test.com" ,NoteText = "test" ,NoteTitle = "title note" ,CompanyName = "LI",ActionType = CrabActionType.Upload,Author = "test author",NoteId = 2,Url = "test",PublicationDate =  DateTime.Now}

                };
            }
        }

        /// <summary>
        /// Gets the move dossier document.
        /// </summary>
        /// <value>
        /// The move dossier document.
        /// </value>
        private static List<MoveDossierDocument> MoveDossierDocument
        {
            get
            {
                return new List<MoveDossierDocument>
                {
                    new MoveDossierDocument {Id = "212121",SpecialType = "Type"},
                    new MoveDossierDocument {Id = "211121",SpecialType = "Type2"}

                };
            }
        }

        /// <summary>
        /// Gets the dossier note update batch.
        /// </summary>
        /// <value>
        /// The dossier note update batch.
        /// </value>
        private static List<DossierNoteBatch> DossierNoteUpdateBatch
        {
            get
            {
                return new List<DossierNoteBatch>
                {
                    new DossierNoteBatch {DocumentId  = "2323",UserId = "1",DossierId = "112",CompanyId = "2",IsPublic = true,UserEmail = "test@test.com" ,NoteText = "test" ,NoteTitle = "title note" ,CompanyName = "LI",ActionType = CrabActionType.Update,Author = "test author",NoteId = 2,Url = "test",PublicationDate =  DateTime.Now}

                };
            }
        }

        /// <summary>
        /// Gets the dossier note delete batch.
        /// </summary>
        /// <value>
        /// The dossier note delete batch.
        /// </value>
        private static List<DossierNoteBatch> DossierNoteDeleteBatch
        {
            get
            {
                return new List<DossierNoteBatch>
                {
                    new DossierNoteBatch {DocumentId  = "2323",UserId = "1",DossierId = "112",CompanyId = "2",IsPublic = true,UserEmail = "test@test.com" ,NoteText = "test" ,NoteTitle = "title note" ,CompanyName = "LI",ActionType = CrabActionType.Delete,Author = "test author",NoteId = 2,Url = "test",PublicationDate =  DateTime.Now}

                };
            }
        }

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
                    new DossierNote {  ID = 212,DateAdded = DateTime.Now,DocumentID = "11111" ,UserID = 2,Authors = "Test Author" ,DossierDoc = DossierDoc,SortPrio = 1,IsPublic = true,Uuid = "2114xcdsfd2f12f12d31fs2ds1f"}
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierDocumentSaveRequest DossierRequest
        {
            get
            {
                return new DossierDocumentSaveRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DocumentId = "42424",
                    DocumentType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    DossierName = "Test Dossier",
                    DossierNoteId = 0,
                    SortingPriority = 2,
                    InternalDossierType = DossierType.Dossier,
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierDocumentSaveRequest AttachedNoteRequest
        {
            get
            {
                var data = new DossierDocumentSaveRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DocumentId = "42424",
                    DocumentType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    DossierName = "Test Dossier",
                    DossierNoteId = 0,
                    SortingPriority = 2,
                    InternalDossierType = DossierType.Dossier,
                };
                data.AttachedNoteIds.AddRange(new List<long> { 41, 54 });
                return data;
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierDocumentSaveRequest DossierSaveRequest
        {
            get
            {
                var data = new DossierDocumentSaveRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DocumentId = "42424",
                    DocumentType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    DossierName = "Test Dossier",
                    DossierNoteId = 10,
                    SortingPriority = 2,
                    InternalDossierType = DossierType.Dossier,
                };
                data.AttachedNoteIds.AddRange(new List<long> { 41, 54 });
                return data;
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierDocumentSaveRequest DossierNoteDocumentRequest
        {
            get
            {
                return new DossierDocumentSaveRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DocumentId = "42424",
                    DocumentType = DossierDocumentType.Note,
                    DossierRemarks = "Remark",
                    DossierName = "Test Dossier",
                    DossierNoteId = 0,
                    SortingPriority = 2,
                    InternalDossierType = DossierType.Dossier
                };
            }
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierDocumentSaveRequest DossierEditRequest
        {
            get
            {
                return new DossierDocumentSaveRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DocumentId = "0",
                    DocumentType = DossierType.Dossier,
                    DossierRemarks = "Remark",
                    DossierName = "Test Dossier",
                    DossierNoteId = 323,
                    SortingPriority = 2,
                    InternalDossierType = DossierType.Dossier
                };
            }
        }

        /// <summary>
        /// Gets the dossier attached note document.
        /// </summary>
        /// <value>
        /// The dossier attached note document.
        /// </value>
        private static List<DossierDocument> Note
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument { DocumentId = "21313", DocumentType = DossierDocumentType.Note, DossierNoteId = 1606, SourceId = 0}
                };
            }
        }

        /// <summary>
        /// Gets the dossier attached note document.
        /// </summary>
        /// <value>
        /// The dossier attached note document.
        /// </value>
        private static List<DossierDocument> DossierDocument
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

        /// <summary>
        /// Gets the note data.
        /// </summary>
        /// <returns>Return the note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetDetachNoteData()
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
            row["AttachedDossierDocumentId"] = DBNull.Value;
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

        /// <summary>
        /// Gets the move dossier note data.
        /// </summary>
        /// <returns>Return the move note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetMoveSubDossierNullData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(long));
            table.Columns.Add("DocumentID", typeof(string));
            table.Columns.Add("DossierHeaderID", typeof(long));
            table.Columns.Add("SortingPrio", typeof(int));
            var row = table.NewRow();
            row["ID"] = 323;
            row["DocumentID"] = "42424";
            row["DossierHeaderID"] = 2424;
            row["SortingPrio"] = 3;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the move dossier note data.
        /// </summary>
        /// <returns>Return the move note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetSubDossierData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(long));
            table.Columns.Add("DocumentID", typeof(string));
            table.Columns.Add("DossierHeaderID", typeof(long));
            table.Columns.Add("SortingPrio", typeof(int));
            var row = table.NewRow();
            row["ID"] = 323;
            row["DocumentID"] = "212121";
            row["DossierHeaderID"] = 2424;
            row["SortingPrio"] = 3;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the move dossier note data.
        /// </summary>
        /// <returns>Return the move note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetMoveDossierNoteData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("ID", typeof(long));
            table.Columns.Add("DocumentID", typeof(string));
            table.Columns.Add("DossierHeaderID", typeof(long));
            table.Columns.Add("SortingPrio", typeof(int));
            var row = table.NewRow();
            row["ID"] = 323;
            row["DocumentID"] = "42424";
            row["DossierHeaderID"] = 2424;
            row["SortingPrio"] = 3;
            table.Rows.Add(row);
            row = table.NewRow();
            row["ID"] = 323;
            row["DocumentID"] = "4244424";
            row["DossierHeaderID"] = 2424;
            row["SortingPrio"] = 3;
            table.Rows.Add(row);
            row = table.NewRow();
            row["ID"] = 65656;
            row["DocumentID"] = "42444234";
            row["DossierHeaderID"] = 24324;
            row["SortingPrio"] = 33;
            table.Rows.Add(row);

            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the minimum sorting priority data.
        /// </summary>
        /// <returns>Return note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetDossierNoteData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("UserId", typeof(int));
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Text", typeof(string));
            table.Columns.Add("Url", typeof(string));
            table.Columns.Add("Authors", typeof(string));
            table.Columns.Add("PublicationDate", typeof(DateTime));
            table.Columns.Add("IsPublic", typeof(bool));
            var row = table.NewRow();
            row["UserId"] = 34;
            row["Title"] = "title";
            row["Text"] = "text";
            row["Url"] = "http://test.com";
            row["Authors"] = "author name";
            row["PublicationDate"] = DateTime.Now;
            row["IsPublic"] = true;
            table.Rows.Add(row);
            row = table.NewRow();
            row["UserId"] = 33;
            row["Title"] = "title1";
            row["Text"] = "text1";
            row["Url"] = "http://test.com";
            row["Authors"] = "author name2";
            row["PublicationDate"] = DateTime.Now;
            row["IsPublic"] = true;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the minimum sorting priority data.
        /// </summary>
        /// <returns>Return note data</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetDossierNoteNotPublicData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("UserId", typeof(int));
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Text", typeof(string));
            table.Columns.Add("Url", typeof(string));
            table.Columns.Add("Authors", typeof(string));
            table.Columns.Add("PublicationDate", typeof(DateTime));
            table.Columns.Add("IsPublic", typeof(bool));
            var row = table.NewRow();
            row["UserId"] = 34;
            row["Title"] = "title";
            row["Text"] = "text";
            row["Url"] = "http://test.com";
            row["Authors"] = "author name";
            row["PublicationDate"] = DateTime.Now;
            row["IsPublic"] = false;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the minimum sorting priority data.
        /// </summary>
        /// <returns>Return minimum sorting priority </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet GetMinSortingPriorityData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("SortingPrio", typeof(int));
            var row = table.NewRow();
            row["SortingPrio"] = 5;
            table.Rows.Add(row);
            data.Tables.Add(table);
            return data;
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static SaveDocumentInDossierRequest SaveDocumentInDossierRequest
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
        /// Gets the save document.
        /// </summary>
        /// <value>
        /// The save document.
        /// </value>
        public static SaveDocumentInDossierRequest SaveDocument
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 5,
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
        /// Gets the save document in dossier no access request.
        /// </summary>
        /// <value>
        /// The save document in dossier no access request.
        /// </value>
        public static SaveDocumentInDossierRequest SaveDocumentInDossierNoAccessRequest
        {
            get
            {
                return new SaveDocumentInDossierRequest
                {
                    UserId = 7895,
                    DossierId = 3224,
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
        /// Gets the edit note request.
        /// </summary>
        /// <value>
        /// The edit note request.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.DossierNoteRequest.set_Text(System.String)")]
        public static DossierNoteRequest EditNoteRequest
        {
            get
            {
                return new DossierNoteRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    UserEmail = "test@com.com",
                    CompanyId = 2,
                    CompanyName = "LI",
                    SubDossierDocumentId = 2222,
                    NoteId = 56,
                    IsShareViaLink = true,
                    IsPublic = true,
                    PublicationDate = DateTime.Now,
                    Authors = "Test Author",
                    SortPriority = 5,
                    Text = "test text",
                    Title = "title text",
                    Url = "https://localhost/liweb",
                };
            }
        }

        /// <summary>
        /// Gets the save dossier note request.
        /// </summary>
        /// <value>
        /// The save dossier note request.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.DossierNoteRequest.set_Text(System.String)")]
        public static DossierNoteRequest SaveDossierNoteRequest
        {
            get
            {
                return new DossierNoteRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    DossierDocumentId = 26,
                    UserEmail = "test@com.com",
                    CompanyId = 2,
                    CompanyName = "LI",
                    SubDossierDocumentId = 2222,
                    NoteId = 56,
                    IsShareViaLink = true,
                    IsPublic = true,
                    PublicationDate = DateTime.Now,
                    Authors = "Test Author",
                    SortPriority = 5,
                    Text = "test text",
                    Title = "title text",
                    Url = "https://localhost/liweb",
                };
            }
        }

        /// <summary>
        /// Gets the standalone note request.
        /// </summary>
        /// <value>
        /// The standalone note request.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.DossierNoteRequest.set_Text(System.String)")]
        public static DossierNoteRequest StandaloneNoteRequest
        {
            get
            {
                return new DossierNoteRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    UserEmail = "test@com.com",
                    DossierDocumentId = 0,
                    CompanyId = 2,
                    CompanyName = "LI",
                    SubDossierDocumentId = 2222,
                    NoteId = 0,
                    IsShareViaLink = true,
                    IsPublic = true,
                    PublicationDate = DateTime.Now,
                    Authors = "Test Author",
                    SortPriority = 5,
                    Text = "test text",
                    Title = "title text",
                    Url = "https://localhost/liweb",
                };
            }
        }

        /// <summary>
        /// Gets the dossier source data request.
        /// </summary>
        /// <value>
        /// The dossier source data request.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.DossierNoteRequest.set_Text(System.String)")]
        public static DossierNoteRequest DossierNoteRequest
        {
            get
            {
                return new DossierNoteRequest
                {
                    UserId = 7895,
                    DossierId = 7784,
                    UserEmail = "test@com.com",
                    CompanyId = 2,
                    CompanyName = "LI",
                    SubDossierDocumentId = 2222,
                    NoteId = 0,
                    IsShareViaLink = true,
                    IsPublic = true,
                    PublicationDate = DateTime.Now,
                    Authors = "Test Author",
                    SortPriority = 5,
                    Text = "test text",
                    Title = "Korte reactietermijn – 3 dagen – toegestaan bij dreigende verjaring (de HR verwijst hierbij naar het arrest  Preque' Italia)",
                    Url = "https://localhost/liweb",
                };
            }
        }

        #endregion
    }
}
