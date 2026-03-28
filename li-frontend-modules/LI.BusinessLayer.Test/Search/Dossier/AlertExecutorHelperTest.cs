using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using AlertSearchInformation = LI.Model.BusinessModel.Awareness.AlertSearchInformation;

namespace LI.BusinessLayer.Test.Search.Dossier
{
    /// <summary>
    /// Alert executor helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlertExecutorHelperTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertExecutorHelper _target;

        /// <summary>
        /// The mock document searcher
        /// </summary>
        private Mock<IDocumentSearcher> _mockDocumentSearcher;

        /// <summary>
        /// The mock dossier information provider
        /// </summary>
        private Mock<IDossierInformationProvider> _mockDossierInformationProvider;

        /// <summary>
        /// The mock dossier note status updater
        /// </summary>
        private Mock<IDossierNoteStatusUpdater> _mockDossierNoteStatusUpdater;

        /// <summary>
        /// The mock awareness sent provider
        /// </summary>
        private Mock<IAwarenessSentProvider> _mockAwarenessSentProvider;

        /// <summary>
        /// The mock dossier search logger
        /// </summary>
        private Mock<IDossierSearchLogger> _mockDossierSearchLogger;

        /// <summary>
        /// The mock dossier tag navigation provider
        /// </summary>
        private Mock<IDossierTagNavigationProvider> _mockDossierTagNavigationProvider;

        /// <summary>
        /// The mock dossier document parser
        /// </summary>
        private Mock<IDossierDocumentParser> _mockDossierDocumentParser;

        /// <summary>
        /// The mock awareness sent repository
        /// </summary>
        private Mock<IAwarenessSentRepository> _mockAwarenessSentRepository;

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
            _mockDocumentSearcher = new Mock<IDocumentSearcher>();
            _mockDossierInformationProvider = new Mock<IDossierInformationProvider>();
            _mockDossierNoteStatusUpdater = new Mock<IDossierNoteStatusUpdater>();
            _mockAwarenessSentProvider = new Mock<IAwarenessSentProvider>();
            _mockDossierSearchLogger = new Mock<IDossierSearchLogger>();
            _mockDossierTagNavigationProvider = new Mock<IDossierTagNavigationProvider>();
            _mockDossierDocumentParser = new Mock<IDossierDocumentParser>();
            _mockAwarenessSentRepository = new Mock<IAwarenessSentRepository>();
            _target = new AlertExecutorHelper(subSiteCode, _mockDocumentSearcher.Object, _mockDossierInformationProvider.Object, _mockDossierNoteStatusUpdater.Object, _mockAwarenessSentProvider.Object, _mockDossierSearchLogger.Object, _mockDossierTagNavigationProvider.Object, _mockDossierDocumentParser.Object, _mockAwarenessSentRepository.Object)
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
        /// Scenario: When user request from dossier result and having few records which are pending notes.
        /// Expectation: Expectation should match with response documents.
        /// </summary>
        [TestMethod]
        public void SetDossierDetailWhenExecutionModeIsSelectorTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector
                }
            };
            var response = GetSearchResponse();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();

            //Act
            _target.SetDossierDetail(request, response);

            //Assert
            _mockDossierInformationProvider.Verify(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user request from dossier result and having few records which are pending notes.
        /// Expectation: Expectation should match with response documents.
        /// </summary>
        [TestMethod]
        public void SetDossierDetailWhenExecutionModeIsNewTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                }
            };
            var response = GetSearchResponse();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockDocumentSearcher.Setup(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Verifiable();

            //Act
            _target.SetDossierDetail(request, response);

            //Assert
            _mockDossierInformationProvider.Verify(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
            _mockDocumentSearcher.Verify(x => x.SetAttachedNotes(It.IsAny<DossierDocumentSearchRequest>()), Times.Once);
            Assert.IsNotNull(response.DossierData);
            Assert.IsNotNull(response.SubDossierData);
            Assert.AreEqual(request.DossierId, response.DossierData.Id);
            Assert.AreEqual(request.SubDossierId, response.SubDossierData.Id);
        }

        /// <summary>
        /// Scenario: Update dossier note status.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void UpdateDossierNoteStatusTest()
        {
            //Arrange
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();

            //Act
            _target.UpdateDossierNoteStatus(3253);

            //Assert
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Get dossier information when new document search with shared alert in dossier search.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void GetDossierInformationWhenNewDocumentSearchForDossierSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445,
                    IsCallFromPhp = true
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test with Selector and dossier search.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierInformationForSelectorDossierSearchTest()
        {
            //Arrange
            DossierDocumentSearchRequest actualDossierDocumentSearchRequest = null;
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Callback((DossierDocumentSearchRequest dossierDocumentRequest) => { actualDossierDocumentSearchRequest = dossierDocumentRequest; }).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualDossierDocumentSearchRequest);
            Assert.AreEqual(new DateTime(2017, 4, 20, 13, 34, 23), actualDossierDocumentSearchRequest.LastSearchDate);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test with Selector and dossier search.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierInformationForSelectorDossierSearchWhenAwarenessBoxHasDocumentsOfAlertTest()
        {
            //Arrange
            DossierDocumentSearchRequest actualDossierDocumentSearchRequest = null;
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Selector,
                    AlertId = 1,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Callback((DossierDocumentSearchRequest dossierDocumentRequest) => { actualDossierDocumentSearchRequest = dossierDocumentRequest; }).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);
            _mockAwarenessSentProvider.Setup(x => x.GetLastDocumentAddedDate(It.IsAny<int>())).Returns(new DateTime(2019, 10, 10, 18, 30, 20));

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualDossierDocumentSearchRequest);
            Assert.AreEqual(new DateTime(2019, 10, 10, 18, 30, 20), actualDossierDocumentSearchRequest.LastSearchDate);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test with dossier new since last alert sent and old scenario.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void GetDossierInformationWithNewSinceLastAlertSentAndOldAlertTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test with dossier new since last alert sent and new scenario.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierInformationWithNewSinceLastAlertSentAndNewAlertTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns((AwarenessSentDTO)null);
            _mockAwarenessSentProvider.Setup(x => x.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>())).Returns(new DateTime(2018, 3, 22, 11, 30, 45));


            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
            _mockAwarenessSentProvider.Verify(x => x.GetOldAwarenessLastTimeChecked(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Get dossier information test with dossier new since last alert sent and new scenario.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierInformationWithNewSinceLastAlertSentAndNewAlertWithRevisedAlertMechanismTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    LastCheckDate = new DateTime(2017, 4, 20, 13, 34, 23)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            DateTime? actualLastSearchDate = null;
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Callback((DossierDocumentSearchRequest dossierSearchRequest) => { actualLastSearchDate = dossierSearchRequest.LastSearchDate; }).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);
            _mockAwarenessSentProvider.Setup(x => x.GetAwarenessLastTimeChecked(It.IsAny<string>())).Returns(new DateTime(2018, 03, 22, 11, 30, 45));
            _mockAwarenessSentRepository.Setup(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>())).Returns(new AwarenessSentDTO { ViewId = "b41f7794-69b9-4568-ac82-4c53835203ce" });

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
            Assert.IsNotNull(actualLastSearchDate);
            Assert.AreEqual(new DateTime(2018, 03, 22, 11, 30, 45).AddMilliseconds(1), actualLastSearchDate.Value);
            _mockAwarenessSentRepository.Verify(x => x.GetLatestViewId(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Get dossier information test for dossier last week document search..
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void GetDossierInformationWithLastWeekDocumentSearchTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.Days,
                    AlertId = 1,
                    Days = 7
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test with dossier new since last alert sent and new scenario.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void GetDossierInformationWithNewDocumentAddedCountForNewSinceLastAlertSentTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    IsCallFromPhp = true
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test with dossier new document search/added.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void GetDossierInformationWithNewDocumentSearchWhenClickFromHomepageTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.New,
                    AlertId = 9445,
                    IsCallFromPhp = true,
                    LastSearchDate = new DateTime(2018, 01, 10, 00, 00, 00)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test to get new documents after user click on dossier alert from personal homepage.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void GetDossierInformationWithNewSinceLastAlertSentOfDossierTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    IsCallFromPhp = true,
                    LastSearchDate = new DateTime(2018, 01, 10, 00, 00, 00)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText
            };
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(new TagSelection());
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Get dossier information test to get new documents after user click on tag filter.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDossierInformationForTagFilterAppliedTest()
        {
            //Arrange
            var tags = new TagSelection
            {
                IncludedTags = { new List<long> { 789, 741 }, new List<long> { 782 } },
                ExcludedTags = { 781 }
            };
            var request = new SearchRequest
            {
                UserId = 1,
                SearchType = SearchType.Dossier,
                DossierId = 4003,
                SubDossierId = 4004,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    ExecutionMode = AwarenessExecutionMode.NewSinceLastAlertSent,
                    AlertId = 9445,
                    IsCallFromPhp = true,
                    LastSearchDate = new DateTime(2018, 01, 10, 00, 00, 00)
                },
                SearchOption = new SearchOption
                {
                    IsExportDossierCall = false
                },
                SearchText = AlertInformation.SearchInfo.SearchText,
            };
            request.Filters.AddRange(new List<string> { string.Concat("/*Test Tag1*/", CustomNavigations.DossierTags, ":", "786") });
            var expectedDocumentWhichHasAttachedNote = new[] { "14340721", "13651982", "13745137" };
            _mockDossierTagNavigationProvider.Setup(x => x.ParseTagsSelectionFilter(It.IsAny<ICollection<string>>())).Returns(tags);
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockDocumentSearcher.Setup(x => x.GetDocumentsHavingAttachedNotes(It.IsAny<DossierDocumentSearchRequest>())).Returns(DocumentsHavingAttachNotes);

            //Act
            var actual = _target.GetDossierInformation(request, AlertInformation);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Documents.Count);
            Assert.AreEqual(3, actual.DocumentHavingAttachedNotes.Count);
            CollectionAssert.AreEqual(expectedDocumentWhichHasAttachedNote, actual.DocumentHavingAttachedNotes.Select(x => x.DocumentId).ToArray());
        }

        /// <summary>
        /// Scenario: Test method to parse dossier documents.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void ParseDossierDocumentsTest()
        {
            //Arrange
            _mockDossierDocumentParser.Setup(x => x.ParseDossierDocuments(It.IsAny<List<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<long>())).Verifiable();

            //Act
            _target.ParseDossierDocuments(GetDossierResultDocuments(), 4003);

            //Assert
            _mockDossierDocumentParser.Verify(x => x.ParseDossierDocuments(It.IsAny<List<Model.BusinessModel.SearchV2.Document>>(), It.IsAny<long>()), Times.Once);
        }


        /// <summary>
        /// Scenario: Get tag navigation test.
        /// Expectation: Expectation should match with actual.
        /// </summary>
        [TestMethod]
        public void GetTagNavigationTest()
        {
            //Arrange
            var request = new SearchRequest
            {
                DossierId = 4003,
                SearchText = "recht"
            };
            var alertInfo = new Alert { SearchInfo = new AlertSearchInformation { ClickedTagIds = "741,745|742" } };
            var documentIds = new[] { "10001", "10002", "10003" };
            _mockDossierTagNavigationProvider.Setup(x => x.GetTagNavigations(It.IsAny<DossierTagNavigationRequest>(), It.IsAny<List<long>>())).Returns(TagNavigation);

            //Act
            var actual = _target.GetTagNavigation(request, documentIds, alertInfo);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.NavigationItems);
            Assert.AreEqual(2, actual.NavigationItems.Count);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierDocument> DossierDocuments => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 17},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 18},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 19},
            new DossierDocument {DocumentId = "17897224", SortingPriority = 20}
        };

        /// <summary>
        /// Gets the documents having attach notes.
        /// </summary>
        /// <value>
        /// The documents having attach notes.
        /// </value>
        private static ICollection<DossierDocument> DocumentsHavingAttachNotes => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 17},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 18},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 19},
        };

        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <returns>
        /// Returns Search response
        /// </returns>
        private static SearchResponse GetSearchResponse()
        {
            var response = new SearchResponse { Count = 4 };
            response.Documents.AddRange(GetDossierResultDocuments());
            return response;
        }

        /// <summary>
        /// Gets the dossier result documents.
        /// </summary>
        /// <returns>
        /// Returns dossier documents.
        /// </returns>
        private static ICollection<Model.BusinessModel.SearchV2.Document> GetDossierResultDocuments()
        {
            var dossierResultDocuments = new List<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document { Id = "14340721", ResultDocumentType = ResultDocumentType.Default },
                new Model.BusinessModel.SearchV2.Document { Id = "13651982", ResultDocumentType = ResultDocumentType.Default },
                new Model.BusinessModel.SearchV2.Document { Id = "13745137", ResultDocumentType = ResultDocumentType.Default },
                new Model.BusinessModel.SearchV2.Document { Id = "17897224", ResultDocumentType = ResultDocumentType.Default }
            };
            return dossierResultDocuments;
        }

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        private static DossierMetadata DossierData => new DossierMetadata
        {
            Id = 4003,
            Access = "FULL",
            DossierType = DossierType.Dossier,
            Name = "Dossier 1",
            IsPublicDossier = false,
            SharingInfo = "Niet gedeeld"
        };

        /// <summary>
        /// Gets or sets the sub dossier data.
        /// </summary>
        /// <value>
        /// The sub dossier data.
        /// </value>
        private static SubDossierMetadata SubDossierData => new SubDossierMetadata
        {
            Id = 4004,
            SubDossierDocumentId = 7894,
            SubDossierTitle = "Sub Dossier"
        };

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static Alert AlertInformation => new Alert
        {
            AlertId = 7586,
            UserId = 11810,
            Name = "Alert-MVC-DR-WithSubDossier",
            CompanyId = 2,
            DateCreated = new DateTime(2014, 12, 27, 15, 27, 2),
            Email = "user@li.comx",
            SearchType = SearchType.Dossier,
            IsExternalPreSelectionProfileUsed = false,
            FilterQueriesItem = new List<string> { "Jurisdiction_HF:1|010_Nederland|010_Rechtspraak" },
            PastPreSelectionProfileData = string.Empty,
            SearchInfo = new AlertSearchInformation { DossierId = 4003, SubDossierId = 4004, Breadcrumb = "Alle resultaten > Nederland/Rechtspraak", SearchText = "recht", ClickedTagIds = "789,788|787", ExcludedTagIds = "741" },
            CopyTo = string.Empty,
            NoAlertToOwner = false,
            CriteriaModifiedOn = null,
            DateModified = null,
            MarkDeleted = false,
            SiteCode = SubSiteCode.LegalIntelligence,
            Frequency = "D",
            LastSearchDate = new DateTime(2017, 4, 24, 11, 27, 43)
        };

        /// <summary>
        /// Gets or sets the tag navigation.
        /// </summary>
        /// <value>
        /// The tag navigation.
        /// </value>
        private static NavigationGroup TagNavigation => new NavigationGroup
        {
            DisplayText = CustomNavigations.DossierTags,
            Field = CustomNavigations.DossierTags,
            SortingPriority = -1,
            NavigationItems = new List<NavigationItem>
            {
                new NavigationItem
                {
                    DisplayText = "Tag1", Count = 2, SortingPriority = 1, Value = "789"
                },
                new NavigationItem
                {
                    DisplayText = "Tag2", Count = 1, SortingPriority = 2, Value = "790"
                }
            }
        };

        #endregion

    }
}
