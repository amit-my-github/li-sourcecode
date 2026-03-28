using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Search.SourceSearch;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.SourceUsage
{
    /// <summary>
    /// Source usage report sender test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SourceUsageReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private SourceUsageReportSender _target;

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

        /// <summary>
        /// The mock source usage report exporter
        /// </summary>
        private Mock<ISourceUsageReportExporter> _mockSourceUsageReportExporter;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The excel generator
        /// </summary>
        private Mock<ISourceUsageReportExcelGenerator> _mockExcelGenerator;

        /// <summary>
        /// The source list provider
        /// </summary>
        private Mock<ISourceListProvider> _mockSourceListProvider;

        /// <summary>
        /// The mock publisher and publication cache
        /// </summary>
        private Mock<IUsageLogPublisherAndPublicationCache> _mockPublisherAndPublicationCache;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockEventProducer = new Mock<IEventProducer>();
            _mockSourceUsageReportExporter = new Mock<ISourceUsageReportExporter>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockExcelGenerator = new Mock<ISourceUsageReportExcelGenerator>();
            _mockSourceListProvider = new Mock<ISourceListProvider>();
            _mockPublisherAndPublicationCache = new Mock<IUsageLogPublisherAndPublicationCache>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new SourceUsageReportSender("LI", _mockMailManager.Object, _mockAppUserRepository.Object,
                _mockEventProducer.Object, _mockSourceUsageReportExporter.Object, _mockCompanyListProvider.Object,
                _mockSourceListProvider.Object, _mockExcelGenerator.Object, _mockPublisherAndPublicationCache.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendSourceUsageReportNullTest()
        {
            //Act
            _target.SendChartData(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSourceUsageReportEvent>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method of send the source usage report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendSourceUsageReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSourceUsageReportEvent>())).Verifiable();

            //Act
            _target.SendChartData(SourceUsageReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportSourceUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestTest()
        {
            //Act
            _target.Send(null);

            //Assert
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(0));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageSourceDataTest()
        {
            //Arrange
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequest);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage report when no data found.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageSourceReportWhenNoDataFoundTest()
        {
            //Arrange
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequest);

            //Assert
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with exist company
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataTestWithExistCompany()
        {
            //Arrange
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithCompanyExist);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageSourceDataWithoutCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithoutCompany);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageSourceDataWithoutMonth()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestMonthsForExport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageSourceDataForWeek()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForWeek);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageSourceDataForMonth()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForMonth);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data without getting publisher titles from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataTWithoutPublisherTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherNullData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data for all publisher without getting publisher titles from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataAllPublisherWithoutPublisherTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherWithNoData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data for all publisher with same display code and publication title from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataAllPublisherWithSameDisplayCodeAndPublicationTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherDataWithSameDisplayCodeAndPublicationTitle).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with access rights and source types.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataWithAllAccessRightsAndSourceTypes()
        {
            //Arrange
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithCompany);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with access rights
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithAllAccessRightsWeekly()
        {
            //Arrange
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithWeekData);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with exist company and sub-site id not zero
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataWithExistCompanyAndSubSiteId()
        {
            //Arrange
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithSubSiteId);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with all companies and publication title
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataWithAllCompaniesAndPublicationTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithPublicationTitle);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with all companies and publication title
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataWithAllCompaniesAndPublicationTitleForWeeklyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithPublicationTitleForWeeklyReport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data where company type
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataTestForCompanyType()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDataWithCompanyType).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithPublicationTitleForWeeklyReport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with all departments
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataTestWithAllDepartments()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllDepartments);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with all departments for weekly report
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataTestWithAllDepartmentsForWeeklyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllDepartmentsForWeeklyReport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data with all departments to get total usage for each title.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataTestWithAllDepartmentsToGetTotalUsageOfEachTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("TestAdmin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllDepartments);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data data when request with account manager.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTotalUsageSourceDataTestWithAccountManagerSelectionTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByAccountManagers(It.IsAny<ICollection<string>>())).Returns(new List<int> { 729 }).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportDataRequestWithAccountManagersSelection);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendUniqueUserSourceDataTest()
        {
            //Arrange
            var request = SourceUsageReportRequest;
            request.IsApplyUniqueUser = true;
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with exist company
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTestWithExistCompany()
        {
            //Arrange
            var request = SourceUsageReportRequestWithCompanyExist;
            request.IsApplyUniqueUser = true;
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendUniqueUserSourceDataWithoutCompanyTest()
        {
            //Arrange
            var request = SourceUsageReportRequestWithoutCompany;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendUniqueUserSourceDataWithoutMonth()
        {
            //Arrange
            var request = SourceUsageReportRequestMonthsForExport;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendUniqueUserSourceDataForWeek()
        {
            //Arrange
            var request = SourceUsageReportRequestForWeek;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendUniqueUserSourceDataForMonth()
        {
            //Arrange
            var request = SourceUsageReportRequestForMonth;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data without getting publisher titles from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTWithoutPublisherTitle()
        {
            //Arrange
            var request = SourceUsageReportRequestPublisher;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherNullData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data for all publisher without getting publisher titles from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataAllPublisherWithoutPublisherTitle()
        {
            //Arrange
            var request = SourceUsageReportRequestWithAllPublisher;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherWithNoData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data for all publisher with same display code and publication title from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataAllPublisherWithSameDisplayCodeAndPublicationTitle()
        {
            //Arrange
            var request = SourceUsageReportRequestWithAllPublisher;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherDataWithSameDisplayCodeAndPublicationTitle).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with access rights and source types
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataWithAllAccessRightsAndSourceTypes()
        {
            //Arrange
            var request = SourceUsageReportRequestWithCompany;
            request.IsApplyUniqueUser = true;
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with access rights
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataWithAllAccessRightsWeekly()
        {
            //Arrange
            var request = SourceUsageReportRequestWithWeekData;
            request.IsApplyUniqueUser = true;
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with exist company and sub-site id not zero
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataWithExistCompanyAndSubSiteId()
        {
            //Arrange
            var request = SourceUsageReportRequestWithSubSiteId;
            request.IsApplyUniqueUser = true;
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with all companies and publication title
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataWithAllCompaniesAndPublicationTitle()
        {
            //Arrange
            var request = SourceUsageReportRequestWithPublicationTitle;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with all companies and publication title
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataWithAllCompaniesAndPublicationTitleForWeeklyReport()
        {
            //Arrange
            var request = SourceUsageReportRequestWithPublicationTitleForWeeklyReport;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data where company type
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTestForCompanyType()
        {
            //Arrange
            var request = SourceUsageReportRequestWithPublicationTitleForWeeklyReport;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDataWithCompanyType).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with all departments
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTestWithAllDepartments()
        {
            //Arrange
            var request = SourceUsageReportRequestWithAllDepartments;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with all departments for weekly report
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTestWithAllDepartmentsForWeeklyReport()
        {
            //Arrange
            var request = SourceUsageReportRequestWithAllDepartmentsForWeeklyReport;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with all departments to get total usage for each title.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTestWithAllDepartmentsToGetTotalUsageOfEachTitle()
        {
            //Arrange
            var request = SourceUsageReportRequestWithAllDepartments;
            request.IsApplyUniqueUser = false;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data data when request with account manager.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTestWithAccountManagerSelectionTest()
        {
            //Arrange
            var request = SourceUsageReportDataRequestWithAccountManagersSelection;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompanyIdsByAccountManagers(It.IsAny<ICollection<string>>())).Returns(new List<int> { 729 }).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending total usage source usage data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTotalUsageSourceDataWithQuarter()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestQuarterlyForExport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataForPublisher(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending unique user source usage data with all departments for weekly report
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendUniqueUserSourceDataTestWithAllDepartmentsForQuarterlyReport()
        {
            //Arrange
            var request = SourceUsageReportRequestWithAllDepartmentsForQuarterlyReport;
            request.IsApplyUniqueUser = true;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(request);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to send the scheduled total usage report.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SendScheduledSourceUsageReportTest()
        {
            //Arrange
            _mockSourceUsageReportExporter.Setup(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(GetScheduledSourceUsageReportRequest);

            //Assert
            _mockSourceUsageReportExporter.Verify(x => x.GetExportDataWithAllDepartments(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<Model.BusinessModel.Reports.SourceUsage.ExportRequest>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Exactly(2));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequest
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("10-06-2021", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                request.Publishers.Add("Wolters Kluwer");
                request.PublicationTitles.Add("Handhaving in de financiële sector - druk: 2 - 2022");
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request with all departments.
        /// </summary>
        /// <value>
        /// The source usage report request with all departments.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithAllDepartments
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-06-2020", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    SubSiteId = 1
                };
                request.CompanyIds.Add(2);
                request.Publishers.Add("All");
                request.PublicationTitles.Add("BGU Berg");
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request demo without company.
        /// </summary>
        /// <value>
        /// The source usage report request demo without company.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithoutCompany => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("10-02-2022", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Month,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request months for export.
        /// </summary>
        /// <value>
        /// The source usage report request months for export.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestMonthsForExport => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("10-02-2019", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Month,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request for week.
        /// </summary>
        /// <value>
        /// The source usage report request for week.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestForWeek => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("10-02-2022", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Week,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request for month.
        /// </summary>
        /// <value>
        /// The source usage report request for month.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestForMonth => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("05-06-2021", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Month,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request publisher.
        /// </summary>
        /// <value>
        /// The source usage report request publisher.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestPublisher => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("05-06-2021", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with all publisher.
        /// </summary>
        /// <value>
        /// The source usage report request with all publisher.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithAllPublisher => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("05-06-2021", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with company.
        /// </summary>
        /// <value>
        /// The source usage report request with company.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithCompany
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-06-2021", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    SubSiteId = 0,
                };
                request.CompanyIds.Add(2);
                request.SourceTypes.Add(SourceType.Book);
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request with week data.
        /// </summary>
        /// <value>
        /// The source usage report request with week data.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithWeekData => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("05-06-2021", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Week,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with company exist.
        /// </summary>
        /// <value>
        /// The source usage report request with company exist.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithCompanyExist
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-06-2020", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    SubSiteId = null
                };
                request.CompanyIds.Add(2);
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request with sub-site identifier.
        /// </summary>
        /// <value>
        /// The source usage report request with sub-site identifier.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithSubSiteId
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-06-2020", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    SubSiteId = null
                };
                request.CompanyIds.Add(2);
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request with publication title.
        /// </summary>
        /// <value>
        /// The source usage report request with publication title.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithPublicationTitle
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-06-2020", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    SubSiteId = 1
                };
                request.Publishers.Add("All");
                request.PublicationTitles.Add("BGU Berg");
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request with all departments for weekly report.
        /// </summary>
        /// <value>
        /// The source usage report request with all departments for weekly report.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithAllDepartmentsForWeeklyReport
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-06-2020", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    SubSiteId = 1
                };
                request.CompanyIds.Add(2);
                request.Publishers.Add("All");
                request.PublicationTitles.Add("BGU Berg");
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report request with publication title for weekly report.
        /// </summary>
        /// <value>
        /// The source usage report request with publication title for weekly report.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithPublicationTitleForWeeklyReport
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("10-03-2020", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    SubSiteId = 1
                };
                request.Publishers.Add("All");
                request.PublicationTitles.Add("BGU Berg");
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report data request with account managers selection.
        /// </summary>
        /// <value>
        /// The source usage report data request with account managers selection.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportDataRequestWithAccountManagersSelection
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("05-04-2022", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Week,
                    SubSiteId = null
                };
                request.AccountManagers.AddRange(new List<string> { "Mr. smit" });
                return request;
            }
        }

        /// <summary>
        /// Gets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        private static SourceUsageReportExportData SourceUsageReportExportData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherData,
            ExportUserData = SourceUsageViewMonthUserExportData,
            ExportViewData = SourceUsageViewMonthExportData,
        };

        /// <summary>
        /// Gets the source usage report export data for publication title.
        /// </summary>
        /// <value>
        /// The source usage report export data for publication title.
        /// </value>
        private static SourceUsageReportExportData SourceUsageReportExportDataForPublicationTitle => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForPublicationTitle,
            ExportUserData = SourceUsageViewWeekExportData,
            ExportViewData = SourceUsageViewWeekExportData,
        };

        /// <summary>
        /// Gets the source usage report export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage report export data for all departments.
        /// </value>
        private static SourceUsageReportExportData SourceUsageReportExportDataForAllDepartments => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForAllDepartments,
            ExportUserData = SourceUsageViewWeekExportData,
            ExportViewData = SourceUsageViewWeekExportData,
        };

        /// <summary>
        /// Gets the solr publisher data.
        /// </summary>
        /// <value>
        /// The solr publisher data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherData
        {
            get
            {
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "Wolters Kluwer±NTB", SourceReportExportData
                    },
                    {
                        "Wolters Kluwer±Publication", SourceReportExportData
                    },
                    {
                        "Wolters Kluwer±Publication111", SourceReportExportData
                    }
                };
                var yearWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "Wolters Kluwer±NTB", SourceReportExportData
                    },
                    {
                        "Wolters Kluwer±Publication", SourceReportExportData
                    },
                    {
                        "Wolters Kluwer±Publication1211", SourceReportExportData
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>{
                    { AppUsageIndex.Year, yearlyData},
                    { string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, separator, AppUsageIndex.UniqueUsers), yearWishUniqueUsers }
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the source report export data.
        /// </summary>
        /// <value>
        /// The source report export data.
        /// </value>
        private static List<SourceReportExportData> SourceReportExportData => new List<SourceReportExportData>
        {
            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
        };

        /// <summary>
        /// Gets the solr publisher data for publication title.
        /// </summary>
        /// <value>
        /// The solr publisher data for publication title.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherDataForPublicationTitle
        {
            get
            {
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "1", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "3", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "4", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        CompanyFilterType.AllCompanies, new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "3", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    }
                };
                var companyIdWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "1", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "3", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "4", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        CompanyFilterType.AllCompanies, new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "3", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>
                {
                    {AppUsageIndex.CompanyId, yearlyData},
                    {string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.CompanyId, separator, AppUsageIndex.UniqueUsers), companyIdWishUniqueUsers}
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the solr publisher data for all departments.
        /// </summary>
        /// <value>
        /// The solr publisher data for all departments.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, Dictionary<string, List<SourceReportExportData>>> SolrPublisherDataForAllDepartments
        {
            get
            {
                var yearlyData = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "IT±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 5, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±Landinrichting"}
                        }
                    },
                    {
                        "-geen-±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "Lab±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "New±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    }
                };
                var departmentWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "IT±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "-geen-±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "Lab±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    },
                    {
                        "New±Wolters Kluwer±NTB", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2021", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"},
                            new SourceReportExportData {Year = "2022", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "Wolters Kluwer±NTB"}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>
                {
                    {AppUsageIndex.Department, yearlyData},
                    {string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Department, separator, AppUsageIndex.UniqueUsers), departmentWishUniqueUsers}
                };
                return solrPublication;
            }
        }

        /// <summary>
        /// Gets the source usage view month export data.
        /// </summary>
        /// <value>
        /// The source usage view month export data.
        /// </value>
        private static ICollection<SourceUsageExportData> SourceUsageViewMonthExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "NTB", Sources = "NTB", OtherSources = "NTB", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "Landinrichting", Sources = "Landinrichting", OtherSources = "Landinrichting", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view week export data.
        /// </summary>
        /// <value>
        /// The source usage view week export data.
        /// </value>
        private static ICollection<SourceUsageExportData> SourceUsageViewWeekExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "Verkeersrecht ANWB", Sources = "Verkeersrecht ANWB", OtherSources = "Verkeersrecht ANWB", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "JWWB", Sources = "JWWB", OtherSources = "JWWB", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "NTB", Sources = "NTB", OtherSources = "NTB", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "Landinrichting", Sources = "Landinrichting", OtherSources = "Landinrichting", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view month user export data.
        /// </summary>
        /// <value>
        /// The source usage view month user export data.
        /// </value>
        private static ICollection<SourceUsageExportData> SourceUsageViewMonthUserExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "NTB", Sources = "NTB", OtherSources = "NTB", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "Wolters Kluwer", Title = "Landinrichting", Sources = "Landinrichting", OtherSources = "Landinrichting", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Totals the search types.
        /// </summary>
        /// <returns>
        /// Returns total search type data.
        /// </returns>
        private static Dictionary<string, string> TotalSearchTypes() => new Dictionary<string, string> { { "test1", "123" }, { "test 2", "1234" } };

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static List<PublicationData> PublisherData => new List<PublicationData>
        {
            new PublicationData{ PublisherName = "Wolters Kluwer",DisplayCode = "_FREE_",PublicationTitle = "Handhaving in de financiële sector - druk: 2 - 2022", SourceType = SourceType.Digibieb, Isbn = "9789013150991"},
            new PublicationData{ PublisherName = "Wolters Kluwer",DisplayCode = "JWB",PublicationTitle = "Uitspraken ondernemingsrecht: met annotaties - druk: 1 - 2007", SourceType = SourceType.Digibieb, Isbn = null },
            new PublicationData{ PublisherName = "Wolters Kluwer",DisplayCode = "NTB",PublicationTitle = "NTB", SourceType = SourceType.Digibieb, Isbn = null },
            new PublicationData{ PublisherName = "Wolters Kluwer",DisplayCode = "Landinrichting",PublicationTitle = "Landinrichting", SourceType = SourceType.Digibieb, Isbn = null }
        };

        /// <summary>
        /// Gets the publisher data with same display code and publication title.
        /// </summary>
        /// <value>
        /// The publisher data with same display code and publication title.
        /// </value>
        private static List<PublicationData> PublisherDataWithSameDisplayCodeAndPublicationTitle => new List<PublicationData>
        {
            new PublicationData{ PublisherName = "Wolters Kluwer",DisplayCode = "A_D",PublicationTitle = "A_D", SourceType = SourceType.Digibieb, Isbn = null }
        };

        /// <summary>
        /// Gets the publisher null data.
        /// </summary>
        /// <value>
        /// The publisher null data.
        /// </value>
        private static List<PublicationData> PublisherNullData => null;

        /// <summary>
        /// Gets the publisher with no data.
        /// </summary>
        /// <value>
        /// The publisher with no data.
        /// </value>
        private static List<PublicationData> PublisherWithNoData => new List<PublicationData>();

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData => new List<CompanyData>
        {
            new CompanyData{ CompanyId = 1,CompanyName = "Test1"},
            new CompanyData{ CompanyId = 2,CompanyName = "Test2"},
            new CompanyData{ CompanyId = 3,CompanyName = "Test3"}
        };

        /// <summary>
        /// Gets the company data with company type.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyDataWithCompanyType => new List<CompanyData>
        {
            new CompanyData{ CompanyId = 1,CompanyName = "Test1", PilotType = PilotType.Customer},
            new CompanyData{ CompanyId = 2,CompanyName = "Test2", CompanyType = "REGULAR"},
            new CompanyData{ CompanyId = 3,CompanyName = "Test3", CompanyType = "GOVERNMENT"},
            new CompanyData{ CompanyId = 4,CompanyName = "Test3", CompanyType = "UNIVERSITY"}
        };

        /// <summary>
        /// Gets the source response.
        /// </summary>
        /// <value>
        /// The source response.
        /// </value>
        private static SourceResponse SourceResponse => new SourceResponse
        {
            Sources = GetSourceItems() as List<SourceItem>
        };

        /// <summary>
        /// Gets the source items.
        /// </summary>
        /// <returns>
        /// The source items.
        /// </returns>
        private static ICollection<SourceItem> GetSourceItems() => new List<SourceItem>
        {
            new SourceItem {PublisherName = "NTB", DisplayCode = "NTB", Id = 1},
            new SourceItem {PublisherName = "Verkeersrecht ANWB", DisplayCode = "Verkeersrecht ANWB", Id = 2},
            new SourceItem {PublisherName = "JWWB", DisplayCode = "JWWB", Id = 3},
            new SourceItem {PublisherName = "Landinrichting", DisplayCode = "Landinrichting", Id = 4}
        };

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the source usage report request quarterly for export.
        /// </summary>
        /// <value>
        /// The source usage report request quarterly for export.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestQuarterlyForExport => new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
        {
            ApplicationId = 1,
            StartDate = Convert.ToDateTime("10-02-2019", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Quarter,
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with all departments for quarterly report.
        /// </summary>
        /// <value>
        /// The source usage report request with all departments for quarterly report.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest SourceUsageReportRequestWithAllDepartmentsForQuarterlyReport
        {
            get
            {
                var request = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime("01-01-2022", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("06-06-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    SubSiteId = 1
                };
                request.CompanyIds.Add(2);
                request.Publishers.Add("All");
                request.PublicationTitles.Add("BGU Berg");
                return request;
            }
        }

        /// <summary>
        /// Gets the get scheduled source usage report request.
        /// </summary>
        /// <value>
        /// The get scheduled source usage report request.
        /// </value>
        private static Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest GetScheduledSourceUsageReportRequest
        {
            get
            {
                var sourceUsageReportRequest = new Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest
                {
                    StartDate = new DateTime(2023, 04, 01),
                    EndDate = new DateTime(2023, 04, 30),
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    IsScheduledReportRequest = true,
                    ScheduleType = ReportScheduleType.Monthly
                };
                sourceUsageReportRequest.Email.AddRange(new List<string> { "user1@test.comx", "user2@test.comx" });
                sourceUsageReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return sourceUsageReportRequest;
            }
        }

        #endregion

    }
}
