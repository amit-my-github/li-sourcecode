using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Logging;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.Search
{
    /// <summary>
    /// Search report sender test class
    /// </summary>
    [TestClass]
    public class SearchReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchReportSender _target;

        /// <summary>
        /// The mock search report export
        /// </summary>
        private Mock<ISearchReportExport> _mockSearchReportExport;

        /// <summary>
        /// The mock search type repository
        /// </summary>
        private Mock<ISearchTypeRepository> _mockSearchTypeRepository;

        /// <summary>
        /// The mock excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            _mockSearchReportExport = new Mock<ISearchReportExport>();
            _mockSearchTypeRepository = new Mock<ISearchTypeRepository>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockEventProducer = new Mock<IEventProducer>();
            _target = new SearchReportSender("LI", _mockSearchReportExport.Object, _mockSearchTypeRepository.Object, _mockExcelGenerator.Object, _mockMailManager.Object, _mockAppUserRepository.Object, _mockEventProducer.Object)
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
        /// Scenario: Test method of send the total search report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTotalSearchReportTest()
        {
            //Arrange
            _mockSearchReportExport.Setup(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportReport).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(GetSearchReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the total search report from web application.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTotalSearchReportWithWebApplicationTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ApplicationId = 1;
            _mockSearchReportExport.Setup(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportReport).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the total search report from web api application.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTotalSearchReportWithWebApiApplicationTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ApplicationId = 3;
            _mockSearchReportExport.Setup(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportReport).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the total search report for previous year.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTotalSearchReportForPreviousYearTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockSearchReportExport.Setup(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportReport).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the total search report with the unique users.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTotalSearchReportWithUniqueUserTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;
            _mockSearchReportExport.Setup(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportReport).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the total search report with the unique users for previous year.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTotalSearchReportWithUniqueUserForPreviousYearTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.IsApplyUniqueUser = true;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockSearchReportExport.Setup(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportReport).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(request);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the total search report when no data found.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTotalSearchReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(GetSearchReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for send frequent search report.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void SendFrequentSearchesReportTest()
        {
            //Arrange
            _mockSearchReportExport.Setup(x => x.GetFrequentSearchesToExport(It.IsAny<SearchReportRequest>())).Returns(FrequentSearchReportData).Verifiable();
            _mockExcelGenerator.Setup(x => x.ExportFrequentSearches(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendFrequentSearchesReport(GetSearchReportRequestForFrequentSearch);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetFrequentSearchesToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.ExportFrequentSearches(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Sends the frequent searches report when no data found test.
        /// Exception: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendFrequentSearchesReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendFrequentSearchesReport(GetSearchReportRequestForFrequentSearch);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetFrequentSearchesToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for send frequent search report with search query.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void SendFrequentSearchesReportWithSearchQueryTest()
        {
            //Arrange
            _mockSearchReportExport.Setup(x => x.GetFrequentSearchesToExport(It.IsAny<SearchReportRequest>())).Returns(FrequentSearchReportDataWithSearchQuery).Verifiable();
            _mockExcelGenerator.Setup(x => x.ExportFrequentSearches(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendFrequentSearchesReport(GetSearchReportRequestForFrequentSearchWithSearchQuery);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetFrequentSearchesToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.ExportFrequentSearches(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }


        /// <summary>
        /// Scenario: Test method for sends the total searches per segment report.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void SendTotalSearchesPerSegmentReportTest()
        {
            //Arrange
            _mockSearchReportExport.Setup(x => x.GetTotalSearchesPerSegmentChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportSearchesPerSegmentData).Verifiable();
            _mockExcelGenerator.Setup(x => x.ExportTotalSearchesPerSegment(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetTotalSearchesPerSegmentChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.ExportTotalSearchesPerSegment(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for send frequent search report with search query.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void SendTotalSearchesPerSegmentReportWithSearchQueryTest()
        {
            //Arrange
            _mockSearchReportExport.Setup(x => x.GetTotalSearchesPerSegmentChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportSearchesPerSegmentDataWithSearchQuery).Verifiable();
            _mockExcelGenerator.Setup(x => x.ExportTotalSearchesPerSegment(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequestWithSearchQuery);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetTotalSearchesPerSegmentChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.ExportTotalSearchesPerSegment(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sends the total searches per segment report when no data found.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void SendTotalSearchesPerSegmentReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchesPerSegmentReport(SearchesPerSegmentReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetTotalSearchesPerSegmentChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.ExportTotalSearchesPerSegment(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for send the search performance report.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void SendSearchPerformanceReportTest()
        {
            //Arrange
            _mockSearchReportExport.Setup(x => x.GetSearchPerformanceReportToExport(It.IsAny<SearchReportRequest>())).Returns(ExportSearchReportData).Verifiable();
            _mockExcelGenerator.Setup(x => x.ExportSearchPerformance(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendSearchPerformanceReport(GetSearchReportRequestForSearchPerformance);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetSearchPerformanceReportToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.ExportSearchPerformance(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sends the search performace report when no data found.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void SendSearchPerformanceReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendSearchPerformanceReport(GetSearchReportRequestForSearchPerformance);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the search report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendSearchReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSearchReportEvent>())).Verifiable();

            //Act
            _target.SendSearchReport(GetSearchReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSearchReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendSearchReportNullTest()
        {
            //Act
            _target.SendSearchReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSearchReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to send the scheduled total search report.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledTotalSearchReportTest()
        {
            //Arrange
            _mockSearchReportExport.Setup(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>())).Returns(ExportReport).Verifiable();
            _mockSearchTypeRepository.Setup(x => x.GetSearchTypes(It.IsAny<List<decimal>>())).Returns(SearchTypesData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTotalSearchReport(GetScheduledSearchReportRequest);

            //Assert
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.AreEqual(Core.Common.Constants.Template.NewReportExportEmail, _mockMailManager.Object.TemplateKey);
            _mockSearchReportExport.Verify(x => x.GetChartDataToExport(It.IsAny<SearchReportRequest>()), Times.Once);
            _mockSearchTypeRepository.Verify(x => x.GetSearchTypes(It.IsAny<List<decimal>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<SearchReportRequest>(), It.IsAny<ExportReport>(), It.IsAny<List<Data.Entity.SearchType>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes
        {
            get
            {
                const string someScenario = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(someScenario);
            }
        }

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static List<Data.Entity.SearchType> SearchTypesData
        {
            get
            {
                return new List<Data.Entity.SearchType>
                {
                    new Data.Entity.SearchType{SearchTypeID = 1,Name = "Eenvoudig zoeken"},
                    new Data.Entity.SearchType{SearchTypeID = 2,Name = "Uitgebreid zoeken"},
                    new Data.Entity.SearchType{SearchTypeID = 3,Name = "Aanpassen zoektekst op resultatenpagina"},
                    new Data.Entity.SearchType{SearchTypeID = 4,Name = "SRU / XML-interface zoeken"}
                };
            }
        }

        /// <summary>
        /// Gets the export report.
        /// </summary>
        /// <value>
        /// The export report.
        /// </value>
        private static ExportReport ExportReport
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportData.AddRange(ExportReportData);
                exportReport.ExportPreviousYearData.AddRange(ExportPreviousYearReportData);
                exportReport.ExportUniqueUserReportData.AddRange(ExportUniqueUserData);
                exportReport.ExportPreviousYearUniqueUserReportData.AddRange(ExportPreviousYearUniqueUserData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the get search report request.
        /// </summary>
        /// <value>
        /// The get search report request.
        /// </value>
        private static SearchReportRequest GetSearchReportRequest
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2021, 02, 23, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2022, 01, 24, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <value>
        /// The export report data.
        /// </value>
        private static ICollection<ExportData> ExportReportData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 1, SearchesTotal = 10 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 2, SearchesTotal = 20 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 3, SearchesTotal = 30 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export previous year report data.
        /// </summary>
        /// <value>
        /// The export previous year report data.
        /// </value>
        private static ICollection<ExportData> ExportPreviousYearReportData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 1, SearchesTotal = 10 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 2, SearchesTotal = 20 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 3, SearchesTotal = 30 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 4, SearchesTotal = 40 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export unique user data.
        /// </summary>
        /// <value>
        /// The export unique user data.
        /// </value>
        private static ICollection<ExportData> ExportUniqueUserData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 1, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 2, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 3, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 4, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export previous year unique user data.
        /// </summary>
        /// <value>
        /// The export previous year unique user data.
        /// </value>
        private static ICollection<ExportData> ExportPreviousYearUniqueUserData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, SearchTypeId = 1, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 2, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 3, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 4, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static Dictionary<string, int> TotalSearchTypes => new Dictionary<string, int>
        {
            {"Test1",1},
            {"Test" , 9},
            {"Test 3" , 10}
        };

        /// <summary>
        /// Gets the search report request for frequent search.
        /// </summary>
        /// <returns>
        /// The search report request for frequent search.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForFrequentSearch
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 03, 23, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2020, 04, 24, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    DisplayLimit = 20
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the get search report request for search performance.
        /// </summary>
        /// <value>
        /// The get search report request for search performance.
        /// </value>
        private static SearchReportRequest GetSearchReportRequestForSearchPerformance
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2021, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    IsApplySearchPerformance = true
                };
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the searches per segment report request.
        /// </summary>
        /// <value>
        /// The searches per segment report request.
        /// </value>
        public static SearchReportRequest SearchesPerSegmentReportRequest => new SearchReportRequest
        {
            StartDate = new DateTime(2020, 03, 23, 0, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 04, 24, 0, 0, 0, 0, DateTimeKind.Unspecified)
        };


        /// <summary>
        /// Gets the searches per segment report request with search query.
        /// </summary>
        /// <value>
        /// The searches per segment report request with search query.
        /// </value>
        public static SearchReportRequest SearchesPerSegmentReportRequestWithSearchQuery => new SearchReportRequest
        {
            StartDate = new DateTime(2019, 10, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2020, 05, 21, 0, 0, 0, 0, DateTimeKind.Unspecified),
            SearchQuery = "SearchText_Search:*recht*"
        };

        /// <summary>
        /// Gets the frequent search report data.
        /// </summary>
        /// <value>
        /// The frequent search report data.
        /// </value>
        private static ExportReport FrequentSearchReportData
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.SearchData.AddRange(FrequentSearchChartData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data.
        /// </summary>
        /// <value>
        /// The frequent search chart data.
        /// </value>
        private static List<SearchData> FrequentSearchChartData => new List<SearchData>
        {
            new SearchData { SearchText = " artikel", Count= 1 },
            new SearchData { SearchText = " boek 1", Count= 1 },
            new SearchData { SearchText = " bw 6=162", Count= 1 },
            new SearchData { SearchText = " lokale bekendmakingen - oldebroek - 11-7-2019", Count= 1 },
            new SearchData { SearchText = " sf alert 14 oct", Count= 1 },
            new SearchData { SearchText = " software rechten", Count= 2 },
            new SearchData { SearchText = " test entry for", Count= 1 },
            new SearchData { SearchText = "\"recht auto\"", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\"", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\" gdgd", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\"gdgd", Count= 1 },
            new SearchData { SearchText = "<script>alert(1);</script>", Count= 1 },
            new SearchData { SearchText = "'", Count= 1 },
            new SearchData { SearchText = "*", Count= 2718 },
            new SearchData { SearchText = "*=*", Count= 7 },
            new SearchData { SearchText = "*sasafsaf", Count= 2 },
            new SearchData { SearchText = "+", Count= 1 },
            new SearchData { SearchText = "+(aa*)", Count= 8 },
            new SearchData { SearchText = "+(recht) -(auto)", Count= 1 },
            new SearchData { SearchText = "+(recht) -(van)", Count= 5 }
        };

        /// <summary>
        /// Gets the search report request for frequent search with search query.
        /// </summary>
        /// <returns>
        /// The search report request for frequent search with search query.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForFrequentSearchWithSearchQuery
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 03, 23, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2020, 04, 24, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    DisplayLimit = 20,
                    SearchQuery = "SearchText_Search:*onrecht*"
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the frequent search report data with search query.
        /// </summary>
        /// <value>
        /// The frequent search report data with search query.
        /// </value>
        private static ExportReport FrequentSearchReportDataWithSearchQuery
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.SearchData.AddRange(FrequentSearchChartDataWithSearchQuery);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data with search query.
        /// </summary>
        /// <value>
        /// The frequent search chart data with search query.
        /// </value>
        private static List<SearchData> FrequentSearchChartDataWithSearchQuery => new List<SearchData>
        {
            new SearchData { SearchText = "Onrechtmatige daad", Count = 25 },
            new SearchData { SearchText = "onrechtmatige daad", Count = 9 },
            new SearchData { SearchText = "Actie uit onrechtmatige daad", Count = 3 },
            new SearchData { SearchText = "onrechtm", Count = 3 },
            new SearchData { SearchText = "Onrechtmatige daad - druk= 8 - 2019", Count = 2 },
            new SearchData { SearchText = "Onrechtmatige daad van gemeente-arrest", Count = 1 },
            new SearchData { SearchText = "Wet conflictenrecht onrechtmatige daad", Count = 1 },
            new SearchData { SearchText = "onrechtmatigheid", Count = 1 }
        };

        /// <summary>
        /// Gets the searches per segment data.
        /// </summary>
        /// <value>
        /// The searches per segment data.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the export searches per segment data.
        /// </summary>
        /// <value>
        /// The export searches per segment data.
        /// </value>
        private static ExportReport ExportSearchesPerSegmentData
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportSegmentChartData.AddRange(SearchesPerSegmentData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the export searches per segment data with search query.
        /// </summary>
        /// <value>
        /// The export searches per segment data with search query.
        /// </value>
        private static ExportReport ExportSearchesPerSegmentDataWithSearchQuery
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportSegmentChartData.AddRange(SearchesPerSegmentDataWithSearchQuery);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the searches per segment data with search query.
        /// </summary>
        /// <value>
        /// The searches per segment data with search query.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentDataWithSearchQuery => new List<SegmentChartData>
        {
            new SegmentChartData { Count= 0, Key= "0.0", Name= "CustomerSegmentUnit", ParentKey= "" },
            new SegmentChartData { Count= 379, Key= "leg", Name= "Legal", ParentKey= "0.0" },
            new SegmentChartData { Count= 2, Key= "lawsmall", Name= "Law Small", ParentKey= "leg" },
            new SegmentChartData { Count= 377, Key= "reprorights", Name= "Reprorights", ParentKey= "leg" }
        };

        /// <summary>
        /// Gets the frequent search report data.
        /// </summary>
        /// <value>
        /// The frequent search report data.
        /// </value>
        private static ExportReport ExportSearchReportData
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportChartData.AddRange(ChartData);
                exportReport.PreviousYearExportChartData.AddRange(PreviousYearChartData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static List<ChartData> ChartData => new List<ChartData>
        {
            new ChartData {Name = "2020-3", Count = 10},
            new ChartData {Name = "2020-4", Count = 10},
            new ChartData {Name = "2020-5", Count = 10},
            new ChartData {Name = "2020-6", Count = 10}
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static List<ChartData> PreviousYearChartData => new List<ChartData>
        {
            new ChartData {Name = "2019-3", Count = 10},
            new ChartData {Name = "2019-4", Count = 10},
            new ChartData {Name = "2019-5", Count = 10},
            new ChartData {Name = "2019-6", Count = 10}
        };

        /// <summary>
        /// Gets the get scheduled search report request.
        /// </summary>
        /// <value>
        /// The get scheduled search report request.
        /// </value>
        private static SearchReportRequest GetScheduledSearchReportRequest
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2023, 04, 01, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    EndDate = new DateTime(2023, 04, 30, 0, 0, 0, 0, DateTimeKind.Unspecified),
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    IsScheduledReportRequest = true,
                    ScheduleType = ReportScheduleType.Monthly
                };
                searchReportRequest.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        #endregion
    }
}
