using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Logging
{
    /// <summary>
    /// Source data filler test class
    /// </summary>
    [TestClass]
    public class SourceDataFillerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceDataFiller _target;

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
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockApplicationSettingProvider = new Mock<IApplicationSettingProvider>();
            _mockInternalDocumentSourceRepository = new Mock<IInternalDocumentSourceRepository>();
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            const string subSiteCode = SubSiteCode.DefaultSubSiteCode;
            _target = new SourceDataFiller(subSiteCode, new PublicationTitleCache(_mockCustomCacheClient.Object, _mockPublicationTitleRepository.Object), _mockApplicationSettingProvider.Object, _mockInternalDocumentSourceRepository.Object)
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
                DocumentSource = "NJ"
            };
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockApplicationSettingProvider.Setup(x => x.GetApplicationSetting(Core.Common.Constants.ApplicationSetting.UnknownSourcePublisherNameForReport)).Returns("Diversen");
            _mockInternalDocumentSourceRepository.Setup(x => x.Add(It.IsAny<InternalDocumentSource>()));
            
            //Act
            _target.FillData(logData);

            //Assert
            Assert.AreEqual("Kluwer", logData.Publisher);
        }

        /// <summary>
        /// Scenario: Test "FillData" method for unknown source.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void FillDataForUnknownSourceTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                UserId = 11109,
                CompanyId = 2,
                DocumentSource = "AB"
            };
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockApplicationSettingProvider.Setup(x => x.GetApplicationSetting(Core.Common.Constants.ApplicationSetting.UnknownSourcePublisherNameForReport)).Returns("Diversen");
            _mockInternalDocumentSourceRepository.Setup(x => x.Add(It.IsAny<InternalDocumentSource>()));

            //Act
            _target.FillData(logData);

            //Assert
            Assert.AreEqual("Diversen", logData.Publisher);
        }

        /// <summary>
        /// Scenario: Test "FillData" method for unknown source and null company.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void FillDataForUnknownSourceAndNullCompanyTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                DocumentSource = "AB"
            };
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockApplicationSettingProvider.Setup(x => x.GetApplicationSetting(Core.Common.Constants.ApplicationSetting.UnknownSourcePublisherNameForReport)).Returns("Diversen");
            _mockInternalDocumentSourceRepository.Setup(x => x.Add(It.IsAny<InternalDocumentSource>()));

            //Act
            _target.FillData(logData);

            //Assert
            Assert.IsNull(logData.Publisher);
        }

        /// <summary>
        /// Scenario: Test "FillData" method where publisher name exists.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void FillDataWithPublisherTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                UserId = 11109,
                CompanyId = 2,
                DocumentSource = "NJ",
                Publisher = "Kluwer"
            };
            
            //Act
            _target.FillData(logData);

            //Assert
            Assert.AreEqual("Kluwer", logData.Publisher);
        }

        #endregion
    }
}
