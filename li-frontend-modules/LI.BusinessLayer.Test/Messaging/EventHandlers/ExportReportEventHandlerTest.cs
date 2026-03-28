using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.EventHandlers;
using LI.BusinessLayer.Messaging.Models;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Messaging.EventHandlers
{
    /// <summary>
    /// Export report event handler test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ExportReportEventHandlerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IEventHandler _target;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<IProcessor<ExportSearchReportEvent>> _mockExportSearchReportEventProcessor;

        /// <summary>
        /// The mock export classic application usage report event processor
        /// </summary>
        private Mock<IProcessor<ExportClassicApplicationUsageReportEvent>> _mockExportClassicApplicationUsageReportEventProcessor;

        /// <summary>
        /// The mock export classic source usage report event processor
        /// </summary>
        private Mock<IProcessor<ExportClassicSourceUsageReportEvent>> _mockExportClassicSourceUsageReportEventProcessor;

        /// <summary>
        /// The mock export source usage report event processor
        /// </summary>
        private Mock<IProcessor<ExportSourceUsageReportEvent>> _mockExportSourceUsageReportEventProcessor;

        /// <summary>
        /// The mock export bookshop transaction report event processor
        /// </summary>
        private Mock<IProcessor<ExportBookshopTransactionReportEvent>> _mockExportBookshopTransactionReportEventProcessor;

        /// <summary>
        /// The mock export bookshop report event processor
        /// </summary>
        private Mock<IProcessor<ExportBookshopReportEvent>> _mockExportBookshopReportEventProcessor;

        /// <summary>
        /// The mock export product overview report event processor
        /// </summary>
        private Mock<IProcessor<ExportProductOverviewReportEvent>> _mockExportProductOverviewReportEventProcessor;

        /// <summary>
        /// The mock export library book report event processor
        /// </summary>
        private Mock<IProcessor<ExportLibraryBookTotalUsageReportEvent>> _mockExportLibraryBookReportEventProcessor;

        /// <summary>
        /// The mock export users report event processor
        /// </summary>
        private Mock<IProcessor<ExportUsersReportEvent>> _mockExportUsersReportEventProcessor;

        /// <summary>
        /// The mock export NPS report event processor
        /// </summary>
        private Mock<IProcessor<ExportNpsReportEvent>> _mockExportNpsReportEventProcessor;

        /// <summary>
        /// The mock export wolters kluwer collections report event processor
        /// </summary>
        private Mock<IProcessor<ExportWoltersKluwerCollectionsReportEvent>> _mockExportWoltersKluwerCollectionsReportEventProcessor;

        /// <summary>
        /// The mock export automatic complete report event processor
        /// </summary>
        private Mock<IProcessor<ExportAutoCompleteReportEvent>> _mockExportAutoCompleteReportEventProcessor;

        /// <summary>
        /// The mock export library book sales statistics report event processor
        /// </summary>
        private Mock<IProcessor<ExportLibraryBookSalesStatisticsReportEvent>> _mockExportLibraryBookSalesStatisticsReportEventProcessor;

        /// <summary>
        /// The mock export catalog usage report event processor
        /// </summary>
        private Mock<IProcessor<ExportCatalogUsageReportEvent>> _mockExportCatalogUsageReportEventProcessor;

        /// <summary>
        /// The mock library shop purchase report event processor
        /// </summary>
        private Mock<IProcessor<ExportLibraryShopPurchaseReportEvent>> _mockLibraryShopPurchaseReportEventProcessor;

        /// <summary>
        /// The mock bookshop teacher questionnaire report event processor
        /// </summary>
        private Mock<IProcessor<ExportBookshopTeacherQuestionnaireReportEvent>> _mockBookshopTeacherQuestionnaireReportEventProcessor;

        /// <summary>
        /// The mock user satisfaction score report event processor
        /// </summary>
        private Mock<IProcessor<ExportUserSatisfactionScoreReportEvent>> _mockUserSatisfactionScoreReportEventProcessor;

        /// <summary>
        /// The mock source access rights change report event processor
        /// </summary>
        private Mock<IProcessor<ExportSourceAccessRightsChangeReportEvent>> _mockSourceAccessRightsChangeReportEventProcessor;

        /// <summary>
        /// The mock alert overview report event processor
        /// </summary>
        private Mock<IProcessor<ExportAlertOverviewReportEvent>> _mockAlertOverviewReportEventProcessor;

        /// <summary>
        /// The mock dossier overview report event processor
        /// </summary>
        private Mock<IProcessor<ExportDossierOverviewReportEvent>> _mockDossierOverviewReportEventProcessor;

        /// <summary>
        /// The mock user activity metrics report event processor
        /// </summary>
        private Mock<IProcessor<ExportUserActivityMetricsReportEvent>> _mockUserActivityMetricsReportEventProcessor;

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
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockExportNpsReportEventProcessor = new Mock<IProcessor<ExportNpsReportEvent>>();
            _mockExportUsersReportEventProcessor = new Mock<IProcessor<ExportUsersReportEvent>>();
            _mockExportSearchReportEventProcessor = new Mock<IProcessor<ExportSearchReportEvent>>();
            _mockExportClassicApplicationUsageReportEventProcessor = new Mock<IProcessor<ExportClassicApplicationUsageReportEvent>>();
            _mockExportClassicSourceUsageReportEventProcessor = new Mock<IProcessor<ExportClassicSourceUsageReportEvent>>();
            _mockExportSourceUsageReportEventProcessor = new Mock<IProcessor<ExportSourceUsageReportEvent>>();
            _mockExportBookshopTransactionReportEventProcessor = new Mock<IProcessor<ExportBookshopTransactionReportEvent>>();
            _mockExportProductOverviewReportEventProcessor = new Mock<IProcessor<ExportProductOverviewReportEvent>>();
            _mockExportBookshopReportEventProcessor = new Mock<IProcessor<ExportBookshopReportEvent>>();
            _mockExportLibraryBookReportEventProcessor = new Mock<IProcessor<ExportLibraryBookTotalUsageReportEvent>>();
            _mockExportWoltersKluwerCollectionsReportEventProcessor = new Mock<IProcessor<ExportWoltersKluwerCollectionsReportEvent>>();
            _mockExportAutoCompleteReportEventProcessor = new Mock<IProcessor<ExportAutoCompleteReportEvent>>();
            _mockExportLibraryBookSalesStatisticsReportEventProcessor = new Mock<IProcessor<ExportLibraryBookSalesStatisticsReportEvent>>();
            _mockExportCatalogUsageReportEventProcessor = new Mock<IProcessor<ExportCatalogUsageReportEvent>>();
            _mockLibraryShopPurchaseReportEventProcessor = new Mock<IProcessor<ExportLibraryShopPurchaseReportEvent>>();
            _mockBookshopTeacherQuestionnaireReportEventProcessor = new Mock<IProcessor<ExportBookshopTeacherQuestionnaireReportEvent>>();
            _mockUserSatisfactionScoreReportEventProcessor = new Mock<IProcessor<ExportUserSatisfactionScoreReportEvent>>();
            _mockSourceAccessRightsChangeReportEventProcessor = new Mock<IProcessor<ExportSourceAccessRightsChangeReportEvent>>();
            _mockAlertOverviewReportEventProcessor = new Mock<IProcessor<ExportAlertOverviewReportEvent>>();
            _mockDossierOverviewReportEventProcessor = new Mock<IProcessor<ExportDossierOverviewReportEvent>>();
            _mockUserActivityMetricsReportEventProcessor = new Mock<IProcessor<ExportUserActivityMetricsReportEvent>>();
            _target = new ExportReportEventHandler(subSiteCode, _mockExportSearchReportEventProcessor.Object, _mockExportClassicApplicationUsageReportEventProcessor.Object,
                _mockExportClassicSourceUsageReportEventProcessor.Object, _mockExportSourceUsageReportEventProcessor.Object, _mockExportBookshopTransactionReportEventProcessor.Object,
                _mockExportBookshopReportEventProcessor.Object, _mockExportProductOverviewReportEventProcessor.Object, _mockExportLibraryBookReportEventProcessor.Object,
                _mockExportUsersReportEventProcessor.Object, _mockExportNpsReportEventProcessor.Object, _mockExportWoltersKluwerCollectionsReportEventProcessor.Object
                , _mockExportAutoCompleteReportEventProcessor.Object, _mockExportLibraryBookSalesStatisticsReportEventProcessor.Object, _mockExportCatalogUsageReportEventProcessor.Object
                , _mockLibraryShopPurchaseReportEventProcessor.Object, _mockBookshopTeacherQuestionnaireReportEventProcessor.Object, _mockUserSatisfactionScoreReportEventProcessor.Object
                , _mockSourceAccessRightsChangeReportEventProcessor.Object, _mockAlertOverviewReportEventProcessor.Object, _mockDossierOverviewReportEventProcessor.Object, _mockUserActivityMetricsReportEventProcessor.Object)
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
        /// Scenario: Test "Handle" method with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleNullTest()
        {
            //Arrange
            _mockExportSearchReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSearchReportEvent>())).Verifiable();

            //Act
            _target.Handle(null);

            //Assert
            _mockExportSearchReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSearchReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleSearchReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.SearchReport),
                Message = GetExportSearchReportEventMessage()
            };
            _mockExportSearchReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSearchReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportSearchReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSearchReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownSearchReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.SearchReport) + "abc",
                Message = GetExportSearchReportEventMessage()
            };
            _mockExportSearchReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSearchReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportSearchReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSearchReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for classic application usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleClassicApplicationUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.ClassicApplicationUsageReport),
                Message = GetExportClassicApplicationUsageReportEventMessage()
            };
            _mockExportClassicApplicationUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportClassicApplicationUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportClassicApplicationUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportClassicApplicationUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown classic application usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownClassicApplicationUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.ClassicApplicationUsageReport) + "abc",
                Message = GetExportClassicApplicationUsageReportEventMessage()
            };
            _mockExportClassicApplicationUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportClassicApplicationUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportClassicApplicationUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportClassicApplicationUsageReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for classic source usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleClassicSourceUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.ClassicSourceUsageReport),
                Message = GetExportClassicSourceUsageReportEventMessage()
            };
            _mockExportClassicSourceUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportClassicSourceUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportClassicSourceUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportClassicSourceUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown classic source usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownClassicSourceUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.ClassicSourceUsageReport) + "abc",
                Message = GetExportClassicSourceUsageReportEventMessage()
            };
            _mockExportClassicSourceUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportClassicSourceUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportClassicSourceUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportClassicSourceUsageReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for source usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleSourceUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.SourceUsageReport),
                Message = GetExportSourceUsageReportEventMessage()
            };
            _mockExportSourceUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSourceUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportSourceUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSourceUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown source usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownSourceUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.SourceUsageReport) + "abc",
                Message = GetExportSourceUsageReportEventMessage()
            };
            _mockExportSourceUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSourceUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportSourceUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSourceUsageReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for shop transaction report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleShopTransactionReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.BookshopTransactionReport),
                Message = GetExportBookshopTransactionReportEventMessage()
            };
            _mockExportBookshopTransactionReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopTransactionReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportBookshopTransactionReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopTransactionReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Handles the shop teacher questionnaire report test.
        /// </summary>
        [TestMethod]
        public void HandleShopTeacherQuestionnaireReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.BookshopTeacherQuestionnaireReport),
                Message = GetExportBookshopTeacherQuestionnaireReportEventMessage()
            };
            _mockBookshopTeacherQuestionnaireReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopTeacherQuestionnaireReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockBookshopTeacherQuestionnaireReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopTeacherQuestionnaireReportEvent>()), Times.Once);
        }
        /// <summary>
        /// Scenario: Test "Handle" method with unknown shop transaction report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownShopTransactionReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.BookshopTransactionReport) + "abc",
                Message = GetExportBookshopTransactionReportEventMessage()
            };
            _mockExportBookshopTransactionReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopTransactionReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportBookshopTransactionReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopTransactionReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for bookshop report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleBookshopReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.BookshopReport),
                Message = GetExportBookshopReportEventMessage()
            };
            _mockExportBookshopReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportBookshopReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown shop purchase report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownShopPurchaseReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.BookshopReport) + "abc",
                Message = GetExportBookshopReportEventMessage()
            };
            _mockExportBookshopReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportBookshopReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for product overview report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleProductOverviewReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.ProductOverviewReport),
                Message = GetExportProductOverviewReportEventMessage()
            };
            _mockExportProductOverviewReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportProductOverviewReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportProductOverviewReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportProductOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown product overview report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownProductOverviewReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.ProductOverviewReport) + "abc",
                Message = GetExportProductOverviewReportEventMessage()
            };
            _mockExportProductOverviewReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportProductOverviewReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportProductOverviewReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportProductOverviewReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for library book report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleLibraryBookReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.LibraryBookTotalUsageReport),
                Message = GetExportLibraryBookReportEventMessage()
            };
            _mockExportLibraryBookReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportLibraryBookTotalUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportLibraryBookReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportLibraryBookTotalUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown  library book report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownLibraryBookReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.LibraryBookTotalUsageReport) + "abc",
                Message = GetExportLibraryBookReportEventMessage()
            };
            _mockExportLibraryBookReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportLibraryBookTotalUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportLibraryBookReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportLibraryBookTotalUsageReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for library book sales statistics report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleLibraryBookSalesStatisticsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.LibraryBookSalesStatisticsReport),
                Message = GetExportLibraryBookSalesStatisticsReportEventMessage()
            };
            _mockExportLibraryBookSalesStatisticsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportLibraryBookSalesStatisticsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportLibraryBookSalesStatisticsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportLibraryBookSalesStatisticsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown library book sales statistics report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownLibraryBookSalesStatisticsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.LibraryBookSalesStatisticsReport) + "abc",
                Message = GetExportLibraryBookSalesStatisticsReportEventMessage()
            };
            _mockExportLibraryBookSalesStatisticsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportLibraryBookSalesStatisticsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportLibraryBookSalesStatisticsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportLibraryBookSalesStatisticsReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for users report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUsersReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.UsersReport),
                Message = GetExportUsersReportEventMessage()
            };
            _mockExportUsersReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportUsersReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportUsersReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportUsersReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown users report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownUsersReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.UsersReport) + "abc",
                Message = GetExportUsersReportEventMessage()
            };
            _mockExportUsersReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportUsersReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportUsersReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportUsersReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for NPS score report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleNpsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.NpsReport),
                Message = GetExportNpsReportEventMessage()
            };
            _mockExportNpsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportNpsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportNpsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportNpsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown NPS score report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownNpsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.NpsReport) + "abc",
                Message = GetExportNpsReportEventMessage()
            };
            _mockExportNpsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportNpsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportNpsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportNpsReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with wolters kluwer collections report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleWoltersKluwerCollectionsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.WoltersKluwerCollectionsReport),
                Message = GetExportWoltersKluwerCollectionsReportEventMessage()
            };
            _mockExportWoltersKluwerCollectionsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportWoltersKluwerCollectionsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportWoltersKluwerCollectionsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportWoltersKluwerCollectionsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown wolters kluwer collections report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownWoltersKluwerCollectionsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.WoltersKluwerCollectionsReport) + "abc",
                Message = GetExportWoltersKluwerCollectionsReportEventMessage()
            };
            _mockExportWoltersKluwerCollectionsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportWoltersKluwerCollectionsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportWoltersKluwerCollectionsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportWoltersKluwerCollectionsReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for auto complete report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleAutoCompleteReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.AutoCompleteReport),
                Message = GetExportAutoCompleteReportEventMessage()
            };
            _mockExportAutoCompleteReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportAutoCompleteReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportAutoCompleteReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportAutoCompleteReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown auto complete report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownAutoCompleteReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.AutoCompleteReport) + "abc",
                Message = GetExportAutoCompleteReportEventMessage()
            };
            _mockExportAutoCompleteReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportAutoCompleteReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportAutoCompleteReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportAutoCompleteReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for catalog usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleCatalogUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.CatalogUsageReport),
                Message = GetExportCatalogUsageReportEventMessage()
            };
            _mockExportCatalogUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportCatalogUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportCatalogUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportCatalogUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown catalog usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownCatalogUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.CatalogUsageReport) + "abc",
                Message = GetExportCatalogUsageReportEventMessage()
            };
            _mockExportCatalogUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportCatalogUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportCatalogUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportCatalogUsageReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for library shop purchase report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleLibraryShopPurchaseReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.LibraryShopPurchaseReport),
                Message = GetExportLibraryShopPurchaseReportEventMessage()
            };
            _mockLibraryShopPurchaseReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportLibraryShopPurchaseReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockLibraryShopPurchaseReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportLibraryShopPurchaseReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for user satisfaction score report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUserSatisfactionScoreReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.UserSatisfactionScoreReport),
                Message = GetExportUserSatisfactionScoreReportEventMessage()
            };
            _mockUserSatisfactionScoreReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportUserSatisfactionScoreReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockUserSatisfactionScoreReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportUserSatisfactionScoreReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown user satisfaction score report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownUserSatisfactionScoreReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.UserSatisfactionScoreReport) + "abc",
                Message = GetExportUserSatisfactionScoreReportEventMessage()
            };
            _mockUserSatisfactionScoreReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportUserSatisfactionScoreReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockUserSatisfactionScoreReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportUserSatisfactionScoreReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled search report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledSearchReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.SearchReport,
                Message = GetExportSearchReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockExportSearchReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSearchReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportSearchReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSearchReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for source access rights change report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleExportSourceAccessRightsChangeReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.SourceAccessRightsChangeReport),
                Message = GetExportSourceAccessRightsChangeReportEventMessage()
            };
            _mockSourceAccessRightsChangeReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSourceAccessRightsChangeReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockSourceAccessRightsChangeReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSourceAccessRightsChangeReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown source access rights change report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownExportSourceAccessRightsChangeReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.SourceAccessRightsChangeReport) + "abc",
                Message = GetExportSourceAccessRightsChangeReportEventMessage()
            };
            _mockSourceAccessRightsChangeReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSourceAccessRightsChangeReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockSourceAccessRightsChangeReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSourceAccessRightsChangeReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled source usage report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledSourceUsageReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.SourceUsageReport,
                Message = GetExportSourceUsageReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockExportSourceUsageReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportSourceUsageReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportSourceUsageReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportSourceUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for alert overview report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleAlertOverviewReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.AlertOverviewReport),
                Message = GetExportAlertOverviewReportEventMessage()
            };
            _mockAlertOverviewReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportAlertOverviewReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockAlertOverviewReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportAlertOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown alert overview report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownAlertOverviewReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.AlertOverviewReport) + "abc",
                Message = GetExportAlertOverviewReportEventMessage()
            };
            _mockAlertOverviewReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportAlertOverviewReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockAlertOverviewReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportAlertOverviewReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for dossier overview report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleDossierOverviewReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.DossierOverviewReport),
                Message = GetExportDossierOverviewReportEventMessage()
            };
            _mockDossierOverviewReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportDossierOverviewReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockDossierOverviewReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportDossierOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method with unknown dossier overview report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleUnknownDossierOverviewReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.DossierOverviewReport) + "abc",
                Message = GetExportDossierOverviewReportEventMessage()
            };
            _mockDossierOverviewReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportDossierOverviewReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockDossierOverviewReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportDossierOverviewReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled product overview report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledProductOverviewReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.ProductOverviewReport,
                Message = GetExportProductOverviewReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockExportProductOverviewReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportProductOverviewReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportProductOverviewReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportProductOverviewReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled wolters kluwer collections report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledWoltersKluwerCollectionsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.WoltersKluwerCollectionsReport,
                Message = GetExportWoltersKluwerCollectionsReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockExportWoltersKluwerCollectionsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportWoltersKluwerCollectionsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportWoltersKluwerCollectionsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportWoltersKluwerCollectionsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled shop transaction report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledShopTransactionReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.BookshopTransactionReport,
                Message = GetExportBookshopTransactionReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockExportBookshopTransactionReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopTransactionReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportBookshopTransactionReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopTransactionReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled bookshop report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledBookshopReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.BookshopReport,
                Message = GetExportBookshopReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockExportBookshopReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportBookshopReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for user activity metrics report.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void HandleExportUserActivityMetricsReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                RoutingKey = ExportReportRoutingKey.GetKey(ExportReportName.UserActivityMetricsReport),
                Message = GetExportUserActivityMetricsReportEventMessage()
            };
            _mockUserActivityMetricsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportUserActivityMetricsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockUserActivityMetricsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportUserActivityMetricsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled nps score report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledNpsScoreReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.NpsReport,
                Message = GetExportNpsReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "mailto:user1@test.comx", "mailto:user2@test.comx" });
            _mockExportNpsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportNpsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockExportNpsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportNpsReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Handle" method for scheduled nps score report.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HandleScheduledTeacherQuestionnaireReportTest()
        {
            //Arrange
            var request = new ExportReportRequest
            {
                ReportCode = ExportReportName.BookshopTeacherQuestionnaireReport,
                Message = GetExportBookshopReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly
            };
            request.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
            _mockBookshopTeacherQuestionnaireReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportBookshopTeacherQuestionnaireReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockBookshopTeacherQuestionnaireReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportBookshopTeacherQuestionnaireReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Handles the export user activity metrics reportfor scheduled test.
        /// </summary>
        [TestMethod]
        public void HandleExportUserActivityMetricsReportScheduledTest()
        {
           // Arrange
            var request = new ExportReportRequest
            {
                Message = GetExportUserActivityMetricsReportEventMessage(),
                IsScheduledReportRequest = true,
                StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                ScheduleType = ReportScheduleType.Monthly,
                ReportCode = ExportReportName.UserActivityMetricsReport,
            };
            _mockUserActivityMetricsReportEventProcessor.Setup(x => x.Process(It.IsAny<ExportUserActivityMetricsReportEvent>())).Verifiable();

            //Act
            _target.Handle(request);

            //Assert
            _mockUserActivityMetricsReportEventProcessor.Verify(x => x.Process(It.IsAny<ExportUserActivityMetricsReportEvent>()), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the export NPS report event message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetExportNpsReportEventMessage()
        {
            var data = new ExportNpsReportEvent
            {
                StartDate = new DateTime(2023, 1, 1, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 2, 12, 15, 30, 3, DateTimeKind.Unspecified),
                ReportPeriod = ReportPeriod.Month,
                ReportOption = SearchReportGroup.CurrentPeriod,
                UserId = 111,
            };
            data.CompanyIds.Add(1);
            var message = new Message<ExportNpsReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.NpsReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export users report event message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetExportUsersReportEventMessage()
        {
            var data = new ExportUsersReportEvent
            {
                StartDate = new DateTime(2021, 6, 2, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 6, 2, 15, 30, 3, DateTimeKind.Unspecified),
                ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                SubSiteId = null,
                UserId = 111,
            };
            data.CompanyIds.Add(1);
            var message = new Message<ExportUsersReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.UsersReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export search report event message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetExportSearchReportEventMessage()
        {
            var data = new ExportSearchReportEvent
            {
                ReportType = SearchReportType.TotalSearches,
                ApplicationId = 0,
                SubSiteId = 1,
                DisplayLimit = 50,
                StartDate = new DateTime(2021, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                ReportPeriod = "WEEK",
                ReportOption = "CURRENTPERIOD",
                IsApplySearchPerformance = true,
                IsApplyUniqueUser = false,
                UserId = 111
            };
            data.CompanyIds.Add(2);
            var message = new Message<ExportSearchReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.SearchReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export classic application usage report event message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetExportClassicApplicationUsageReportEventMessage()
        {
            var data = new ExportClassicApplicationUsageReportEvent
            {
                ApplicationId = 1,
                DepartmentName = "IT",
                FunctionName = "IT",
                StartDate = new DateTime(2021, 5, 2, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 5, 2, 15, 30, 3, DateTimeKind.Unspecified),
                ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                SubSiteId = null,
                UserId = 111
            };
            data.CompanyIds.Add(-5034);
            data.SearchTypeIds.AddRange(new List<string> { "31", "32", "34" });
            var message = new Message<ExportClassicApplicationUsageReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.SearchReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export classic source usage report event message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetExportClassicSourceUsageReportEventMessage()
        {
            var data = new ExportClassicSourceUsageReportEvent
            {
                ApplicationId = 1,
                DepartmentName = "IT",
                FunctionName = "IT",
                StartDate = new DateTime(2021, 5, 2, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 5, 2, 15, 30, 3, DateTimeKind.Unspecified),
                ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                SubSiteId = null,
                UserId = 111,
                Publisher = "alle uitgevers",
                PublicationTitle = "0",
            };
            data.CompanyIds.Add(-5034);
            var message = new Message<ExportClassicSourceUsageReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.SearchReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export source usage report event message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetExportSourceUsageReportEventMessage()
        {
            var data = new ExportSourceUsageReportEvent
            {
                ApplicationId = 1,
                StartDate = new DateTime(2021, 5, 2, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 5, 2, 15, 30, 3, DateTimeKind.Unspecified),
                ReportPeriod = LI.Core.Solr.Field.AppUsageIndex.Year,
                SubSiteId = null,
                UserId = 111,
                IsApplyUniqueUser = true
            };
            data.CompanyIds.Add(-5034);
            data.Publishers.Add("Kluwer");
            data.PublicationTitles.Add("European Banking Authority");
            var message = new Message<ExportSourceUsageReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.SearchReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export bookshop transaction report event message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetExportBookshopTransactionReportEventMessage()
        {
            var data = new ExportBookshopTransactionReportEvent
            {
                StartDate = new DateTime(2021, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                ExportedBy = 111
            };
            var message = new Message<ExportBookshopTransactionReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.BookshopTransactionReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export bookshop report event message.
        /// </summary>
        /// <returns>
        /// Returns bookshop report event message
        /// </returns>
        private static string GetExportBookshopReportEventMessage()
        {
            var data = new ExportBookshopReportEvent
            {
                StartDate = new DateTime(2021, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                ExportedBy = 111,
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            var message = new Message<ExportBookshopReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.BookshopReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export product overview report event message.
        /// </summary>
        /// <returns>
        /// Returns product overview report message
        /// </returns>
        private static string GetExportProductOverviewReportEventMessage()
        {
            var data = new ExportProductOverviewReportEvent
            {
                ExportedBy = 111,
                AccessType = ProductAccessType.Free,
                PageSize = 50,
                SubSiteId = 1,
                CompanyId = 1
            };
            var message = new Message<ExportProductOverviewReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.ProductOverviewReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export library book report event message.
        /// </summary>
        /// <returns>
        /// Returns library book report event message
        /// </returns>
        private static string GetExportLibraryBookReportEventMessage()
        {
            var data = new ExportLibraryBookTotalUsageReportEvent
            {
                UserId = 1,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            data.CompanyIds.AddRange(new List<int> { 1, 2 });
            data.Publishers.Add("Wolters Kluwer");
            data.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
            var message = new Message<ExportLibraryBookTotalUsageReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.LibraryBookTotalUsageReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export wolters kluwer collections report event message.
        /// </summary>
        /// <returns>
        /// Returns the event message.
        /// </returns>
        private static string GetExportWoltersKluwerCollectionsReportEventMessage()
        {
            var data = new ExportWoltersKluwerCollectionsReportEvent
            {
                SubSiteId = 1,
                PublicationTitleId = 1,
            };
            var message = new Message<ExportWoltersKluwerCollectionsReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.WoltersKluwerCollectionsReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export automatic complete report event message.
        /// </summary>
        /// <returns>
        /// Returns export automatic complete report event message.
        /// </returns>
        private static string GetExportAutoCompleteReportEventMessage()
        {
            var data = new ExportAutoCompleteReportEvent
            {
                StartDate = new DateTime(2023, 1, 1, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 2, 12, 15, 30, 3, DateTimeKind.Unspecified),
                ReportPeriod = ReportPeriod.Month,
                ReportOption = SearchReportGroup.CurrentPeriod,
                UserId = 111,
            };
            data.CompanyIds.Add(1);
            var message = new Message<ExportAutoCompleteReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.AutoCompleteReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export library book sales statistics report event message.
        /// </summary>
        /// <returns>
        /// Returns library book sales statistics report event message
        /// </returns>
        private static string GetExportLibraryBookSalesStatisticsReportEventMessage()
        {
            var data = new ExportLibraryBookSalesStatisticsReportEvent
            {
                UserId = 1,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            data.CompanyIds.AddRange(new List<int> { 1, 2 });
            data.Publishers.Add("Wolters Kluwer");
            data.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
            var message = new Message<ExportLibraryBookSalesStatisticsReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.LibraryBookSalesStatisticsReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export bookshop report event message.
        /// </summary>
        /// <returns>
        /// Returns bookshop report event message
        /// </returns>
        private static string GetExportCatalogUsageReportEventMessage()
        {
            var data = new ExportCatalogUsageReportEvent
            {
                StartDate = new DateTime(2021, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 2, 22, 15, 30, 3, DateTimeKind.Unspecified),
                UserId = 111,
                ReportPeriod = ReportPeriod.Week,
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportType = CatalogUsageReportType.DocumentUsageReport
            };
            var message = new Message<ExportCatalogUsageReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.CatalogUsageReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export library shop purchase report event message.
        /// </summary>
        /// <returns>
        /// Returns export library shop purchase report event message.
        /// </returns>
        private static string GetExportLibraryShopPurchaseReportEventMessage()
        {
            var data = new ExportLibraryShopPurchaseReportEvent
            {
                UserId = 1,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date,
                ReportOption = SearchReportGroup.CurrentPeriod
            };
            data.CompanyIds.AddRange(new List<int> { 1, 2 });
            data.Publishers.Add("Wolters Kluwer");
            data.PublicationTitles.Add("25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019");
            data.OrderTypes.AddRange(new List<string> { DigibiebAddedFromType.Access, DigibiebAddedFromType.Shopping });
            var message = new Message<ExportLibraryShopPurchaseReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.LibraryShopPurchaseReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export bookshop teacher questionnaire report event message.
        /// </summary>
        /// <returns>
        /// Returns export bookshop teacher questionnaire report event message.
        /// </returns>
        private static string GetExportBookshopTeacherQuestionnaireReportEventMessage()
        {
            var data = new ExportBookshopTeacherQuestionnaireReportEvent
            {
                StartDate = new DateTime(2023, 1, 1, 15, 30, 3, DateTimeKind.Unspecified),
                EndDate = new DateTime(2023, 2, 12, 15, 30, 3, DateTimeKind.Unspecified)
            };
            var message = new Message<ExportBookshopTeacherQuestionnaireReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.BookshopTeacherQuestionnaireReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export user satisfaction score report event message.
        /// </summary>
        /// <returns>
        /// Returns user satisfaction score report event message.
        /// </returns>
        private static string GetExportUserSatisfactionScoreReportEventMessage()
        {
            var data = new ExportUserSatisfactionScoreReportEvent
            {
                ReportOption = SearchReportGroup.CurrentPeriod,
                ReportPeriod = ReportPeriod.Week,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            var message = new Message<ExportUserSatisfactionScoreReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.UserSatisfactionScoreReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export source access rights change report event message.
        /// </summary>
        /// <returns>
        /// Returns source access rights change report event message.
        /// </returns>
        private static string GetExportSourceAccessRightsChangeReportEventMessage()
        {
            var data = new ExportSourceAccessRightsChangeReportEvent
            {
                RunId = 123,
                CompanyId = 1,
                ExportedBy = 144,
            };
            var message = new Message<ExportSourceAccessRightsChangeReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.SourceAccessRightsChangeReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export alert overview report event message.
        /// </summary>
        /// <returns>
        /// Returns alert overview report event message.
        /// </returns>
        private static string GetExportAlertOverviewReportEventMessage()
        {
            var data = new ExportAlertOverviewReportEvent
            {
                CompanyId = 1,
                ExportedBy = 144,
            };
            var message = new Message<ExportAlertOverviewReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.AlertOverviewReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export dossier overview report event message.
        /// </summary>
        /// <returns>
        /// Returns dossier overview report event message.
        /// </returns>
        private static string GetExportDossierOverviewReportEventMessage()
        {
            var data = new ExportDossierOverviewReportEvent
            {
                CompanyId = 1,
                ExportedBy = 144,
            };
            var message = new Message<ExportDossierOverviewReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.DossierOverviewReport
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Gets the export user activity metrics report event message.
        /// </summary>
        /// <returns>
        /// Returns user activity metrics report event message
        /// </returns>
        private static string GetExportUserActivityMetricsReportEventMessage()
        {
            var data = new ExportUserActivityMetricsReportEvent
            {
                ReportRequestedBy = 1
            };
            var message = new Message<ExportUserActivityMetricsReportEvent>
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode.LegalIntelligence,
                UiCultureCode = CultureCode.DutchNetherlands,
                Data = data,
                Name = ExportReportName.UserActivityMetricsReport
            };
            return JsonConvert.SerializeObject(message);
        }

        #endregion
    }

}