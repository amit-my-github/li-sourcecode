using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Sub dossier management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SubDossierManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubDossierManagement _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier header repository
        /// </summary>
        private Mock<IDossierHeaderRepository> _mockDossierHeaderRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock homepage template dossier repository
        /// </summary>
        private Mock<IHomepageTemplateDossierRepository> _mockHomepageTemplateDossierRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The sub dossier unit of work
        /// </summary>
        private ISubDossierUnitOfWork _subDossierUnitOfWork;

        /// <summary>
        /// The mock sub dossier data structure provider
        /// </summary>
        private Mock<ISubDossierDataStructureProvider> _mockSubDossierDataStructureProvider;

        /// <summary>
        /// The mock sub dossier data structure updater
        /// </summary>
        private Mock<ISubDossierDataStructureUpdater> _mockSubDossierDataStructureUpdater;

        /// <summary>
        /// The mock sub dossier data structure remover
        /// </summary>
        private Mock<ISubDossierDataStructureRemover> _mockSubDossierDataStructureRemover;

        /// <summary>
        /// The mock dossier note XML generator
        /// </summary>
        private Mock<IDossierNoteXmlGenerator> _mockDossierNoteXmlGenerator;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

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
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockDossierHeaderRepository = new Mock<IDossierHeaderRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageTemplateDossierRepository = new Mock<IHomepageTemplateDossierRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSubDossierDataStructureProvider = new Mock<ISubDossierDataStructureProvider>();
            _mockSubDossierDataStructureUpdater = new Mock<ISubDossierDataStructureUpdater>();
            _mockSubDossierDataStructureRemover = new Mock<ISubDossierDataStructureRemover>();
            _mockDossierNoteXmlGenerator = new Mock<IDossierNoteXmlGenerator>();
            _mockIndexer = new Mock<IIndexer>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            _subDossierUnitOfWork = new SubDossierUnitOfWork(_mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierHeaderRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockHomepageDossierRepository.Object, _mockHomepageTemplateDossierRepository.Object, _mockDossierNoteRepository.Object, _mockDossierDocTagRepository.Object, _mockAppUserRepository.Object, _mockDocumentAnnotationRepository.Object);
            _target = new SubDossierManagement(SubSiteCode.LegalIntelligence, _mockDossierAuthorization.Object, _subDossierUnitOfWork, _mockSubDossierDataStructureProvider.Object, _mockSubDossierDataStructureUpdater.Object, _mockSubDossierDataStructureRemover.Object, _mockDossierNoteXmlGenerator.Object, _mockIndexer.Object, _mockDossierLogger.Object)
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
        /// Scenario: Test "CreateSubDossier" method with un-authorized dossier access.
        /// Expectation: Result should return no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CreateSubDossierWithNoAccessTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.CreateSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetStructuredDossierData(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockSubDossierDataStructureProvider.Verify(x => x.PrepareSubDossierDataStructure(It.IsAny<CreateSubDossierRequest>(), It.IsAny<ICollection<DossierData>>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "CreateSubDossier" method with normal document, notes and other sub-dossier data.
        /// Expectation: Result should return success status. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CreateSubDossierTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(StructuredDossierData);
            _mockSubDossierDataStructureProvider.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<CreateSubDossierRequest>(), It.IsAny<ICollection<DossierData>>(), It.IsAny<string>())).Returns(DossierDocuments);
            _mockDossierHeaderRepository.SetupSequence(x => x.GetId(It.IsAny<string>(), It.IsAny<int>())).Returns(100).Returns((long?)null);
            _mockDossierDocRepository.Setup(x => x.Add(It.IsAny<DossierDoc>())).Returns(100);
            _mockDossierDocRepository.Setup(x => x.GetDossierHeaderId(It.IsAny<long>())).Returns(1);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>())).Returns(DossierAlertMappingList);
            _mockDossierDocRepository.Setup(x => x.UpdateById(It.IsAny<DossierDoc>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>())).Verifiable();
            _mockDossierHeaderRepository.Setup(x => x.Add(It.IsAny<DossierHeader>())).Verifiable();
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.CreateSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(100, actual.DossierDocumentId);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Exactly(1));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Exactly(3));
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Exactly(3));
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Exactly(3));
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Test "CreateSubDossier" method to add sub-dossier with batch validation.
        /// Expectation: Result should return success status, sub dossier added and rearrange sorting priority.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CreateSubDossierWithBatchTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sub-dossier1",
                UserId = 1,
                ParentDossierDocumentId = 273350
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(BatchDossierData);
            _mockSubDossierDataStructureProvider.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<CreateSubDossierRequest>(), It.IsAny<ICollection<DossierData>>(), It.IsAny<string>())).Returns(BatchDossierDocuments);
            _mockDossierDocRepository.Setup(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>())).Verifiable();

            //Act
            var actual = _target.CreateSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.AtLeastOnce);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "CreateSubDossier" method to add sub-dossier with duplicate header.
        /// Expectation: Result should return duplicate dossier name status. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CreateSubDossierWithDuplicateTest()
        {
            //Arrange
            var subDossierRequest = new CreateSubDossierRequest
            {
                DossierId = 1,
                SubDossierName = "sd2",
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(DossierDataForDuplicate);

            //Act
            var actual = _target.CreateSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DuplicateDossierName, actual.Status);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "CreateSubDossier" method with null request.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [TestMethod]
        public void CreateSubDossierWithNullRequestTest()
        {
            //Act
            var actual = _target.CreateSubDossier(null);

            //Assert
            Assert.IsNotNull(actual);
            _mockDossierAuthorization.Verify(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetStructuredDossierData(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "MoveSubDossier" method with un-authorized dossier access.
        /// Expectation: Result should return no access status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MoveSubDossierWithNoAccessTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282171,
                DossierId = 7160,
                IsReorderSubDossier = true,
                ParentDossierDocumentId = 282166,
                Position = MoveSubDossierPosition.Last,
                ReferenceId = 282166,
                UserId = 113720
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.MoveSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetStructuredDossierData(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockSubDossierDataStructureUpdater.Verify(x => x.PrepareSubDossierDataStructure(It.IsAny<MoveSubDossierRequest>(), It.IsAny<ICollection<DossierData>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "MoveSubDossier" method to move sub-dossier.
        /// Expectation: Result should return success status. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MoveSubDossierTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282166,
                DossierId = 7160,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 282164,
                Position = MoveSubDossierPosition.Last,
                ReferenceId = 282164,
                UserId = 113720
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(DossierStructuredData);
            _mockSubDossierDataStructureUpdater.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<MoveSubDossierRequest>(), It.IsAny<ICollection<DossierData>>())).Returns(MovedDossierDocuments);

            //Act
            var actual = _target.MoveSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Exactly(8));
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Exactly(8));
        }

        /// <summary>
        /// Scenario: Test "MoveSubDossier" method to move sub-dossier with duplicate header.
        /// Expectation: Result should return duplicate dossier name status. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MoveSubDossierWithDuplicateTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 282359,
                DossierId = 7171,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 0,
                Position = MoveSubDossierPosition.Before,
                ReferenceId = 0,
                UserId = 113720
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(MoveDossierStructuredDataForDuplicateHeader);
            _mockSubDossierDataStructureUpdater.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<MoveSubDossierRequest>(), It.IsAny<ICollection<DossierData>>())).Returns(MovedDossierDocumentsForDuplicateHeader);

            //Act
            var actual = _target.MoveSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DuplicateDossierName, actual);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "MoveSubDossier" method to move sub-dossier with no document id.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [TestMethod]
        public void MoveSubDossierWhenNoDocumentIdTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 0,
                DossierId = 7171,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 0,
                Position = MoveSubDossierPosition.Before,
                ReferenceId = 0,
                UserId = 113720
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(MoveDossierStructuredDataForDuplicateHeader);

            //Act
            var actual = _target.MoveSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetStructuredDossierData(It.IsAny<long>()), Times.Once);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "MoveSubDossier" method to move sub-dossier when no structured documents test.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [TestMethod]
        public void MoveSubDossierWhenNoStructuredDocumentsTest()
        {
            //Arrange
            var subDossierRequest = new MoveSubDossierRequest
            {
                DossierDocumentId = 11396,
                DossierId = 7171,
                IsReorderSubDossier = false,
                ParentDossierDocumentId = 0,
                Position = MoveSubDossierPosition.Before,
                ReferenceId = 0,
                UserId = 113720
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockSubDossierDataStructureUpdater.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<MoveSubDossierRequest>(), It.IsAny<ICollection<DossierData>>()));
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(MoveDossierStructuredDataForDuplicateHeader);

            //Act
            var actual = _target.MoveSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetStructuredDossierData(It.IsAny<long>()), Times.Once);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "MoveSubDossier" method with null request.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MoveSubDossierWithNullRequestTest()
        {
            //Act
            var actual = _target.MoveSubDossier(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
            _mockDossierAuthorization.Verify(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetSubDossierId(It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetStructuredDossierData(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.Add(It.IsAny<DossierHeader>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDocumentId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateDossierSortingPriorityByDossierNoteId(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
            _mockSubDossierDataStructureUpdater.Verify(x => x.PrepareSubDossierDataStructure(It.IsAny<MoveSubDossierRequest>(), It.IsAny<ICollection<DossierData>>()), Times.Never);
        }

        /// <summary>
        ///Scenario: Renames the sub dossier test for unauthorized dossier access.
        /// Expectation:Result should return no access status
        /// </summary>
        [TestMethod]
        public void RenameSubDossierTestForUnauthorizedDossierAccess()
        {
            //Arrange
            var renameSubDossierRequest = new RenameSubDossierRequest
            {
                Name = "RenameTest",
                DossierDocumentId = 1,
                DossierId = 1,
                CompanyId = 1,
                UserId = 2
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(false);

            //Act
            var actual = _target.RenameSubDossier(renameSubDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);

            _mockDossierHeaderRepository.Verify(x => x.GetSubDossierData(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);

        }

        /// <summary>
        /// Scenario:Test method for Renaming the sub dossier.
        /// Expectation: Result should return success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RenameSubDossierTest()
        {
            //Arrange
            var renameSubDossierRequest = new RenameSubDossierRequest
            {
                Name = "RenameTest",
                DossierDocumentId = 282167,
                DossierId = 1,
                CompanyId = 1,
                UserId = 2
            };
            const long id = 1;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(DossierStructuredData);
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns(RenameSubDossierData);
            _mockDossierDocRepository.Setup(x => x.GetDossierHeaderId(It.IsAny<long>())).Returns(id);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.RenameSubDossier(renameSubDossierRequest);

            //Arrange
            Assert.IsNotNull(actual);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Exactly(1));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Test "RenameSubDossier" method to rename sub-dossier with no document id.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [TestMethod]
        public void RenameSubDossierWhenNoDocumentIdTest()
        {
            //Arrange
            var renameSubDossierRequest = new RenameSubDossierRequest
            {
                Name = "RenameTest",
                DossierDocumentId = 0,
                DossierId = 1,
                CompanyId = 1,
                UserId = 2
            };
            const long id = 1;
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(DossierStructuredData);
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns(RenameSubDossierData);
            _mockDossierDocRepository.Setup(x => x.GetDossierHeaderId(It.IsAny<long>())).Returns(id);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>())).Returns(DossierAlertMappingList);

            //Act
            var actual = _target.RenameSubDossier(renameSubDossierRequest);

            //Arrange
            Assert.IsNull(actual);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
        }

        /// <summary>
        /// Scenario:Test method for renaming the sub dossier with duplicate test.
        /// Expectation: result should return with status of duplicate dossier.
        /// </summary>
        [TestMethod]
        public void RenameSubDossierWithDuplicateTest()
        {
            //Arrange
            var renameSubDossierRequest = new RenameSubDossierRequest
            {
                Name = "RenameTest",
                DossierDocumentId = 1,
                DossierId = 1,
                CompanyId = 1,
                UserId = 2
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(RenameSubDossierDuplicateData);
            //Act
            var actual = _target.RenameSubDossier(renameSubDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DuplicateDossierName, actual.Status);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);

        }

        /// <summary>
        /// Scenario:Renames the sub dossier test with null request.
        /// Expectation: Result should return null
        /// </summary>
        [TestMethod]
        public void RenameSubDossierTestWithNullRequest()
        {
            //Act
            var actual = _target.RenameSubDossier(null);

            //Assert
            Assert.IsNull(actual);
            _mockDossierRepository.Verify(x => x.GetStructuredDossierData(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
            _mockDossierHeaderRepository.Verify(x => x.GetSubDossierData(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario:Renames the sub dossier test with null data.
        /// Expectation: Result should return null
        /// </summary>
        [TestMethod]
        public void RenameSubDossierTestWithNullData()
        {
            //Arrange
            var renameSubDossierRequest = new RenameSubDossierRequest
            {
                Name = "RenameTest",
                DossierDocumentId = 282167,
                DossierId = 1,
                CompanyId = 1,
                UserId = 2
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), DossierAuthorizationMode.WriteAccess)).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(DossierStructuredData);
            _mockDossierHeaderRepository.Setup(x => x.GetSubDossierData(It.IsAny<long>())).Returns((DataSet)null);

            //Act
            var actual = _target.RenameSubDossier(renameSubDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockDossierHeaderRepository.Verify(x => x.GetId(It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.GetDossierHeaderId(It.IsAny<long>()), Times.Exactly(1));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateDossierHeaderId(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.UpdateById(It.IsAny<DossierDoc>()), Times.Exactly(1));
            _mockDossierDocRepository.Verify(x => x.Add(It.IsAny<DossierDoc>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "DeleteSubDossier" method with un-authorized dossier access.
        /// Expectation: Result should return no access status.
        /// </summary>
        [TestMethod]
        public void DeleteSubDossierWithNoAccessTest()
        {
            //Arrange
            var subDossierRequest = new DeleteSubDossierRequest
            {
                DossierId = 7222,
                DossierDocumentId = 348154,
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.DeleteSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockHomepageDossierRepository.Verify(x => x.DeleteBySubDossierDocId(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteDossierHeaderById(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.DeleteByDossierHeaderId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.DeleteByIds(It.IsAny<ICollection<long>>()), Times.Never);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Never);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<ICollection<long>>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>()), Times.Never);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "DeleteSubDossier" method with null request.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [TestMethod]
        public void DeleteSubDossierWithNullRequestTest()
        {
            //Act
            var actual = _target.DeleteSubDossier(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
            _mockHomepageDossierRepository.Verify(x => x.DeleteBySubDossierDocId(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteDossierHeaderById(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.DeleteByDossierHeaderId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.DeleteByIds(It.IsAny<ICollection<long>>()), Times.Never);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Never);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<ICollection<long>>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>()), Times.Never);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "DeleteSubDossier" method to delete sub-dossier with no document id.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [TestMethod]
        public void DeleteSubDossierWhenNoDocumentIdTest()
        {
            //Arrange
            var subDossierRequest = new DeleteSubDossierRequest
            {
                DossierId = 7222,
                DossierDocumentId = 0,
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(StructuredDossierData);
            

            //Act
            var actual = _target.DeleteSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }


        /// <summary>
        /// Scenario: Test "DeleteSubDossier" method to delete sub-dossier when no structured documents test.
        /// Expectation: Result should be matched with expectation. 
        /// </summary>
        [TestMethod]
        public void DeleteSubDossierWhenNoStructuredDocumentsTest()
        {
            //Arrange
            var subDossierRequest = new DeleteSubDossierRequest
            {
                DossierId = 7222,
                DossierDocumentId = 3178,
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(StructuredDossierData);
            _mockSubDossierDataStructureRemover.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<DeleteSubDossierRequest>(), It.IsAny<ICollection<DossierData>>()));


            //Act
            var actual = _target.DeleteSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test "DeleteSubDossier" method to delete sub-dossier.
        /// Expectation: Result should return success status. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteSubDossierTest()
        {
            //Arrange
            var subDossierRequest = new DeleteSubDossierRequest
            {
                DossierId = 7222,
                DossierDocumentId = 348154,
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(StructuredDossierData);
            _mockSubDossierDataStructureRemover.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<DeleteSubDossierRequest>(), It.IsAny<ICollection<DossierData>>())).Returns(DeleteDossierDocuments);
            _mockHomepageDossierRepository.Setup(x => x.DeleteBySubDossierDocId(It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteDossierHeaderById(It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteByDossierHeaderId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>())).Returns(DossierAlertMappingList);
            _mockDossierDocRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(DeleteDossierDoc);
            _mockDossierNoteRepository.Setup(x => x.GetDocumentIdsByDossierDocId(It.IsAny<long>())).Returns(new List<string> { "100" });
            _mockDossierNoteRepository.Setup(x => x.DeleteByIds(It.IsAny<ICollection<long>>())).Verifiable();
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(DetachedNoteData);
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDossierNoteIds(It.IsAny<ICollection<long>>(), It.IsAny<long>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(DetachedNotes);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForDeleteDossierNote(It.IsAny<List<string>>())).Returns("documentId=123&documentId=456");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();
            _mockDocumentAnnotationRepository.Setup(x => x.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(It.IsAny<ICollection<long>>())).Verifiable();

            //Act
            var actual = _target.DeleteSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockHomepageDossierRepository.Verify(x => x.DeleteBySubDossierDocId(It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.DeleteDossierHeaderById(It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.DeleteByDossierHeaderId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>()), Times.Once);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<ICollection<long>>(), It.IsAny<long>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>()), Times.Once);
            _mockDossierNoteRepository.Verify(x => x.DeleteByIds(It.IsAny<ICollection<long>>()), Times.Exactly(2));
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(2));
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            _mockDocumentAnnotationRepository.Verify(x => x.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(It.IsAny<ICollection<long>>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "DeleteSubDossier" method to delete sub-dossier.
        /// Expectation: Result should return success status. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteSubDossierForBatchSizeTest()
        {
            //Arrange
            var subDossierRequest = new DeleteSubDossierRequest
            {
                DossierId = 7222,
                DossierDocumentId = 348154,
                UserId = 1
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetStructuredDossierData(It.IsAny<long>())).Returns(StructuredDossierData);
            _mockSubDossierDataStructureRemover.Setup(x => x.PrepareSubDossierDataStructure(It.IsAny<DeleteSubDossierRequest>(), It.IsAny<ICollection<DossierData>>())).Returns(DeleteDossierDocumentsBatch);
            _mockHomepageDossierRepository.Setup(x => x.DeleteBySubDossierDocId(It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteDossierHeaderById(It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteByDossierHeaderId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>())).Returns(DossierAlertMappingList);
            _mockDossierDocRepository.Setup(x => x.GetAttachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(DeleteDossierDoc);
            _mockDossierNoteRepository.Setup(x => x.GetDocumentIdsByDossierDocId(It.IsAny<long>())).Returns(new List<string> { "100" });
            _mockDossierNoteRepository.Setup(x => x.DeleteByIds(It.IsAny<ICollection<long>>())).Verifiable();
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNoteData(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(DetachedNoteData);
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDossierNoteIds(It.IsAny<ICollection<long>>(), It.IsAny<long>())).Verifiable();
            _mockDossierDocRepository.Setup(x => x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Verifiable();
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(DetachedNotes);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForDeleteDossierNote(It.IsAny<List<string>>())).Returns("documentId=123&documentId=456");
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.DeleteSubDossier(subDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockHomepageDossierRepository.Verify(x => x.DeleteBySubDossierDocId(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteDossierHeaderById(It.IsAny<long>(), It.IsAny<long>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.DeleteByDossierHeaderId(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Exactly(2));
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<ICollection<long>>(), It.IsAny<long>()), Times.Never);
            _mockDossierDocRepository.Verify(x => x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>()), Times.Never);
            _mockDossierNoteRepository.Verify(x => x.DeleteByIds(It.IsAny<ICollection<long>>()), Times.Never);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the structured dossier data.
        /// </summary>
        /// <value>
        /// The structured dossier data.
        /// </value>
        private static DataSet StructuredDossierData
        {
            get
            {
                var dossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dossierDetails = new DataTable("DossierDetails"))
                {
                    dossierDetails.Locale = CultureInfo.InvariantCulture;
                    dossierDetails.Clear();
                    dossierDetails.Columns.Add("SortingPriority", typeof(int));
                    dossierDetails.Columns.Add("DossierId", typeof(long));
                    dossierDetails.Columns.Add("HeaderName", typeof(string));
                    dossierDetails.Columns.Add("Level", typeof(int));
                    dossierDetails.Columns.Add("DossierItemId", typeof(string));
                    dossierDetails.Columns.Add("DocumentType", typeof(string));
                    dossierDetails.Columns.Add("DossierDocumentId", typeof(long));
                    var dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 1;
                    dossierDetail["DossierId"] = 6917;
                    dossierDetail["HeaderName"] = "Test";
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "6388";
                    dossierDetail["DocumentType"] = DossierDocumentType.Note;
                    dossierDetail["DossierDocumentId"] = "273398";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 2;
                    dossierDetail["DossierId"] = 6917;
                    dossierDetail["HeaderName"] = "2885547 - Title";
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2885547";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "273390";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 3;
                    dossierDetail["DossierId"] = 6917;
                    dossierDetail["HeaderName"] = "2864873 - Title";
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2864873";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "273391";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 4;
                    dossierDetail["DossierId"] = 6917;
                    dossierDetail["HeaderName"] = "sd2";
                    dossierDetail["Level"] = 1;
                    dossierDetail["DossierItemId"] = "3068";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "273397";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 5;
                    dossierDetail["DossierId"] = 6917;
                    dossierDetail["HeaderName"] = "2886825 - Title";
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2886825";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "273400";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 6;
                    dossierDetail["DossierId"] = 6917;
                    dossierDetail["HeaderName"] = "sd1";
                    dossierDetail["Level"] = 1;
                    dossierDetail["DossierItemId"] = "3069";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "273396";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 7;
                    dossierDetail["DossierId"] = 6917;
                    dossierDetail["HeaderName"] = "sd1";
                    dossierDetail["Level"] = 2;
                    dossierDetail["DossierItemId"] = "3070";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "273401";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierData.Tables.Add(dossierDetails);
                }
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierData> DossierDocuments => new List<DossierData>
        {
            new DossierData
            {
                SortingPriority = 1,
                HeaderName = "Test",
                Level = 0,
                DossierItemId = "6388",
                DocumentType = DossierDocumentType.Note,
                DossierDocumentId = 273398,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 2,
                HeaderName = "2885547 - Title",
                Level = 0,
                DossierItemId = "2885547",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 273390,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 3,
                HeaderName = "2864873 - Title",
                Level = 0,
                DossierItemId = "2864873",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 273391,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 4,
                HeaderName = "sd2",
                Level = 1,
                DossierItemId = "3068",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273397,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 5,
                HeaderName = "2886825 - Title",
                Level = 0,
                DossierItemId = "2886825",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 273400,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 6,
                HeaderName = "sd1",
                Level = 1,
                DossierItemId = "3069",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273396,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 7,
                HeaderName = "sd1",
                Level = 2,
                DossierItemId = "3070",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273401,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 8,
                HeaderName = "sub-dossier1",
                Level = 1,
                DossierItemId = "3071",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 273402,
                Operation = SubDossierOperation.Create
            }
        };

        /// <summary>
        /// Gets the batch dossier data.
        /// </summary>
        /// <value>
        /// The batch dossier data.
        /// </value>
        private static DataSet BatchDossierData
        {
            get
            {
                var dossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dossierDetails = new DataTable("DossierDetails"))
                {
                    dossierDetails.Locale = CultureInfo.InvariantCulture;
                    dossierDetails.Clear();
                    dossierDetails.Columns.Add("SortingPriority", typeof(int));
                    dossierDetails.Columns.Add("DossierId", typeof(long));
                    dossierDetails.Columns.Add("HeaderName", typeof(string));
                    dossierDetails.Columns.Add("Level", typeof(int));
                    dossierDetails.Columns.Add("DossierItemId", typeof(string));
                    dossierDetails.Columns.Add("DocumentType", typeof(string));
                    dossierDetails.Columns.Add("DossierDocumentId", typeof(long));
                    for (var i = 1; i < 52; i++)
                    {
                        var dossierDetail = dossierDetails.NewRow();
                        dossierDetail["SortingPriority"] = i;
                        dossierDetail["DossierId"] = 6917;
                        dossierDetail["HeaderName"] = i.ToString(CultureInfo.InvariantCulture) + " - Title";
                        dossierDetail["Level"] = 0;
                        dossierDetail["DossierItemId"] = i;
                        dossierDetail["DocumentType"] = DossierDocumentType.General;
                        dossierDetail["DossierDocumentId"] = i;
                        dossierDetails.Rows.Add(dossierDetail);
                    }

                    dossierData.Tables.Add(dossierDetails);
                }
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the batch dossier documents.
        /// </summary>
        /// <value>
        /// The batch dossier documents.
        /// </value>
        private static ICollection<DossierData> BatchDossierDocuments
        {
            get
            {
                var dossierDocuments = new List<DossierData>();
                for (var i = 1; i < 52; i++)
                {
                    var dossierData = new DossierData
                    {
                        SortingPriority = i,
                        Level = 0,
                        HeaderName = i.ToString(CultureInfo.InvariantCulture) + " - Title",
                        DossierItemId = i.ToString(CultureInfo.CurrentCulture),
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = i,
                        Operation = SubDossierOperation.Update
                    };
                    dossierDocuments.Add(dossierData);
                }

                return dossierDocuments;
            }
        }

        /// <summary>
        /// Gets the dossier data for duplicate.
        /// </summary>
        /// <value>
        /// The dossier data for duplicate.
        /// </value>
        private static DataSet DossierDataForDuplicate
        {
            get
            {
                var dossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dossierDetails = new DataTable("DossierDetails"))
                {
                    dossierDetails.Locale = CultureInfo.InvariantCulture;
                    dossierDetails.Clear();
                    dossierDetails.Columns.Add("SortingPriority", typeof(int));
                    dossierDetails.Columns.Add("DossierId", typeof(long));
                    dossierDetails.Columns.Add("HeaderName", typeof(string));
                    dossierDetails.Columns.Add("Level", typeof(int));
                    dossierDetails.Columns.Add("DossierItemId", typeof(string));
                    dossierDetails.Columns.Add("DocumentType", typeof(string));
                    dossierDetails.Columns.Add("DossierDocumentId", typeof(long));
                    var dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 1;
                    dossierDetail["DossierId"] = 1;
                    dossierDetail["HeaderName"] = "sd2";
                    dossierDetail["Level"] = 1;
                    dossierDetail["DossierItemId"] = "3068";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "273397";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierData.Tables.Add(dossierDetails);
                }
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the dossier structured data.
        /// </summary>
        /// <value>
        /// The dossier structured data.
        /// </value>
        private static DataSet DossierStructuredData
        {
            get
            {
                var dossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dossierDetails = new DataTable("DossierDetails"))
                {
                    dossierDetails.Locale = CultureInfo.InvariantCulture;
                    dossierDetails.Clear();
                    dossierDetails.Columns.Add("SortingPriority", typeof(int));
                    dossierDetails.Columns.Add("DossierId", typeof(long));
                    dossierDetails.Columns.Add("HeaderName", typeof(string));
                    dossierDetails.Columns.Add("Level", typeof(int));
                    dossierDetails.Columns.Add("DossierItemId", typeof(string));
                    dossierDetails.Columns.Add("DocumentType", typeof(string));
                    dossierDetails.Columns.Add("DossierDocumentId", typeof(long));
                    var dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 1;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2896853";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282167";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 2;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "3";
                    dossierDetail["Level"] = 1;
                    dossierDetail["DossierItemId"] = "306";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282166";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 3;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "3128364";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282170";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 4;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "2";
                    dossierDetail["Level"] = 1;
                    dossierDetail["DossierItemId"] = "305";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282165";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 5;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "3128363";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282169";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 6;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "1";
                    dossierDetail["Level"] = 1;
                    dossierDetail["DossierItemId"] = "146";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282164";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 7;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "3110431";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282168";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 8;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "1.3";
                    dossierDetail["Level"] = 2;
                    dossierDetail["DossierItemId"] = "1171";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282173";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 9;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2933432";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282176";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 10;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "1.1.1";
                    dossierDetail["Level"] = 3;
                    dossierDetail["DossierItemId"] = "774";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282194";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 11;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "1.2";
                    dossierDetail["Level"] = 2;
                    dossierDetail["DossierItemId"] = "1141";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282172";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 12;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2930193";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282175";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 13;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "1.1";
                    dossierDetail["Level"] = 2;
                    dossierDetail["DossierItemId"] = "443";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282171";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 14;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2982310";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282174";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 15;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = "3";
                    dossierDetail["Level"] = 2;
                    dossierDetail["DossierItemId"] = "244";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["DossierDocumentId"] = "282203";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierData.Tables.Add(dossierDetails);
                }
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the moved dossier documents.
        /// </summary>
        /// <value>
        /// The moved dossier documents.
        /// </value>
        private static ICollection<DossierData> MovedDossierDocuments => new List<DossierData>
        {
            new DossierData
            {
                SortingPriority = 1,
                HeaderName = string.Empty,
                Level = 0,
                DossierItemId = "2896853",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 282167,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 2,
                HeaderName = "3",
                Level = 1,
                DossierItemId = "306",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282166,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 3,
                HeaderName = string.Empty,
                Level = 0,
                DossierItemId = "3128364",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 282170,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 4,
                HeaderName = "2",
                Level = 1,
                DossierItemId = "305",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282165,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 5,
                HeaderName = string.Empty,
                Level = 0,
                DossierItemId = "3128363",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 282169,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 6,
                HeaderName = "1",
                Level = 1,
                DossierItemId = "146",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282164,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 7,
                HeaderName = string.Empty,
                Level = 0,
                DossierItemId = "3110431",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 282168,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 8,
                HeaderName = "1.3",
                Level = 2,
                DossierItemId = "1171",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282173,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 9,
                HeaderName = string.Empty,
                Level = 0,
                DossierItemId = "2933432",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 282176,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 10,
                HeaderName = "1.1.1",
                Level = 3,
                DossierItemId = "774",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282194,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 11,
                HeaderName = "1.2",
                Level = 2,
                DossierItemId = "1141",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282172,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 12,
                HeaderName = string.Empty,
                Level = 0,
                DossierItemId = "2930193",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 282175,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 13,
                HeaderName = "1.1",
                Level = 2,
                DossierItemId = "443",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282171,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 14,
                HeaderName = string.Empty,
                Level = 0,
                DossierItemId = "2982310",
                DocumentType = DossierDocumentType.General,
                DossierDocumentId = 282174,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 15,
                HeaderName = "3",
                Level = 2,
                DossierItemId = "244",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282203,
                Operation = SubDossierOperation.Update
            }
        };

        /// <summary>
        /// Gets the moved dossier documents for duplicate header.
        /// </summary>
        /// <value>
        /// The moved dossier documents for duplicate header.
        /// </value>
        private static ICollection<DossierData> MovedDossierDocumentsForDuplicateHeader => new List<DossierData>
        {
            new DossierData
            {
                SortingPriority = 1,
                HeaderName = "1",
                Level = 1,
                DossierItemId = "146",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282358,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 2,
                HeaderName = "1",
                Level = 1,
                DossierItemId = "243",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282359,
                Operation = SubDossierOperation.Update
            },
            new DossierData
            {
                SortingPriority = 3,
                HeaderName = "1",
                Level = 2,
                DossierItemId = "1139",
                DocumentType = DossierDocumentType.Header,
                DossierDocumentId = 282360,
                Operation = SubDossierOperation.Update

            }
        };

        /// <summary>
        /// Gets the move dossier structured data for duplicate header.
        /// </summary>
        /// <value>
        /// The move dossier structured data for duplicate header.
        /// </value>
        private static DataSet MoveDossierStructuredDataForDuplicateHeader
        {
            get
            {
                var dossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dossierDetails = new DataTable("DossierDetails"))
                {
                    dossierDetails.Locale = CultureInfo.InvariantCulture;
                    dossierDetails.Clear();
                    dossierDetails.Columns.Add("SortingPriority", typeof(int));
                    dossierDetails.Columns.Add("DossierId", typeof(long));
                    dossierDetails.Columns.Add("HeaderName", typeof(string));
                    dossierDetails.Columns.Add("Level", typeof(int));
                    dossierDetails.Columns.Add("DossierItemId", typeof(string));
                    dossierDetails.Columns.Add("DocumentType", typeof(string));
                    dossierDetails.Columns.Add("DossierDocumentId", typeof(long));
                    var dossierDetail = dossierDetails.NewRow();
                    dossierDetail["SortingPriority"] = 1;
                    dossierDetail["DossierId"] = 7160;
                    dossierDetail["HeaderName"] = string.Empty;
                    dossierDetail["Level"] = 0;
                    dossierDetail["DossierItemId"] = "2896853";
                    dossierDetail["DocumentType"] = DossierDocumentType.General;
                    dossierDetail["DossierDocumentId"] = "282167";
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierData.Tables.Add(dossierDetails);
                }
                return dossierData;
            }
        }

        /// <summary>
        /// Renames the sub dossier duplicate data.
        /// </summary>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet RenameSubDossierDuplicateData()
        {
            var subDossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
            using (var dataTable = new DataTable())
            {
                dataTable.Locale = CultureInfo.InvariantCulture;
                dataTable.Clear();
                dataTable.Columns.Add("SortingPriority", typeof(int));
                dataTable.Columns.Add("DossierId", typeof(long));
                dataTable.Columns.Add("HeaderName", typeof(string));
                dataTable.Columns.Add("Level", typeof(int));
                dataTable.Columns.Add("DossierItemId", typeof(string));
                dataTable.Columns.Add("DocumentType", typeof(string));
                dataTable.Columns.Add("DossierDocumentId", typeof(long));

                var dataRow = dataTable.NewRow();
                dataRow["SortingPriority"] = 1;
                dataRow["DossierId"] = 1;
                dataRow["HeaderName"] = "RenameTest";
                dataRow["Level"] = 1;
                dataRow["DossierItemId"] = "Test";
                dataRow["DocumentType"] = "Header";
                dataRow["DossierDocumentId"] = 1;
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["SortingPriority"] = 1;
                dataRow["DossierId"] = 1;
                dataRow["HeaderName"] = "RenameTest";
                dataRow["Level"] = 1;
                dataRow["DossierItemId"] = "Test";
                dataRow["DocumentType"] = "Header";
                dataRow["DossierDocumentId"] = 1;
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["SortingPriority"] = 1;
                dataRow["DossierId"] = 1;
                dataRow["HeaderName"] = "RenameTest";
                dataRow["Level"] = 1;
                dataRow["DossierItemId"] = "Test";
                dataRow["DocumentType"] = "Header";
                dataRow["DossierDocumentId"] = 1;
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["SortingPriority"] = 1;
                dataRow["DossierId"] = 1;
                dataRow["HeaderName"] = "RenameTest";
                dataRow["Level"] = 1;
                dataRow["DossierItemId"] = "Test";
                dataRow["DocumentType"] = "Test";
                dataRow["DossierDocumentId"] = 1;
                dataTable.Rows.Add(dataRow);
                subDossierData.Tables.Add(dataTable);

            }
            return subDossierData;
        }

        /// <summary>
        /// Gets the rename sub dossier data.
        /// </summary>
        /// <value>
        /// The rename sub dossier data.
        /// </value>
        private static DataSet RenameSubDossierData
        {
            get
            {
                var dossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dossierDetails = new DataTable("DossierDetails"))
                {
                    dossierDetails.Locale = CultureInfo.InvariantCulture;
                    dossierDetails.Clear();
                    dossierDetails.Columns.Add("Id", typeof(string));
                    dossierDetails.Columns.Add("DossierHeaderID", typeof(long));
                    dossierDetails.Columns.Add("ID", typeof(long));
                    dossierDetails.Columns.Add("SubDossierName", typeof(string));
                    dossierDetails.Columns.Add("DocumentType", typeof(string));
                    dossierDetails.Columns.Add("LinkedAlertCount", typeof(int));
                    var dossierDetail = dossierDetails.NewRow();
                    dossierDetail["Id"] = "-1";
                    dossierDetail["DossierHeaderID"] = 1;
                    dossierDetail["ID"] = 6917;
                    dossierDetail["SubDossierName"] = "Test";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["LinkedAlertCount"] = 2;
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["Id"] = "-1";
                    dossierDetail["DossierHeaderID"] = 1;
                    dossierDetail["ID"] = 6917;
                    dossierDetail["SubDossierName"] = "Test";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["LinkedAlertCount"] = 2;
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["Id"] = "-1";
                    dossierDetail["DossierHeaderID"] = 1;
                    dossierDetail["ID"] = 6917;
                    dossierDetail["SubDossierName"] = "Test";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["LinkedAlertCount"] = 2;
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierDetail = dossierDetails.NewRow();
                    dossierDetail["Id"] = "-1";
                    dossierDetail["DossierHeaderID"] = 1;
                    dossierDetail["ID"] = 6917;
                    dossierDetail["SubDossierName"] = "Test";
                    dossierDetail["DocumentType"] = DossierDocumentType.Header;
                    dossierDetail["LinkedAlertCount"] = 2;
                    dossierDetails.Rows.Add(dossierDetail);
                    dossierData.Tables.Add(dossierDetails);
                }
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the delete dossier documents.
        /// </summary>
        /// <value>
        /// The delete dossier documents.
        /// </value>
        private static ICollection<DossierData> DeleteDossierDocuments => new List<DossierData>
                {
                    new DossierData
                    {
                        SortingPriority = 1,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3196964",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 348153,
                        Operation = SubDossierOperation.Update
                    },
                    new DossierData
                    {
                        SortingPriority = 2,
                        HeaderName = "sd",
                        Level = 1,
                        DossierItemId = "3145",
                        DocumentType = DossierDocumentType.Header,
                        DossierDocumentId = 348154,
                        Operation = SubDossierOperation.Delete
                    },
                    new DossierData
                    {
                        SortingPriority = 2,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "7036",
                        DocumentType = DossierDocumentType.Note,
                        DossierDocumentId = 348156,
                        Operation = SubDossierOperation.Delete
                    },
                    new DossierData
                    {
                        SortingPriority = 2,
                        HeaderName = string.Empty,
                        Level = 0,
                        DossierItemId = "3196974",
                        DocumentType = DossierDocumentType.General,
                        DossierDocumentId = 348155,
                        Operation = SubDossierOperation.Delete
                    }
                };

        /// <summary>
        /// Gets the detached notes.
        /// </summary>
        /// <value>
        /// The detached notes.
        /// </value>
        private static DataSet DetachedNotes
        {
            get
            {
                var detachedNoteData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var noteData = new DataTable("NoteData"))
                {
                    noteData.Locale = CultureInfo.InvariantCulture;
                    noteData.Clear();
                    noteData.Columns.Add("ID", typeof(long));
                    var dossierDetail = noteData.NewRow();
                    dossierDetail["ID"] = 7037;
                    noteData.Rows.Add(dossierDetail);
                    detachedNoteData.Tables.Add(noteData);
                }
                return detachedNoteData;
            }
        }

        /// <summary>
        /// Gets the delete dossier document.
        /// </summary>
        /// <value>
        /// The delete dossier document.
        /// </value>
        private static ICollection<DossierDocDTO> DeleteDossierDoc => new List<DossierDocDTO>
        {
            new DossierDocDTO
            {
                ID = 348155,
                DocumentID = "3196974",
                DossierNoteID = 7037
            }
        };

        /// <summary>
        /// Gets the detached note data.
        /// </summary>
        /// <value>
        /// The detached note data.
        /// </value>
        private static DataSet DetachedNoteData
        {
            get
            {
                var detachedNoteData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var noteData = new DataTable("NoteData"))
                {
                    noteData.Locale = CultureInfo.InvariantCulture;
                    noteData.Clear();
                    noteData.Columns.Add("NoteDocId", typeof(string));
                    noteData.Columns.Add("NoteId", typeof(long));
                    var dossierDetail = noteData.NewRow();
                    dossierDetail["NoteDocId"] = "101";
                    dossierDetail["NoteId"] = 7036;
                    noteData.Rows.Add(dossierDetail);
                    detachedNoteData.Tables.Add(noteData);
                }
                return detachedNoteData;
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping list.
        /// </summary>
        /// <value>
        /// The dossier alert mapping list.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierAlertMappingList => new List<DossierHeaderAlertMappingDTO>
        {
            new DossierHeaderAlertMappingDTO { DossierID = 1, DossierHeaderID = 1, AlertID = 1 },
            new DossierHeaderAlertMappingDTO { DossierID = 2, DossierHeaderID = 2, AlertID = 2 }
        };

        /// <summary>
        /// Deletes the dossier documents batch.
        /// </summary>
        /// <returns>
        /// Returns dossier documents list
        /// </returns>
        private static ICollection<DossierData> DeleteDossierDocumentsBatch()
        {
            var dossierDataList = new List<DossierData>();
            for (var i = 0; i < 1001; i++)
            {
                var dossierData = new DossierData
                {
                    SortingPriority = 1,
                    HeaderName = string.Empty,
                    Level = 0,
                    DossierItemId = "3196964",
                    DocumentType = DossierDocumentType.General,
                    DossierDocumentId = 348153,
                    Operation = SubDossierOperation.Delete
                };
                dossierDataList.Add(dossierData);
            }
            return dossierDataList;
        }

        #endregion
    }
}
