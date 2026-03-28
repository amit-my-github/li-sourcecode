using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Logging;
using LI.Data.Repository.Source;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Messaging;
using System.Net;

namespace LI.BusinessLayer.Test.Logging
{
    /// <summary>
    /// MSMQ message handler test class
    /// </summary>
    [TestClass]
    public class MsmqMessageHandlerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IMsmqMessageHandler _target;
        
        /// <summary>
        /// The _mock solr indexer
        /// </summary>
        private Mock<ISolrIndexer> _mockSolrIndexer;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock event repository
        /// </summary>
        private Mock<IEventRepository> _mockEventRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<Data.Repository.User.IAppUserRepository> _mockAppUserRepository;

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
        /// The solr connection
        /// </summary>
        private Mock<ISolrConnection> _mockSolrConnection;

        /// <summary>
        /// The mock customer segment repository
        /// </summary>
        private Mock<ICustomerSegmentRepository> _mockCustomerSegmentRepository;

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
            _mockSolrIndexer = new Mock<ISolrIndexer>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockEventRepository = new Mock<IEventRepository>();
            _mockAppUserRepository = new Mock<Data.Repository.User.IAppUserRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockApplicationSettingProvider = new Mock<IApplicationSettingProvider>();
            _mockInternalDocumentSourceRepository = new Mock<IInternalDocumentSourceRepository>();
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockSolrConnection = new Mock<ISolrConnection>();
            _mockCustomerSegmentRepository = new Mock<ICustomerSegmentRepository>();
            const string subSiteCode = SubSiteCode.DefaultSubSiteCode;
            var sourceDataFiller = new SourceDataFiller(subSiteCode, new PublicationTitleCache(_mockCustomCacheClient.Object, _mockPublicationTitleRepository.Object), _mockApplicationSettingProvider.Object, _mockInternalDocumentSourceRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            var applicationLogDataFiller = new ApplicationUsageLogDataFiller(subSiteCode, _mockSubSiteInformation.Object, new EventCache(_mockCustomCacheClient.Object, _mockEventRepository.Object), sourceDataFiller, _mockAppUserRepository.Object, _mockCustomerSegmentRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            var logProcessorFactory = new LogProcessorFactory(subSiteCode, new ApplicationUsageLogProcessor(subSiteCode, applicationLogDataFiller, new SolrIndexer(new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), new DefaultQuerySerializer(new DefaultFieldSerializer())))), new SecurityLogProcessor(subSiteCode, _mockSolrIndexer.Object))
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new MsmqMessageHandler(subSiteCode, logProcessorFactory)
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
        /// Scenario: Test "Process" method for security log.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ProcessSecurityLogTest()
        {
            //Arrange
            var log = new SecurityLog
                {
                EventId = 42,
                SubSiteId = 2,
                Timestamp = new DateTime(2015, 11, 20, 15, 34, 45)
            };
            var message = new Message
            {
                Label = MessageQueueType.SecurityLog,
                Body = JsonConvert.SerializeObject(log)
            };
            _mockSolrIndexer.Setup(x => x.Add(It.IsAny<SolrClient.Configuration.SolrConfiguration>(), It.IsAny<List<SolrDocument>>())).Returns(HttpStatusCode.OK);
            
            //Act
            var actual = _target.Process(message);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessApplicationUsageLogTest()
        {
            //Arrange
            var log = new ApplicationUsageLog
            {
                Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
                EventId = 27,
                SubSiteId = 1,
                Timestamp = new DateTime(2015, 11, 20, 15, 34, 45),
                UserId = 11109,
                SearchTypeId = 14,
                DocumentSource = "NJ",
                DocumentUrl = "https://localhost/LIWeb/documents/12089747"
            };
            var message = new Message
            {
                Label = MessageQueueType.ApplicationUsageLog,
                Body = JsonConvert.SerializeObject(log)
            };
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK)
                                     .Callback((ConnectionData connectionData, string postContent) =>
                                     {
                                         actualConnectionData = connectionData;
                                         actualPostContent = postContent;
                                     });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(GetEvents());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(GetTitles());
            _mockCustomCacheClient.Setup(x => x.GetItem<EventDTO>(CustomCacheKeys.EventDataCache)).Returns((EventDTO) null);
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO) null);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO {CompID = 2, Department = "IT", FunctionArea = ".NET"});
            _mockApplicationSettingProvider.Setup(x => x.GetApplicationSetting(Core.Common.Constants.ApplicationSetting.UnknownSourcePublisherNameForReport)).Returns("Diversen");
            _mockInternalDocumentSourceRepository.Setup(x => x.Add(It.IsAny<InternalDocumentSource>()));

            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20151120]]></field><field name=\"Year\"><![CDATA[2015]]></field><field name=\"Week\"><![CDATA[47]]></field><field name=\"Quarter\"><![CDATA[4]]></field><field name=\"Month\"><![CDATA[11]]></field><field name=\"EventID\"><![CDATA[27]]></field><field name=\"SearchTypeID\"><![CDATA[14]]></field><field name=\"UserID\"><![CDATA[11109]]></field><field name=\"DocumentURL\"><![CDATA[https://localhost/LIWeb/documents/12089747]]></field><field name=\"DocumentSource\"><![CDATA[NJ]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"Publisher\"><![CDATA[Kluwer]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field></doc></add>";

            //Act
            var actual = _target.Process(message);

            //Assert
            Assert.IsTrue(actual);
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method for unknown message.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ProcessUnknownMessageTypeTest()
        {
            //Arrange
            var message = new Message
            {
                Label = "Unknown",
                Body = JsonConvert.SerializeObject(11)
            };
            
            //Act
            var actual = _target.Process(message);

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the events.
        /// </summary>
        /// <returns>
        /// Returns events
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<EventDTO> GetEvents()
        {
            return new List<EventDTO>
                {
                    new EventDTO{ EventID = 27, AppID = 1},
                    new EventDTO{ EventID = 23, AppID = 1},
                    new EventDTO{ EventID = 220, AppID = 1},
                    new EventDTO{ EventID = 223, AppID = 1},
                    new EventDTO{ EventID = 227, AppID = 1},
                    new EventDTO{ EventID = 231, AppID = 1}
                };
        }

        /// <summary>
        /// Gets the titles.
        /// </summary>
        /// <returns>
        /// Returns titles
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<PublicationTitleDTO> GetTitles()
        {
            return new List<PublicationTitleDTO>
                {
                    new PublicationTitleDTO{ Displaycode = "NJ", PublisherName = "Kluwer"}
                };
        }

        #endregion
    }
}
