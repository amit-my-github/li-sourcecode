using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.SourceUsage;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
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
    /// Source usage report export test.
    /// </summary>
    [TestClass]
    public class SourceUsageReportExportTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private SourceUsageReportExport _target;

        /// <summary>
        /// The export
        /// </summary>
        private Mock<IExport> _mockExport;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

        /// <summary>
        /// The source list provider
        /// </summary>
        private Mock<ISourceListProvider> _mockSourceListProvider;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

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
            _mockExport = new Mock<IExport>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _mockSourceListProvider = new Mock<ISourceListProvider>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockEventProducer = new Mock<IEventProducer>();
            _mockPublisherAndPublicationCache = new Mock<IUsageLogPublisherAndPublicationCache>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _target = new SourceUsageReportExport("LI", _mockExport.Object, _mockCompanyListProvider.Object, _mockExcelGenerator.Object, _mockSourceListProvider.Object, _mockPublisherRepository.Object, _mockMailManager.Object, _mockAppUserRepository.Object, _mockEventProducer.Object, _mockPublisherAndPublicationCache.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test method for sending source usage data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendSourceDataTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetGovernmentCompanies()).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequest);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetGovernmentCompanies(), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendSourceDataWithoutCompanyTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportMonthlyData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithoutCompany);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendSourceDataWithoutMonth()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportMonthlyData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestMonthsForExport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendSourceDataForWeek()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForWeek);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data without pass company Id
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendSourceDataForMonth()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportMonthlyData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForMonth);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data without getting publisher titles from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTWithoutPublisherTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherNullData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data for all publisher without getting publisher titles from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataAllPublisherWithoutPublisherTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherWithNoData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data for all publisher with same display code and publication title from solr
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataAllPublisherWithSameDisplayCodeAndPublicationTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherDataWithSameDisplayCodeAndPublicationTitle).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with access rights
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithAllAccessRights()
        {
            //Arrange
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithCompany);

            //Assert
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with access rights
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithAllAccessRightsWeekly()
        {
            //Arrange
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithWeekData);

            //Assert
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source usage data with exist company
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTestWithExistCompany()
        {
            //Arrange
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithCompanyExist);

            //Assert
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source usage data with exist company and sub-site id not zero
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithExistCompanyAndSubSiteId()
        {
            //Arrange
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithSubSiteId);

            //Assert
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting publisher drill down data
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetPublisherDrilldownNullTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyNullData).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test send report with valid publisher test
        /// Expectation: Result should not be null and export data should be of requested publisher
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithValidPublisherTest()
        {
            //Arrange 
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyData).Callback((ExportRequest request) => { actualPublisher = request.SourceUsageReportRequest.Publisher; }).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "pub2" }).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherRepository.Verify(x => x.GetPublisherByCompanyId(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test send report with invalid publisher test
        /// Expectation: Result should not be null and send data should be of actual publisher
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithInvalidPublisherTest()
        {
            //Arrange 
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyData).Callback((ExportRequest request) => { actualPublisher = request.SourceUsageReportRequest.Publisher; }).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "pub3" }).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherRepository.Verify(x => x.GetPublisherByCompanyId(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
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
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Never);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Never);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with all companies and publication title
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithAllCompaniesAndPublicationTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithPublicationTitle);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with all companies and publication title
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithAllCompaniesAndPublicationTitleForWeeklyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithPublicationTitleForWeeklyReport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data where company type
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTestForCompanyType()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDataWithCompanyType).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithPublicationTitleForWeeklyReport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with all departments
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTestWithAllDepartments()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllDepartments);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockExport.Verify(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with all departments for weekly report
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTestWithAllDepartmentsForWeeklyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllDepartmentsForWeeklyReport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with all departments to get total usage for each title.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTestWithAllDepartmentsToGetTotalUsageOfEachTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("LI company");

            //Act
            _target.Send(SourceUsageReportRequestWithAllDepartments);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockExport.Verify(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with year in valid publisher login.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportWithYearValidPublisherTest()
        {
            //Arrange 
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyData).Callback((ExportRequest request) => { actualPublisher = request.SourceUsageReportRequest.Publisher; });
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse);
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData);
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "pub2" });
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestForPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockPublisherRepository.Verify(x => x.GetPublisherByCompanyId(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendSourceUsageReportNullTest()
        {
            //Act
            _target.SendSourceUsageReport(null);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportClassicSourceUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the source usage report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendApplicationUsageReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportClassicSourceUsageReportEvent>())).Verifiable();

            //Act
            _target.SendSourceUsageReport(SourceUsageReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportClassicSourceUsageReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data test for publication title for quarterly report.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTestForPublicationTitleForQuarterlyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDataWithCompanyType).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportQuarterlyDataForPublicationTitle).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithPublicationTitleForQuarterlyReport);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(2));
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with all departments for quarterly report
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataTestWithAllDepartmentsForQuarterlyReport()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportQuarterlyDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportQuarterlyRequestWithAllDepartments);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending quarterly source data with all departments to get total usage for each title.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendQuarterlySourceDataTestWithAllDepartmentsToGetTotalUsageOfEachTitle()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData).Verifiable();
            _mockExport.Setup(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportQuarterlyDataForAllDepartments).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportQuarterlyRequestWithAllDepartments);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Exactly(1));
            _mockExport.Verify(x => x.GetExportDataForPublisherWithAllDepartments(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending source data with quarterly in valid publisher login.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportWithQuarterlyValidPublisherTest()
        {
            //Arrange 
            var actualPublisher = string.Empty;
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportQuarterlyData).Callback((ExportRequest request) => { actualPublisher = request.SourceUsageReportRequest.Publisher; });
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes);
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse);
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData);
            _mockPublisherRepository.Setup(x => x.GetPublisherByCompanyId(It.IsAny<int>())).Returns(new PublisherDTO { Name = "pub2" });
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx");
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(ExportQuarterSourceUsageReportRequestForPublisher);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockSourceListProvider.Verify(x => x.GetSources(It.IsAny<SourceRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockPublisherRepository.Verify(x => x.GetPublisherByCompanyId(It.IsAny<int>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending the source data with company and source types.
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendSourceDataWithCompanyAndSourceTypes()
        {
            //Arrange
            _mockExport.Setup(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>())).Returns(SourceUsageReportExportYearlyData).Verifiable();
            _mockSourceListProvider.Setup(x => x.GetSources(It.IsAny<SourceRequest>())).Returns(SourceResponse).Verifiable();
            _mockPublisherAndPublicationCache.Setup(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>())).Returns(PublisherData).Verifiable();
            _mockExcelGenerator.Setup(x => x.Export(It.IsAny<ExportRequest>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("test company");

            //Act
            _target.Send(SourceUsageReportRequestWithCompanyAndSourceTypes);

            //Assert
            _mockExport.Verify(x => x.GetExportDataForPublisher(It.IsAny<ExportRequest>()), Times.Once);
            _mockPublisherAndPublicationCache.Verify(x => x.GetPublisherWithTitleCache(It.IsAny<ICollection<string>>()), Times.Once);
            _mockExcelGenerator.Verify(x => x.Export(It.IsAny<ExportRequest>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData => new List<CompanyData>
        {
            new CompanyData{CompanyId = 1,CompanyName = "Test1"},
            new CompanyData{CompanyId = 2,CompanyName = "Test2"},
            new CompanyData{CompanyId = 3,CompanyName = "Test3"}
        };

        /// <summary>
        /// Gets the company data with company type.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyDataWithCompanyType => new List<CompanyData>
        {
            new CompanyData{CompanyId = 1,CompanyName = "Test1", PilotType = PilotType.Customer},
            new CompanyData{CompanyId = 2,CompanyName = "Test2", CompanyType = "REGULAR"},
            new CompanyData{CompanyId = 3,CompanyName = "Test3", CompanyType = "GOVERNMENT"},
            new CompanyData{CompanyId = 4,CompanyName = "Test3", CompanyType = "UNIVERSITY"}
        };

        /// <summary>
        /// Gets the source response.
        /// </summary>
        /// <value>
        /// The source response.
        /// </value>
        public static SourceResponse SourceResponse => new SourceResponse
        {
            Sources = SourceItems as List<SourceItem>
        };

        /// <summary>
        /// Gets the company null data.
        /// </summary>
        /// <value>
        /// The company null data.
        /// </value>
        private static ICollection<CompanyData> CompanyNullData => null;

        /// <summary>
        /// Gets the source items.
        /// </summary>
        /// <value>
        /// The source items.
        /// </value>
        public static ICollection<SourceItem> SourceItems => new List<SourceItem>
        {
            new SourceItem{PublisherName = "abc",DisplayCode = "Publication2",Id = 1},
                new SourceItem{PublisherName = "abc1",DisplayCode = "Publication",Id = 2},
                    new SourceItem{PublisherName = "abc2",DisplayCode = "A_D",Id = 3},
                        new SourceItem{PublisherName = "new14",DisplayCode = "new3",Title = "new3",Id = 4}
        };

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
        /// Gets the get source usage report request.
        /// </summary>
        /// <value>
        /// The get source usage report request.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequest => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { -5034 },
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request demo without company.
        /// </summary>
        /// <value>
        /// The source usage report request demo without company.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithoutCompany => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2015", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Month,
            LoggedInUserCompanyId = 2,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request months for export.
        /// </summary>
        /// <value>
        /// The source usage report request months for export.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestMonthsForExport => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2018", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Month,
            LoggedInUserCompanyId = 2,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request for week.
        /// </summary>
        /// <value>
        /// The source usage report request for week.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestForWeek => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2015", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 2,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request for month.
        /// </summary>
        /// <value>
        /// The source usage report request for month.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestForMonth => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2016", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Month,
            LoggedInUserCompanyId = 2,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request publisher.
        /// </summary>
        /// <value>
        /// The source usage report request publisher.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestPublisher => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2016", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 2,
            Publisher = "abh",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with all publisher.
        /// </summary>
        /// <value>
        /// The source usage report request with all publisher.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithAllPublisher => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2016", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 2,
            Publisher = "0",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with company.
        /// </summary>
        /// <value>
        /// The source usage report request with company.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithCompany => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2016", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 2,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 0,
            IsCompanyAdmin = true
        };

        /// <summary>
        /// Gets the source usage report request with week data.
        /// </summary>
        /// <value>
        /// The source usage report request with week data.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithWeekData => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2015", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Week,
            LoggedInUserCompanyId = 2,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with company exist.
        /// </summary>
        /// <value>
        /// The source usage report request with company exist.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithCompanyExist => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Week,
            LoggedInUserCompanyId = 5,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = null
        };

        /// <summary>
        /// Gets the source usage report request with sub-site identifier.
        /// </summary>
        /// <value>
        /// The source usage report request with sub-site identifier.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithSubSiteId => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 5,
            Publisher = "alle uitgevers",
            PublicationTitle = "0",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with publication title.
        /// </summary>
        /// <value>
        /// The source usage report request with publication title.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithPublicationTitle => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 5,
            Publisher = "All",
            PublicationTitle = "BGU Berg",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with all departments.
        /// </summary>
        /// <value>
        /// The source usage report request with all departments.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithAllDepartments => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "all",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 5,
            Publisher = "All",
            PublicationTitle = "BGU Beerg",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with all departments for weekly report.
        /// </summary>
        /// <value>
        /// The source usage report request with all departments for weekly report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithAllDepartmentsForWeeklyReport => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "all",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Week,
            LoggedInUserCompanyId = 5,
            Publisher = "All",
            PublicationTitle = "BGU Beerg",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with publication title for weekly report.
        /// </summary>
        /// <value>
        /// The source usage report request with publication title for weekly report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithPublicationTitleForWeeklyReport => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Week,
            LoggedInUserCompanyId = 5,
            Publisher = "All",
            PublicationTitle = "BGU Berg",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request for publisher.
        /// </summary>
        /// <value>
        /// The source usage report request for publisher.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestForPublisher => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2015", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2017", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Year,
            LoggedInUserCompanyId = 5,
            Publisher = "kluwer",
            PublicationTitle = "0",
            SubSiteId = 1,
            IsPublisher = true
        };

        /// <summary>
        /// Gets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherData,
            ExportUserData = SourceUsageViewWeekUserExportData,
            ExportViewData = SourceUsageViewWeekExportData
        };

        /// <summary>
        /// Gets the source usage report export monthly data.
        /// </summary>
        /// <value>
        /// The source usage report export monthly data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportMonthlyData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherData,
            ExportUserData = SourceUsageViewMonthUserExportData,
            ExportViewData = SourceUsageViewMonthExportData
        };

        /// <summary>
        /// Gets the source usage report export quarterly data.
        /// </summary>
        /// <value>
        /// The source usage report export quarterly data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportQuarterlyData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherData,
            ExportUserData = SourceUsageViewQuarterUserExportData,
            ExportViewData = SourceUsageViewQuarterExportData
        };

        /// <summary>
        /// Gets the source usage report export yearly data.
        /// </summary>
        /// <value>
        /// The source usage report export yearly data.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportYearlyData => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherData,
            ExportUserData = SourceUsageViewYearUserExportData,
            ExportViewData = SourceUsageViewYearExportData
        };

        /// <summary>
        /// Gets the source usage report export data for publication title.
        /// </summary>
        /// <value>
        /// The source usage report export data for publication title.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportDataForPublicationTitle => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForPublicationTitle,
            ExportUserData = SourceUsageViewWeekExportData,
            ExportViewData = SourceUsageViewWeekExportData
        };

        /// <summary>
        /// Gets the source usage report export data for all departments.
        /// </summary>
        /// <value>
        /// The source usage report export data for all departments.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportDataForAllDepartments => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForAllDepartments,
            ExportUserData = SourceUsageViewWeekExportData,
            ExportViewData = SourceUsageViewWeekExportData
        };

        /// <summary>
        /// Gets the source usage report export yearly data for all departments.
        /// </summary>
        /// <value>
        /// The source usage report export yearly data for all departments.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportYearlyDataForAllDepartments => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForAllDepartments,
            ExportUserData = SourceUsageViewYearUserExportData,
            ExportViewData = SourceUsageViewYearExportData
        };

        /// <summary>
        /// Gets the source usage report export quarterly data for publication title.
        /// </summary>
        /// <value>
        /// The source usage report export quarterly data for publication title.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportQuarterlyDataForPublicationTitle => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForPublicationTitle,
            ExportUserData = SourceUsageViewQuarterUserExportData,
            ExportViewData = SourceUsageViewQuarterExportData
        };

        /// <summary>
        /// Gets the source usage report export quarterly data for all departments.
        /// </summary>
        /// <value>
        /// The source usage report export quarterly data for all departments.
        /// </value>
        public static SourceUsageReportExportData SourceUsageReportExportQuarterlyDataForAllDepartments => new SourceUsageReportExportData
        {
            SourceUsageExportData = SolrPublisherDataForAllDepartments,
            ExportUserData = SourceUsageViewQuarterUserExportData,
            ExportViewData = SourceUsageViewQuarterExportData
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
                        "publisher1±Publication2", SourceReportExportData
                    },
                    {
                        "publisher2±Publication", SourceReportExportData
                    },
                    {
                        "publisher24±Publication111", SourceReportExportData
                    }
                };
                var yearWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "publisher1±Publication2", SourceReportExportData
                    },
                    {
                        "publisher2±Publication", SourceReportExportData
                    },
                    {
                        "publisher54±Publication1211", SourceReportExportData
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
            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1},
            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1}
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
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "3", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "4", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        CompanyFilterType.AllCompanies, new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2015", Period = "3", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    }
                };
                var companyIdWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "1", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "3", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "4", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        CompanyFilterType.AllCompanies, new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2015", Period = "3", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    }
                };
                const string separator = ",";
                var solrPublication = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>
                {
                    { AppUsageIndex.CompanyId, yearlyData},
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
                        "IT±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 5, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication3"}
                        }
                    },
                    {
                        "-geen-±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "Lab±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "New±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    }
                };
                var departmentWishUniqueUsers = new Dictionary<string, List<SourceReportExportData>>
                {
                    {
                        "IT±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "-geen-±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "Lab±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
                        }
                    },
                    {
                        "New±publisher1±Publication2", new List<SourceReportExportData>
                        {
                            new SourceReportExportData {Year = "2015", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"},
                            new SourceReportExportData {Year = "2016", Period = "1", TotalViewCount = 10, UniqueUserViewCount = 1, PublisherAndPublicationTitle = "publisher1±Publication2"}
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
        public static ICollection<SourceUsageExportData> SourceUsageViewMonthExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "Publication223", OtherSources = "Publication223", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view year export data.
        /// </summary>
        /// <value>
        /// The source usage view year export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewYearExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view year user export data.
        /// </summary>
        /// <value>
        /// The source usage view year user export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewYearUserExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view week export data.
        /// </summary>
        /// <value>
        /// The source usage view week export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "Publication4", OtherSources = "Publication4", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new13", Title = "new1", Sources = "newab", OtherSources = "newab", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new14", Title = "new3", Sources = "new3", OtherSources = "new3", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view month user export data.
        /// </summary>
        /// <value>
        /// The source usage view month user export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewMonthUserExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view month export data.
        /// </summary>
        /// <value>
        /// The source usage view month export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewQuarterExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "Publication223", OtherSources = "Publication223", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" }
        };

        /// <summary>
        /// Gets the source usage view quarter user export data.
        /// </summary>
        /// <value>
        /// The source usage view quarter user export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewQuarterUserExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek" },
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek"}
        };

        /// <summary>
        /// Gets the source usage view week user export data.
        /// </summary>
        /// <value>
        /// The source usage view week user export data.
        /// </value>
        public static ICollection<SourceUsageExportData> SourceUsageViewWeekUserExportData => new List<SourceUsageExportData>
        {
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "Publication4", OtherSources = "Publication4", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek"},
            new SourceUsageExportData {Publisher = "new1", Title = "new1", Sources = "ab", OtherSources = "ab1", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek"},
            new SourceUsageExportData {Publisher = "new13", Title = "new1", Sources = "newab", OtherSources = "newab", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek"},
            new SourceUsageExportData {Publisher = "new14", Title = "new1", Sources = "ab23", OtherSources = "ab23", TotalSearchTypes = TotalSearchTypes(), SourceType ="Boek"}
        };

        /// <summary>
        /// Totals the search types.
        /// </summary>
        /// <returns>
        /// Returns total search type data.
        /// </returns>
        private static Dictionary<string, string> TotalSearchTypes()
        {
            var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"test1", "123"},
                        {"test 2", "1234"}
                    };
            return globalPlaceholders;
        }

        /// <summary>
        /// Gets the publisher data.
        /// </summary>
        /// <value>
        /// The publisher data.
        /// </value>
        private static List<PublicationData> PublisherData => new List<PublicationData>
        {
            new PublicationData{PublisherName = "Publication",DisplayCode = "Publication2",PublicationTitle = "Publication2", SourceType = SourceType.Digibieb, Isbn = "9789013150991"},
            new PublicationData{PublisherName = "pub123",DisplayCode = "Publication",PublicationTitle = "new343", SourceType = SourceType.Digibieb, Isbn = null },
            new PublicationData{PublisherName = "pub3",DisplayCode = "A_D",PublicationTitle = "Publication", SourceType = SourceType.Digibieb, Isbn = null },
            new PublicationData{PublisherName = "pub2",DisplayCode = "abc2",PublicationTitle = "new3", SourceType = SourceType.Digibieb, Isbn = null }
        };

        /// <summary>
        /// Gets the publisher data with same display code and publication title.
        /// </summary>
        /// <value>
        /// The publisher data with same display code and publication title.
        /// </value>
        private static List<PublicationData> PublisherDataWithSameDisplayCodeAndPublicationTitle => new List<PublicationData>
        {
            new PublicationData{PublisherName = "pub3",DisplayCode = "A_D",PublicationTitle = "A_D", SourceType = SourceType.Digibieb, Isbn = null }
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
        /// Gets the export quarter source usage report request for publisher.
        /// </summary>
        /// <value>
        /// The export quarter source usage report request for publisher.
        /// </value>
        public static SourceUsageReportRequest ExportQuarterSourceUsageReportRequestForPublisher => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2020", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Quarter,
            LoggedInUserCompanyId = 5,
            Publisher = "kluwer",
            PublicationTitle = "0",
            SubSiteId = 1,
            IsPublisher = true
        };

        /// <summary>
        /// Gets the source usage report quarterly request with all departments.
        /// </summary>
        /// <value>
        /// The source usage report quarterly request with all departments.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportQuarterlyRequestWithAllDepartments => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = new List<int> { 2 },
            DepartmentName = "all",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-01-2022", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Quarter,
            LoggedInUserCompanyId = 5,
            Publisher = "All",
            PublicationTitle = "BGU Beerg",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with publication title for quarterly report.
        /// </summary>
        /// <value>
        /// The source usage report request with publication title for quarterly report.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithPublicationTitleForQuarterlyReport => new SourceUsageReportRequest
        {
            ApplicationId = 1,
            CompanyIds = null,
            DepartmentName = "IT",
            FunctionName = "IT",
            StartDate = Convert.ToDateTime("10-02-2020", CultureInfo.InvariantCulture).Date,
            EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
            ReportPeriod = ReportPeriod.Quarter,
            LoggedInUserCompanyId = 5,
            Publisher = "All",
            PublicationTitle = "BGU Berg",
            SubSiteId = 1
        };

        /// <summary>
        /// Gets the source usage report request with company and source types.
        /// </summary>
        /// <value>
        /// The source usage report request with company and source types.
        /// </value>
        public static SourceUsageReportRequest SourceUsageReportRequestWithCompanyAndSourceTypes
        {
            get
            {
                var sourceUsageReportRequest = new SourceUsageReportRequest
                {
                    ApplicationId = 1,
                    CompanyIds = new List<int> { 2 },
                    DepartmentName = "IT",
                    FunctionName = "IT",
                    StartDate = Convert.ToDateTime("10-02-2022", CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime("10-08-2022", CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Year,
                    LoggedInUserCompanyId = 2,
                    Publisher = "alle uitgevers",
                    PublicationTitle = "0",
                    SubSiteId = 0,
                    IsCompanyAdmin = true
                };
                sourceUsageReportRequest.SourceTypes.AddRange(new List<string> { SourceType.Book });
                return sourceUsageReportRequest;
            }
        }

        #endregion
    }
}
