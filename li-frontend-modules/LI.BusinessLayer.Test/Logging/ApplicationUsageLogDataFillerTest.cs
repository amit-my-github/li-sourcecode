using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.Logging;
using LI.Data.Repository.Source;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using IAppUserRepository = LI.Data.Repository.User.IAppUserRepository;

namespace LI.BusinessLayer.Test.Logging
{
    /// <summary>
    /// Application usage log data filler test class
    /// </summary>
    [TestClass]
    public class ApplicationUsageLogDataFillerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IApplicationUsageLogDataFiller _target;

        /// <summary>
        /// The mock event repository
        /// </summary>
        private Mock<IEventRepository> _mockEventRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock application setting provider
        /// </summary>
        private Mock<IApplicationSettingProvider> _mockApplicationSettingProvider;

        /// <summary>
        /// The mock internal document source repository
        /// </summary>
        private Mock<IInternalDocumentSourceRepository> _mockInternalDocumentSourceRepository;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock customer segment repository
        /// </summary>
        private Mock<ICustomerSegmentRepository> _mockCustomerSegmentRepository;
        
        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;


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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockEventRepository = new Mock<IEventRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockApplicationSettingProvider = new Mock<IApplicationSettingProvider>();
            _mockInternalDocumentSourceRepository = new Mock<IInternalDocumentSourceRepository>();
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockCustomerSegmentRepository = new Mock<ICustomerSegmentRepository>();
            const string subSiteCode = SubSiteCode.DefaultSubSiteCode;
            var sourceDataFiller = new SourceDataFiller(subSiteCode, new PublicationTitleCache(_mockCustomCacheClient.Object, _mockPublicationTitleRepository.Object), _mockApplicationSettingProvider.Object, _mockInternalDocumentSourceRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new ApplicationUsageLogDataFiller(subSiteCode, _mockSubSiteInformation.Object, new EventCache(_mockCustomCacheClient.Object, _mockEventRepository.Object), sourceDataFiller, _mockAppUserRepository.Object, _mockCustomerSegmentRepository.Object)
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
        /// Scenario: Test "FillData" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void FillDataTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                UserId = 11109,
                CompanyId = 2,
                DocumentSource = "NJ",
                EventId = 27,
                SearchTypeId = 14
            };
            FillDataCommonArrange();

            //Act
            _target.FillData(logData);

            //Assert
            Assert.AreEqual("Kluwer", logData.Publisher);
            Assert.AreEqual(2, logData.CompanyId);
            Assert.AreEqual("IT", logData.Department);
            Assert.AreEqual(".NET", logData.FunctionArea);
            Assert.AreNotEqual(DateTime.MinValue, logData.Timestamp);
            Assert.AreEqual(1, logData.SubSiteId);
            Assert.AreEqual(1, logData.ApplicationId);
            Assert.AreEqual("Legal", logData.CustomerSegmentUnit);
            Assert.AreEqual("Companies", logData.CustomerSegment);
        }

        /// <summary>
        /// Scenario: Test "FillData" method with null event.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void FillDataWithNullEventTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                UserId = 11109,
                CompanyId = 2,
                DocumentSource = "NJ",
                SubSiteId = 1
            };
            FillDataCommonArrange();

            //Act
            _target.FillData(logData);

            //Assert
            Assert.IsNull(logData.ApplicationId);
        }

        /// <summary>
        /// Scenario: Test "FillData" method with null event data.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void FillDataWithNullEventDataTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                UserId = 11109,
                CompanyId = 2,
                DocumentSource = "NJ",
                SubSiteId = 1,
                EventId = 27,
                SearchTypeId = 14,
                Department = "IT",
                IsUserDataSet = true
            };
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockEventRepository.Setup(x => x.GetEvents()).Returns((List<EventDTO>)null);
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockCustomCacheClient.Setup(x => x.GetItem<EventDTO>(CustomCacheKeys.EventDataCache)).Returns((EventDTO)null);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(logData.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            _mockApplicationSettingProvider.Setup(x => x.GetApplicationSetting(Core.Common.Constants.ApplicationSetting.UnknownSourcePublisherNameForReport)).Returns("Diversen");
            _mockInternalDocumentSourceRepository.Setup(x => x.Add(It.IsAny<InternalDocumentSource>()));
            _mockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.FillData(logData);

            //Assert
            Assert.IsNull(logData.ApplicationId);
        }

        /// <summary>
        /// Fills the data common arrange.
        /// </summary>
        private void FillDataCommonArrange()
        {
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockCustomCacheClient.Setup(x => x.GetItem<EventDTO>(CustomCacheKeys.EventDataCache)).Returns((EventDTO)null);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            _mockApplicationSettingProvider.Setup(x => x.GetApplicationSetting(Core.Common.Constants.ApplicationSetting.UnknownSourcePublisherNameForReport)).Returns("Diversen");
            _mockInternalDocumentSourceRepository.Setup(x => x.Add(It.IsAny<InternalDocumentSource>()));
            _mockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(new SiteInformationDTO { ID = 1 });
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegmentOfCompany(It.IsAny<int>())).Returns(new CustomerSegmentDTO {Name = "Companies", CustomerSegmentUnitName = "Legal"});
        }

        #endregion
    }
}
