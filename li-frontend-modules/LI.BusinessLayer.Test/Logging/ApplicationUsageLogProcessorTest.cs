using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Logging;
using LI.Data.Repository.Source;
using LI.SolrClient;
using LI.SolrClient.Commands;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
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
    /// Application usage log processor test class
    /// </summary>
    [TestClass]
    public class ApplicationUsageLogProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILogProcessor _target;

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
            _target = new ApplicationUsageLogProcessor(subSiteCode, applicationLogDataFiller, new SolrIndexer(new SolrCommandExecutor(_mockSolrConnection.Object, new DefaultFieldSerializer(), new DefaultQuerySerializer(new DefaultFieldSerializer()))))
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
        /// Scenario: Test "Process" method for application usage log.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            var log = new ApplicationUsageLog
            {
                Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
                EventId = 23,
                SubSiteId = 1,
                Timestamp = new DateTime(2015, 11, 20, 15, 34, 45, DateTimeKind.Unspecified),
                UserId = 11109,
                SearchTypeId = 61,
                SearchText = "recht",
                TotalResult = 20,
                VisitedSource = "NJ"
            };


            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK)
                                     .Callback((ConnectionData connectionData, string postContent) =>
                                     {
                                         actualConnectionData = connectionData;
                                         actualPostContent = postContent;
                                     });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockCustomCacheClient.Setup(x => x.GetItem<EventDTO>(CustomCacheKeys.EventDataCache)).Returns((EventDTO)null);
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });

            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20151120]]></field><field name=\"Year\"><![CDATA[2015]]></field><field name=\"Week\"><![CDATA[47]]></field><field name=\"Quarter\"><![CDATA[4]]></field><field name=\"Month\"><![CDATA[11]]></field><field name=\"EventID\"><![CDATA[23]]></field><field name=\"SearchTypeID\"><![CDATA[61]]></field><field name=\"UserID\"><![CDATA[11109]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"SearchText\"><![CDATA[recht]]></field><field name=\"VisitedSource\"><![CDATA[NJ]]></field><field name=\"TotalResult\"><![CDATA[20]]></field></doc></add>";
            var message = new Message
            {
                Label = MessageQueueType.ApplicationUsageLog,
                Body = JsonConvert.SerializeObject(log)
            };

            //Act
            _target.Process(message.Body);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method with null message.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ProcessWithNullMessageTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK)
                                     .Callback((ConnectionData connectionData, string postContent) =>
                                     {
                                         actualConnectionData = connectionData;
                                         actualPostContent = postContent;
                                     });

            //Act
            _target.Process(null);

            //Assert
            Assert.IsNull(actualConnectionData);
            Assert.IsNull(actualPostContent);
        }

        /// <summary>
        /// Scenario: Test "Process" method with empty.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ProcessWithEmptyDataTest()
        {
            //Arrange
            var log = new ApplicationUsageLog();

            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.BadRequest);
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents()).Verifiable();
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockCustomCacheClient.Setup(x => x.GetItem<EventDTO>(CustomCacheKeys.EventDataCache)).Returns((EventDTO)null);
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });

            var message = new Message
            {
                Label = MessageQueueType.ApplicationUsageLog,
                Body = JsonConvert.SerializeObject(log)
            };

            //Act
            _target.Process(message.Body);

            // Assert
            _mockSolrConnection.Verify(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>()), Times.Once);
        }


        /// <summary>
        /// Scenario: Test "ProcessForDocumentPosition" method for application usage log with document index.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForDocumentPositionTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLog;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockPublicationTitleRepository.Setup(x => x.GetPublicationTitlesWithPublisher()).Returns(MsmqMessageHandlerTest.GetTitles());
            _mockCustomCacheClient.Setup(x => x.GetItem<EventDTO>(CustomCacheKeys.EventDataCache)).Returns((EventDTO)null);
            _mockCustomCacheClient.Setup(x => x.GetItem<PublicationTitleDTO>(CustomCacheKeys.PublicationTitlePublisherMapCache)).Returns((PublicationTitleDTO)null);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20151120]]></field><field name=\"Year\"><![CDATA[2015]]></field><field name=\"Week\"><![CDATA[47]]></field><field name=\"Quarter\"><![CDATA[4]]></field><field name=\"Month\"><![CDATA[11]]></field><field name=\"EventID\"><![CDATA[23]]></field><field name=\"SearchTypeID\"><![CDATA[61]]></field><field name=\"UserID\"><![CDATA[11109]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"SearchText\"><![CDATA[recht]]></field><field name=\"VisitedSource\"><![CDATA[NJ]]></field><field name=\"DocumentPosition\"><![CDATA[1]]></field><field name=\"TotalResult\"><![CDATA[20]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "ProcessForDocumentPosition" method for application usage log with search session.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForSearchSessionTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogForSearchSession;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20151120]]></field><field name=\"Year\"><![CDATA[2015]]></field><field name=\"Week\"><![CDATA[47]]></field><field name=\"Quarter\"><![CDATA[4]]></field><field name=\"Month\"><![CDATA[11]]></field><field name=\"EventID\"><![CDATA[220]]></field><field name=\"SearchTypeID\"><![CDATA[1]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"SearchText\"><![CDATA[recht]]></field><field name=\"SearchSessionId\"><![CDATA[30a1661a-143f-4f71-80a8-5143707f9c68]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "ProcessForSearchSessionFilter" method for application usage log with search session filter.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForSearchSessionFilterTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogForSearchSessionFilter;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20151120]]></field><field name=\"Year\"><![CDATA[2015]]></field><field name=\"Week\"><![CDATA[47]]></field><field name=\"Quarter\"><![CDATA[4]]></field><field name=\"Month\"><![CDATA[11]]></field><field name=\"EventID\"><![CDATA[223]]></field><field name=\"SearchTypeID\"><![CDATA[1]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"FilterPath\"><![CDATA[recht]]></field><field name=\"SearchSessionId\"><![CDATA[30a1661a-143f-4f71-80a8-5143707f9c68]]></field><field name=\"IsRemoved\"><![CDATA[false]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "ProcessForSearchSessionQueryReformulation" method for application usage log with search session query reformulation.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForSearchSessionQueryReformulationTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogForSearchSessionQueryReformulation;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20151120]]></field><field name=\"Year\"><![CDATA[2015]]></field><field name=\"Week\"><![CDATA[47]]></field><field name=\"Quarter\"><![CDATA[4]]></field><field name=\"Month\"><![CDATA[11]]></field><field name=\"EventID\"><![CDATA[227]]></field><field name=\"SearchTypeID\"><![CDATA[1]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"SearchText\"><![CDATA[Rechtspraak]]></field><field name=\"SearchSessionId\"><![CDATA[30a1661a-143f-4f71-80a8-5143707f9c68]]></field><field name=\"Difference\"><![CDATA[0.67]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log with runid map with li.requestid.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessWithRunIdTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogWithRunId;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20190503]]></field><field name=\"Year\"><![CDATA[2019]]></field><field name=\"Week\"><![CDATA[18]]></field><field name=\"Quarter\"><![CDATA[2]]></field><field name=\"Month\"><![CDATA[5]]></field><field name=\"EventID\"><![CDATA[27]]></field><field name=\"SearchTypeID\"><![CDATA[14]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"SearchText\"><![CDATA[recht]]></field><field name=\"RunID\"><![CDATA[d21d4e50-82bc-4a70-8222-c304aa25a984]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log when user login or visits after inactive session of 30 minutes.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessWithUserVisits()
        {
            //Arrange
            string actualPostContent = null;
            var log = UserVisitsApplicationUsageLog;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[771574d6-766b-46ca-9dad-75f610d7178e]]></field><field name=\"TimeStamp\"><![CDATA[" + log.Timestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture) + "]]></field><field name=\"ShortTimeStamp\"><![CDATA[20190603]]></field><field name=\"Year\"><![CDATA[2019]]></field><field name=\"Week\"><![CDATA[23]]></field><field name=\"Quarter\"><![CDATA[2]]></field><field name=\"Month\"><![CDATA[6]]></field><field name=\"EventID\"><![CDATA[231]]></field><field name=\"UserID\"><![CDATA[114907]]></field><field name=\"AppID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"CustomerSegment\"><![CDATA[Companies]]></field><field name=\"CustomerSegmentUnit\"><![CDATA[Legal]]></field><field name=\"LanguageCode\"><![CDATA[nl-NL]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedPostContent, actualPostContent);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log with search session score.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForSearchSessionScoreTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogForSearchSessionScore;
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[2019-09-12T10:04:45.000Z]]></field><field name=\"ShortTimeStamp\"><![CDATA[20190912]]></field><field name=\"Year\"><![CDATA[2019]]></field><field name=\"Week\"><![CDATA[37]]></field><field name=\"Quarter\"><![CDATA[3]]></field><field name=\"Month\"><![CDATA[9]]></field><field name=\"EventID\"><![CDATA[233]]></field><field name=\"SearchTypeID\"><![CDATA[1]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"SearchSessionId\"><![CDATA[30a1661a-143f-4f71-80a8-5143707f9c68]]></field><field name=\"SatisfactionScore\"><![CDATA[80]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log when product removed from cart.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForProductRemovedFromCartTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogForProductRemovedFromCart;
            log.IsbnIssn.AddRange(new List<string> { "9789013167115" });
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[2022-06-02T10:04:45.000Z]]></field><field name=\"ShortTimeStamp\"><![CDATA[20220602]]></field><field name=\"Year\"><![CDATA[2022]]></field><field name=\"Week\"><![CDATA[23]]></field><field name=\"Quarter\"><![CDATA[2]]></field><field name=\"Month\"><![CDATA[6]]></field><field name=\"EventID\"><![CDATA[270]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"LanguageCode\"><![CDATA[nl-NL]]></field><field name=\"ISBNISSN\"><![CDATA[9789013167115]]></field><field name=\"BookTitle\"><![CDATA[Geld in beweging: actualiteiten geld en betalingsverkeer - druk: 1 - 2022]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log when order checkout initiated.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForOrderCheckoutInitiatedTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogForOrderCheckoutInitiated;
            log.IsbnIssn.AddRange(new List<string> { "9789013167115", "9789013166378", "9789013167313", "9789013167535" });
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[2022-06-02T10:04:45.000Z]]></field><field name=\"ShortTimeStamp\"><![CDATA[20220602]]></field><field name=\"Year\"><![CDATA[2022]]></field><field name=\"Week\"><![CDATA[23]]></field><field name=\"Quarter\"><![CDATA[2]]></field><field name=\"Month\"><![CDATA[6]]></field><field name=\"EventID\"><![CDATA[271]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"LanguageCode\"><![CDATA[nl-NL]]></field><field name=\"ISBNISSN\"><![CDATA[9789013167115]]></field><field name=\"ISBNISSN\"><![CDATA[9789013166378]]></field><field name=\"ISBNISSN\"><![CDATA[9789013167313]]></field><field name=\"ISBNISSN\"><![CDATA[9789013167535]]></field><field name=\"OrderAmount\"><![CDATA[221.95]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log when order payment initiated.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessForOrderPaymentInitiatedTest()
        {
            //Arrange
            ConnectionData actualConnectionData = null;
            string actualPostContent = null;
            var log = ApplicationUsageLogForOrderPaymentInitiated;
            log.IsbnIssn.AddRange(new List<string> { "9789013167115", "9789013166378", "9789013167313", "9789013167535" });
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualConnectionData = connectionData; actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            const string expectedUrl = "http://solr.test.legalintelligence.com/solr/Logging/update";
            const string expectedContentType = "text/xml; charset=UTF-8";
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[8291fa11-e07e-4a37-8c29-9d0b62a1c331]]></field><field name=\"TimeStamp\"><![CDATA[2022-06-02T10:04:45.000Z]]></field><field name=\"ShortTimeStamp\"><![CDATA[20220602]]></field><field name=\"Year\"><![CDATA[2022]]></field><field name=\"Week\"><![CDATA[23]]></field><field name=\"Quarter\"><![CDATA[2]]></field><field name=\"Month\"><![CDATA[6]]></field><field name=\"EventID\"><![CDATA[273]]></field><field name=\"UserID\"><![CDATA[1]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"LanguageCode\"><![CDATA[nl-NL]]></field><field name=\"ISBNISSN\"><![CDATA[9789013167115]]></field><field name=\"ISBNISSN\"><![CDATA[9789013166378]]></field><field name=\"ISBNISSN\"><![CDATA[9789013167313]]></field><field name=\"ISBNISSN\"><![CDATA[9789013167535]]></field><field name=\"OrderAmount\"><![CDATA[221.95]]></field><field name=\"PaymentProviderId\"><![CDATA[FVLBNL22]]></field><field name=\"OrderReferenceId\"><![CDATA[00001017]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedUrl, actualConnectionData.Url);
            Assert.AreEqual(expectedPostContent, actualPostContent);
            Assert.AreEqual(expectedContentType, actualConnectionData.ContentType);
        }

        /// <summary>
        /// Scenario: Test "Process" method for application usage log for query assistant.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessWithQueryAssistant()
        {
            //Arrange
            string actualPostContent = null;
            var log = new ApplicationUsageLog
            {
                Id = "771574d6-766b-46ca-9dad-75f610d7178e",
                EventId = EventType.QueryAssistantGenerateQuery,
                SearchSessionId = "121574d6-126b-34ca-9dad-75f780d7178a",
                SubSiteId = 1,
                Timestamp = new DateTime(2019, 06, 03, 15, 34, 45, DateTimeKind.Unspecified),
                UserId = 114907,
                CompanyId = 729,
                Department = "Admin Department",
                ConfigurationId = 1,
                CompletionTokens = 100,                
                PromptTokens = 20,
                TotalTokens = 120,
                Input = "This is test",
                Output = "(\"test\")",
                LanguageCode = CultureCode.DutchNetherlands
            };
            _mockSolrConnection.Setup(x => x.PostToGetStatusCode(It.IsAny<ConnectionData>(), It.IsAny<string>())).Returns(HttpStatusCode.OK).Callback((ConnectionData connectionData, string postContent) => { actualPostContent = postContent; });
            _mockEventRepository.Setup(x => x.GetEvents()).Returns(MsmqMessageHandlerTest.GetEvents());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(log.UserId.Value)).Returns(new AppUserDTO { CompID = 2, Department = "IT", FunctionArea = ".NET" });
            var expectedPostContent = "<?xml version=\"1.0\" encoding=\"utf-8\"?><add><doc><field name=\"ID\"><![CDATA[771574d6-766b-46ca-9dad-75f610d7178e]]></field><field name=\"TimeStamp\"><![CDATA[2019-06-03T10:04:45.000Z]]></field><field name=\"ShortTimeStamp\"><![CDATA[20190603]]></field><field name=\"Year\"><![CDATA[2019]]></field><field name=\"Week\"><![CDATA[23]]></field><field name=\"Quarter\"><![CDATA[2]]></field><field name=\"Month\"><![CDATA[6]]></field><field name=\"EventID\"><![CDATA[306]]></field><field name=\"UserID\"><![CDATA[114907]]></field><field name=\"CompID\"><![CDATA[2]]></field><field name=\"Department\"><![CDATA[IT]]></field><field name=\"FunctionArea\"><![CDATA[.NET]]></field><field name=\"SiteID\"><![CDATA[1]]></field><field name=\"SearchSessionId\"><![CDATA[121574d6-126b-34ca-9dad-75f780d7178a]]></field><field name=\"LanguageCode\"><![CDATA[nl-NL]]></field><field name=\"ConfigurationId\"><![CDATA[1]]></field><field name=\"CompletionTokens\"><![CDATA[100]]></field><field name=\"PromptTokens\"><![CDATA[20]]></field><field name=\"TotalTokens\"><![CDATA[120]]></field><field name=\"Input\"><![CDATA[This is test]]></field><field name=\"Output\"><![CDATA[(\"test\")]]></field></doc></add>";
            var message = JsonConvert.SerializeObject(log);

            //Act
            _target.Process(message);

            //Assert
            Assert.AreEqual(expectedPostContent, actualPostContent);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the application usage log.
        /// </summary>
        /// <value>
        /// The application usage log.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLog => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 23,
            SubSiteId = 1,
            Timestamp = new DateTime(2015, 11, 20, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 11109,
            SearchTypeId = 61,
            SearchText = "recht",
            TotalResult = 20,
            VisitedSource = "NJ",
            DocumentPosition = 1
        };

        /// <summary>
        /// Gets the application usage log.
        /// </summary>
        /// <value>
        /// The application usage log.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogForSearchSession => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 220,
            SubSiteId = 1,
            Timestamp = new DateTime(2015, 11, 20, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            SearchTypeId = 1,
            SearchText = "recht",
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68"
        };

        /// <summary>
        /// Gets the application usage log for search session filter.
        /// </summary>
        /// <value>
        /// The application usage log for search session filter.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogForSearchSessionFilter => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 223,
            SubSiteId = 1,
            Timestamp = new DateTime(2015, 11, 20, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            SearchTypeId = 1,
            FilterPath = "recht",
            IsRemoved = false,
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68"
        };

        /// <summary>
        /// Gets the application usage log for search session query reformulation.
        /// </summary>
        /// <value>
        /// The application usage log for search session query reformulation.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogForSearchSessionQueryReformulation => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 227,
            SubSiteId = 1,
            Timestamp = new DateTime(2015, 11, 20, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            SearchTypeId = 1,
            SearchText = "Rechtspraak",
            Difference = 0.67,
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68"
        };

        /// <summary>
        /// Gets the application usage log with run identifier.
        /// </summary>
        /// <value>
        /// The application usage log with run identifier.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogWithRunId => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 27,
            SubSiteId = 1,
            Timestamp = new DateTime(2019, 05, 03, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            SearchTypeId = 14,
            SearchText = "recht",
            RunId = "d21d4e50-82bc-4a70-8222-c304aa25a984"
        };

        /// <summary>
        /// Gets the user visits application usage log.
        /// </summary>
        /// <value>
        /// The user visits application usage log.
        /// </value>
        private static ApplicationUsageLog UserVisitsApplicationUsageLog => new ApplicationUsageLog
        {
            Id = "771574d6-766b-46ca-9dad-75f610d7178e",
            EventId = EventType.UserVisits,
            SubSiteId = 1,
            Timestamp = new DateTime(2019, 06, 03, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 114907,
            CompanyId = 729,
            Department = "Admin Department",
            CustomerSegment = "Companies",
            CustomerSegmentUnit = "Legal",
            LanguageCode = CultureCode.DutchNetherlands
        };

        /// <summary>
        /// Gets the application usage log for search session score.
        /// </summary>
        /// <value>
        /// The application usage log for search session score.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogForSearchSessionScore => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 233,
            SubSiteId = 1,
            Timestamp = new DateTime(2019, 09, 12, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            SearchTypeId = 1,
            SatisfactionScore = 80,
            SearchSessionId = "30a1661a-143f-4f71-80a8-5143707f9c68"
        };

        /// <summary>
        /// Gets the application usage log for product removed from cart.
        /// </summary>
        /// <value>
        /// The application usage log for product removed from cart.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogForProductRemovedFromCart => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 270,
            SubSiteId = 1,
            Timestamp = new DateTime(2022, 06, 02, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            LanguageCode = CultureCode.DutchNetherlands,
            UserEmailAddress = "test@test.comx",
            BookTitle = "Geld in beweging: actualiteiten geld en betalingsverkeer - druk: 1 - 2022"
        };

        /// <summary>
        /// Gets the application usage log for order checkout initiated.
        /// </summary>
        /// <value>
        /// The application usage log for order checkout initiated.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogForOrderCheckoutInitiated => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 271,
            SubSiteId = 1,
            Timestamp = new DateTime(2022, 06, 02, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            LanguageCode = CultureCode.DutchNetherlands,
            UserEmailAddress = "test@test.comx",
            OrderAmount = 221.95f
        };

        /// <summary>
        /// Gets the application usage log for order payment initiated.
        /// </summary>
        /// <value>
        /// The application usage log for order payment initiated.
        /// </value>
        private static ApplicationUsageLog ApplicationUsageLogForOrderPaymentInitiated => new ApplicationUsageLog
        {
            Id = "8291fa11-e07e-4a37-8c29-9d0b62a1c331",
            EventId = 273,
            SubSiteId = 1,
            Timestamp = new DateTime(2022, 06, 02, 15, 34, 45, DateTimeKind.Unspecified),
            UserId = 1,
            LanguageCode = CultureCode.DutchNetherlands,
            UserEmailAddress = "test@test.comx",
            OrderAmount = 221.95f,
            PaymentProviderId = "FVLBNL22",
            OrderReferenceId = "00001017"
        };

        #endregion
    }
}
