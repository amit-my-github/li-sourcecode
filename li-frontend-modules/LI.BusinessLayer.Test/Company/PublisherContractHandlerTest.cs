using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Publisher contract handler test class
    /// </summary>
    [TestClass]
    public class PublisherContractHandlerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherContractHandler _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock publisher contract report generator
        /// </summary>
        private Mock<IPublisherContractReportGenerator> _mockPublisherContractReportGenerator;

        /// <summary>
        /// The mock publisher contract management
        /// </summary>
        private Mock<IPublisherContractManagement> _mockPublisherContractManagement;

        /// <summary>
        /// The company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The publisher contract repository
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

        /// <summary>
        /// The publication title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPublicationTitleContractRepository;

        /// <summary>
        /// The Application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The mock publication titles repository
        /// </summary>
        private Mock<IPublicationTitlesRepository> _mockPublicationTitlesRepository;

        /// <summary>
        /// The publisher unit of work
        /// </summary>
        private IPublisherUnitOfWork _publisherUnitOfWork;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _mockDirectoryWrapper;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockPublicationTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockPublicationTitlesRepository = new Mock<IPublicationTitlesRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMailManager = new Mock<IMailManager>();
            _mockPublisherContractReportGenerator = new Mock<IPublisherContractReportGenerator>();
            _mockPublisherContractManagement = new Mock<IPublisherContractManagement>();
            _mockLogger = new Mock<ILogger>();
            _mockDirectoryWrapper = new Mock<IDirectoryWrapper>();
            _mockFileWrapper = new Mock<IFileWrapper>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _publisherUnitOfWork = new PublisherUnitOfWork(_mockCompanyAccessRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockPublicationTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockPublicationTitlesRepository.Object, _mockCompanySiteAccessRepository.Object, _mockBatchJobRepository.Object);
            _target = new PublisherContractHandler(SubSiteCode.LegalIntelligence, _publisherUnitOfWork, _mockAccessCodeCache.Object, _mockBatchJobProvider.Object, _mockSubSiteInformation.Object, _mockMailManager.Object, _mockPublisherContractReportGenerator.Object, _mockPublisherContractManagement.Object, _mockLogger.Object, _mockDirectoryWrapper.Object, _mockFileWrapper.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test clean up.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to apply publisher contract when batch job is not active.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyPublisherContractForInactiveBatchJobTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
            _mockPublisherContractRepository.Verify(x => x.GetPublisherContractDetail(), Times.Never);
            _mockPublisherContractManagement.Verify(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>()), Times.Never);
            _mockPublicationTitlesRepository.Verify(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>()), Times.Never);
            _mockPublicationTitlesRepository.Verify(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetLiAdmin(), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteNameByCode(It.IsAny<string>()), Times.Never);
            _mockCompanySiteAccessRepository.Verify(x => x.GetSubSiteAccessCount(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobRepository.Verify(x => x.GetBatchJobDetails(It.IsAny<string>()), Times.Never);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to apply publisher contract.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyPublisherContractTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContractDetail()).Returns(PublisherContractDetailDataSet);
            _mockPublisherContractManagement.SetupSequence(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>())).Returns(new List<int> { 1114, 1743 }).Returns(new List<int> { 1114, 1743 }).Returns((ICollection<int>)null);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet);
            _mockAppUserRepository.SetupSequence(x => x.GetLiAdmin()).Returns(LiAdminDetails).Returns(LiAdminDetails);
            _mockSubSiteInformation.SetupSequence(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence").Returns("Legal Intelligence");
            _mockCompanySiteAccessRepository.SetupSequence(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(2).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeSolrFilterCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllExcludedAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireExcludedSourcesSolrFilterCache()).Verifiable();
            _mockPublisherContractManagement.Setup(x => x.RemoveContractExpireAccessCodes(It.IsAny<int?>())).Returns((DataSet)null);
            _mockPublisherContractReportGenerator.Setup(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>())).Returns(GetBytes);
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.ElementAt(1).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Exactly(1));
            _mockPublisherContractReportGenerator.Verify(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>()), Times.Once());
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once());
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobRepository.Verify(x => x.GetBatchJobDetails(It.IsAny<string>()), Times.Once);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to apply publisher contract when multiple publisher in company found.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyPublisherContractWithMultiplePublisherInCompanyTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContractDetail()).Returns(MultiplePublisherContractDetailDataSet);
            _mockPublisherContractManagement.SetupSequence(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>())).Returns(new List<int> { 1114, 1743 }).Returns((ICollection<int>)null);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(MultiplePublicationTitleDetailsByPublisherDataSet);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(PublicationTitlesByPublisherDataSet).Returns(MultiplePublicationTitlesByPublisherDataSet);
            _mockAppUserRepository.SetupSequence(x => x.GetLiAdmin()).Returns(LiAdminDetails).Returns(LiAdminDetails);
            _mockSubSiteInformation.SetupSequence(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence").Returns("Legal Intelligence");
            _mockCompanySiteAccessRepository.SetupSequence(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(2).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeSolrFilterCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllExcludedAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireExcludedSourcesSolrFilterCache()).Verifiable();
            _mockPublisherContractManagement.Setup(x => x.RemoveContractExpireAccessCodes(It.IsAny<int?>())).Returns((DataSet)null);
            _mockPublisherContractReportGenerator.Setup(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>())).Returns(GetBytes);
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.ElementAt(1).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Exactly(1));
            _mockPublisherContractReportGenerator.Verify(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>()), Times.Once());
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once());
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobRepository.Verify(x => x.GetBatchJobDetails(It.IsAny<string>()), Times.Once);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to apply publisher contract when no publisher contract found.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyPublisherContractForNoPublisherContractTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContractDetail()).Returns((DataSet)null);
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeSolrFilterCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllExcludedAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireExcludedSourcesSolrFilterCache()).Verifiable();
            _mockPublisherContractManagement.Setup(x => x.RemoveContractExpireAccessCodes(It.IsAny<int?>())).Returns((DataSet)null);
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPublisherContractManagement.Verify(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>()), Times.Never);
            _mockPublicationTitlesRepository.Verify(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>()), Times.Never);
            _mockPublicationTitlesRepository.Verify(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetLiAdmin(), Times.Never);
            _mockSubSiteInformation.Verify(x => x.GetSiteNameByCode(It.IsAny<string>()), Times.Never);
            _mockCompanySiteAccessRepository.Verify(x => x.GetSubSiteAccessCount(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobRepository.Verify(x => x.GetBatchJobDetails(It.IsAny<string>()), Times.Never);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to apply publisher contract with inactive access code.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyPublisherContractWithInactiveAccessCodeTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContractDetail()).Returns(PublisherContractDetailDataSet);
            _mockPublisherContractManagement.SetupSequence(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>())).Returns(new List<int> { 1114, 1743 }).Returns(new List<int> { 1114, 1743 }).Returns((ICollection<int>)null);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet);
            _mockAppUserRepository.SetupSequence(x => x.GetLiAdmin()).Returns(LiAdminDetails).Returns(LiAdminDetails);
            _mockSubSiteInformation.SetupSequence(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence").Returns("Legal Intelligence");
            _mockCompanySiteAccessRepository.SetupSequence(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(2).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeSolrFilterCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllExcludedAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireExcludedSourcesSolrFilterCache()).Verifiable();
            _mockPublisherContractManagement.Setup(x => x.RemoveContractExpireAccessCodes(It.IsAny<int?>())).Returns(InactiveAccessCodeDataSet);
            _mockPublisherContractReportGenerator.Setup(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>())).Returns(GetBytes);
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.ElementAt(1).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Exactly(1));
            _mockPublisherContractReportGenerator.Verify(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>()), Times.Once());
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once());
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobRepository.Verify(x => x.GetBatchJobDetails(It.IsAny<string>()), Times.Once);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to apply publisher contract with active access codes.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyPublisherContractWithActiveAccessCodeTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContractDetail()).Returns(PublisherContractDetailDataSet);
            _mockPublisherContractManagement.SetupSequence(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>())).Returns(new List<int> { 1114, 1743 }).Returns(new List<int> { 1114, 1743 }).Returns((ICollection<int>)null);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet);
            _mockAppUserRepository.SetupSequence(x => x.GetLiAdmin()).Returns(LiAdminDetails).Returns(LiAdminDetails);
            _mockSubSiteInformation.SetupSequence(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence").Returns("Legal Intelligence");
            _mockCompanySiteAccessRepository.SetupSequence(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(2).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeSolrFilterCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllExcludedAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireExcludedSourcesSolrFilterCache()).Verifiable();
            _mockPublisherContractManagement.Setup(x => x.RemoveContractExpireAccessCodes(It.IsAny<int?>())).Returns(ActiveAccessCodesDataSet);
            _mockPublisherContractReportGenerator.Setup(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>())).Returns(GetBytes);
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.ElementAt(1).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Exactly(1));
            _mockPublisherContractReportGenerator.Verify(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>()), Times.Once());
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once());
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobRepository.Verify(x => x.GetBatchJobDetails(It.IsAny<string>()), Times.Once);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to apply publisher contract when it throws exception.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ApplyPublisherContractThrowsExceptionTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContractDetail()).Returns(PublisherContractDetailDataSet);
            _mockPublisherContractManagement.SetupSequence(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>())).Returns(new List<int> { 1114, 1743 }).Returns(new List<int> { 1114, 1743 }).Returns((ICollection<int>)null);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet);
            _mockAppUserRepository.SetupSequence(x => x.GetLiAdmin()).Returns(LiAdminDetails).Returns(LiAdminDetails);
            _mockSubSiteInformation.SetupSequence(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence").Returns("Legal Intelligence");
            _mockCompanySiteAccessRepository.SetupSequence(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(2).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeSolrFilterCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllExcludedAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireExcludedSourcesSolrFilterCache()).Verifiable();
            _mockPublisherContractManagement.Setup(x => x.RemoveContractExpireAccessCodes(It.IsAny<int?>())).Returns((DataSet)null);
            _mockPublisherContractReportGenerator.Setup(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>())).Returns(GetBytes);
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.ElementAt(1).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Exactly(1));
            _mockPublisherContractReportGenerator.Verify(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>()), Times.Once());
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once());
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobRepository.Verify(x => x.GetBatchJobDetails(It.IsAny<string>()), Times.Once);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to apply publisher contract when file is not uploaded.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ApplyPublisherContractWhenFileNotUploadTest()
        {
            //Arrange
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockPublisherContractRepository.Setup(x => x.GetPublisherContractDetail()).Returns(PublisherContractDetailDataSet);
            _mockPublisherContractManagement.SetupSequence(x => x.ProcessAllInContractType(It.IsAny<SavePublisherContractRequest>(), It.IsAny<bool>())).Returns(new List<int> { 1114, 1743 }).Returns(new List<int> { 1114, 1743 }).Returns((ICollection<int>)null);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetPublicationTitleDetailsByPublisher(It.IsAny<List<int>>(), It.IsAny<List<int>>())).Returns(PublicationTitleDetailsByPublisherDataSet).Returns(PublicationTitleDetailsByPublisherDataSet);
            _mockPublicationTitlesRepository.SetupSequence(x => x.GetUniquePublicationTitlesByPublisher(It.IsAny<List<int>>(), It.IsAny<int>(), It.IsAny<string>())).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet).Returns(PublicationTitlesByPublisherDataSet);
            _mockAppUserRepository.SetupSequence(x => x.GetLiAdmin()).Returns(LiAdminDetails).Returns(LiAdminDetails);
            _mockSubSiteInformation.SetupSequence(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns("Legal Intelligence").Returns("Legal Intelligence");
            _mockCompanySiteAccessRepository.SetupSequence(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(2).Returns(0);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllAccessCodeSolrFilterCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireAllExcludedAccessCodeCaches()).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireExcludedSourcesSolrFilterCache()).Verifiable();
            _mockPublisherContractManagement.Setup(x => x.RemoveContractExpireAccessCodes(It.IsAny<int?>())).Returns((DataSet)null);
            _mockPublisherContractReportGenerator.Setup(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>())).Returns(GetBytes);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.ApplyPublisherContract();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(EventType.ChangeCompanyAccessRights, expectedApplicationUsageLog.ElementAt(1).EventId);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(2));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllAccessCodeSolrFilterCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireAllExcludedAccessCodeCaches(), Times.Exactly(1));
            _mockAccessCodeCache.Verify(x => x.ExpireExcludedSourcesSolrFilterCache(), Times.Exactly(1));
            _mockPublisherContractReportGenerator.Verify(x => x.GeneratePublisherContractReport(It.IsAny<ICollection<PublisherContractItem>>(), It.IsAny<string>()), Times.Once());
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobReportUploader.Verify(x => x.Upload(It.IsAny<BatchJobReportDetails>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the li admin details.
        /// </summary>
        /// <value>
        /// The li admin details.
        /// </value>
        private static AppUserDTO LiAdminDetails => new AppUserDTO { CompID = 1, FullName = "xzy", CompanyName = "XYZ", UserID = 1, Email = "User1@xyz.com", AdminUserId = 1 };

        /// <summary>
        /// Gets the publisher contract detail data set.
        /// </summary>
        /// <value>
        /// The publisher contract detail data set.
        /// </value>
        private static DataSet PublisherContractDetailDataSet
        {
            get
            {
                var response = new DataSet("PublisherContractDetail")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publisherContractDetailDataTable = PublisherContractDetailDataTable;
                response.Tables.Add(publisherContractDetailDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publisher contract detail data table.
        /// </summary>
        /// <value>
        /// The publisher contract detail data table.
        /// </value>
        private static DataTable PublisherContractDetailDataTable
        {
            get
            {
                var dataTable = new DataTable("PublisherContractDetailDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompId", typeof(int));
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("CompanyName", typeof(string));
                dataTable.Columns.Add("SiteID", typeof(int));
                dataTable.Columns.Add("SiteName", typeof(string));
                dataTable.Columns.Add("SiteCode", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["CompId"] = 748;
                dataRow["PublisherID"] = 7;
                dataRow["CompanyName"] = "Deval Company";
                dataRow["SiteID"] = 3;
                dataRow["SiteName"] = "Public Intelligence";
                dataRow["SiteCode"] = "PI";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompId"] = 748;
                dataRow["PublisherID"] = 7;
                dataRow["CompanyName"] = "Deval Company";
                dataRow["SiteID"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["SiteCode"] = "LI";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompId"] = 34;
                dataRow["PublisherID"] = 3;
                dataRow["CompanyName"] = "Kluwers International";
                dataRow["SiteID"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["SiteCode"] = "LI";
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the publication title details by publisher data set.
        /// </summary>
        /// <value>
        /// The publication title details by publisher data set.
        /// </value>
        private static DataSet PublicationTitleDetailsByPublisherDataSet
        {
            get
            {
                var response = new DataSet("PublicationTitleDetailsByPublisher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitleDetailsByPublisherDataTable = PublicationTitleDetailsByPublisherDataTable;
                response.Tables.Add(publicationTitleDetailsByPublisherDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publication title details by publisher data table.
        /// </summary>
        /// <value>
        /// The publication title details by publisher data table.
        /// </value>
        private static DataTable PublicationTitleDetailsByPublisherDataTable
        {
            get
            {
                var dataTable = new DataTable("PublicationTitleDetailsByPublisherDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("PublicationTitleName", typeof(string));
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("PublisherName", typeof(string));
                dataTable.Columns.Add("Displaycode", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["PublicationTitleName"] = "Tijds. v. Religie, Recht en Beleid";
                dataRow["PublisherID"] = 7;
                dataRow["AccessCode"] = "BJU_TVRRB_NW";
                dataRow["AccessCodeID"] = 1114;
                dataRow["PublisherName"] = "BJU";
                dataRow["Displaycode"] = "B&TV&N";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["PublicationTitleName"] = "Tijds. v. Toezicht";
                dataRow["PublisherID"] = 7;
                dataRow["AccessCode"] = "BJU_TVT_NW";
                dataRow["AccessCodeID"] = 1743;
                dataRow["PublisherName"] = "BJU";
                dataRow["Displaycode"] = "B&T&N";
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the publication titles by publisher data set.
        /// </summary>
        /// <value>
        /// The publication titles by publisher data set.
        /// </value>
        private static DataSet PublicationTitlesByPublisherDataSet
        {
            get
            {
                var response = new DataSet("PublicationTitlesByPublisher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitlesByPublisherDataTable = PublicationTitlesByPublisherDataTable;
                response.Tables.Add(publicationTitlesByPublisherDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publication titles by publisher data table.
        /// </summary>
        /// <value>
        /// The publication titles by publisher data table.
        /// </value>
        private static DataTable PublicationTitlesByPublisherDataTable
        {
            get
            {
                var dataTable = new DataTable("PublicationTitlesByPublisherDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("PubName", typeof(string));
                dataTable.Columns.Add("PublisherID", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["Name"] = "Tijds. v. Religie, Recht en Beleid";
                dataRow["PubName"] = "BJU";
                dataRow["PublisherID"] = 7;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the publisher contract detail data set.
        /// </summary>
        /// <value>
        /// The publisher contract detail data set.
        /// </value>
        private static DataSet MultiplePublisherContractDetailDataSet
        {
            get
            {
                var response = new DataSet("MultiplePublisherContractDetail")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publisherContractDetailDataTable = MultiplePublisherContractDetailDataTable;
                response.Tables.Add(publisherContractDetailDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publisher contract detail data table.
        /// </summary>
        /// <value>
        /// The publisher contract detail data table.
        /// </value>
        private static DataTable MultiplePublisherContractDetailDataTable
        {
            get
            {
                var dataTable = new DataTable("MultiplePublisherContractDetailDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompId", typeof(int));
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("CompanyName", typeof(string));
                dataTable.Columns.Add("SiteID", typeof(int));
                dataTable.Columns.Add("SiteName", typeof(string));
                dataTable.Columns.Add("SiteCode", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["CompId"] = 748;
                dataRow["PublisherID"] = 7;
                dataRow["CompanyName"] = "Deval Company";
                dataRow["SiteID"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["SiteCode"] = "LI";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompId"] = 748;
                dataRow["PublisherID"] = 2;
                dataRow["CompanyName"] = "Deval Company";
                dataRow["SiteID"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["SiteCode"] = "LI";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompId"] = 34;
                dataRow["PublisherID"] = 3;
                dataRow["CompanyName"] = "Kluwers International";
                dataRow["SiteID"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["SiteCode"] = "LI";
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the publication title details by publisher data set.
        /// </summary>
        /// <value>
        /// The publication title details by publisher data set.
        /// </value>
        private static DataSet MultiplePublicationTitleDetailsByPublisherDataSet
        {
            get
            {
                var response = new DataSet("PublicationTitleDetailsByPublisher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitleDetailsByPublisherDataTable = MultiplePublicationTitleDetailsByPublisherDataTable;
                response.Tables.Add(publicationTitleDetailsByPublisherDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publication title details by publisher data table.
        /// </summary>
        /// <value>
        /// The publication title details by publisher data table.
        /// </value>
        private static DataTable MultiplePublicationTitleDetailsByPublisherDataTable
        {
            get
            {
                var dataTable = new DataTable("PublicationTitleDetailsByPublisherDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("PublicationTitleName", typeof(string));
                dataTable.Columns.Add("PublisherID", typeof(int));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeID", typeof(int));
                dataTable.Columns.Add("PublisherName", typeof(string));
                dataTable.Columns.Add("Displaycode", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["PublicationTitleName"] = "Tijds. v. Religie, Recht en Beleid";
                dataRow["PublisherID"] = 7;
                dataRow["AccessCode"] = "BJU_TVRRB_NW";
                dataRow["AccessCodeID"] = 1114;
                dataRow["PublisherName"] = "BJU";
                dataRow["Displaycode"] = "B&TV&N";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["PublicationTitleName"] = "Kluwer Pensioen Online";
                dataRow["PublisherID"] = 2;
                dataRow["AccessCode"] = "KLU_CurBel_S&E_NW";
                dataRow["AccessCodeID"] = 1743;
                dataRow["PublisherName"] = "Kluwers";
                dataRow["Displaycode"] = "K&CS&EN";
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the publication titles by publisher data set.
        /// </summary>
        /// <value>
        /// The publication titles by publisher data set.
        /// </value>
        private static DataSet MultiplePublicationTitlesByPublisherDataSet
        {
            get
            {
                var response = new DataSet("PublicationTitlesByPublisher")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var publicationTitlesByPublisherDataTable = MultiplePublicationTitlesByPublisherDataTable;
                response.Tables.Add(publicationTitlesByPublisherDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the publication titles by publisher data table.
        /// </summary>
        /// <value>
        /// The publication titles by publisher data table.
        /// </value>
        private static DataTable MultiplePublicationTitlesByPublisherDataTable
        {
            get
            {
                var dataTable = new DataTable("PublicationTitlesByPublisherDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("PubName", typeof(string));
                dataTable.Columns.Add("PublisherID", typeof(int));
                var dataRow = dataTable.NewRow();
                dataRow["Name"] = "Kluwer Pensioen Online";
                dataRow["PubName"] = "Kluwers";
                dataRow["PublisherID"] = 2;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the active access codes data set.
        /// </summary>
        /// <value>
        /// The active access codes data set.
        /// </value>
        private static DataSet ActiveAccessCodesDataSet
        {
            get
            {
                var response = new DataSet("ActiveAccessCodes")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var activeAccessCodesTable = ActiveAccessCodesTable;
                response.Tables.Add(activeAccessCodesTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the active access codes data table.
        /// </summary>
        /// <value>
        /// The active access codes data table.
        /// </value>
        private static DataTable ActiveAccessCodesTable
        {
            get
            {

                var dataTable = new DataTable("ActiveAccessCodes")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompanyName", typeof(string));
                dataTable.Columns.Add("CompId", typeof(int));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeId", typeof(int));
                dataTable.Columns.Add("SiteId", typeof(int));
                dataTable.Columns.Add("SiteName", typeof(string));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                dataTable.Columns.Add("PubTitleStartDate", typeof(DateTime));
                dataTable.Columns.Add("PubTitleEndDate", typeof(DateTime));
                var dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "M D Enterprice";
                dataRow["CompId"] = 186;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "Ars Aequi KwartaalSignaal";
                dataRow["AccessCode"] = "ARS_AAK";
                dataRow["AccessCodeID"] = 135;
                dataRow["StartDate"] = new DateTime(2011, 02, 23);
                dataRow["EndDate"] = new DateTime(2012, 04, 23);
                dataRow["PubTitleStartDate"] = new DateTime(2011, 02, 23);
                dataRow["PubTitleEndDate"] = new DateTime(DateTime.Now.Year + 2, 04, 23);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "M D Enterprice";
                dataRow["CompId"] = 186;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "AA - Ars Aequi Maandblad";
                dataRow["AccessCode"] = "ARS_AA";
                dataRow["AccessCodeID"] = 136;
                dataRow["StartDate"] = new DateTime(2011, 02, 23);
                dataRow["EndDate"] = new DateTime(2012, 04, 23);
                dataRow["PubTitleStartDate"] = new DateTime(2011, 02, 23);
                dataRow["PubTitleEndDate"] = new DateTime(DateTime.Now.Year + 2, 04, 23);
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the inactive access code data set.
        /// </summary>
        /// <value>
        /// The inactive access code data set.
        /// </value>
        private static DataSet InactiveAccessCodeDataSet
        {
            get
            {
                var response = new DataSet("PublishersContractDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var inactiveAccessCodeDataTable = InactiveAccessCodeDataTable;
                response.Tables.Add(inactiveAccessCodeDataTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the inactive access code data table.
        /// </summary>
        /// <value>
        /// The inactive access code data table.
        /// </value>
        private static DataTable InactiveAccessCodeDataTable
        {
            get
            {
                var dataTable = new DataTable("InactiveAccessCodeDataTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Clear();
                dataTable.Columns.Add("CompanyName", typeof(string));
                dataTable.Columns.Add("CompId", typeof(int));
                dataTable.Columns.Add("Title", typeof(string));
                dataTable.Columns.Add("AccessCode", typeof(string));
                dataTable.Columns.Add("AccessCodeId", typeof(int));
                dataTable.Columns.Add("SiteId", typeof(int));
                dataTable.Columns.Add("SiteName", typeof(string));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                var dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "AAK - Ars Aequi KwartaalSignaal";
                dataRow["AccessCode"] = "ARS_AAK";
                dataRow["AccessCodeID"] = 135;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2002, 12, 31);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "AA - Ars Aequi Maandblad";
                dataRow["AccessCode"] = "ARS_AA";
                dataRow["AccessCodeID"] = 136;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = DBNull.Value;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 1;
                dataRow["SiteName"] = "Legal Intelligence";
                dataRow["Title"] = "Jurisprudentie Media- en Informatierecht - Juris. Media- en Informatierecht";
                dataRow["AccessCode"] = "ARS_JPB_MediaEnInfo";
                dataRow["AccessCodeID"] = 143;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2002, 12, 31);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 2;
                dataRow["SiteName"] = "Tax Intelligence";
                dataRow["Title"] = "--";
                dataRow["AccessCode"] = "KLU_Ass";
                dataRow["AccessCodeID"] = 5;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2003, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 2;
                dataRow["SiteName"] = "Tax Intelligence";
                dataRow["Title"] = "--";
                dataRow["AccessCode"] = "KLU_Gro";
                dataRow["AccessCodeID"] = 8;
                dataRow["StartDate"] = DBNull.Value;
                dataRow["EndDate"] = new DateTime(2003, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 2;
                dataRow["SiteName"] = "Tax Intelligence";
                dataRow["Title"] = "Executief - Executief : Maandblad v. Burgerlijke Rechtsvordering";
                dataRow["AccessCode"] = "BJU_EXEC";
                dataRow["AccessCodeID"] = 118;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2004, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 3;
                dataRow["SiteName"] = "Public Intelligence";
                dataRow["Title"] = "BJu boeken - Algemeen";
                dataRow["AccessCode"] = "BJU_LIBRA_NW";
                dataRow["AccessCodeID"] = 2218;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2004, 01, 01);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["CompanyName"] = "ABC";
                dataRow["CompId"] = 1;
                dataRow["SiteId"] = 3;
                dataRow["SiteName"] = "Public Intelligence";
                dataRow["Title"] = "BJu boeken - Arbeidsrecht en socialezekerheidsrecht";
                dataRow["AccessCode"] = "BJU_LIBRA_NW";
                dataRow["AccessCodeID"] = 2218;
                dataRow["StartDate"] = new DateTime(2001, 01, 01);
                dataRow["EndDate"] = new DateTime(2004, 01, 01);
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <value>
        /// The batch job details.
        /// </value>
        private static BatchJob BatchJobDetails => new BatchJob
        {
            Id = 1,
            JobCode = BatchJobCodes.PublisherContractService,
            Description = "Apply publisher contracts All-In.",
            ToRecipients = "info@li.comx",
            CcRecipients = "abc@gmail.comx"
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
                const string bytes = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(bytes);
            }
        }
        #endregion
    }
}
